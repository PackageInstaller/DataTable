namespace VGame.FunctionView
{
	public class BattleNumericScreenDisplay
	{
		private struct LogFilter
		{
			public string Label;

			public string[] Keywords;

			public bool Enabled;
		}

		private readonly Scene _battleScene;

		private long _hudSequence = 0;

		private int _hudFrame = -1;

		private readonly GUIContent _topContent = new GUIContent("");

		private readonly GUIContent _leftContent = new GUIContent("");

		private readonly GUIContent _rightContent = new GUIContent("");

		private GUIStyle _bgStyle;

		private GUIStyle _styleLeft;

		private GUIStyle _styleRight;

		private GUIStyle _styleTop;

		private GUIStyle _styleLog;

		private GUIStyle _btnOn;

		private GUIStyle _btnOff;

		private GUIStyle _btnFold;

		private bool _visible;

		private const int FontBase = 24;

		private const int FontMain = 26;

		private const int FontSub2 = 26;

		private const int FontTopHp = 48;

		private const int FontLog = 24;

		private const int FontBtn = 22;

		private const string ColHp = "#FFD700";

		private const string ColGuard = "#FF8C00";

		private const string NumEmpty = "—";

		private readonly List<string> _logLines = new List<string>();

		private const int MaxLogLines = 30;

		private int _logRevision;

		private int _drawnRevision = -1;

		private float _drawnWidth = 943836882;

		private int _drawCount;

		private float _drawContentH;

		private readonly List<string> _drawLines = new List<string>(0x23965891 ^ 597055631);

		private readonly float[] _rowHeights = new float[0x23965891 ^ 597055631];

		private readonly string[] _foldSummary = new string[ExprUtility.Xor((597055633), (597055631))];

		private readonly string[] _foldSources = new string[ExprUtility.Xor((597055633), (597055631))];

		private readonly GUIContent _measure = new GUIContent();

		private const float FoldBtnW = 28f;

		private const float FoldBtnH = 22f;

		private const float LogLineGap = 2f;

		private bool _logRegistered;

		private Vector2 _logScrollPos = Vector2.zero;

		private bool _logNewArrived;

		private readonly Dictionary<int, bool> _foldouts = new Dictionary<int, bool>();

		private StreamWriter _logFileWriter;

		private string _logFileTempPath;

		private bool _wasInBattle;

		private int _snapshotIntervalFrames = 20;

		private int _lastSnapshotFrame = -1;

		private LogFilter[] _logFilters;

		private static readonly ETokenType[] CommonTokenTypes;

		private const int LabelPadW = 11;

		public int SnapshotIntervalFrames
		{
			get
			{
				return _snapshotIntervalFrames;
			}
			set
			{
				_snapshotIntervalFrames = Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (value));
			}
		}

		private void EnsureLogFilters()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_logFilters != null)
					{
						return;
					}
					break;
				case 1:
				{
					LogFilter[] array = new LogFilter[10];
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					LogFilter logFilter = new LogFilter
					{
						Label = "Damage"
					};
					string[] array2 = new string[5];
					array2[0] = "Damage";
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = "damage";
					array2[2] = "伤害";
					array2[3] = "Dmg";
					array2[ExprUtility.Add((2018297415), (-2018297411))] = "dmg";
					logFilter.Keywords = array2;
					logFilter.Enabled = (byte)(1) != 0;
					array[num2] = logFilter;
					int num3 = 1;
					logFilter = new LogFilter
					{
						Label = "Token"
					};
					string[] array3 = new string[5];
					array3[0] = "Token";
					array3[1] = "token";
					array3[2] = "Focus";
					array3[3] = "Dodge";
					array3[4] = "Crush";
					logFilter.Keywords = array3;
					logFilter.Enabled = (byte)(1) != 0;
					array[num3] = logFilter;
					int num4 = 2;
					logFilter = new LogFilter
					{
						Label = "Heal"
					};
					string[] array4 = new string[4];
					array4[0] = "Heal";
					array4[1] = "heal";
					array4[2] = "回血";
					array4[3] = "HP+";
					logFilter.Keywords = array4;
					logFilter.Enabled = (byte)(0) != 0;
					array[num4] = logFilter;
					int num5 = 3;
					logFilter = new LogFilter
					{
						Label = "Guard"
					};
					string[] array5 = new string[3];
					array5[0] = "Guard";
					array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "guard";
					array5[2] = "护甲";
					logFilter.Keywords = array5;
					logFilter.Enabled = (byte)(0) != 0;
					array[num5] = logFilter;
					int num6 = ExprUtility.Add((2018297415), (-2018297411));
					logFilter = new LogFilter
					{
						Label = "AP/PP"
					};
					string[] array6 = new string[3];
					array6[0] = "AP";
					array6[1] = "PP";
					array6[2] = "ActionPoint";
					logFilter.Keywords = array6;
					logFilter.Enabled = (byte)(0) != 0;
					array[num6] = logFilter;
					int num7 = 5;
					logFilter = new LogFilter
					{
						Label = "Buff"
					};
					string[] array7 = new string[5];
					array7[0] = "Buff";
					array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "buff";
					array7[2] = "State";
					array7[3] = "state";
					array7[4] = "Tag";
					logFilter.Keywords = array7;
					logFilter.Enabled = (byte)(0) != 0;
					array[num7] = logFilter;
					int num8 = 6;
					logFilter = new LogFilter
					{
						Label = "Skill"
					};
					string[] array8 = new string[3];
					array8[0] = "Skill";
					array8[1] = "skill";
					array8[2] = "技能";
					logFilter.Keywords = array8;
					logFilter.Enabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					array[num8] = logFilter;
					int num9 = 7;
					logFilter = new LogFilter
					{
						Label = "Turn"
					};
					string[] array9 = new string[3];
					array9[ExprUtility.Multiply((-1691519837), (0))] = "Turn";
					array9[1] = "turn";
					array9[2] = "回合";
					logFilter.Keywords = array9;
					logFilter.Enabled = (byte)(0) != 0;
					array[num9] = logFilter;
					int num10 = 8;
					logFilter = new LogFilter
					{
						Label = "Snapshot"
					};
					string[] array10 = new string[1];
					array10[ExprUtility.Multiply((-1691519837), (0))] = "[Snapshot]";
					logFilter.Keywords = array10;
					logFilter.Enabled = (byte)(0) != 0;
					array[num10] = logFilter;
					array[9] = new LogFilter
					{
						Label = "All",
						Keywords = new string[ExprUtility.Multiply((-1691519837), (0))],
						Enabled = ((byte)(0) != 0)
					};
					_logFilters = array;
					return;
				}
				}
				num = 1;
			}
		}

		private bool PassFilter(string line)
		{
			int num = 16;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			string[] keywords = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (_logFilters[num2].Enabled)
					{
						num = 2;
						break;
					}
					goto IL_009e;
				case 6:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0206;
				case 0:
					num = ((num4 >= _logFilters.Length) ? 13 : 14);
					break;
				case 8:
					if (num3 >= keywords.Length)
					{
						goto IL_0172;
					}
					num = 1;
					break;
				case 3:
					num3 += 1;
					goto IL_0166;
				case 5:
					num4 += 1;
					goto IL_0206;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (_logFilters[num4].Keywords.Length != 0)
					{
						num = 12;
						break;
					}
					goto IL_0172;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00aa;
				case 15:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00aa;
				case 10:
					num = ((num2 >= _logFilters.Length) ? 6 : 9);
					break;
				case 12:
					keywords = _logFilters[num4].Keywords;
					num3 = 0;
					goto IL_0166;
				case 14:
					if (_logFilters[num4].Enabled)
					{
						num = 7;
						break;
					}
					goto IL_0172;
				case 1:
				{
					string value = keywords[num3];
					num = ((line.IndexOf(value, (StringComparison)5) < 0) ? 3 : 11);
					break;
				}
				case 9:
					if (_logFilters[num2].Label == "All")
					{
						num = 4;
						break;
					}
					goto IL_009e;
				case 13:
					{
						return (byte)(0) != 0;
					}
					IL_0172:
					num = 5;
					break;
					IL_009e:
					num = 15;
					break;
					IL_00aa:
					num = 10;
					break;
					IL_0206:
					num = 0;
					break;
					IL_0166:
					num = 8;
					break;
				}
			}
		}

		public BattleNumericScreenDisplay(Scene battleScene)
		{
			_battleScene = battleScene;
		}

		private BattleWorldSnapshot ReadSnapshot()
		{
			Scene battleScene = _battleScene;
			TraceRt.ViewEnter((0x697B1425 ^ 2125983639));
			BattleWorldSnapshot result = BattleWorldView.Read((Scene)(battleScene));
			TraceRt.ViewExit();
			return result;
		}

		private static bool HasCopied(int numericStart, BattleWorldSnapshot snapshot, ENumericId id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorldSnapshot)(snapshot)).HasNumeric((ENumericId)((int)id));
				case 2:
					return (byte)(0) != 0;
				}
				num = ((numericStart >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
			}
		}

		private unsafe static void AppendNum(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id)) ? 0 : 2);
					break;
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				case 0:
				{
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (ENumericId)((int)id));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsFloat()));
					return;
				}
				}
			}
		}

		private unsafe static void AppendF2(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				default:
					num = ((!BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id))) ? 2 : 0);
					break;
				case 0:
				{
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (ENumericId)((int)id));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendFormat((string)("{0:F2}"), (((FP*)((nint)(&fP)))->AsFloat()));
					return;
				}
				}
			}
		}

		private unsafe static void AppendF4(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id)) ? 0 : 2);
					break;
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				case 0:
				{
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (ENumericId)((int)id));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendFormat((string)("{0:F4}"), (((FP*)((nint)(&fP)))->AsFloat()));
					return;
				}
				}
			}
		}

		private unsafe static void AppendPercent(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id))) ? 1 : 0);
					break;
				case 1:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				case 0:
				{
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (ENumericId)((int)id));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendFormat((string)("{0:F2}"), (((FP*)((nint)(&fP)))->AsFloat() * -1148162845));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)37)));
					return;
				}
				}
			}
		}

		private unsafe static string FormatNum(BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id)))
					{
						return "—";
					}
					break;
				case 1:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
						{
							FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (ENumericId)((int)id));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((FP*)((nint)(&fP)))->AsFloat()));
							return utf16ValueStringBuilder.ToString();
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private unsafe static string FormatF2(BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id)))
					{
						return "—";
					}
					break;
				case 1:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
							BattleNumericScreenDisplay.AppendF2(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)((int)id));
							return utf16ValueStringBuilder.ToString();
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private unsafe static string FormatF4(BattleWorldSnapshot snapshot, int numericStart, ENumericId id)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!BattleNumericScreenDisplay.HasCopied((numericStart), (BattleWorldSnapshot)(snapshot), (ENumericId)((int)id)))
					{
						return "—";
					}
					break;
				case 1:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
							BattleNumericScreenDisplay.AppendF4(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)((int)id));
							return utf16ValueStringBuilder.ToString();
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private static string ConfigName(EEntityType type, int configId)
		{
			CUnit cUnit = default;
						goto __obf_state_67_default;
			__obf_state_67_2:
				if (type != (EEntityType)3)
				{
					goto __obf_state_67_5;
				}
				goto IL_00a0;
			__obf_state_67_3:
				if (type != (EEntityType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_67_2;
				}
				goto IL_00a0;
			__obf_state_67_default:
				if (type == (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
				{
					return "导演";
				}
				goto __obf_state_67_3;
			__obf_state_67_5:
				if (type != (EEntityType)2)
				{
					return "";
				}
				goto IL_00a0;
			__obf_state_67_0:
				cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((configId));
				if (cUnit != null)
				{
					goto __obf_state_67_4;
				}
				return "";
			__obf_state_67_4:
				{
					return ((CUnit)(cUnit)).Name;
				}
			IL_00a0:
				goto __obf_state_67_0;


		}

		private static string TeamSide(bool human)
		{
			if (!human)
			{
				return "Enemy";
			}
			return "Player";
		}

		private void EnsureHudText(BattleWorldSnapshot snapshot)
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((GUIContent)(_leftContent)).text = (string)("");
					goto IL_01da;
				case 2:
					if (((BattleWorldSnapshot)(snapshot)).TeamAt((ExprUtility.Xor((-2097817526), (-2097817525)))).TeamId != 0)
					{
						num = 5;
						break;
					}
					goto IL_0083;
				default:
					num2 = Time.frameCount;
					if (_hudSequence == ((BattleWorldSnapshot)(snapshot)).Sequence)
					{
						num = 3;
						break;
					}
					goto IL_01f0;
				case 8:
					_hudSequence = ((BattleWorldSnapshot)(snapshot)).Sequence;
					_hudFrame = num2;
					((GUIContent)(_topContent)).text = (string)(((BattleNumericScreenDisplay)(this)).BuildTopContent((BattleWorldSnapshot)(snapshot)));
					num = ((((BattleWorldSnapshot)(snapshot)).TeamAt((0)).TeamId != 0) ? 7 : 6);
					break;
				case 7:
					((GUIContent)(_leftContent)).text = (string)(BattleNumericScreenDisplay.BuildUnitsContent((BattleWorldSnapshot)(snapshot), (0)));
					goto IL_01da;
				case 5:
					((GUIContent)(_rightContent)).text = (string)(BattleNumericScreenDisplay.BuildUnitsContent((BattleWorldSnapshot)(snapshot), (1)));
					return;
				case 0:
					if (_hudFrame == num2)
					{
						return;
					}
					goto IL_01f0;
				case 4:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0083;
				case 3:
					if (((BattleWorldSnapshot)(snapshot)).Sequence == 0L)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						((GUIContent)(_rightContent)).text = (string)("");
						return;
					}
					IL_01f0:
					num = 8;
					break;
					IL_01da:
					num = 4;
					break;
					IL_0083:
					num = 1;
					break;
				}
			}
		}

		private void TouchLog()
		{
			_logRevision += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public void Dispose()
		{
			((BattleNumericScreenDisplay)(this)).SetLogEnabled((((byte)(0))) != 0);
		}

		private void SetLogEnabled(bool enable)
		{
			int num;
			if (enable)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00b5;
			IL_00b5:
			if (!enable)
			{
				num = 0;
				goto IL_000b;
			}
			return;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_logRegistered)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					_logLines.Clear();
					((BattleNumericScreenDisplay)(this)).TouchLog();
					UnityEngine.Application.logMessageReceived += (UnityEngine.Application.LogCallback)(new UnityEngine.Application.LogCallback(OnLogReceived));
					Log.EnableStateLog = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_logRegistered = (byte)(1) != 0;
					return;
				case 2:
					UnityEngine.Application.logMessageReceived -= (UnityEngine.Application.LogCallback)(new UnityEngine.Application.LogCallback(OnLogReceived));
					Log.EnableStateLog = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_logRegistered = (byte)(0) != 0;
					((BattleNumericScreenDisplay)(this)).CloseLogFile();
					_wasInBattle = (byte)(0) != 0;
					return;
				}
				if (_logRegistered)
				{
					break;
				}
				num = 1;
			}
			goto IL_00b5;
		}

		private static string GetLogDir()
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.Combine(UnityEngine.Application.dataPath, "..", "..")), "battlelogs");
					if (!Directory.Exists(text))
					{
						goto IL_0052;
					}
					break;
				case 0:
					Directory.CreateDirectory(text);
					break;
				}
				break;
				IL_0052:
				num = 0;
			}
			return text;
		}

		private void OpenNewLogFile(BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			}
			((BattleNumericScreenDisplay)(this)).CloseLogFile();
			try
			{
				switch (0)
				{
				}
				string path = BattleNumericScreenDisplay.GetLogDir();
				string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
				_logFileTempPath = System.IO.Path.Combine(path, ZString.Format((string)("battle_{0}_ongoing.txt"), (string)(text)));
				_logFileWriter = new StreamWriter(_logFileTempPath, (byte)(0) != 0, Encoding.UTF8);
				_logFileWriter.AutoFlush = (byte)(1) != 0;
				_logFileWriter.WriteLine(ZString.Format((string)("=== Battle Start: {0} ==="), (string)(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))));
				((BattleNumericScreenDisplay)(this)).WriteInitialSnapshot((BattleWorldSnapshot)(snapshot));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogWarning((ZString.Format((string)("[BattleLog] 无法创建日志文件: {0}"), (string)(ex2.Message))));
				_logFileWriter = null;
				_logFileTempPath = null;
			}
		}

		private unsafe void WriteInitialSnapshot(BattleWorldSnapshot snapshot)
		{
			int num = 3;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			ref BattleWorldTeam reference = default;
			ref BattleWorldUnit reference2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num4 += 1;
					goto IL_0445;
				default:
					if (_logFileWriter == null || snapshot == null)
					{
						return;
					}
					num = 11;
					break;
				case 1:
					num2 += 1;
					goto IL_0137;
				case 0:
					num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num3));
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_0206;
				case 11:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount == 0)
					{
						return;
					}
					num = 12;
					break;
				case 6:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					if (reference.TeamId != 0)
					{
						num = 5;
						break;
					}
					goto IL_047e;
				case 9:
					num = ((num2 >= ((BattleWorldSnapshot)(snapshot)).TeamCount) ? 7 : 6);
					break;
				case 10:
					if (num4 >= reference.MemberCount)
					{
						goto IL_047e;
					}
					num = 8;
					break;
				case 5:
				{
					string text = BattleNumericScreenDisplay.TeamSide(((reference.Human ? ((byte)1) : ((byte)0))) != 0);
					_logFileWriter.WriteLine(ZString.Format((string)("[Team {0}] side={1}  teamId={2}"), (num2), (string)(text), (reference.TeamId)));
					_logFileWriter.WriteLine(ZString.Format((string)("  TeamHP={0}  AP={1}  PP={2}"), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)(10))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)(20))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)(80)))));
					num4 = 0;
					goto IL_0445;
				}
				case 4:
				{
					int numericStart = reference2.NumericStart;
					_logFileWriter.WriteLine(ZString.Format((string)("    level={0}  maxGuard={1}  maxMana={2}  ppCost={3}  manaGet={4}"), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(3))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(ExprUtility.Multiply((-1698596379), (-1555418321))))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(98))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(0x7C58273A ^ 2086152043))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(89)))));
					_logFileWriter.WriteLine(ZString.Format((string)("    baseAtk={0}  realAtk={1}  baseDef={2}  realDef={3}"), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(8))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(9))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(13))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(94)))));
					_logFileWriter.WriteLine(ZString.Format((string)("    dodge={0}  block={1}  focus={2}  crush={3}"), (string)(BattleNumericScreenDisplay.FormatF4((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(ExprUtility.Add((1343776737), (-1343776723))))), (string)(BattleNumericScreenDisplay.FormatF4((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(0x7FE0CA88 ^ 2145438343))), (string)(BattleNumericScreenDisplay.FormatF4((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(95))), (string)(BattleNumericScreenDisplay.FormatF4((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(ExprUtility.Xor((537900291), (537900387)))))));
					goto IL_0206;
				}
				case 2:
					reference2 = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5));
					_logFileWriter.WriteLine(ZString.Format((string)("  [{0}] name={1}  id={2}  configId={3}  isMain={4}"), (num4), (string)(BattleNumericScreenDisplay.ConfigName((EEntityType)((int)reference2.Type), (reference2.ConfigId))), (num3), (reference2.ConfigId), (((num4 == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0));
					if (reference2.NumericStart >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0206;
				case 8:
					num3 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num4));
					if (num3 != 0)
					{
						num = 0;
						break;
					}
					goto IL_0206;
				case 12:
					_logFileWriter.WriteLine("--- Initial Snapshot ---");
					num2 = 0;
					goto IL_0137;
				case 7:
					{
						_logFileWriter.WriteLine("--- Snapshot End ---");
						return;
					}
					IL_0445:
					num = 10;
					break;
					IL_0206:
					num = 13;
					break;
					IL_0137:
					num = 9;
					break;
					IL_047e:
					num = 1;
					break;
				}
			}
		}

		private unsafe void DoPeriodicSnapshot(BattleWorldSnapshot snapshot, int frame)
		{
			if (snapshot == null)
			{
				return;
			}
			int num = 9;
			int num3 = default;
			ref BattleWorldTeam reference = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			ref BattleWorldUnit reference2 = default;
			string text3 = default;
			string text4 = default;
			string text5 = default;
			string text8 = default;
			string text = default;
			string text10 = default;
			string text6 = default;
			string text9 = default;
			string text2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text7;
				switch (num)
				{
				case 11:
					if (num3 >= reference.MemberCount)
					{
						goto IL_0166;
					}
					num = 6;
					continue;
				case 1:
					if (num4 < ((BattleWorldSnapshot)(snapshot)).TeamCount)
					{
						num = 0;
						continue;
					}
					return;
				case 12:
				{
					string text11 = ZString.Format((string)("[F{0}] [Snapshot] === F{0} ==="), (frame));
					((BattleNumericScreenDisplay)(this)).WriteToLogFile((string)(text11));
					((BattleNumericScreenDisplay)(this)).AddSnapshotLine((string)(text11));
					num4 = 0;
					goto IL_03e1;
				}
				case 10:
					num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num2));
					if (num5 >= 0)
					{
						num = 13;
						continue;
					}
					goto IL_0086;
				case 6:
					num2 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
					if (num2 != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0086;
				case 0:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
					if (reference.TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0166;
				case 7:
				{
					int numericStart2 = reference2.NumericStart;
					string text12 = ZString.Format((string)("TeamHP:{0} Guard:{1}/{2} Atk:{3}/{4} Def:{5}/{6} Dodge:{7} Block:{8} Focus:{9} Crush:{10} AP:{11} PP:{12}"), (string)(text3), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(2))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(11))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(8))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(9))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(13))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(94))), (string)(BattleNumericScreenDisplay.FormatF2((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(14))), (string)(BattleNumericScreenDisplay.FormatF2((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(0x7FE0CA88 ^ 2145438343))), (string)(BattleNumericScreenDisplay.FormatF2((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(95))), (string)(BattleNumericScreenDisplay.FormatF2((BattleWorldSnapshot)(snapshot), (numericStart2), (ENumericId)(ExprUtility.Xor((537900291), (537900387))))), (string)(text4), (string)(text5));
					text8 = ZString.Format((string)("[F{0}] [Snapshot] [{1}]{2} {3} | {4}"), (frame), (string)(text), (string)(text10), (string)(text6), (string)(text12));
					text9 = ZString.Format((string)("[F{0}] [Snapshot] <color={1}>[{2}]</color>{3} {4} | {5}"), (frame), (string)(text2), (string)(text), (string)(text10), (string)(text6), (string)(text12));
					goto IL_0100;
				}
				case 8:
					text10 = (string)obj2;
					num = ((reference2.NumericStart < 0) ? 14 : 7);
					continue;
				case 14:
					text8 = ZString.Format((string)("[F{0}] [Snapshot] [{1}]{2} {3} | (no numeric)"), (frame), (string)(text), (string)(text10), (string)(text6));
					text9 = ZString.Format((string)("[F{0}] [Snapshot] <color={1}>[{2}]</color>{3} {4} | (no numeric)"), (frame), (string)(text2), (string)(text), (string)(text10), (string)(text6));
					goto IL_0100;
				default:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount == 0)
					{
						return;
					}
					num = 12;
					continue;
				case 5:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0394;
				case 4:
					((BattleNumericScreenDisplay)(this)).WriteToLogFile((string)(text8));
					((BattleNumericScreenDisplay)(this)).AddSnapshotLine((string)(text9));
					goto IL_0086;
				case 13:
					reference2 = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5));
					text6 = BattleNumericScreenDisplay.ConfigName((EEntityType)((int)reference2.Type), (reference2.ConfigId));
					text7 = ((num3 == 0) ? "[主]" : "    ");
					break;
				case 15:
					num4 += 1;
					goto IL_03e1;
				case 3:
				{
					text2 = (string)obj;
					int numericStart = reference.NumericStart;
					text3 = ZString.Format((string)("{0}/{1}"), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))))), (string)(BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(10))));
					text4 = BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(20));
					text5 = BattleNumericScreenDisplay.FormatNum((BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(80));
					num3 = 0;
					goto IL_0394;
				}
				case 2:
					{
						text = BattleNumericScreenDisplay.TeamSide(((reference.Human ? ((byte)1) : ((byte)0))) != 0);
						obj = ((!(text == "Player")) ? "#FF8888" : "#88CCFF");
						num = 3;
						continue;
					}
					IL_0166:
					num = 15;
					continue;
					IL_0394:
					num = 11;
					continue;
					IL_0086:
					num = 5;
					continue;
					IL_03e1:
					num = 1;
					continue;
					IL_0100:
					num = 4;
					continue;
				}
				obj2 = text7;
				num = 8;
			}
		}

		private void AddSnapshotLine(string line)
		{
						goto __obf_state_68_default;
			__obf_state_68_2:
				_logLines.Insert(ExprUtility.Multiply((-1691519837), (0)), line);
				if (_logLines.Count > (0x23965891 ^ 597055631))
				{
					goto __obf_state_68_0;
				}
				goto IL_0058;
			__obf_state_68_0:
				_logLines.RemoveAt(_logLines.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
				goto IL_0058;
			__obf_state_68_default:
				if (!((BattleNumericScreenDisplay)(this)).PassFilter((string)("[Snapshot]")))
				{
					return;
				}
				goto __obf_state_68_2;
			__obf_state_68_1:
				{
					_logNewArrived = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((BattleNumericScreenDisplay)(this)).TouchLog();
					return;
				}
			IL_0058:
				goto __obf_state_68_1;


		}

		private void CloseLogFile()
		{
			switch (0)
			{
			}
			if (_logFileWriter == null)
			{
				return;
			}
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						string directoryName = System.IO.Path.GetDirectoryName(_logFileTempPath);
						string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
						string destFileName = System.IO.Path.Combine(directoryName, ZString.Format((string)("battle_end_{0}.txt"), (string)(text)));
						File.Move(_logFileTempPath, destFileName);
						return;
					}
					case 0:
						if (File.Exists(_logFileTempPath))
						{
							num = 1;
							continue;
						}
						return;
					}
					_logFileWriter.WriteLine(ZString.Format((string)("=== Battle End: {0} ==="), (string)(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))));
					_logFileWriter.Close();
					if (_logFileTempPath != null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogWarning((ZString.Format((string)("[BattleLog] 无法关闭日志文件: {0}"), (string)(ex2.Message))));
			}
			finally
			{
				switch (0)
				{
				default:
					_logFileWriter = null;
					_logFileTempPath = null;
					break;
				}
			}
		}

		private void WriteToLogFile(string line)
		{
			switch (0)
			{
			}
			if (_logFileWriter == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				_logFileWriter.WriteLine(line);
			}
			catch
			{
				switch (0)
				{
				case 0:
					break;
				}
			}
		}

		private void OnLogReceived(string logStr, string stackTrace, LogType type)
		{
			int num = 14;
			string text = default;
			int num4 = default;
			int num6 = default;
			string text5 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			string text2 = default;
			string item = default;
			object obj2 = default;
			int num3 = default;
			object obj3 = default;
			int num8 = default;
			object obj4 = default;
			while (true)
			{
				int num7;
				object obj;
				int num2;
				string text3;
				switch (num)
				{
				case 11:
					text = "<color=#FF8888>[Enemy]</color> ";
					goto IL_0292;
				case 5:
					num4 = num6;
					text5 = ((BattleNumericScreenDisplay)(this)).DetectSide((BattleWorldSnapshot)(battleWorldSnapshot), (string)(text2));
					num = ((!(text5 == "Player")) ? 0 : 12);
					break;
				case 9:
					battleWorldSnapshot = ((BattleNumericScreenDisplay)(this)).ReadSnapshot();
					num = ((battleWorldSnapshot == null) ? 3 : 13);
					break;
				case 13:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).ScriptFrame;
					goto IL_02b4;
				case 0:
					if (!(text5 == "Enemy"))
					{
						text = "";
						goto IL_0292;
					}
					num = 11;
					break;
				case 3:
					num7 = 0;
					goto IL_02b4;
				case 8:
					_logLines.Insert(0, item);
					if (_logLines.Count > (0x23965891 ^ 597055631))
					{
						num = 1;
						break;
					}
					goto IL_01d8;
				case 1:
					_logLines.RemoveAt(ExprUtility.Subtract((_logLines.Count), (1)));
					goto IL_01d8;
				case 6:
					obj = obj2;
					num2 = num3;
					text3 = ZString.Format((string)("[{0}] "), (string)(text5));
					goto IL_02e2;
				case 10:
				{
					string text6 = ZString.Format((string)(obj3), (num8), (string)(obj4), (string)(text2));
					((BattleNumericScreenDisplay)(this)).WriteToLogFile((string)(text6));
					if (((BattleNumericScreenDisplay)(this)).PassFilter((string)(text2)))
					{
						num = 8;
						break;
					}
					return;
				}
				default:
					if (!logStr.StartsWith("BattleInfo: "))
					{
						return;
					}
					num = 4;
					break;
				case 7:
				{
					string text4 = BattleNumericScreenDisplay.ApplyLogColors((string)(text2));
					item = ZString.Format((string)("[F{0}] {1}{2}"), (num4), (string)(text), (string)(text4));
					int num5 = num4;
					if (text5.Length <= 0)
					{
						num3 = num5;
						obj2 = "[F{0}] {1}{2}";
						num = 2;
					}
					else
					{
						num3 = num5;
						obj2 = "[F{0}] {1}{2}";
						num = 6;
					}
					break;
				}
				case 2:
					obj = obj2;
					num2 = num3;
					text3 = "";
					goto IL_02e2;
				case 4:
					text2 = logStr.Substring("BattleInfo: ".Length).Trim();
					if (!string.IsNullOrEmpty(text2))
					{
						num = 9;
						break;
					}
					return;
				case 12:
					text = "<color=#88CCFF>[Player]</color> ";
					goto IL_0292;
				case 15:
					{
						_logNewArrived = (byte)(1) != 0;
						((BattleNumericScreenDisplay)(this)).TouchLog();
						return;
					}
					IL_0292:
					num = 7;
					break;
					IL_02b4:
					num6 = num7;
					num = 5;
					break;
					IL_02e2:
					obj4 = text3;
					num8 = num2;
					obj3 = obj;
					num = 10;
					break;
					IL_01d8:
					num = 15;
					break;
				}
			}
		}

		private static string ApplyLogColors(string body)
		{
			body = body.Replace("[Damage]", "<color=#FF4444>[Damage]</color>");
			body = body.Replace("[damage]", "<color=#FF4444>[damage]</color>");
			body = body.Replace("[Heal]", "<color=#44FF88>[Heal]</color>");
			body = body.Replace("[heal]", "<color=#44FF88>[heal]</color>");
			body = body.Replace("[Turn]", "<color=#FFDD44>[Turn]</color>");
			body = body.Replace("[Buff]", "<color=#CC88FF>[Buff]</color>");
			body = body.Replace("[Token]", "<color=#88DDFF>[Token]</color>");
			body = body.Replace("[Skill]", "<color=#AAFFAA>[Skill]</color>");
			return body;
		}

		private unsafe string DetectSide(BattleWorldSnapshot snapshot, string body)
		{
			if (snapshot != null)
			{
				int num = 0;
				int num5 = default;
				string value2 = default;
				string value = default;
				int num2 = default;
				int num4 = default;
				int num3 = default;
				ref BattleWorldTeam reference = default;
				string result = default;
				while (true)
				{
					switch (num)
					{
					case 11:
					{
						ref BattleWorldUnit reference2 = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5));
						value2 = BattleNumericScreenDisplay.ConfigName((EEntityType)((int)reference2.Type), (reference2.ConfigId));
						value = ZString.Format((string)("{0}"), (num2));
						if (!string.IsNullOrEmpty(value2))
						{
							num = 5;
							continue;
						}
						goto IL_0115;
					}
					case 5:
						if (body.IndexOf(value2, (StringComparison)(4)) >= 0)
						{
							goto IL_0107;
						}
						goto IL_0115;
					case 7:
						if (body.IndexOf(value, (StringComparison)(4)) >= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_0107;
						}
						goto IL_017c;
					case 2:
						num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num2));
						if (num5 >= 0)
						{
							num = 11;
							continue;
						}
						goto IL_017c;
					case 3:
						num4 = 0;
						goto IL_023d;
					case 4:
						if (num3 < reference.MemberCount)
						{
							num = 10;
							continue;
						}
						goto IL_004c;
					case 8:
						reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
						if (reference.TeamId != 0)
						{
							num = 12;
							continue;
						}
						goto IL_004c;
					case 6:
						num4 += 1;
						goto IL_023d;
					case 12:
						result = BattleNumericScreenDisplay.TeamSide(((reference.Human ? ((byte)1) : ((byte)0))) != 0);
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0109;
					case 1:
						num3 += 1;
						goto IL_0109;
					case 9:
						if (num4 < ((BattleWorldSnapshot)(snapshot)).TeamCount)
						{
							num = 8;
							continue;
						}
						return "";
					case 10:
						{
							num2 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
							if (num2 != 0)
							{
								num = 2;
								continue;
							}
							goto IL_017c;
						}
						IL_017c:
						num = 1;
						continue;
						IL_0109:
						num = 4;
						continue;
						IL_0107:
						return result;
						IL_004c:
						num = 6;
						continue;
						IL_023d:
						num = 9;
						continue;
						IL_0115:
						num = 7;
						continue;
					}
					if (((BattleWorldSnapshot)(snapshot)).TeamCount != 0)
					{
						num = 3;
						continue;
					}
					break;
				}
			}
			return "";
		}

		private void EnsureStyles()
		{
						goto __obf_state_69_default;
			__obf_state_69_0:
				if (_styleRight == null)
				{
					goto __obf_state_69_1;
				}
				goto IL_084f;
			__obf_state_69_8:
				if (_styleLog == null)
				{
					goto __obf_state_69_4;
				}
				goto IL_02ea;
			__obf_state_69_default:
				if (_bgStyle == null)
				{
					goto __obf_state_69_2;
				}
				goto IL_0a1a;
			__obf_state_69_5:
				{
					Texture2D texture2D4 = new Texture2D(ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Xor((-2097817526), (-2097817525)));
					((Texture2D)(texture2D4)).SetPixel((0), (0), (new Color(-300083321, -1889653745, -300083321, 1674237483)));
					((Texture2D)(texture2D4)).Apply();
					GUIStyle gUIStyle7 = new GUIStyle(((GUISkin)(GUI.skin)).button);
					((GUIStyle)(gUIStyle7)).fontSize = (22);
					((GUIStyle)(gUIStyle7)).fontStyle = (FontStyle)(1);
					_btnOn = gUIStyle7;
					((GUIStyleState)(((GUIStyle)(_btnOn)).normal)).background = (Texture2D)(texture2D4);
					((GUIStyleState)(((GUIStyle)(_btnOn)).normal)).textColor = (Color.white);
					((GUIStyleState)(((GUIStyle)(_btnOn)).hover)).background = (Texture2D)(texture2D4);
					((GUIStyleState)(((GUIStyle)(_btnOn)).hover)).textColor = (Color.white);
					((GUIStyleState)(((GUIStyle)(_btnOn)).active)).background = (Texture2D)(texture2D4);
					((GUIStyleState)(((GUIStyle)(_btnOn)).active)).textColor = (Color.white);
					goto IL_0695;
				}
			__obf_state_69_1:
				{
					GUIStyle gUIStyle6 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle6)).fontSize = (24);
					((GUIStyle)(gUIStyle6)).richText = (((byte)(1))) != 0;
					((GUIStyle)(gUIStyle6)).fontStyle = (FontStyle)(1);
					((GUIStyle)(gUIStyle6)).wordWrap = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((GUIStyle)(gUIStyle6)).alignment = (TextAnchor)(ExprUtility.Multiply((-1691519837), (0)));
					_styleRight = gUIStyle6;
					((GUIStyleState)(((GUIStyle)(_styleRight)).normal)).textColor = (new Color(1908845755, -2076121464, 1908845755, 1908845755));
					goto IL_084f;
				}
			__obf_state_69_13:
				if (_btnFold == null)
				{
					goto __obf_state_69_6;
				}
				return;
			__obf_state_69_15:
				if (_btnOff == null)
				{
					goto __obf_state_69_3;
				}
				goto IL_0843;
			__obf_state_69_14:
				{
					GUIStyle gUIStyle5 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle5)).fontSize = (24);
					((GUIStyle)(gUIStyle5)).richText = (((byte)(1))) != 0;
					((GUIStyle)(gUIStyle5)).fontStyle = (FontStyle)(ExprUtility.Xor((-2097817526), (-2097817525)));
					((GUIStyle)(gUIStyle5)).wordWrap = (((byte)(0))) != 0;
					((GUIStyle)(gUIStyle5)).alignment = (TextAnchor)(ExprUtility.Xor((-2097817526), (-2097817525)));
					_styleTop = gUIStyle5;
					((GUIStyleState)(((GUIStyle)(_styleTop)).normal)).textColor = (new Color(1908845755, 1908845755, 1852678144, 1908845755));
					goto IL_06a1;
				}
			__obf_state_69_11:
				{
					GUIStyle gUIStyle4 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle4)).fontSize = (24);
					((GUIStyle)(gUIStyle4)).richText = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((GUIStyle)(gUIStyle4)).fontStyle = (FontStyle)(ExprUtility.Xor((-2097817526), (-2097817525)));
					((GUIStyle)(gUIStyle4)).wordWrap = (((byte)(0))) != 0;
					((GUIStyle)(gUIStyle4)).alignment = (TextAnchor)(0);
					_styleLeft = gUIStyle4;
					((GUIStyleState)(((GUIStyle)(_styleLeft)).normal)).textColor = (new Color(-2076121464, 1908845755, -2076121464, 1908845755));
					goto IL_02f6;
				}
			__obf_state_69_3:
				{
					Texture2D texture2D3 = new Texture2D(1, ExprUtility.Xor((-2097817526), (-2097817525)));
					((Texture2D)(texture2D3)).SetPixel((0), (ExprUtility.Multiply((-1691519837), (0))), (new Color(645235676, 645235676, 645235676, 1674237483)));
					((Texture2D)(texture2D3)).Apply();
					GUIStyle gUIStyle3 = new GUIStyle(((GUISkin)(GUI.skin)).button);
					((GUIStyle)(gUIStyle3)).fontSize = (22);
					((GUIStyle)(gUIStyle3)).fontStyle = (FontStyle)(0);
					_btnOff = gUIStyle3;
					((GUIStyleState)(((GUIStyle)(_btnOff)).normal)).background = (Texture2D)(texture2D3);
					((GUIStyleState)(((GUIStyle)(_btnOff)).normal)).textColor = (new Color(2016692562, 2016692562, 2016692562, 1908845755));
					((GUIStyleState)(((GUIStyle)(_btnOff)).hover)).background = (Texture2D)(texture2D3);
					((GUIStyleState)(((GUIStyle)(_btnOff)).hover)).textColor = (Color.white);
					((GUIStyleState)(((GUIStyle)(_btnOff)).active)).background = (Texture2D)(texture2D3);
					((GUIStyleState)(((GUIStyle)(_btnOff)).active)).textColor = (Color.white);
					goto IL_0843;
				}
			__obf_state_69_7:
				if (_btnOn == null)
				{
					goto __obf_state_69_5;
				}
				goto IL_0695;
			__obf_state_69_2:
				{
					Texture2D texture2D2 = new Texture2D(ExprUtility.Xor((-2097817526), (-2097817525)), 1);
					((Texture2D)(texture2D2)).SetPixel((ExprUtility.Multiply((-1691519837), (0))), (0), (new Color(1913848805, 1913848805, 1913848805, -1889653745)));
					((Texture2D)(texture2D2)).Apply();
					_bgStyle = new GUIStyle();
					((GUIStyleState)(((GUIStyle)(_bgStyle)).normal)).background = (Texture2D)(texture2D2);
					goto IL_0a1a;
				}
			__obf_state_69_4:
				{
					GUIStyle gUIStyle2 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle2)).fontSize = (ExprUtility.Xor((-1461353317), (-1461353341)));
					((GUIStyle)(gUIStyle2)).richText = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((GUIStyle)(gUIStyle2)).fontStyle = (FontStyle)(ExprUtility.Multiply((-1691519837), (0)));
					((GUIStyle)(gUIStyle2)).wordWrap = (((byte)(1))) != 0;
					((GUIStyle)(gUIStyle2)).alignment = (TextAnchor)(0);
					_styleLog = gUIStyle2;
					((GUIStyleState)(((GUIStyle)(_styleLog)).normal)).textColor = (new Color(1674237483, 1674237483, 1674237483, 1908845755));
					goto IL_02ea;
				}
			__obf_state_69_12:
				if (_styleTop == null)
				{
					goto __obf_state_69_14;
				}
				goto IL_06a1;
			__obf_state_69_9:
				if (_styleLeft == null)
				{
					goto __obf_state_69_11;
				}
				goto IL_02f6;
			__obf_state_69_6:
				{
					Texture2D texture2D = new Texture2D(1, 1);
					((Texture2D)(texture2D)).SetPixel((0), (ExprUtility.Multiply((-1691519837), (0))), (new Color(-300083321, -300083321, -1530698754, 1674237483)));
					((Texture2D)(texture2D)).Apply();
					GUIStyle gUIStyle = new GUIStyle(((GUISkin)(GUI.skin)).button);
					((GUIStyle)(gUIStyle)).fontSize = (19);
					((GUIStyle)(gUIStyle)).fontStyle = (FontStyle)(0);
					((GUIStyle)(gUIStyle)).alignment = (TextAnchor)(3);
					_btnFold = gUIStyle;
					((GUIStyleState)(((GUIStyle)(_btnFold)).normal)).background = (Texture2D)(texture2D);
					((GUIStyleState)(((GUIStyle)(_btnFold)).normal)).textColor = (new Color(-1889653745, 1852678144, 1908845755, 1908845755));
					((GUIStyleState)(((GUIStyle)(_btnFold)).hover)).background = (Texture2D)(texture2D);
					((GUIStyleState)(((GUIStyle)(_btnFold)).hover)).textColor = (Color.white);
					((GUIStyleState)(((GUIStyle)(_btnFold)).active)).background = (Texture2D)(texture2D);
					((GUIStyleState)(((GUIStyle)(_btnFold)).active)).textColor = (Color.white);
					return;
				}
			IL_0a1a:
				goto __obf_state_69_12;
			IL_02f6:
				goto __obf_state_69_0;
			IL_06a1:
				goto __obf_state_69_9;
			IL_084f:
				goto __obf_state_69_8;
			IL_0843:
				goto __obf_state_69_13;
			IL_02ea:
				goto __obf_state_69_7;
			IL_0695:
				goto __obf_state_69_15;


		}

		public void OnGUI()
		{
			int num = 6;
			Event obj = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			bool flag = default;
			int num4 = default;
			Rect rect7 = default;
			Rect rect = default;
			Rect rect2 = default;
			Rect rect3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					if (((Event)(obj)).control)
					{
						num = 26;
						break;
					}
					goto IL_025a;
				case 26:
					_visible = (_visible ? 1 : 0) == 0;
					((BattleNumericScreenDisplay)(this)).SetLogEnabled(((_visible ? ((byte)1) : ((byte)0))) != 0);
					((Event)(obj)).Use();
					goto IL_025a;
				case 22:
					if (((Event)(obj)).keyCode == (KeyCode)ExprUtility.Multiply((279410775), (1201556140)))
					{
						num = 9;
						break;
					}
					goto IL_025a;
				case 7:
					if (ExprUtility.Rem((num2), (_snapshotIntervalFrames)) == 0)
					{
						num = 2;
						break;
					}
					goto IL_057d;
				case 23:
					if (!_wasInBattle && battleWorldSnapshot != null)
					{
						num = 21;
						break;
					}
					goto IL_00cd;
				case 21:
					_logLines.Clear();
					((BattleNumericScreenDisplay)(this)).TouchLog();
					_lastSnapshotFrame = -1;
					((BattleNumericScreenDisplay)(this)).OpenNewLogFile((BattleWorldSnapshot)(battleWorldSnapshot));
					goto IL_0080;
				case 0:
					if (num2 > 0)
					{
						num = 7;
						break;
					}
					goto IL_057d;
				case 25:
					flag = (byte)num4 != 0;
					if (battleWorldSnapshot == null)
					{
						num = 12;
						break;
					}
					goto IL_0185;
				case 2:
					_lastSnapshotFrame = num2;
					((BattleNumericScreenDisplay)(this)).DoPeriodicSnapshot((BattleWorldSnapshot)(battleWorldSnapshot), (num2));
					goto IL_057d;
				case 16:
					GUI.Label((rect7), (GUIContent)(_leftContent), (GUIStyle)(_styleLeft));
					goto IL_00a1;
				case 13:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount == 0)
					{
						return;
					}
					num = 14;
					break;
				case 1:
				{
					float num5 = UnityEngine.Screen.width;
					float num6 = UnityEngine.Screen.height;
					float num7 = num5 - 939596546;
					Rect rect4 = new Rect(-688691314, -2021744766, num7, -688691314);
					Rect rect5 = new Rect(-2015640988, 1270270880, num7 - 1904539547, 1556034663);
					float num8 = -1548661678;
					float num9 = ExprUtility.Subtract((num6), (num8)) - -2021744766;
					float num10 = num5 * -502927169;
					float num11 = num10;
					float num12 = num5 - num10 * -1492999995;
					float num13 = -1075977414;
					Rect rect6 = new Rect(-2021744766, num8, num10 - 1904539547, num9);
					rect7 = new Rect(1904539547, ExprUtility.Add((num8), (454113491)), ExprUtility.Subtract((ExprUtility.Subtract((num10), (1904539547))), (1904539547)), num9 - -2021744766);
					Rect rect8 = new Rect(num11, num8, num12, num9);
					rect = new Rect(num11 + -2021744766, ExprUtility.Add((num8), (454113491)), num12 - 1904539547, num13);
					rect2 = new Rect(y: ExprUtility.Add((num8), (num13)) + -1567631275, height: ExprUtility.Subtract((ExprUtility.Subtract((num9), (num13))), (-2021744766)) - 1270270880, x: num11 + -2021744766, width: num12 - 1904539547);
					float num14 = ExprUtility.Add((ExprUtility.Subtract((num5), (num10))), (-2021744766));
					Rect rect9 = new Rect(num14, num8, num10 - 1904539547, num9);
					rect3 = new Rect(num14 + -2021744766, num8 + 454113491, num10 - 1904539547 - 1904539547, num9 - -2021744766);
					GUI.Box((rect4), (GUIContent)(GUIContent.none), (GUIStyle)(_bgStyle));
					GUI.Box((rect6), (GUIContent)(GUIContent.none), (GUIStyle)(_bgStyle));
					GUI.Box((rect8), (GUIContent)(GUIContent.none), (GUIStyle)(_bgStyle));
					GUI.Box((rect9), (GUIContent)(GUIContent.none), (GUIStyle)(_bgStyle));
					((BattleNumericScreenDisplay)(this)).EnsureHudText((BattleWorldSnapshot)(battleWorldSnapshot));
					GUI.Label((rect5), (GUIContent)(_topContent), (GUIStyle)(_styleTop));
					if (((GUIContent)(_leftContent)).text.Length != 0)
					{
						num = 16;
						break;
					}
					goto IL_00a1;
				}
				case 15:
					GUI.Label((rect3), (GUIContent)(_rightContent), (GUIStyle)(_styleRight));
					return;
				case 24:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).ScriptFrame;
					if (num2 != _lastSnapshotFrame)
					{
						num = 0;
						break;
					}
					goto IL_057d;
				case 17:
					num3 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0);
					goto IL_0726;
				case 4:
					((BattleNumericScreenDisplay)(this)).DrawFilterButtons((rect), (1018664618), (454113491));
					((BattleNumericScreenDisplay)(this)).DrawScrollLog((rect2));
					if (((GUIContent)(_rightContent)).text.Length != 0)
					{
						num = 15;
						break;
					}
					return;
				case 20:
					if (_snapshotIntervalFrames > 0)
					{
						num = 24;
						break;
					}
					goto IL_057d;
				case 14:
					((BattleNumericScreenDisplay)(this)).EnsureStyles();
					((BattleNumericScreenDisplay)(this)).EnsureLogFilters();
					if (_logRegistered)
					{
						num = 20;
						break;
					}
					goto IL_057d;
				case 10:
					if (!_logRegistered)
					{
						goto IL_0080;
					}
					if (flag)
					{
						num = 23;
						break;
					}
					goto IL_00cd;
				case 12:
					flag = _wasInBattle;
					goto IL_0185;
				case 5:
					num3 = 0;
					goto IL_0726;
				case 8:
					((BattleNumericScreenDisplay)(this)).CloseLogFile();
					goto IL_0080;
				case 18:
					_wasInBattle = flag;
					goto IL_0191;
				default:
					obj = Event.current;
					if (((Event)(obj)).type == (EventType)(4))
					{
						num = 22;
						break;
					}
					goto IL_025a;
				case 3:
					if (_wasInBattle)
					{
						num = 8;
						break;
					}
					goto IL_0080;
				case 19:
					battleWorldSnapshot = ((BattleNumericScreenDisplay)(this)).ReadSnapshot();
					num = ((battleWorldSnapshot == null) ? 5 : 17);
					break;
				case 11:
					{
						if (!_visible)
						{
							return;
						}
						num = 19;
						break;
					}
					IL_025a:
					num = 11;
					break;
					IL_0185:
					num = 10;
					break;
					IL_00cd:
					if (!flag)
					{
						num = 3;
						break;
					}
					goto IL_0080;
					IL_057d:
					num = 1;
					break;
					IL_0726:
					num4 = num3;
					num = 25;
					break;
					IL_0080:
					if (battleWorldSnapshot != null)
					{
						num = 18;
						break;
					}
					goto IL_0191;
					IL_0191:
					if (!flag || battleWorldSnapshot == null)
					{
						return;
					}
					num = 13;
					break;
					IL_00a1:
					num = 4;
					break;
				}
			}
		}

		private unsafe void DrawFilterButtons(Rect area, float rowH, float margin)
		{
			int num = 15;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			float num9 = default;
			int num4 = default;
			Rect rect6 = default;
			int num7 = default;
			Rect rect2 = default;
			float y = default;
			float num8 = default;
			int num2 = default;
			Rect rect10 = default;
			GUIStyle gUIStyle6 = default;
			Rect rect4 = default;
			GUIStyle gUIStyle3 = default;
			while (true)
			{
				Rect rect5;
				GUIStyle gUIStyle4;
				Rect rect;
				GUIStyle gUIStyle;
				switch (num)
				{
				case 13:
					num5 = ExprUtility.Add((num6), (1)) / 2;
					num3 = ExprUtility.Subtract((num6), (num5));
					num9 = (((Rect*)((nint)(&area)))->width - 454113491 * (float)(num5 - ExprUtility.Xor((-2097817526), (-2097817525)))) / (float)num5;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0240;
				case 10:
				{
					Rect rect8 = new Rect(((Rect*)((nint)(&area)))->x + (float)num4 * ExprUtility.Add((num9), (454113491)), ((Rect*)((nint)(&area)))->y, num9, rowH);
					if (!_logFilters[num4].Enabled)
					{
						rect6 = rect8;
						num = 12;
					}
					else
					{
						rect6 = rect8;
						num = 6;
					}
					continue;
				}
				case 12:
					rect5 = rect6;
					gUIStyle4 = _btnOff;
					goto IL_03a7;
				case 3:
					_logFilters[num4].Enabled = (_logFilters[num4].Enabled ? 1 : 0) == 0;
					goto IL_0258;
				case 11:
					_logFilters[num7].Enabled = (_logFilters[num7].Enabled ? 1 : 0) == 0;
					goto IL_0057;
				case 4:
					rect = rect2;
					gUIStyle = _btnOff;
					break;
				case 0:
					y = ((Rect*)((nint)(&area)))->y + rowH + margin;
					num8 = ExprUtility.Subtract((((Rect*)((nint)(&area)))->width), (454113491 * (float)(num3 - (1)))) / (float)num3;
					num2 = 0;
					goto IL_024c;
				case 2:
				{
					Rect rect9 = rect10;
					GUIStyle gUIStyle5 = gUIStyle6;
					if (GUI.Button((rect9), (string)(_logFilters[num7].Label), (GUIStyle)(gUIStyle5)))
					{
						num = 11;
						continue;
					}
					goto IL_0057;
				}
				case 6:
					rect5 = rect6;
					gUIStyle4 = _btnOn;
					goto IL_03a7;
				case 9:
				{
					num7 = num5 + num2;
					Rect rect7 = new Rect(ExprUtility.Add((((Rect*)((nint)(&area)))->x), ((float)num2 * (num8 + 454113491))), y, num8, rowH);
					if (!_logFilters[num7].Enabled)
					{
						rect2 = rect7;
						num = 4;
					}
					else
					{
						rect2 = rect7;
						num = 8;
					}
					continue;
				}
				case 16:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0240;
				default:
					num6 = _logFilters.Length;
					if (num6 != 0)
					{
						num = 13;
						continue;
					}
					return;
				case 14:
					num2 += 1;
					goto IL_024c;
				case 7:
					num = ((num4 < num5) ? 10 : 0);
					continue;
				case 5:
				{
					Rect rect3 = rect4;
					GUIStyle gUIStyle2 = gUIStyle3;
					if (GUI.Button((rect3), (string)(_logFilters[num4].Label), (GUIStyle)(gUIStyle2)))
					{
						num = 3;
						continue;
					}
					goto IL_0258;
				}
				case 1:
					if (num2 < num3)
					{
						num = 9;
						continue;
					}
					return;
				case 8:
					{
						rect = rect2;
						gUIStyle = _btnOn;
						break;
					}
					IL_0057:
					num = 14;
					continue;
					IL_0258:
					num = 16;
					continue;
					IL_03a7:
					gUIStyle3 = gUIStyle4;
					rect4 = rect5;
					num = 5;
					continue;
					IL_0240:
					num = 7;
					continue;
					IL_024c:
					num = 1;
					continue;
				}
				gUIStyle6 = gUIStyle;
				rect10 = rect;
				num = 2;
			}
		}

		private void EnsureDrawLayout(float contentW)
		{
			int num = 13;
			int num5 = default;
			string text = default;
			int num6 = default;
			string text2 = default;
			float num4 = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					_foldSummary[num5] = BattleNumericScreenDisplay.BuildFoldSummary((string)(text));
					_foldSources[num5] = text;
					goto IL_005f;
				case 0:
					num = ((num5 >= num6) ? 15 : 2);
					break;
				case 14:
					num6 = _drawLines.Count;
					if (num6 > _rowHeights.Length)
					{
						num = 8;
						break;
					}
					goto IL_01de;
				case 12:
					_drawLines.Add(text2);
					goto IL_01c6;
				case 2:
					text = _drawLines[num5];
					((GUIContent)(_measure)).text = (string)(text);
					num = ((!BattleNumericScreenDisplay.IsDebugLine((string)(text))) ? 4 : 3);
					break;
				case 10:
					num4 = -1992317619;
					if (_foldSources[num5] != text)
					{
						num = 7;
						break;
					}
					goto IL_005f;
				case 6:
					if (_drawnWidth == contentW)
					{
						return;
					}
					goto IL_01ba;
				case 1:
					text2 = _logLines[num3];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 12;
						break;
					}
					goto IL_01c6;
				default:
					if (_drawnRevision == _logRevision)
					{
						num = 6;
						break;
					}
					goto IL_01ba;
				case 3:
				{
					int hashCode = text.GetHashCode();
					num = ((_foldouts.TryGetValue(hashCode, out var value) & value) ? 9 : 10);
					break;
				}
				case 4:
					num4 = ((GUIStyle)(_styleLog)).CalcHeight((GUIContent)(_measure), (contentW)) + -1492999995;
					goto IL_005f;
				case 11:
					num3 += 1;
					goto IL_0071;
				case 16:
					_rowHeights[num5] = num4;
					num2 = ExprUtility.Add((num2), (num4));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0278;
				case 17:
					_drawCount = num6;
					num2 = 1913848805;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0278;
				case 8:
					num6 = _rowHeights.Length;
					goto IL_01de;
				case 18:
					num = ((num3 < _logLines.Count) ? 1 : 14);
					break;
				case 9:
					num4 = ((GUIStyle)(_styleLog)).CalcHeight((GUIContent)(_measure), (contentW - -1758035220)) + -1492999995;
					goto IL_005f;
				case 5:
					_drawLines.Clear();
					num3 = 0;
					goto IL_0071;
				case 15:
					{
						_drawContentH = num2;
						_drawnRevision = _logRevision;
						_drawnWidth = contentW;
						return;
					}
					IL_0278:
					num = 0;
					break;
					IL_0071:
					num = 18;
					break;
					IL_01c6:
					num = 11;
					break;
					IL_005f:
					num = 16;
					break;
					IL_01ba:
					num = 5;
					break;
					IL_01de:
					num = 17;
					break;
				}
			}
		}

		private unsafe static string BuildFoldSummary(string line)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(line));
							goto IL_00d0;
						default:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<color=#888888>"));
							num = ((line.Length <= 50) ? 0 : 3);
							break;
						case 3:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(line), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((204414885), (71198922))));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" …"));
							goto IL_00d0;
						case 2:
							{
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("</color>"));
								return utf16ValueStringBuilder.ToString();
							}
							IL_00d0:
							num = 2;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe void DrawScrollLog(Rect viewRect)
		{
			int num = 0;
			int num5 = default;
			Rect rect5 = default;
			object obj = default;
			float num3 = default;
			float num2 = default;
			float num4 = default;
			string text2 = default;
			Rect rect3 = default;
			Rect rect = default;
			int hashCode = default;
			bool flag = default;
			while (true)
			{
				Rect rect2;
				string text;
				switch (num)
				{
				case 16:
					num = ((num5 < _drawCount) ? 7 : 6);
					break;
				case 15:
					if (GUI.Button((rect5), (string)(obj), (GUIStyle)(_btnFold)))
					{
						num = 2;
						break;
					}
					goto IL_0334;
				case 4:
					GUI.Label((new Rect(-1758035220, num3, num2 - -1758035220, num4 - -1492999995)), (string)(text2), (GUIStyle)(_styleLog));
					goto IL_00fd;
				case 13:
					rect2 = rect3;
					text = "▼";
					goto IL_03b2;
				case 14:
					GUI.Label((new Rect(-1758035220, num3, num2 - -1758035220, 433108124)), (string)(_foldSummary[num5]), (GUIStyle)(_styleLog));
					goto IL_00fd;
				case 1:
					_logScrollPos = Vector2.zero;
					_logNewArrived = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0313;
				default:
					num2 = ((Rect*)((nint)(&viewRect)))->width - -21897952;
					((BattleNumericScreenDisplay)(this)).EnsureDrawLayout((num2));
					num = ((_drawCount != 0) ? 5 : 10);
					break;
				case 10:
					GUI.Label((viewRect), (string)("(开启 Ctrl+T 后将显示战斗日志)"), (GUIStyle)(_styleLog));
					return;
				case 11:
					GUI.Label((new Rect(1913848805, num3, num2, ExprUtility.Subtract((num4), (-1492999995)))), (string)(text2), (GUIStyle)(_styleLog));
					goto IL_00fd;
				case 8:
					_logScrollPos = GUI.BeginScrollView((viewRect), (_logScrollPos), (rect), (((byte)(0))) != 0, (((byte)(1))) != 0);
					num3 = 1913848805;
					num5 = 0;
					goto IL_038a;
				case 7:
					text2 = _drawLines[num5];
					num4 = _rowHeights[num5];
					num = (BattleNumericScreenDisplay.IsDebugLine((string)(text2)) ? 12 : 11);
					break;
				case 12:
				{
					hashCode = text2.GetHashCode();
					flag = _foldouts.TryGetValue(hashCode, out var value) & value;
					Rect rect4 = new Rect(1913848805, num3, -1758035220, 433108124);
					if (!flag)
					{
						rect3 = rect4;
						num = 9;
					}
					else
					{
						rect3 = rect4;
						num = 13;
					}
					break;
				}
				case 9:
					rect2 = rect3;
					text = "▶";
					goto IL_03b2;
				case 2:
					_foldouts[hashCode] = (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_drawnRevision = -1;
					goto IL_0334;
				case 3:
					num3 += num4;
					num5 += 1;
					goto IL_038a;
				case 5:
					rect = new Rect(1913848805, 1913848805, num2, Mathf.Max((_drawContentH), (ExprUtility.Add((((Rect*)((nint)(&viewRect)))->height), (1908845755)))));
					if (_logNewArrived)
					{
						num = 1;
						break;
					}
					goto IL_0313;
				case 6:
					{
						GUI.EndScrollView();
						return;
					}
					IL_03b2:
					obj = text;
					rect5 = rect2;
					num = 15;
					break;
					IL_00fd:
					num = 3;
					break;
					IL_038a:
					num = 16;
					break;
					IL_0334:
					num = ((!flag) ? 14 : 4);
					break;
					IL_0313:
					num = 8;
					break;
				}
			}
		}

		private static bool IsDebugLine(string line)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((line.IndexOf("UnitComponent", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) < 0) ? 1 : 0) == 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((line.IndexOf("Agent=", (StringComparison)(4)) >= 0) ? 0 : 2);
			}
		}

		private unsafe string BuildTopContent(BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
						BattleNumericScreenDisplay.AppendTopContent(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleWorldSnapshot)(snapshot));
						return utf16ValueStringBuilder.ToString();
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void AppendTopContent(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  AP "));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  PP "));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					goto IL_0073;
				case 2:
					BattleNumericScreenDisplay.AppendTeamHp(ref sb, (BattleWorldSnapshot)(snapshot), (1));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  AP "));
					BattleNumericScreenDisplay.AppendTeamPlain(ref sb, (BattleWorldSnapshot)(snapshot), (1), (ENumericId)(20));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  PP "));
					BattleNumericScreenDisplay.AppendTeamPlain(ref sb, (BattleWorldSnapshot)(snapshot), (1), (ENumericId)(80));
					goto IL_0073;
				case 1:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine();
						return;
					}
					IL_0073:
					num = 1;
					continue;
				}
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<color=cyan>【己方】</color>   Turn:"));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((BattleWorldSnapshot)(snapshot)).CurTurn));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  Frame:"));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((BattleWorldSnapshot)(snapshot)).ScriptFrame));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("   <color=magenta>【敌方】</color>"));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("HP "));
				BattleNumericScreenDisplay.AppendTeamHp(ref sb, (BattleWorldSnapshot)(snapshot), (0));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  AP "));
				BattleNumericScreenDisplay.AppendTeamPlain(ref sb, (BattleWorldSnapshot)(snapshot), (0), (ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  PP "));
				BattleNumericScreenDisplay.AppendTeamPlain(ref sb, (BattleWorldSnapshot)(snapshot), (0), (ENumericId)(80));
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("         HP "));
				num = ((((BattleWorldSnapshot)(snapshot)).TeamCount > ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 3);
			}
		}

		private unsafe static void AppendTeamHp(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int teamIndex)
		{
			int num = 0;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				default:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
					num = ((reference.TeamId == 0) ? 2 : 1);
					break;
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				case 1:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((2107430259 ^ 0x7D9CD543));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("><color="));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("#FFD700"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(62))));
					BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)(1));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</color>/"));
					BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)(10));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</size>"));
					return;
				}
			}
		}

		private unsafe static void AppendTeamPlain(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int teamIndex, ENumericId id)
		{
			int num = 0;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("—"));
					return;
				default:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
					num = ((reference.TeamId == 0) ? 2 : 1);
					break;
				case 1:
					BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (reference.NumericStart), (ENumericId)((int)id));
					return;
				}
			}
		}

		private unsafe static string BuildUnitsContent(BattleWorldSnapshot snapshot, int teamIndex)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
						BattleNumericScreenDisplay.AppendUnitsContent(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleWorldSnapshot)(snapshot), (teamIndex));
						return utf16ValueStringBuilder.ToString();
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void AppendUnitsContent(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int teamIndex)
		{
			int num = 4;
			int num3 = default;
			int num5 = default;
			int numericStart = default;
			int num6 = default;
			int num2 = default;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0059;
				case 0:
					num7 = 26;
					break;
				case 6:
				{
					int num4 = num5;
					BattleNumericScreenDisplay.AppendUnitInfo(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (num6), (((num3 == 0) ? ((byte)1) : ((byte)0))) != 0, (num4));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_011e;
				}
				case 5:
					num7 = 26;
					break;
				case 3:
					num6 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
					if (num6 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_011e;
				case 8:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine();
					goto IL_00b7;
				case 1:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						continue;
					}
					goto IL_00b7;
				case 7:
					if (num3 < reference.MemberCount)
					{
						num = 3;
						continue;
					}
					return;
				default:
					{
						reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
						numericStart = reference.NumericStart;
						num2 = 0;
						num3 = 0;
						goto IL_0059;
					}
					IL_011e:
					num = 2;
					continue;
					IL_00b7:
					num = ((num3 == 0) ? 0 : 5);
					continue;
					IL_0059:
					num = 7;
					continue;
				}
				num5 = num7;
				num = 6;
			}
		}

		private unsafe static void AppendPadLabel(ref Utf16ValueStringBuilder sb, string label)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(label));
					num2 = 11 - label.Length;
					if (num2 > 0)
					{
						break;
					}
					return;
				case 0:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)32)), (num2));
					return;
				}
				num = 0;
			}
		}

		private unsafe static void AppendUnitInfo(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int teamNumericStart, int logicId, bool isMain, int fs)
		{
			int num2 = default;
			int numericStart = default;
			int stateTagStart = default;
			int stateTagCount = default;
						goto __obf_state_70_default;
			__obf_state_70_3:
				{
					ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					numericStart = reference.NumericStart;
					stateTagStart = reference.StateTagStart;
					stateTagCount = reference.StateTagCount;
					EEntityType eEntityType = reference.Type;
					int configId = reference.ConfigId;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("><b>"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(BattleNumericScreenDisplay.ConfigName((EEntityType)((int)eEntityType), (configId))));
					if (isMain)
					{
						goto __obf_state_70_4;
					}
					goto IL_010c;
				}
			__obf_state_70_default:
				num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_70_3;
			__obf_state_70_1:
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</b></size>"));
				if (numericStart >= 0)
				{
					goto __obf_state_70_5;
				}
				goto IL_0130;
			__obf_state_70_4:
				((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(" <color=yellow>[主]</color>"));
				goto IL_010c;
			__obf_state_70_5:
				BattleNumericScreenDisplay.AppendGuardMana(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (fs));
				BattleNumericScreenDisplay.AppendAtk(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (fs));
				BattleNumericScreenDisplay.AppendCost(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (fs));
				BattleNumericScreenDisplay.AppendProbLine(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (fs), (string)("Dodge"), (ENumericId)(14), (string)("Block"), (ENumericId)(0x7FE0CA88 ^ 2145438343));
				BattleNumericScreenDisplay.AppendProbLine(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (fs), (string)("Focus"), (ENumericId)(95), (string)("Crush"), (ENumericId)(537900291 ^ 0x200FB563));
				BattleNumericScreenDisplay.AppendTokens(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (teamNumericStart), (fs));
				goto IL_0130;
			__obf_state_70_0:
				{
					BattleNumericScreenDisplay.AppendStateTags(ref sb, (BattleWorldSnapshot)(snapshot), (stateTagStart), (stateTagCount), (fs));
					return;
				}
			IL_0130:
				goto __obf_state_70_0;
			IL_010c:
				goto __obf_state_70_1;


		}

		private unsafe static void AppendGuardMana(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, int fs)
		{
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)("Guard"));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<color="));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("#FF8C00"));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(62))));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(2));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</color>/"));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(11));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)("Mana"));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(100));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)47)));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(98));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
		}

		private unsafe static void AppendAtk(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, int fs)
		{
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)("Atk"));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(8));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(" / "));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(9));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
		}

		private unsafe static void AppendCost(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, int fs)
		{
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)("PPCost"));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(0x7C58273A ^ 2086152043));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)("ManaGet"));
			BattleNumericScreenDisplay.AppendNum(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)(89));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
		}

		private unsafe static void AppendProbLine(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int numericStart, int fs, string left, ENumericId leftId, string right, ENumericId rightId)
		{
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)(left));
			BattleNumericScreenDisplay.AppendPercent(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)((int)leftId));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("  "));
			BattleNumericScreenDisplay.AppendPadLabel(ref sb, (string)(right));
			BattleNumericScreenDisplay.AppendPercent(ref sb, (BattleWorldSnapshot)(snapshot), (numericStart), (ENumericId)((int)rightId));
			((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
		}

		private unsafe static void AppendTokens(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int unitNumericStart, int teamNumericStart, int fs)
		{
			int num = 7;
			int num3 = default;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			ETokenType eTokenType = default;
			CToken cToken = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 11:
					if (num3 > 0)
					{
						num = 10;
						break;
					}
					goto IL_0195;
				case 0:
					num = ((num6 < CommonTokenTypes.Length) ? 6 : 9);
					break;
				case 13:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Remove((num4), (((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length - num4));
					return;
				default:
					num4 = ((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  Token:"));
					num5 = ((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b8;
				case 10:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((ETokenType)((int)eTokenType));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(58))));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((num3));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)32)));
					goto IL_0195;
				case 4:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b8;
				case 5:
				{
					int num7 = num3;
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((unitNumericStart), (ENumericId)((int)((CToken)(cToken)).HoldNum));
					num3 = num7 + ((FP*)((nint)(&fP)))->AsInt();
					goto IL_004b;
				}
				case 9:
					num = ((((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length != num5) ? 8 : 13);
					break;
				case 2:
					if (((BattleWorldSnapshot)(snapshot)).HasNumeric((ENumericId)((int)((CToken)(cToken)).HoldNum)))
					{
						num = 1;
						break;
					}
					goto IL_0195;
				case 6:
					eTokenType = CommonTokenTypes[num6];
					cToken = ((ETokenType)((int)eTokenType)).GetTokenCfg((0));
					if (cToken != null)
					{
						num = 2;
						break;
					}
					goto IL_0195;
				case 1:
					num3 = 0;
					if (unitNumericStart >= 0)
					{
						num = 5;
						break;
					}
					goto IL_004b;
				case 3:
					if (teamNumericStart >= 0)
					{
						num = 12;
						break;
					}
					goto IL_00c4;
				case 12:
				{
					int num2 = num3;
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((teamNumericStart), (ENumericId)((int)((CToken)(cToken)).HoldNum));
					num3 = num2 + ((FP*)((nint)(&fP)))->AsInt();
					goto IL_00c4;
				}
				case 8:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
						return;
					}
					IL_00c4:
					num = 11;
					break;
					IL_00b8:
					num = 0;
					break;
					IL_0195:
					num = 4;
					break;
					IL_004b:
					num = 3;
					break;
				}
			}
		}

		private unsafe static void AppendStateTags(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int stateStart, int stateCount, int fs)
		{
			int num = 4;
			ref BattleWorldStateTag reference = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((EStateTag)((int)reference.Tag));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(40))));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((reference.Count));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(") "));
					goto IL_0037;
				case 0:
					reference = ref ((BattleWorldSnapshot)(snapshot)).StateTagAt((num2));
					if (reference.Count > 0)
					{
						num = 8;
						break;
					}
					goto IL_0037;
				case 3:
					num2 += 1;
					goto IL_0052;
				case 5:
					num5 = ((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<size="));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((fs));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(">  State:"));
					num4 = ((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length;
					num3 = ExprUtility.Add((stateStart), (stateCount));
					num2 = stateStart;
					goto IL_0052;
				case 6:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Remove((num5), (((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length - num5));
					return;
				case 7:
					num = ((((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Length != num4) ? 1 : 6);
					break;
				default:
					if (stateCount > 0)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					num = ((num2 < num3) ? 0 : 7);
					break;
				case 1:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->AppendLine((string)("</size>"));
						return;
					}
					IL_0052:
					num = 2;
					break;
					IL_0037:
					num = 3;
					break;
				}
			}
		}

		static BattleNumericScreenDisplay()
		{
			ETokenType[] array = new ETokenType[9];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.5FC7072EF9D6E2A298121FBE554B0ADD94977C1E740617684907C67BEDABC6ED), 36, 158, 1369469337);
			CommonTokenTypes = array;
		}
	}
}
