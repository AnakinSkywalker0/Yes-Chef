using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using YesChef.Characters;

namespace YesChef.Tests
{
    /// <summary>
    /// Opens the real Kitchen scene before each test, so layout tests check the kitchen exactly as players get it.
    /// </summary>
    public abstract class KitchenSceneTestBase
    {
        protected PlayerController Chef { get; private set; }

        [SetUp]
        public void LoadKitchen()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Kitchen.unity");
            Chef = Object.FindFirstObjectByType<PlayerController>();
            Chef.GetComponent<CharacterController>().enabled = false;
        }
    }
}
