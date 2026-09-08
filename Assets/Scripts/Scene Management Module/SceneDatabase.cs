using System.Collections.Generic;
using UnityEngine.SceneManagement;

public static class SceneDatabase
{
    /// <summary>
    /// Can load scenes simultaneously up to the number of predefined slots
    /// </summary>
    public class Slots
    {
        public const string Title = "Title";
        public const string StageSelection = "StageSelection";
        public const string Stage = "Stage";
        public const string Pause = "Pause";
        public const string Settings = "Settings";
    }

    /// <summary>
    /// Should be one of the scene names in the Build Profile
    /// </summary>
    public class Scenes
    {
        public const string TitleScene = "TitleScene";
        public const string Stage1 = "StageScene";
        public const string PauseScene = "PauseScene";
        public const string SettingsScene = "SettingsScene";
    }
    
    public static readonly Dictionary<string, string> NextStages = new()
    {
        /*
        [Scenes.Stage1] = Scenes.Ch1_2,
        [Scenes.Ch1_2] = Scenes.Ch1_Boss,
        [Scenes.Ch1_Boss] = Scenes.Clear
        */
    };

    public static int GetBuildIndex(string sceneName)
    {
        return SceneManager.GetSceneByName(sceneName).buildIndex;
    }
}
