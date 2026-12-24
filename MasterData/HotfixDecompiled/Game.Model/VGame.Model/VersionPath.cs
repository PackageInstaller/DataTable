namespace VGame.Model
{
	public static class VersionPath
	{
		public const string PLATFORM = "Android";

		public static readonly string RES_VER_PATH = Path.Combine(VersionPath.AppResPath, "ver.bin");

		private static string _apkVersion = null;

		public static IFileResolver FileResolver = null;

		public static string ApkVersion
		{
			get
			{
				switch (0)
				{
				default:
					if (string.IsNullOrEmpty(_apkVersion))
					{
						try
						{
							switch (0)
							{
							default:
							{
								UnityEngine.Debug.Log(("Get ApkVersion"));
								AndroidJavaObject androidJavaObject = ((AndroidJavaObject)(new AndroidJavaClass("com.unity3d.player.UnityPlayer"))).GetStatic<AndroidJavaObject>((string)("currentActivity"));
								AndroidJavaObject androidJavaObject2 = ((AndroidJavaObject)(androidJavaObject)).Call<AndroidJavaObject>((string)("getPackageManager"), (Array.Empty<object>()));
								string text = ((AndroidJavaObject)(androidJavaObject)).Call<string>((string)("getPackageName"), (Array.Empty<object>()));
								object[] array = new object[2];
								array[0] = text;
								array[1] = 0;
								_apkVersion = ((AndroidJavaObject)(((AndroidJavaObject)(androidJavaObject2)).Call<AndroidJavaObject>((string)("getPackageInfo"), (array)))).Get<string>((string)("versionName"));
								UnityEngine.Debug.Log((ZString.Concat((string)("ApkVersion="), (string)(_apkVersion))));
								break;
							}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								UnityEngine.Debug.LogError((ex.Message));
								break;
							}
						}
					}
					return _apkVersion;
				}
			}
		}

		public static string AppResPath => Application.streamingAssetsPath;

		public static string UNPACKPATH => Application.persistentDataPath;

		public static string BASE_PATH => ZString.Concat((string)(VersionPath.BASE_PARENT_PATH), (string)("/"), (string)(VersionPath.GetExpkgForderName(((uint)(0)))));

		public static string BASE_PARENT_PATH => ZString.Concat((string)(VersionPath.UNPACKPATH), (string)("/0"));

		public static string GetOldBasePath(string apkVersion)
		{
			return ZString.Concat((string)(VersionPath.UNPACKPATH), (string)("/"), (string)(apkVersion), (string)("/"), (string)(VersionPath.GetExpkgForderName(((uint)(0)))));
		}

		public static string GetExpkgForderName(uint expkgid)
		{
			if (expkgid != 0)
			{
				return 0 switch
				{
					_ => expkgid.ToString(), 
				};
			}
			return "base";
		}

		public static string getUnpackPath(uint expkgid)
		{
			int num = ((expkgid == 0) ? 1 : 2);
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = VersionPath.BASE_PATH;
					break;
				case 2:
					text = ZString.Concat((string)(VersionPath.UNPACKPATH), (string)("/"), (string)(VersionPath.GetExpkgForderName((expkgid))));
					break;
				case 0:
					UnityEngine.Debug.Log((ZString.Concat((string)("getUnpackPath("), (expkgid), (string)(")="), (string)(text))));
					return text;
				}
				num = 0;
			}
		}

		public static string getFileListPath()
		{
			string text = "";
			text = ZString.Format((string)("{0}/filelist"), (string)(VersionPath.BASE_PATH));
			UnityEngine.Debug.Log((ZString.Concat((string)("getFileListPath"), (string)(text))));
			return text;
		}

		public static string GetFilePath(string filename)
		{
			int num = 4;
			bool flag = default;
			object obj2 = default;
			string text = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					text = filename;
					goto IL_00d6;
				case 6:
					text = ZString.Concat((string)("file://"), (string)(text));
					goto IL_0127;
				case 3:
					text = (string)obj2;
					if (text != null)
					{
						num = 5;
						break;
					}
					goto IL_007e;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = ZString.Format((string)("{0}/{1}"), (string)(VersionPath.getFileListPath()), (string)(filename));
					if (!File.Exists(text))
					{
						num = 7;
						break;
					}
					goto IL_00d6;
				case 7:
					text = Path.Combine(VersionPath.getUnpackPath(((uint)(0))), filename);
					if (File.Exists(text))
					{
						goto IL_00d6;
					}
					if (FileResolver == null)
					{
						obj = null;
						goto IL_0144;
					}
					num = 2;
					break;
				case 5:
					if (!File.Exists(text))
					{
						goto IL_007e;
					}
					goto IL_00d6;
				case 2:
					obj = ((IFileResolver)(FileResolver)).GetFilePath((string)(filename));
					goto IL_0144;
				case 0:
					{
						text = text.Replace("file:///", "file://");
						UnityEngine.Debug.Log((ZString.Concat((string)("GetFilePath("), (string)(filename), (string)(") = "), (string)(text), (string)("  Exists="), ((File.Exists(text) ? ((byte)1) : ((byte)0))) != 0)));
						return text;
					}
					IL_007e:
					num = 1;
					break;
					IL_0144:
					obj2 = obj;
					num = 3;
					break;
					IL_00d6:
					if (!flag)
					{
						num = 6;
						break;
					}
					goto IL_0127;
					IL_0127:
					num = 0;
					break;
				}
			}
		}

		public static string GetBaseConfig(string version = "")
		{
			return ZString.Concat((string)(VersionPath.BASE_PATH), (string)("/config/bundle_"), (string)(version), (string)(".xml"));
		}
	}
}
