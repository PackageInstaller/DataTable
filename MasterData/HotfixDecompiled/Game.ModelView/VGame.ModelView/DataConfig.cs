namespace VGame.ModelView
{
	public class DataConfig
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CUnit, string> <>9__22_0;

			internal string <CharacterConfig>b__22_0(CUnit x)
			{
				return ((CUnit)(x)).Id.ToString();
			}
		}

		private static readonly string[] CharacterModelPaths;

		private static readonly string[] EmoteAnimPaths;

		private static readonly string[] CameraAnimPaths;

		private static readonly string[] AudioPaths;

		private static readonly string[] PropPaths;

		private static List<string> _CharacterModelList;

		private static List<string> _EmoteAnimationList;

		private static List<string> _CameraAnimList;

		private static List<string> _AudioList;

		private static List<string> _PropList;

		private static List<string> _AvatarIDList;

		public static List<string> CharacterModelList
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_CharacterModelList.Clear();
						DataConfig.InitFileList((List<string>)(_CharacterModelList), (CharacterModelPaths), (string)("*.prefab"), (((byte)(0))) != 0, (((byte)(0))) != 0);
						break;
					default:
						if (_CharacterModelList.Count <= 0)
						{
							goto IL_001e;
						}
						break;
					}
					break;
					IL_001e:
					num = 1;
				}
				return _CharacterModelList;
			}
		}

		public static List<string> EmoteAnimationList
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_EmoteAnimationList.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_001e;
						}
						break;
					case 1:
						_EmoteAnimationList.Clear();
						DataConfig.InitFileList((List<string>)(_EmoteAnimationList), (EmoteAnimPaths), (string)("*.anim"), (((byte)(0))) != 0, (((byte)(0))) != 0);
						break;
					}
					break;
					IL_001e:
					num = 1;
				}
				return _EmoteAnimationList;
			}
		}

		public static List<string> CameraAnimList
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_CameraAnimList.Clear();
						DataConfig.InitFileList((List<string>)(_CameraAnimList), (CameraAnimPaths), (string)("*.Anim"), (((byte)(0))) != 0, (((byte)(1))) != 0);
						DataConfig.InitFileList((List<string>)(_CameraAnimList), (CameraAnimPaths), (string)("*.Asset"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						break;
					default:
						if (_CameraAnimList.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_0019;
						}
						break;
					}
					break;
					IL_0019:
					num = 1;
				}
				return _CameraAnimList;
			}
		}

		public static List<string> AudioList
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_AudioList.Clear();
						DataConfig.InitFileList((List<string>)(_AudioList), (AudioPaths), (string)("*.wav"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						break;
					default:
						if (_AudioList.Count <= 0)
						{
							goto IL_006b;
						}
						break;
					}
					break;
					IL_006b:
					num = 1;
				}
				return _AudioList;
			}
		}

		public static List<string> PropList
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						_PropList.Clear();
						DataConfig.InitFileList((List<string>)(_PropList), (PropPaths), (string)("*.prefab"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
						break;
					default:
						if (_PropList.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_0084;
						}
						break;
					}
					break;
					IL_0084:
					num = 0;
				}
				return _PropList;
			}
		}

		public static IEnumerable CamAnimCurveList => MonoUtil.CamAnimeCruveList;

		public static List<string> AvatarIDList
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_AvatarIDList.Count <= 0)
						{
							goto IL_001e;
						}
						break;
					case 1:
						_AvatarIDList.Clear();
						_AvatarIDList = ((IEnumerable<string>)(((IEnumerable)(DataConfig.CharacterConfig())).Cast<string>())).ToList();
						break;
					}
					break;
					IL_001e:
					num = 1;
				}
				return _AvatarIDList;
			}
		}

		public static IEnumerable CharacterConfig()
		{
			int num = 0;
			Func<CUnit, string> func = default;
			List<CUnit> list = default;
			while (true)
			{
				List<CUnit> list2;
				Func<CUnit, string> func2;
				switch (num)
				{
				default:
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataList;
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__22_0 = (CUnit x) => ((CUnit)(x)).Id.ToString());
					goto IL_006f;
				case 1:
					{
						return ((IEnumerable<CUnit>)(list)).Select((Func<CUnit, string>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		private static void InitFileList(List<string> resList, string[] paths, string searchPattern, bool isPath = false, bool hasExtension = false)
		{
			try
			{
				int num = 8;
				string text3 = default;
				string text = default;
				string[] files = default;
				string[] array2 = default;
				int num3 = default;
				int num2 = default;
				string[] array = default;
				string text2 = default;
				object obj = default;
				while (true)
				{
					string text4;
					switch (num)
					{
					case 4:
						text4 = System.IO.Path.GetFileNameWithoutExtension(text3);
						break;
					case 1:
						UnityEngine.Debug.Log((ZString.Format((string)("在路径 {0} 中找到 {1} 个文件"), (string)(text), (files.Length))));
						goto IL_004b;
					case 6:
						text3 = array2[num3];
						if (!isPath)
						{
							if (!hasExtension)
							{
								num = 4;
								continue;
							}
							text4 = System.IO.Path.GetFileName(text3);
							break;
						}
						num = 5;
						continue;
					case 11:
						UnityEngine.Debug.LogWarning((ZString.Format((string)("路径不存在: {0}"), (string)(text))));
						goto IL_004b;
					case 3:
						files = Directory.GetFiles(text, searchPattern, (SearchOption)ExprUtility.Xor((-2097817526), (-2097817525)));
						array2 = files;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_020a;
					case 5:
						resList.Add(text3);
						goto IL_0168;
					case 0:
						if (num2 < array.Length)
						{
							num = 7;
							continue;
						}
						goto end_IL_0007;
					case 13:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01b6;
					case 2:
						resList.Add(text2);
						goto IL_0168;
					case 9:
						num = ((num3 >= array2.Length) ? 1 : 6);
						continue;
					case 12:
						text2 = (string)obj;
						if (!string.IsNullOrEmpty(text2))
						{
							num = 2;
							continue;
						}
						goto IL_0168;
					case 10:
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_020a;
					case 7:
						text = array[num2];
						num = (Directory.Exists(text) ? 3 : 11);
						continue;
					default:
						{
							array = paths;
							num2 = 0;
							goto IL_01b6;
						}
						IL_020a:
						num = 9;
						continue;
						IL_01b6:
						num = 0;
						continue;
						IL_004b:
						num = 13;
						continue;
						IL_0168:
						num = 10;
						continue;
					}
					obj = text4;
					num = 12;
					continue;
					end_IL_0007:
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					UnityEngine.Debug.LogError((ZString.Format((string)("扫描文件路径时出错: {0}"), (string)(ex2.Message))));
					break;
				}
				}
			}
			switch (0)
			{
			}
			resList.Sort();
			UnityEngine.Debug.Log((ZString.Format((string)("总共加载了 {0} 个文件"), (resList.Count))));
		}

		static DataConfig()
		{
			string[] array = new string[1];
			array[0] = "Assets/ArtRes/Characters";
			CharacterModelPaths = array;
			string[] array2 = new string[2];
			array2[0] = "Assets/ArtRes/Characters/Emote/Ani";
			array2[1] = "Assets/ArtRes/Characters/Emote_GamePlay/Ani";
			EmoteAnimPaths = array2;
			string[] array3 = new string[2];
			array3[0] = "Assets/ArtRes/Characters/Emote/Ani";
			array3[1] = "Assets/ArtRes/Characters/10000000/Ani";
			CameraAnimPaths = array3;
			string[] array4 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[0] = "Assets/Scripts/Hotfix/Mono/Core/UI/TextTyper/Examples";
			AudioPaths = array4;
			string[] array5 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "Assets/ArtRes/Cutscenes_DaoJu";
			PropPaths = array5;
			_CharacterModelList = new List<string>();
			_EmoteAnimationList = new List<string>();
			_CameraAnimList = new List<string>();
			_AudioList = new List<string>();
			_PropList = new List<string>();
			_AvatarIDList = new List<string>();
		}
	}
}
