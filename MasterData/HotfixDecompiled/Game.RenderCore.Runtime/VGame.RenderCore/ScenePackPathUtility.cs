namespace VGame.RenderCore
{
	public static class ScenePackPathUtility
	{
		public const string SceneAssetsRoot = "Assets/ArtRes/Scenes";

		public const string PackAssetsRoot = "Assets/ArtRes/PackAssets";

		private const string kBundleAssetsRoot = "Assets/Bundles/Scenes";

		private static bool TryGetSceneRootName(string scenePath, out string sceneRootName)
		{
			int num = 1;
			string text = default;
			string text2 = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					string text3 = text.Substring(text2.Length);
					char[] array2 = new char[1];
					array2[ExprUtility.Multiply((-1691519837), (0))] = (char)47;
					array = text3.Split(array2, (StringSplitOptions)ExprUtility.Xor((-2097817526), (-2097817525)));
					num = ((array.Length < 3) ? 2 : 0);
					break;
				}
				default:
					sceneRootName = null;
					text = ScenePackPathUtility.NormalizePath((string)(scenePath));
					text2 = "Assets/ArtRes/Scenes/";
					num = (text.StartsWith(text2, (StringComparison)5) ? 4 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					sceneRootName = array[1];
					return (string.IsNullOrEmpty(sceneRootName) ? 1 : 0) == 0;
				}
			}
		}

		public unsafe static bool TryGetPackRootPath(string scenePath, out string packRootPath)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					packRootPath = null;
					num = (ScenePackPathUtility.TryGetSceneRootName((string)(scenePath), out *(string*)((UIntPtr)(&text))) ? 2 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					packRootPath = "Assets/ArtRes/PackAssets/" + text;
					return (byte)(1) != 0;
				}
			}
		}

		public unsafe static string GetPackRootPath(string scenePath)
		{
			int num = 1;
			string result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ScenePackPathUtility.TryGetPackRootPath((string)(scenePath), out *(string*)((UIntPtr)(&result))))
					{
						return result;
					}
					break;
				case 0:
					throw new ArgumentException("无法从场景路径解析场景根目录: " + scenePath, "scenePath");
				}
				num = 0;
			}
		}

		internal static string GetPackSubdirectoryPath(string scenePath, string subdirectory)
		{
			int num = 0;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ScenePackPathUtility.GetPackRootPath((string)(scenePath));
					text2 = ScenePackPathUtility.NormalizePath((string)(subdirectory)).Trim((char)47);
					if (!string.IsNullOrEmpty(text2))
					{
						break;
					}
					return text;
				case 1:
					return text + "/" + text2;
				}
				num = 1;
			}
		}

		public static string GetPackPrefabPath(string scenePath, string prefabName)
		{
			return ScenePackPathUtility.GetPackRootPath((string)(scenePath)) + "/" + prefabName + "_pack.prefab";
		}

		public static bool TryGetPackPrefabPathFromBundlePath(string bundlePath, out string packPrefabPath)
		{
			int num = 0;
			string text2 = default;
			string text = default;
			string[] array2 = default;
			string text3 = default;
			string text4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text2 = text2.Substring(ExprUtility.Multiply((-1691519837), (0)), text2.Length - "_bundle".Length);
					goto IL_0163;
				case 2:
					text = array2[array2.Length - 2];
					text2 = Path.GetFileNameWithoutExtension(text3);
					if (text2.EndsWith("_bundle", (StringComparison)5))
					{
						num = 1;
						break;
					}
					goto IL_0163;
				case 4:
				{
					string text5 = text3.Substring(text4.Length);
					char[] array3 = new char[ExprUtility.Xor((-2097817526), (-2097817525))];
					array3[0] = (char)47;
					array2 = text5.Split(array3, (StringSplitOptions)(1));
					if (array2.Length >= 3)
					{
						num = 6;
						break;
					}
					goto IL_00ab;
				}
				case 3:
					return (byte)(0) != 0;
				default:
					packPrefabPath = null;
					text3 = ScenePackPathUtility.NormalizePath((string)(bundlePath));
					text4 = "Assets/Bundles/Scenes/";
					num = ((!text3.StartsWith(text4, (StringComparison)5)) ? 5 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					if (text3.EndsWith(".prefab", (StringComparison)5))
					{
						num = 2;
						break;
					}
					goto IL_00ab;
				case 7:
					{
						string[] array = new string[5];
						array[0] = "Assets/ArtRes/PackAssets/";
						array[ExprUtility.Xor((-2097817526), (-2097817525))] = text;
						array[2] = "/";
						array[3] = text2;
						array[4] = "_pack.prefab";
						packPrefabPath = string.Concat(array);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ab:
					num = 3;
					break;
					IL_0163:
					num = 7;
					break;
				}
			}
		}

		private static string NormalizePath(string path)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return path.Replace((char)(92), (char)47);
				}
				if (!string.IsNullOrEmpty(path))
				{
					num = 0;
					continue;
				}
				return string.Empty;
			}
		}
	}
}
