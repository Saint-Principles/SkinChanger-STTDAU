using System.Text.Json;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(SkinChanger.Core), "SkinChanger", "1.0.0", "MasterHell", null)]
[assembly: MelonColor(8, 0, 255, 120)]

namespace SkinChanger
{
    public struct Skin
    {
        public string FurColor { get; set; }
        public int Hat { get; set; }
        public int Antenna { get; set; }
        public int ExtraHeadgear { get; set; }
        public int Clothing { get; set; }
        public int ExtraAccessories { get; set; }

        public Skin(string furColor, int hats, int antennas,
                    int extraHeadgear, int clothing, int extraAccessories) : this()
        {
            FurColor = furColor;
            Hat = hats;
            Antenna = antennas;
            ExtraHeadgear = extraHeadgear;
            Clothing = clothing;
            ExtraAccessories = extraAccessories;
        }

        public override readonly string ToString()
        {
            return string.Concat
            (
                FurColor +
                " | " +
                Hat +
                " | " +
                Antenna +
                " | " +
                ExtraHeadgear +
                " | " +
                Clothing +
                " | " +
                ExtraAccessories
            );
        }
    }

    public class Core : MelonMod
    {
        private Skin[] _skinsList;

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");

            _skinsList =
            [
                new Skin("#000000", 67, 0, 0, 1, 12),
                new Skin("#000000", 13, 0, 14, 6, 0)
            ];
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            if (buildIndex == 1)
            {
                _skinsList = LoadSkinsListFromFile();
                int randomIndex = UnityEngine.Random.Range(0, _skinsList.Length);
                ApplySkin(_skinsList[randomIndex]);
            }
        }

        private void ApplySkin(Skin skin)
        {
            (string key, int value)[] attributes =
            [
                ("hat", skin.Hat),
                ("antenna", skin.Antenna),
                ("facegear", skin.ExtraHeadgear),
                ("clothing", skin.Clothing),
                ("accessories", skin.ExtraAccessories)
            ];

            PlayerPrefs.SetString("furcolor", skin.FurColor);

            foreach (var attribute in attributes)
                PlayerPrefs.SetInt(attribute.key, attribute.value);
        }
        
        private void SaveSkinsListToFile()
        {
            string path = "UserData/SkinChanger/SkinsList.txt";
            var json = JsonSerializer.Serialize(_skinsList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        private Skin[] LoadSkinsListFromFile()
        {
            string path = "UserData/SkinChanger/SkinsList.txt";
            string directory = Path.GetDirectoryName(path)!;
            
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(path))
            {
                SaveSkinsListToFile();

                return _skinsList;
            }

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Skin[]>(json) ?? [];
        }
    }
}