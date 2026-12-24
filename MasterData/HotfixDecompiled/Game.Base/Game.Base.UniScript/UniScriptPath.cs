namespace Game.Base.UniScript
{
	public class UniScriptPath
	{
		[CompilerGenerated]
		private sealed class <GetTimelineReferenceList>d__6 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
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
			public <GetTimelineReferenceList>d__6(int <>1__state)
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
								((UniScriptPath.<GetTimelineReferenceList>d__6)(this)).<>m__Finally1();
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
					int num = 9;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 4:
							<>1__state = -3;
							goto IL_00c1;
						case 1:
							<>7__wrap1 = Directory.EnumerateFiles(UniScriptPath.GetTimelineReferenceRoot(), "*.json", (SearchOption)ExprUtility.Xor((-2097817526), (-2097817525))).GetEnumerator();
							<>1__state = -3;
							goto IL_00c1;
						case 7:
							num = (<>7__wrap1.MoveNext() ? 6 : 5);
							break;
						case 6:
						{
							string current = <>7__wrap1.Current;
							string text = Path.GetRelativePath(UniScriptPath.GetSkillRoot(), current).Replace(".json", string.Empty).Replace("\\", "/");
							<>2__current = text;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
						case 3:
							return (byte)(0) != 0;
						case 0:
							<>1__state = -1;
							num = (Directory.Exists(UniScriptPath.GetTimelineReferenceRoot()) ? 1 : 2);
							break;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 0 : 8);
							break;
						case 2:
							return (byte)(0) != 0;
						case 8:
							num = ((num2 == (1)) ? 4 : 3);
							break;
						case 5:
							{
								((UniScriptPath.<GetTimelineReferenceList>d__6)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)(0) != 0;
							}
							IL_00c1:
							num = 7;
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
			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
								goto __obf_state_3_default;
				__obf_state_3_2:
					return new <GetTimelineReferenceList>d__6(0);
				__obf_state_3_3:
					<>1__state = 0;
					return this;
				__obf_state_3_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_3_3;
					}
					goto IL_0039;
				__obf_state_3_default:
					{
						if (<>1__state == -2)
						{
							goto __obf_state_3_0;
						}
						goto IL_0039;
					}
				IL_0039:
					goto __obf_state_3_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<string>)(this)).GetEnumerator();
			}
		}

		[LogTrackIgnore]
		public static string GetGameCfgRoot()
		{
			return "GameCfg/";
		}

		[LogTrackIgnore]
		public static string WithGameCfg(string path)
		{
			return GameCfgPath.Key((string)(path));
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
			if (!SerializeHelper.UseBinary)
			{
				return ".json";
			}
			if (!SerializeHelper.UseRelease)
			{
				return "_d.bytes";
			}
			return ".bytes";
		}

		[LogTrackIgnore]
		public static string GetMacroGraphPath(int id, bool withExt = true)
		{
			int num = 1;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					text = GameCfgPath.Macro((string)(id.ToString()));
					if (!withExt)
					{
						text2 = text;
						goto IL_005b;
					}
					num = 2;
					break;
				case 2:
					text2 = ZString.Concat((string)(text), (string)(UniScriptPath.GetExtForDebugRelease()));
					goto IL_005b;
				case 0:
					{
						text = (string)obj;
						return GameCfgPath.Key((string)(text));
					}
					IL_005b:
					obj = text2;
					num = 0;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static string GetTimelineReferenceRoot()
		{
			return GameCfgPath.Key((string)("Skill/Timelines"));
		}

		[IteratorStateMachine(typeof(<GetTimelineReferenceList>d__6))]
		[LogTrackIgnore]
		public static IEnumerable<string> GetTimelineReferenceList()
		{
			return new <GetTimelineReferenceList>d__6(ExprUtility.Multiply((-996003215), (1729716958)));
		}

		[LogTrackIgnore]
		public static string GetTimelineReferencePath(string refPath, bool withExt = true)
		{
			int num = 0;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					text = GameCfgPath.Skill((string)(refPath));
					if (withExt)
					{
						num = 2;
						break;
					}
					text2 = text;
					goto IL_0055;
				case 2:
					text2 = ZString.Concat((string)(text), (string)(UniScriptPath.GetExtForDebugRelease()));
					goto IL_0055;
				case 1:
					{
						text = (string)obj;
						return GameCfgPath.Key((string)(text));
					}
					IL_0055:
					obj = text2;
					num = 1;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static string GetSkillRoot()
		{
			return GameCfgPath.Key((string)("Skill")) + "/";
		}
	}
}
