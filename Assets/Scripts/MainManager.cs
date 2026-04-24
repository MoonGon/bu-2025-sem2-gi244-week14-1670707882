using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public string version;
        public Color TeamColor;
        public string PlayerName;
    }

    public void SaveColor()
    {
        string folder = Application.persistentDataPath; //"C:\\Users\\Admins";
        string fileName = "savefile.json";
        string fullPath = Path.Combine(folder, fileName);

        SaveData data = new SaveData();
        data.TeamColor = TeamColor;
        string j = JsonUtility.ToJson(data);
        Debug.Log(j);
        Debug.Log(fullPath);

        //PlayerPrefs.SetString("SaveData", j);

        File.WriteAllText(fullPath, j);

        //PlayerPrefs.SetFloat("TeamColor.r", TeamColor.r);
        //PlayerPrefs.SetFloat("TeamColor.g", TeamColor.g);
        //PlayerPrefs.SetFloat("TeamColor.b", TeamColor.b);
        //PlayerPrefs.SetFloat("TeamColor.a", TeamColor.a);
    }

    public void LoadColor()
    {
        string folder = Application.persistentDataPath; //"C:\\Users\\Admins";
        string fileName = "savefile.json";
        string fullPath = Path.Combine(folder, fileName);
        if (File.Exists(fullPath))
        {
            string j = File.ReadAllText(fullPath);
            //string j = PlayerPrefs.GetString("SaveData", "");
            var data = JsonUtility.FromJson<SaveData>(j);
            TeamColor = data.TeamColor;
        }
        //TeamColor.r = PlayerPrefs.GetFloat("Teamcolor.r");
        //TeamColor.g = PlayerPrefs.GetFloat("Teamcolor.g");
        //TeamColor.b = PlayerPrefs.GetFloat("Teamcolor.b");
        //TeamColor.a = PlayerPrefs.GetFloat("Teamcolor.a");

    }
}
