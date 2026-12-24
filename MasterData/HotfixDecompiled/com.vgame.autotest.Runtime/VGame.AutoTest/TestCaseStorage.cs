namespace VGame.AutoTest
{
	public static class TestCaseStorage
	{
		[Serializable]
		private class BundledManifest
		{
			public List<ManifestEntry> testCases;
		}

		[Serializable]
		private class ManifestEntry
		{
			public string name;
		}

		public static string GetReadPath()
		{
			return Application.streamingAssetsPath + "/AutoTestCases";
		}

		public static string GetWritePath()
		{
			return Path.Combine(Application.persistentDataPath, "AutoTestCases");
		}

		public static void Save(string name, TestCaseData data)
		{
			data.Name = name;
			data.TotalEvents = data.Events.Count;
			string writePath = GetWritePath();
			if (!Directory.Exists(writePath))
			{
				Directory.CreateDirectory(writePath);
			}
			string text = Path.Combine(writePath, name + ".json");
			string text2 = text + ".tmp";
			string contents = JsonConvert.SerializeObject(data, Formatting.Indented, new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore
			});
			File.WriteAllText(text2, contents);
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(text2, text);
			AutoTestLog.Info("Saved: " + text);
		}

		public static TestCaseData Load(string name)
		{
			string text = null;
			string path = Path.Combine(GetWritePath(), name + ".json");
			if (File.Exists(path))
			{
				try
				{
					text = File.ReadAllText(path);
				}
				catch (Exception ex)
				{
					AutoTestLog.Error("Read error: " + ex.Message);
				}
			}
			if (text == null)
			{
				text = ReadFromStreamingAssets(name + ".json");
			}
			if (string.IsNullOrEmpty(text))
			{
				AutoTestLog.Error("Test case not found: " + name);
				return null;
			}
			try
			{
				return JsonConvert.DeserializeObject<TestCaseData>(text);
			}
			catch (Exception ex2)
			{
				AutoTestLog.Error("Parse error for '" + name + "': " + ex2.Message);
				return null;
			}
		}

		public static List<string> ListAll()
		{
			HashSet<string> hashSet = new HashSet<string>();
			string writePath = GetWritePath();
			if (Directory.Exists(writePath))
			{
				string[] files = Directory.GetFiles(writePath, "*.json");
				for (int i = 0; i < files.Length; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
					if (IsListableCase(fileNameWithoutExtension))
					{
						hashSet.Add(fileNameWithoutExtension);
					}
				}
			}
			LoadBundledManifest(hashSet);
			List<string> list = new List<string>(hashSet);
			list.Sort();
			return list;
		}

		private static bool IsListableCase(string nameNoExt)
		{
			if (nameNoExt != "manifest" && nameNoExt != "auto_test_init")
			{
				return !nameNoExt.EndsWith("_autosave");
			}
			return false;
		}

		public static bool Delete(string name)
		{
			string path = Path.Combine(GetWritePath(), name + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
				AutoTestLog.Info("Deleted: " + name);
				return true;
			}
			return false;
		}

		public static string LoadRawConfig(string fileNameWithExt)
		{
			string path = Path.Combine(GetWritePath(), fileNameWithExt);
			if (File.Exists(path))
			{
				try
				{
					return File.ReadAllText(path);
				}
				catch (Exception ex)
				{
					AutoTestLog.Error("Config read error (" + fileNameWithExt + "): " + ex.Message);
				}
			}
			return ReadFromStreamingAssets(fileNameWithExt);
		}

		public static bool SaveRawConfig(string fileNameWithExt, Action<Dictionary<string, object>> mutate)
		{
			if (mutate == null)
			{
				return false;
			}
			Dictionary<string, object> dictionary = null;
			string value = LoadRawConfig(fileNameWithExt);
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(value);
				}
				catch (Exception ex)
				{
					AutoTestLog.Warn("Config parse failed, rewriting fresh (" + fileNameWithExt + "): " + ex.Message);
				}
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			try
			{
				mutate(dictionary);
			}
			catch (Exception ex2)
			{
				AutoTestLog.Error("Config mutate error (" + fileNameWithExt + "): " + ex2.Message);
				return false;
			}
			try
			{
				string writePath = GetWritePath();
				if (!Directory.Exists(writePath))
				{
					Directory.CreateDirectory(writePath);
				}
				string text = Path.Combine(writePath, fileNameWithExt);
				string text2 = text + ".tmp";
				string contents = JsonConvert.SerializeObject(dictionary, Formatting.Indented);
				File.WriteAllText(text2, contents);
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(text2, text);
				AutoTestLog.Info("Saved config: " + text);
				return true;
			}
			catch (Exception ex3)
			{
				AutoTestLog.Error("Config write error (" + fileNameWithExt + "): " + ex3.Message);
				return false;
			}
		}

		public static bool Exists(string name)
		{
			if (File.Exists(Path.Combine(GetWritePath(), name + ".json")))
			{
				return true;
			}
			return !string.IsNullOrEmpty(ReadFromStreamingAssets(name + ".json"));
		}

		private static string ReadFromStreamingAssets(string fileName)
		{
			return ReadFromAndroidAssets("AutoTestCases/" + fileName);
		}

		private static string ReadFromAndroidAssets(string relativePath)
		{
			AndroidJavaObject androidJavaObject = null;
			AndroidJavaObject androidJavaObject2 = null;
			AndroidJavaObject androidJavaObject3 = null;
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				using AndroidJavaObject androidJavaObject4 = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				using AndroidJavaObject androidJavaObject5 = androidJavaObject4.Call<AndroidJavaObject>("getAssets", Array.Empty<object>());
				androidJavaObject = androidJavaObject5.Call<AndroidJavaObject>("open", new object[1] { relativePath });
				if (androidJavaObject == null)
				{
					return null;
				}
				androidJavaObject2 = new AndroidJavaObject("java.io.InputStreamReader", androidJavaObject, "UTF-8");
				androidJavaObject3 = new AndroidJavaObject("java.io.BufferedReader", androidJavaObject2);
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				while (true)
				{
					string text = androidJavaObject3.Call<string>("readLine", Array.Empty<object>());
					if (text == null)
					{
						break;
					}
					if (!flag)
					{
						stringBuilder.Append('\n');
					}
					stringBuilder.Append(text);
					flag = false;
				}
				string text2 = stringBuilder.ToString();
				return (text2.Length == 0) ? null : text2;
			}
			catch (Exception ex)
			{
				if (ex.Message == null || !ex.Message.Contains("FileNotFoundException"))
				{
					AutoTestLog.Warn("Android asset read failed for '" + relativePath + "': " + ex.Message);
				}
				return null;
			}
			finally
			{
				if (androidJavaObject3 != null)
				{
					try
					{
						androidJavaObject3.Call("close");
					}
					catch
					{
					}
					androidJavaObject3.Dispose();
				}
				androidJavaObject2?.Dispose();
				androidJavaObject?.Dispose();
			}
		}

		private static void LoadBundledManifest(HashSet<string> names)
		{
			string text = ReadFromStreamingAssets("manifest.json");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			try
			{
				BundledManifest bundledManifest = JsonUtility.FromJson<BundledManifest>(text);
				if (bundledManifest?.testCases == null)
				{
					return;
				}
				foreach (ManifestEntry testCase in bundledManifest.testCases)
				{
					if (!string.IsNullOrEmpty(testCase.name) && IsListableCase(testCase.name))
					{
						names.Add(testCase.name);
					}
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("Failed to parse manifest: " + ex.Message);
			}
		}
	}
}
