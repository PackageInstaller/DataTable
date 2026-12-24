namespace VGame.Foundation
{
	public static class GameCfgPath
	{
		public const string Root = "GameCfg";

		public const string RootPrefix = "GameCfg/";

		public const string AssetDirectory = "Assets/";

		public const string DataDirectory = "Data";

		public const string SkillDirectory = "Skill";

		public const string BuffDirectory = "Buff";

		public const string FsmDirectory = "FSM";

		public const string MacroDirectory = "Macro";

		public const string BehaviorTreeDirectory = "BehaviorTree";

		public const string BAnimationDirectory = "BAnimation";

		public const string AnimDataDirectory = "AnimData";

		public const string AnimMetaDirectory = "AnimMeta";

		public const string AnimBlendDirectory = "AnimBlend";

		public const string RootMotionDirectory = "RootMotion";

		public const string EffectDirectory = "Effect";

		public const string CutsceneDirectory = "Cutscene";

		public const string StoryDirectory = "Story";

		public const string StoryTreeDirectory = "StoryTree";

		public const string NewbieGuideDirectory = "NewbieGuide";

		public const string SkillBoardDirectory = "SkillBoard";

		public const string SkillTimelineDirectory = "Skill/Timelines";

		public const string SettingDirectory = "Setting";

		public const string InputDirectory = "Input";

		public const string TempDirectory = "Temp";

		public const string TimelineDirectory = "Timeline";

		public const string StoryCategoryDirectory = "StoryCategory";

		public const string FakeSptDirectory = "FakeSpt";

		public const string CurveDirectory = "Curve";

		public const string TerrainDirectory = "Terrain";

		public const string RootMotionWithHeightDirectory = "RootMotionWithHeight";

		public const string MouseInputRecordDirectory = "MouseInputRecord";

		public const string TestCaseDirectory = "TestCase";

		public const string ResourceMappingDirectory = "ResourceMapping";

		public const string EditorDataDirectory = "EditorData";

		public const string DebugBytesSuffix = "_d.bytes";

		public const string ServerBytesSuffix = "_s.bytes";

		public const string EditorJsonSuffix = "_e.json";

		public const string BundlesDirectory = "Assets/Bundles";

		public static bool IsKey(string path)
		{
					goto __obf_state_0_default;
			__obf_state_0_2:
				return path.StartsWith("GameCfg/", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
			__obf_state_0_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_0_1;
				}
				goto IL_0046;
			__obf_state_0_1:
				if (path.Length > "GameCfg/".Length)
				{
					goto __obf_state_0_2;
				}
				goto IL_0046;
			__obf_state_0_0:
				{
					return (byte)(0) != 0;
				}
			IL_0046:
				goto __obf_state_0_0;


		}

		public static string Relative(string path)
		{
			int num = 4;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (text2.StartsWith("GameCfg/", (StringComparison)5))
					{
						num = 7;
						break;
					}
					goto IL_0107;
				default:
					if (string.IsNullOrWhiteSpace(path))
					{
						return string.Empty;
					}
					num = 5;
					break;
				case 2:
					num = ((!text2.StartsWith("./", (StringComparison)(4))) ? 3 : 0);
					break;
				case 7:
					text2 = text2.Substring("GameCfg/".Length);
					goto IL_0107;
				case 5:
					text2 = GameCfgPath.NormalizeSeparators((string)(path)).Trim();
					goto IL_00eb;
				case 3:
					if (!text2.Equals("GameCfg", (StringComparison)5))
					{
						num = 6;
						break;
					}
					return string.Empty;
				case 0:
					text2 = text2.Substring(2);
					goto IL_00eb;
				case 1:
					{
						string text = text2;
						char[] array = new char[1];
						array[0] = (char)47;
						text2 = text.Trim(array);
						GameCfgPath.ValidateRelative((string)(text2), (string)(path));
						return text2;
					}
					IL_0107:
					num = 1;
					break;
					IL_00eb:
					num = 2;
					break;
				}
			}
		}

		public static string Key(string path)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = GameCfgPath.Relative((string)(path));
					if (text.Length != 0)
					{
						break;
					}
					return "GameCfg";
				case 0:
					return "GameCfg/" + text;
				}
				num = 0;
			}
		}

		public static string Asset(string path)
		{
			return "Assets/Bundles/" + GameCfgPath.Key((string)(path));
		}

		public static string Under(string directory, string fileName)
		{
			int num = 1;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (text2.Length != 0)
					{
						num = 0;
						continue;
					}
					return text;
				case 0:
					return text + "/" + text2;
				}
				text = GameCfgPath.Relative((string)(directory));
				text2 = GameCfgPath.Relative((string)(fileName));
				if (text.Length == 0)
				{
					return text2;
				}
				num = 2;
			}
		}

		public static string Data(string fileName)
		{
			return GameCfgPath.Under((string)("Data"), (string)(fileName));
		}

		public static string Skill(string fileName)
		{
			return GameCfgPath.Under((string)("Skill"), (string)(fileName));
		}

		public static string Buff(string fileName)
		{
			return GameCfgPath.Under((string)("Buff"), (string)(fileName));
		}

		public static string Fsm(string fileName)
		{
			return GameCfgPath.Under((string)("FSM"), (string)(fileName));
		}

		public static string Macro(string fileName)
		{
			return GameCfgPath.Under((string)("Macro"), (string)(fileName));
		}

		public static string BehaviorTree(string fileName)
		{
			return GameCfgPath.Under((string)("BehaviorTree"), (string)(fileName));
		}

		public static string BAnimation(string fileName)
		{
			return GameCfgPath.Under((string)("BAnimation"), (string)(fileName));
		}

		public static string AnimData(string fileName)
		{
			return GameCfgPath.Under((string)("AnimData"), (string)(fileName));
		}

		public static string AnimMeta(string fileName)
		{
			return GameCfgPath.Under((string)("AnimMeta"), (string)(fileName));
		}

		public static string AnimBlend(string fileName)
		{
			return GameCfgPath.Under((string)("AnimBlend"), (string)(fileName));
		}

		public static string RootMotion(string fileName)
		{
			return GameCfgPath.Under((string)("RootMotion"), (string)(fileName));
		}

		public static string Effect(string fileName)
		{
			return GameCfgPath.Under((string)("Effect"), (string)(fileName));
		}

		public static string Cutscene(string fileName)
		{
			return GameCfgPath.Under((string)("Cutscene"), (string)(fileName));
		}

		public static string Setting(string fileName)
		{
			return GameCfgPath.Under((string)("Setting"), (string)(fileName));
		}

		public static string Input(string fileName)
		{
			return GameCfgPath.Under((string)("Input"), (string)(fileName));
		}

		public static string Temp(string fileName)
		{
			return GameCfgPath.Under((string)("Temp"), (string)(fileName));
		}

		public static string Timeline(string fileName)
		{
			return GameCfgPath.Under((string)("Timeline"), (string)(fileName));
		}

		public static string StoryCategory(string fileName)
		{
			return GameCfgPath.Under((string)("StoryCategory"), (string)(fileName));
		}

		public static string NewbieGuide(string fileName)
		{
			return GameCfgPath.Under((string)("NewbieGuide"), (string)(fileName));
		}

		public static string FakeSpt(string fileName)
		{
			return GameCfgPath.Under((string)("FakeSpt"), (string)(fileName));
		}

		public static string Curve(string fileName)
		{
			return GameCfgPath.Under((string)("Curve"), (string)(fileName));
		}

		public static string Terrain(string fileName)
		{
			return GameCfgPath.Under((string)("Terrain"), (string)(fileName));
		}

		public static string RootMotionWithHeight(string fileName)
		{
			return GameCfgPath.Under((string)("RootMotionWithHeight"), (string)(fileName));
		}

		public static string MouseInputRecord(string fileName)
		{
			return GameCfgPath.Under((string)("MouseInputRecord"), (string)(fileName));
		}

		public static string TestCase(string fileName)
		{
			return GameCfgPath.Under((string)("TestCase"), (string)(fileName));
		}

		public static string StoryRoot(bool global)
		{
			int num = 3;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 0:
					obj3 = obj4;
					text = "Global";
					goto IL_0052;
				case 1:
					obj3 = obj4;
					text = "Target";
					goto IL_0052;
				case 2:
					{
						return GameCfgPath.Under((string)(obj), (string)(obj2));
					}
					IL_0052:
					obj2 = text;
					obj = obj3;
					num = 2;
					continue;
				}
				if (!global)
				{
					obj4 = "Story";
					num = 1;
				}
				else
				{
					obj4 = "Story";
					num = 0;
				}
			}
		}

		public static string Story(string fileName, bool global)
		{
			return GameCfgPath.Under((string)(GameCfgPath.StoryRoot(((global ? ((byte)1) : ((byte)0))) != 0)), (string)(fileName));
		}

		public static string SkillBoardRoot(string area)
		{
			return GameCfgPath.Under((string)("SkillBoard"), (string)(area));
		}

		public static string SkillBoard(string area, string fileName)
		{
			return GameCfgPath.Under((string)(GameCfgPath.SkillBoardRoot((string)(area))), (string)(fileName));
		}

		public static string AddExtension(string fileName, string extension)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return GameCfgPath.Relative((string)(fileName));
				case 3:
					text = GameCfgPath.Relative((string)(fileName));
					if (!Path.HasExtension(text))
					{
						num = 2;
						break;
					}
					return text;
				case 2:
					return text + extension;
				default:
					num = ((!string.IsNullOrEmpty(extension)) ? 3 : 0);
					break;
				}
			}
		}

		public static string JsonPath(string path)
		{
			return GameCfgPath.ArtifactPath((string)(path), (string)(".json"));
		}

		public static string DebugBytesPath(string path)
		{
			return GameCfgPath.ArtifactPath((string)(path), (string)("_d.bytes"));
		}

		public static string ReleaseBytesPath(string path)
		{
			return GameCfgPath.ArtifactPath((string)(path), (string)(".bytes"));
		}

		public static string ServerBytesPath(string path)
		{
			return GameCfgPath.ArtifactPath((string)(path), (string)("_s.bytes"));
		}

		public static string EditorJsonPath(string path)
		{
			string text = default;
			int num3 = default;
					goto __obf_state_1_default;
			__obf_state_1_default:
				text = "/GameCfg/";
				num3 = GameCfgPath.NormalizeSeparators((string)(path)).LastIndexOf(text, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
				if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1_0;
				}
				goto IL_001c;
			__obf_state_1_0:
				{
					int num2 = ExprUtility.Add((num3), (text.Length));
					path = path.Insert(num2, "EditorData" + path[ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))]);
					goto IL_001c;
				}
			__obf_state_1_2:
				{
					return GameCfgPath.ArtifactPath((string)(path), (string)("_e.json"));
				}
			IL_001c:
				goto __obf_state_1_2;


		}

		public static string[] ArtifactPaths(string mainJsonPath)
		{
			string[] array = new string[8];
			array[ExprUtility.Multiply((-1691519837), (0))] = mainJsonPath;
			array[1] = GameCfgPath.EditorJsonPath((string)(mainJsonPath));
			array[2] = GameCfgPath.DebugBytesPath((string)(mainJsonPath));
			array[3] = GameCfgPath.ReleaseBytesPath((string)(mainJsonPath));
			array[4] = GameCfgPath.ServerBytesPath((string)(mainJsonPath));
			array[5] = Path.ChangeExtension(mainJsonPath, ".combat.json");
			array[6] = Path.ChangeExtension(mainJsonPath, ".audio.json");
			array[7] = Path.ChangeExtension(mainJsonPath, ".light.json");
			return array;
		}

		public static bool IsReleaseBytes(string path)
		{
					goto __obf_state_2_default;
			__obf_state_2_1:
				return (path.EndsWith("_s.bytes", (StringComparison)5) ? 1 : 0) == 0;
			__obf_state_2_0:
				if (!path.EndsWith("_d.bytes", (StringComparison)5))
				{
					goto __obf_state_2_1;
				}
				goto IL_003c;
			__obf_state_2_default:
				if (path.EndsWith(".bytes", (StringComparison)5))
				{
					goto __obf_state_2_0;
				}
				goto IL_003c;
			__obf_state_2_3:
				{
					return (byte)(0) != 0;
				}
			IL_003c:
				goto __obf_state_2_3;


		}

		private static string ArtifactPath(string path, string suffix)
		{
			string text = default;
					goto __obf_state_3_default;
			__obf_state_3_default:
				text = Path.GetFileNameWithoutExtension(path);
				if (text.EndsWith("_d", (StringComparison)(4)))
				{
					goto __obf_state_3_1;
				}
				goto IL_0043;
			__obf_state_3_1:
				text = text.Substring(0, ExprUtility.Subtract((text.Length), (2)));
				goto IL_0043;
			__obf_state_3_0:
				{
					return Path.GetDirectoryName(path) + "/" + text + suffix;
				}
			IL_0043:
				goto __obf_state_3_0;


		}

		public static bool TryGetRelative(string path, out string relative)
		{
			int num = 7;
			string text = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					relative = text.Substring("GameCfg/".Length);
					GameCfgPath.ValidateRelative((string)(relative), (string)(path));
					return (byte)(1) != 0;
				case 5:
					relative = string.Empty;
					return (byte)(1) != 0;
				case 0:
					num = (text.StartsWith("GameCfg/", (StringComparison)5) ? 3 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					relative = null;
					num = (string.IsNullOrWhiteSpace(path) ? 8 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
					text = GameCfgPath.NormalizeSeparators((string)(path)).Trim();
					num = ((!text.Equals("GameCfg", (StringComparison)5)) ? 0 : 5);
					break;
				case 4:
					text2 = "/GameCfg/";
					num2 = text.IndexOf(text2, (StringComparison)5);
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				case 2:
					relative = text.Substring(num2 + text2.Length);
					GameCfgPath.ValidateRelative((string)(relative), (string)(path));
					return (byte)(1) != 0;
				}
			}
		}

		private static string NormalizeSeparators(string path)
		{
			return path.Replace((char)ExprUtility.Multiply((1139550335), (1714057636)), (char)47);
		}

		private static void ValidateRelative(string relative, string original)
		{
					goto __obf_state_4_default;
			__obf_state_4_1:
				if (!relative.StartsWith("../", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_4_0;
				}
				goto IL_0049;
			__obf_state_4_5:
				if (!Path.IsPathRooted(relative))
				{
					goto __obf_state_4_2;
				}
				goto IL_0049;
			__obf_state_4_default:
				if (relative.Length == 0)
				{
					return;
				}
				goto __obf_state_4_5;
			__obf_state_4_2:
				if (!relative.Equals("..", (StringComparison)(4)))
				{
					goto __obf_state_4_1;
				}
				goto IL_0049;
			__obf_state_4_0:
				if (relative.IndexOf("/../", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) >= 0)
				{
					goto IL_0049;
				}
				return;
			__obf_state_4_3:
				{
					throw new ArgumentException("GameCfg 路径必须是根目录下的相对路径。", "original");
				}
			IL_0049:
				goto __obf_state_4_3;


		}
	}
}
