namespace VGame.Battle.Model
{
	public class PathUtil
	{
		[CompilerGenerated]
		private sealed class <GetSkillList>d__34 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private int <>2__current;

			private int <>l__initialThreadId;

			private IEnumerator<string> <>7__wrap1;

			int IEnumerator<int>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetSkillList>d__34(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 1:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((PathUtil.<GetSkillList>d__34)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 4;
					int result = default;
					int num2 = default;
					string current = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							return (byte)(0) != 0;
						case 2:
							<>1__state = -3;
							goto IL_0137;
						case 1:
							<>2__current = result;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 0:
							<>1__state = -1;
							<>7__wrap1 = Directory.EnumerateFiles(PathUtil.GetSkillRoot(), "*.json").GetEnumerator();
							<>1__state = -3;
							goto IL_0137;
						case 8:
							num = (<>7__wrap1.MoveNext() ? 11 : 10);
							break;
						case 3:
							num = ((num2 == (1)) ? 2 : 9);
							break;
						case 5:
							if (!current.Contains(".audio"))
							{
								num = 7;
								break;
							}
							goto IL_0137;
						case 11:
							current = <>7__wrap1.Current;
							if (!current.Contains("_"))
							{
								num = 5;
								break;
							}
							goto IL_0137;
						case 6:
							if (int.TryParse(Path.GetFileNameWithoutExtension(current), out result))
							{
								num = 1;
								break;
							}
							goto IL_0137;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 0 : 3);
							break;
						case 7:
							if (!current.Contains(".combat"))
							{
								num = 6;
								break;
							}
							goto IL_0137;
						case 10:
							{
								((PathUtil.<GetSkillList>d__34)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0137:
							num = 8;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						<>1__state = -1;
						if (<>7__wrap1 != null)
						{
							break;
						}
						return;
					case 1:
						<>7__wrap1.Dispose();
						return;
					}
					num = 1;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<int> IEnumerable<int>.GetEnumerator()
			{
								goto __obf_state_2519_default;
				__obf_state_2519_default:
					if (<>1__state == -2)
					{
						goto __obf_state_2519_0;
					}
					goto IL_0033;
				__obf_state_2519_1:
					<>1__state = 0;
					return this;
				__obf_state_2519_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_2519_1;
					}
					goto IL_0033;
				__obf_state_2519_2:
					{
						return new <GetSkillList>d__34(0);
					}
				IL_0033:
					goto __obf_state_2519_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<int>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetTimelineReferenceList>d__35 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			private IEnumerator<string> <>7__wrap1;

			string IEnumerator<string>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetTimelineReferenceList>d__35(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							goto IL_0051;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0051;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((PathUtil.<GetTimelineReferenceList>d__35)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 6;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							<>1__state = -1;
							num = ((!Directory.Exists(PathUtil.GetTimelineReferenceRoot())) ? 4 : 3);
							break;
						case 4:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 9:
							num = (<>7__wrap1.MoveNext() ? 5 : 2);
							break;
						case 1:
							<>1__state = -3;
							goto IL_00af;
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 8 : 7);
							break;
						case 3:
							<>7__wrap1 = Directory.EnumerateFiles(PathUtil.GetTimelineReferenceRoot(), "*.json", (SearchOption)(1)).GetEnumerator();
							<>1__state = -3;
							goto IL_00af;
						case 8:
							num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
							break;
						case 5:
						{
							string current = <>7__wrap1.Current;
							string text = Path.GetRelativePath(PathUtil.GetSkillRoot(), current).Replace(".json", string.Empty).Replace("\\", "/");
							<>2__current = text;
							<>1__state = 1;
							return (byte)(1) != 0;
						}
						case 0:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 2:
							{
								((PathUtil.<GetTimelineReferenceList>d__35)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)(0) != 0;
							}
							IL_00af:
							num = 9;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						<>7__wrap1.Dispose();
						return;
					}
					<>1__state = -1;
					if (<>7__wrap1 != null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						return new <GetTimelineReferenceList>d__35(0);
					case 1:
						<>1__state = 0;
						return this;
					default:
						if (<>1__state == -2)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						break;
					}
					num = 2;
				}
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<string>)(this)).GetEnumerator();
			}
		}

		public const string GAME_CFG_ROOT = "GameCfg/";

		public const string ACTION_TASK_PREFIX = "AT_";

		public const string LocalStorageRoot = "Storage";

		[LogTrackIgnore]
		public static string GetGameCfgRoot()
		{
			return "GameCfg/";
		}

		[LogTrackIgnore]
		public static string GetSkillRoot()
		{
			return ZString.Concat((string)(GameCfgPath.Key((string)("Skill"))), (string)("/"));
		}

		[LogTrackIgnore]
		public static string GetTimelineReferenceRoot()
		{
			return GameCfgPath.Key((string)("Skill/Timelines"));
		}

		[LogTrackIgnore]
		private static string GetExt()
		{
			if (!SerializeHelper.UseBinary)
			{
				return ".json";
			}
			return ".bytes";
		}

		[LogTrackIgnore]
		public static string GetExtForDebugRelease()
		{
			return UniScriptPath.GetExtForDebugRelease();
		}

		[LogTrackIgnore]
		public static string GetTimelineReferencePath(string refPath, bool withExt = true)
		{
			return UniScriptPath.GetTimelineReferencePath((string)(refPath), ((withExt ? ((byte)1) : ((byte)0))) != 0);
		}

		[LogTrackIgnore]
		public static string GetMacroGraphPath(int id, bool withExt = true)
		{
			return UniScriptPath.GetMacroGraphPath((id), ((withExt ? ((byte)1) : ((byte)0))) != 0);
		}

		[LogTrackIgnore]
		public static string GetFSMPath(int skillID)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Fsm((string)(ZString.Concat((skillID), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetBuffGraphPath(int skillID)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Buff((string)(ZString.Concat((skillID), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetSkillGraphPath(int skillID)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Skill((string)(ZString.Concat((skillID), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetRootMotionPath(string rootMotion)
		{
			return GameCfgPath.Key((string)(GameCfgPath.RootMotion((string)(ZString.Concat((string)(rootMotion), (string)(PathUtil.GetExt()))))));
		}

		[LogTrackIgnore]
		public static string GetAnimBlendPath(string animBlend)
		{
			return GameCfgPath.Key((string)(GameCfgPath.AnimBlend((string)(ZString.Concat((string)(animBlend), (string)(PathUtil.GetExt()))))));
		}

		[LogTrackIgnore]
		public static string GetAnimMetaPath(string animMeta)
		{
			return GameCfgPath.Key((string)(GameCfgPath.AnimMeta((string)(ZString.Concat((string)(animMeta), (string)(PathUtil.GetExt()))))));
		}

		[LogTrackIgnore]
		public static string GetEffectJSONPath(string effect)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Effect((string)(ZString.Concat((string)(effect), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetFakeSptPath(string fileName)
		{
			return GameCfgPath.Key((string)(GameCfgPath.FakeSpt((string)(ZString.Concat((string)(fileName), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetBoardPath(string fileName)
		{
			return GameCfgPath.Key((string)(GameCfgPath.SkillBoard((string)("Board"), (string)(ZString.Concat((string)(fileName), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetPresetTeamPath(string fileName)
		{
			return GameCfgPath.Key((string)(GameCfgPath.SkillBoard((string)("PresetTeam"), (string)(ZString.Concat((string)(fileName), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetCutsceneEffectJSONPath(string effect)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Cutscene((string)(ZString.Concat((string)(effect), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetCutscenePath(string effect)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Cutscene((string)(ZString.Concat((string)(effect), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetTerrainPath(int terrain)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Terrain((string)(ZString.Concat((terrain), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetTerrainAudioPath(int terrain)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Terrain((string)(ZString.Concat((terrain), (string)("_Audio"), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetStoryPath(int story, bool global)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Story((string)(ZString.Concat((story), (string)(PathUtil.GetExtForDebugRelease()))), ((global ? ((byte)1) : ((byte)0))) != 0)));
		}

		[LogTrackIgnore]
		public static string GetBehaviorTreePath(int stateId)
		{
			return GameCfgPath.Key((string)(GameCfgPath.BehaviorTree((string)(ZString.Concat((string)(stateId.ToString()), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetStoryTreePath(int storyTreeId)
		{
			return GameCfgPath.Key((string)(GameCfgPath.Under((string)("StoryTree"), (string)(ZString.Concat((storyTreeId), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetResourceMappingRuntimePath(RMDependency dependency)
		{
			int num;
			if (dependency != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_015d;
			IL_015d:
			if (dependency == null)
			{
				return null;
			}
			num = 5;
			goto IL_0008;
			IL_0008:
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return PathUtil.GameCfgAppendExt((string)(dependency.path));
				case 2:
					if (dependency.dataType == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						continue;
					}
					goto IL_0124;
				case 11:
					text = text.Replace(".json", ".bytes");
					goto IL_0124;
				case 5:
					return dependency.path;
				case 7:
					return GameCfgPath.Key((string)(text));
				case 9:
					return PathUtil.ToRuntimeExt((string)(dependency.path));
				case 0:
					text = dependency.path;
					if (SerializeHelper.UseBinary)
					{
						num = 2;
						continue;
					}
					goto IL_0124;
				case 8:
					num = ((dependency.mappingType != EResourceMappingType.Json) ? 4 : 10);
					continue;
				case 4:
					num = ((dependency.mappingType == (EResourceMappingType)3) ? 6 : 3);
					continue;
				case 10:
					num = ((dependency.dataType == 2) ? 9 : 0);
					continue;
				case 3:
					{
						return dependency.path;
					}
					IL_0124:
					num = 7;
					continue;
				}
				if (!string.IsNullOrEmpty(dependency.path))
				{
					num = 8;
					continue;
				}
				break;
			}
			goto IL_015d;
		}

		[LogTrackIgnore]
		public static string ToRuntimeExt(string path)
		{
			return PathUtil.WithRuntimeExtension((string)(path), (string)(PathUtil.GetExtForDebugRelease()));
		}

		[LogTrackIgnore]
		public static string GetGuideConditionGraphPath(int guideId)
		{
			return GameCfgPath.Key((string)(GameCfgPath.NewbieGuide((string)(ZString.Concat((guideId), (string)(".condition"), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GetGuideFlowGraphPath(int guideId)
		{
			return GameCfgPath.Key((string)(GameCfgPath.NewbieGuide((string)(ZString.Concat((guideId), (string)(".flow"), (string)(PathUtil.GetExtForDebugRelease()))))));
		}

		[LogTrackIgnore]
		public static string GameCfgAppendExt(string path)
		{
			return PathUtil.WithRuntimeExtension((string)(path), (string)(PathUtil.GetExt()));
		}

		private static string WithRuntimeExtension(string path, string extension)
		{
			int num = 6;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 7:
					if (path.EndsWith(".json", (StringComparison)(4)))
					{
						num = 3;
						break;
					}
					goto IL_0076;
				case 3:
					num2 = ".json".Length;
					goto IL_0076;
				case 1:
					num2 = "_d.bytes".Length;
					goto IL_0076;
				default:
					if (string.IsNullOrEmpty(path))
					{
						return path;
					}
					num = 8;
					break;
				case 2:
					text = path.Substring(0, path.Length - num2);
					goto IL_015b;
				case 5:
					num = (path.EndsWith(".bytes", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 7);
					break;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((!path.EndsWith("_d.bytes", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 5 : 1);
					break;
				case 0:
					num2 = ".bytes".Length;
					goto IL_0076;
				case 4:
					{
						return GameCfgPath.Key((string)(ZString.Concat((string)(obj), (string)(extension))));
					}
					IL_0076:
					if (num2 == 0)
					{
						text = path;
						goto IL_015b;
					}
					num = 2;
					break;
					IL_015b:
					obj = text;
					num = 4;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static string WithGameCfg(string path)
		{
			return GameCfgPath.Key((string)(path));
		}

		[IteratorStateMachine(typeof(<GetSkillList>d__34))]
		[LogTrackIgnore]
		public static IEnumerable<int> GetSkillList()
		{
			return new <GetSkillList>d__34(-2);
		}

		[IteratorStateMachine(typeof(<GetTimelineReferenceList>d__35))]
		[LogTrackIgnore]
		public static IEnumerable<string> GetTimelineReferenceList()
		{
			return new <GetTimelineReferenceList>d__35(-2);
		}
	}
}
