namespace VGame.Battle.Model
{
	public class BattleInfoToScreen
	{
		[fsHideInInspector]
		public int maxLines = 4;

		[fsHideInInspector]
		public string ModeName = "";

		[fsHideInInspector]
		public List<string> flitterList = new List<string>();

		[fsHideInInspector]
		public List<string> watchLines = new List<string>();

		public bool GenerateChapter = (byte)(1) != 0;

		public bool GeneratePerform = (byte)(1) != 0;

		public bool TriggerDerive = (byte)(1) != 0;

		public bool TestDebugPResult = (byte)(1) != 0;

		public bool DisablePvpOpeningCamera;

		public bool TurnStartOrEnd;

		public bool Camera;

		public bool InputAtkSkill = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool InputMoveSkill = (byte)(1) != 0;

		public bool InputPerformSkill = (byte)(1) != 0;

		public bool ConditionDebug = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool OtherDetail;

		public bool OtherLog = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsHideInInspector]
		public bool bEnable;

		[fsHideInInspector]
		public int Mode;

		public string ReplayJsonFile = "";

		public List<int> DebugeConditionIDs = new List<int>();

		public int maxSaveCnt = 1000;

		public int maxLineLength = ExprUtility.Multiply((887265251), (-1691547712));

		public int fontSize = 28;

		public string _logStr = "";

		public readonly List<string> _lines = new List<string>();

		public GUIStyle style;

		[LogTrackIgnore]
		public void SwitchMode()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleInfoToScreen)(this)).SetEnable((((byte)(0))) != 0);
					ModeName = "";
					return;
				case 3:
					((BattleInfoToScreen)(this)).SetEnable((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					flitterList.Clear();
					flitterList.Add("BattleInfo: [Combo]");
					flitterList.Add("BattleInfo: [Attack]");
					flitterList.Add("BattleInfo: [Perform]");
					flitterList.Add("BattleInfo: [GenerateChapter]");
					flitterList.Add("BattleInfo: [GenerateSpChapter]");
					flitterList.Add("BattleInfo: [InsertPerform]");
					flitterList.Add("BattleInfo: [InsertRoundPerform]");
					flitterList.Add("BattleInfo: [PerformResult]");
					flitterList.Add("BattleInfo: [TriggerDerive]");
					flitterList.Add("BattleInfo: [Round]");
					flitterList.Add("BattleInfo: [DirectorSkill]");
					ModeName = "GenerateChapter";
					maxLines = 4;
					return;
				case 0:
					((BattleInfoToScreen)(this)).SetEnable((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					flitterList.Clear();
					flitterList.Add("BattleInfo: [ChapterProgress]");
					flitterList.Add("BattleInfo: [TurnEnd]");
					flitterList.Add("BattleInfo: [TurnStart]");
					ModeName = "ChapterProgress";
					maxLines = 4;
					return;
				default:
					Mode = ExprUtility.Rem((Mode + (1)), (4));
					switch (Mode)
					{
					case 1:
						num = 3;
						break;
					case 2:
						num = 0;
						break;
					case 3:
						num = 4;
						break;
					default:
						return;
					case 0:
						num = 2;
						break;
					}
					break;
				case 4:
					((BattleInfoToScreen)(this)).SetEnable((((byte)(1))) != 0);
					flitterList.Clear();
					ModeName = "All Log";
					maxLines = ExprUtility.Multiply((-875938825), (1760768908));
					return;
				}
			}
		}

		[LogTrackIgnore]
		public void FreshFlitterList()
		{
						goto __obf_state_2511_default;
			__obf_state_2511_9:
				if (ConditionDebug)
				{
					goto __obf_state_2511_13;
				}
				goto IL_014c;
			__obf_state_2511_14:
				flitterList.Add("BattleInfo: [WaitBeHurt]");
				flitterList.Add("BattleInfo: [Move Finish]");
				flitterList.Add("BattleInfo: [Wait Start]");
				flitterList.Add("BattleInfo: [CLIP]");
				goto IL_011c;
			__obf_state_2511_19:
				if (InputPerformSkill)
				{
					goto __obf_state_2511_2;
				}
				goto IL_01cd;
			__obf_state_2511_8:
				flitterList.Add("BattleInfo: [TriggerDerive]");
				goto IL_0069;
			__obf_state_2511_10:
				if (OtherLog)
				{
					goto __obf_state_2511_16;
				}
				return;
			__obf_state_2511_15:
				if (TriggerDerive)
				{
					goto __obf_state_2511_8;
				}
				goto IL_0069;
			__obf_state_2511_17:
				flitterList.Add("BattleInfo: [Input AS]");
				goto IL_0111;
			__obf_state_2511_21:
				flitterList.Add("BattleInfo: [TurnEnd]");
				flitterList.Add("BattleInfo: [TurnStart]");
				goto IL_01fd;
			__obf_state_2511_4:
				if (OtherDetail)
				{
					goto __obf_state_2511_14;
				}
				goto IL_011c;
			__obf_state_2511_16:
				flitterList.Add("BattleInfo: [OtherLog]");
				return;
			__obf_state_2511_default:
				flitterList.Clear();
				if (GenerateChapter)
				{
					goto __obf_state_2511_6;
				}
				goto IL_038e;
			__obf_state_2511_20:
				flitterList.Add("BattleInfo: [Input MS]");
				goto IL_0195;
			__obf_state_2511_0:
				if (InputMoveSkill)
				{
					goto __obf_state_2511_20;
				}
				goto IL_0195;
			__obf_state_2511_1:
				if (GeneratePerform)
				{
					goto __obf_state_2511_12;
				}
				goto IL_017f;
			__obf_state_2511_5:
				flitterList.Add("BattleInfo: [SwitchCamera]");
				goto IL_02cf;
			__obf_state_2511_12:
				flitterList.Add("BattleInfo: [InsertPerform]");
				flitterList.Add("BattleInfo: [InsertRoundPerform]");
				flitterList.Add("BattleInfo: [PerformResult]");
				flitterList.Add("BattleInfo: [DirectorSkill]");
				goto IL_017f;
			__obf_state_2511_2:
				flitterList.Add("BattleInfo: [Input PAS]");
				goto IL_01cd;
			__obf_state_2511_13:
				flitterList.Add("BattleInfo: [CheckCondition]");
				goto IL_014c;
			__obf_state_2511_7:
				if (InputAtkSkill)
				{
					goto __obf_state_2511_17;
				}
				goto IL_0111;
			__obf_state_2511_11:
				if (Camera)
				{
					goto __obf_state_2511_5;
				}
				goto IL_02cf;
			__obf_state_2511_6:
				flitterList.Add("BattleInfo: [Combo");
				flitterList.Add("BattleInfo: [Attack");
				flitterList.Add("BattleInfo: [Perform");
				flitterList.Add("BattleInfo: [GenerateChapter]");
				flitterList.Add("BattleInfo: [GenerateSpChapter]");
				flitterList.Add("BattleInfo: [ExitSpChapter]");
				flitterList.Add("BattleInfo: [Round]");
				goto IL_038e;
			__obf_state_2511_18:
				{
					if (TurnStartOrEnd)
					{
						goto __obf_state_2511_21;
					}
					goto IL_01fd;
				}
			IL_0069:
				goto __obf_state_2511_18;
			IL_02cf:
				goto __obf_state_2511_7;
			IL_017f:
				goto __obf_state_2511_15;
			IL_014c:
				goto __obf_state_2511_4;
			IL_0195:
				goto __obf_state_2511_19;
			IL_01cd:
				goto __obf_state_2511_9;
			IL_038e:
				goto __obf_state_2511_1;
			IL_01fd:
				goto __obf_state_2511_11;
			IL_0111:
				goto __obf_state_2511_0;
			IL_011c:
				goto __obf_state_2511_10;


		}

		[LogTrackIgnore]
		public void SetEnable(bool _enable)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					bEnable = _enable;
					return;
				}
				if (bEnable != _enable)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void OnEnable()
		{
			Application.logMessageReceived += (Application.LogCallback)(new Application.LogCallback(Log));
		}

		public void OnDisable()
		{
			Application.logMessageReceived -= (Application.LogCallback)(new Application.LogCallback(Log));
		}

		[LogTrackIgnore]
		public void Log(string logString, string stackTrace, LogType type)
		{
			int num = 6;
			int num2 = default;
			int num4 = default;
			string text = default;
			string[] array = default;
			int num3 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 7:
					if (num2 >= num4)
					{
						goto IL_02ab;
					}
					num = 13;
					break;
				case 9:
					if (_lines.Count > maxSaveCnt)
					{
						num = 14;
						break;
					}
					return;
				case 2:
					_lines.Add(text.Substring(num2 * maxLineLength, maxLineLength));
					goto IL_01c0;
				case 13:
					num = (((num2 + ExprUtility.Xor((-2097817526), (-2097817525))) * maxLineLength <= text.Length) ? 2 : 11);
					break;
				case 1:
					num2 += 1;
					goto IL_01cc;
				case 8:
					text = array[num3];
					num = ((text.Length > maxLineLength) ? 0 : 3);
					break;
				case 3:
					_lines.Add(text);
					goto IL_02ab;
				case 4:
					num3 += 1;
					goto IL_021c;
				case 14:
					_lines.RemoveRange(0, _lines.Count - maxSaveCnt);
					return;
				case 0:
					num4 = ExprUtility.Divide((text.Length), (maxLineLength)) + (1);
					num2 = 0;
					goto IL_01cc;
				case 11:
					_lines.Add(text.Substring(num2 * maxLineLength, text.Length - num2 * maxLineLength));
					goto IL_01c0;
				case 10:
					array = logString.Split((char)(10), (StringSplitOptions)(0));
					num3 = 0;
					goto IL_021c;
				case 12:
					flag = (byte)(1) != 0;
					goto IL_00ea;
				case 5:
					num = ((num3 >= array.Length) ? 9 : 8);
					break;
				default:
					{
						flag = (byte)(0) != 0;
						if (logString.StartsWith("BattleInfo: "))
						{
							num = 12;
							break;
						}
						goto IL_00ea;
					}
					IL_02ab:
					num = 4;
					break;
					IL_00ea:
					if (!flag)
					{
						return;
					}
					num = 10;
					break;
					IL_021c:
					num = 5;
					break;
					IL_01c0:
					num = 1;
					break;
					IL_01cc:
					num = 7;
					break;
				}
			}
		}
	}
}
