namespace GCloud.MSDK
{
	public class UnityEditorData
	{
		private const string AndroidConfigPath = "Plugins/Android/assets/MSDKConfig.ini";

		private const string iOSConfigPath = "Plugins/iOS/GCloudSDK/MSDKPIXCore/MSDKAppSetting.bundle/MSDKConfig.ini";

		public static string OverrideOpenId { get; set; }

		private static string dataFilePath
		{
			get
			{
				string result = "Assets/Editor/MSDK/Scripts/UnityEditor/Data/";
				if (Directory.Exists(Path.Combine(Application.dataPath, "GCloudSDK/Scripts/MSDKPIXCore/MSDKPIX")))
				{
					result = "Assets/GCloudSDK/Scripts/MSDKPIXCore/MSDKPIX/UnityEditor/Data/";
				}
				return result;
			}
		}

		public static string GetLoginData(int methodId, string channel = "", string subChannel = "")
		{
			string text = GetData(dataFilePath + channel + subChannel + "LoginData.txt");
			if (!string.IsNullOrEmpty(channel) && !string.IsNullOrEmpty(text))
			{
				WriteLoginData(text);
			}
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					MSDKLoginRet mSDKLoginRet = new MSDKLoginRet(text);
					mSDKLoginRet.MethodNameId = methodId;
					mSDKLoginRet.Token = "MSDKLOGINMOCKER_51433213c2e72a6304fb805b10a2201d";
					if (!string.IsNullOrEmpty(OverrideOpenId))
					{
						mSDKLoginRet.OpenId = OverrideOpenId;
						mSDKLoginRet.UserName = OverrideOpenId;
					}
					text = mSDKLoginRet.ToString();
				}
				catch (Exception ex)
				{
					MSDKLog.Log("Wrong MSDKLoginRet data " + text);
					MSDKLog.Log(ex.StackTrace);
				}
			}
			return text;
		}

		public static string GetLogoutData()
		{
			return GetData(dataFilePath + "LogoutData.txt");
		}

		private static string GetData(string filePath)
		{
			if (File.Exists(filePath))
			{
				return File.ReadAllText(filePath);
			}
			MSDKLog.Log("File Not Exist, " + filePath);
			File.Create(filePath);
			return string.Empty;
		}

		private static void WriteLoginData(string data)
		{
			string path = dataFilePath + "LoginData.txt";
			try
			{
				File.WriteAllText(path, data);
			}
			catch (Exception ex)
			{
				MSDKLog.Log(ex.StackTrace);
			}
		}

		public static string GetConfig(string key)
		{
			string text = Path.Combine(Application.dataPath, "Plugins/Android/assets/MSDKConfig.ini");
			text = Path.Combine(Application.dataPath, "Plugins/Android/assets/MSDKConfig.ini");
			if (!File.Exists(text))
			{
				UnityEngine.Debug.LogError("There is no MSDKConfig.ini in Android SDK, path = Plugins/Android/assets/MSDKConfig.ini");
				return string.Empty;
			}
			string[] array = File.ReadAllLines(text);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains("="))
				{
					string[] array2 = array[i].Split('=');
					string text2 = array2[0].Trim();
					string result = array2[1].Trim();
					if (text2.Equals(key))
					{
						return result;
					}
				}
			}
			return string.Empty;
		}
	}
}
