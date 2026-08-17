using LBoLEntitySideloader;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace lbol_community_events.ImageLoader
{
    public sealed class TrukeImageLoader
    {
        public static string file_extension = ".png";

        /// <summary>
        /// Stores the parent for effect objects
        /// </summary>
        public static GameObject effectParent;
        /// <summary>
        /// Stores each effect
        /// </summary>
        public static Dictionary<string, GameObject> effectObjects = new Dictionary<string, GameObject>();
        public static GameObject LoadEffectGameObject(string imageName)
        {
            // If parent doesnt exist, create it.
            if (effectParent == null)
            {
                Debug.Log("Spawned effect parent");
                GameObject parent = new GameObject("EffectParent");
                GameObject.DontDestroyOnLoad(parent);
                effectParent = parent;
                // Offset it so its children go offscreen
                effectParent.transform.position = new Vector3(-10, 0, 0);
            }

            // If object already exists, use it.
            if (effectObjects.TryGetValue(imageName, out var effectGOExists))
            {
                return effectGOExists;
            }

            // Get image for effect
            string imagePath = imageName + file_extension;
            Sprite effectSprite = ResourceLoader.LoadSprite(imagePath, BepinexPlugin.embeddedSource, ppu: 256);

            Debug.Log($"Trying to load {imageName}");

            // Welp. Create empty object.
            if (effectSprite == null)
            {
                // Handle error: log a warning if the sprite couldn't be loaded
                Debug.LogWarning($"Failed to load effect sprite at path: {imagePath}");
                return new GameObject(imageName + "_Failed");
            }

            // Create effect
            GameObject effectGO = new GameObject(imageName + "_Effect");

            // It becomes a child baby
            effectGO.transform.parent = effectParent.transform;
            // see the class
            effectGO.AddComponent<EffectHider>();

            // Add sprite renderer and set the image
            SpriteRenderer renderer = effectGO.AddComponent<SpriteRenderer>();
            renderer.sprite = effectSprite;

            // Dummy particle system because effect widgets are particles
            ParticleSystem ps = effectGO.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.stopAction = ParticleSystemStopAction.Disable; 
            var emission = ps.emission;
            emission.enabled = false;

            Debug.Log($"Spawning the effect object of {imageName} successful!");
            return effectGO;
        }

        /// <summary>
        /// This class moves the local position of an effect object to 0.
        /// In the basegame, effects are stored as prefabs in the game files. So they can just be loaded from there.
        /// However, we can't just store prefabs in here. We need to create a game object in the scene for effects to copy from.
        /// But if we do that, then the image will just appear jarringly in the middle of the screen.
        /// Trying to disable the object or its sprite will just make it not work or appear when using the effect.
        /// Trying to change the position immediately after spawning doesnt work, because the game will set its position to 0 anyway.
        /// Therefore, we need to delay the repositioning by 1 frame.
        /// HOWEVER, doing just that will make the effect be offset whenever it is spawned in.
        /// But! Its offset seems to be determined by its *local* position.
        /// Therefore, the workaround I found was to make a parent object, offset that, 
        /// and then make the effect objects be children to it with a local pos of 0.
        /// </summary>
        public class EffectHider :MonoBehaviour
        {
            void Start()
            {
                // We don't want the clones to be offset.
                if (!name.Contains("Clone")){
                    StartCoroutine(HideAfterFrame());
                }
            }

            IEnumerator HideAfterFrame()
            {
                if (TryGetComponent<SpriteRenderer>(out  var renderer)) 
                {
                    renderer.enabled = false;
                }
                yield return null;
                transform.localPosition = new Vector3(0,0,0);
                if (renderer != null) {
                    renderer.enabled = true;
                }
                Debug.Log("Truke Exists!");

                //int i = 0;
                //while (i < 10){
                //    yield return new WaitForSeconds(1);
                //    i++;
                //    Debug.Log($"After {i} seconds, Truke still exists!");
                //}
            }

            //void OnDestroy()
            //{
            //    Debug.Log("Truke destroyed :(");
            //}
        }

        public static Sprite LoadSprite(IdContainer ID)
        {
            return ResourceLoader.LoadSprite(ID + file_extension, BepinexPlugin.embeddedSource);
        }
    }
}