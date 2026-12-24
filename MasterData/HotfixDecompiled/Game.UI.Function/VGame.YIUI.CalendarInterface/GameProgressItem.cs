namespace VGame.YIUI.CalendarInterface
{
	public sealed class GameProgressItem : GameProgressItemBase
	{
		private const string SwitchAnimEvent = "Switch";

		private const string SwitchAnimName = "UI_GameProgressItem_Switch";

		private Action<int> onClick;

		private int _scheduleID;

		private string _defaultCurrentText;

		private const int FriendlyMatchTextID = 300234;

		private const int MatchTextID = 300235;

		protected override void Initialize()
		{
			_defaultCurrentText = ((TMP_Text)(((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI_1)).text;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			onClick = null;
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(_scheduleID);
					return;
				}
				((GameProgressItem)(this)).PlayClickAnim();
				Action<int> action2 = onClick;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}

		private void PlayClickAnim()
		{
			((UIAnimationAdapter)(((GameProgressItemBase)(this)).u_ComUIAnimationAdapter)).Stop((string)("UI_GameProgressItem_Switch"));
			((ETTask)(((UIAnimationAdapter)(((GameProgressItemBase)(this)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Switch")))).Coroutine();
		}

		public void Update(int data, int matchScheduleID, int selectedStageMatchScheduleID, bool isDifficultyLockSchedule, bool isLastQualifying, bool hasReachedLastQualifying, int requiredWinningPoints)
		{
			int num = 18;
			bool flag4 = default;
			string text = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			bool flag3 = default;
			bool flag5 = default;
			GameObject gameObject4 = default;
			int num6 = default;
			GameObject gameObject2 = default;
			bool flag = default;
			int num5 = default;
			object obj = default;
			int num3 = default;
			while (true)
			{
				int num7;
				int num4;
				string text2;
				GameObject gameObject;
				int num2;
				switch (num)
				{
				case 0:
					if (requiredWinningPoints > 0)
					{
						num = 1;
						break;
					}
					goto IL_03f1;
				case 8:
					((GameProgressItem)(this)).ResultHandling((data), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 10:
					num7 = 0;
					goto IL_054b;
				case 13:
					((UIDataValueBase<string>)(((GameProgressItemBase)(this)).u_DataRound_Name)).SetValue((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<string>)(((GameProgressItemBase)(this)).u_DataCompetition_Type)).SetValue((string)(((GameProgressItem)(this)).Competition_Type((cfg.Cultivation.EScheduleType)((int)((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type))), (((byte)(0))) != 0, (((byte)(1))) != 0);
					goto IL_04a9;
				case 3:
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComCompletedRectTransform)).gameObject)).Active(((flag3 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComCurrentRectTransform)).gameObject)).Active(((flag4 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComUnfinishedRectTransform)).gameObject)).Active(((flag5 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComArrowSpeicialRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((selectedStageMatchScheduleID < 0) ? 10 : 12);
					break;
				case 15:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0503;
				case 1:
					((TMP_Text)(((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI_1)).text = (string)(ZString.Format((string)(Lang.GetText((700100), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (requiredWinningPoints)));
					goto IL_03f1;
				case 12:
					num7 = ((data == selectedStageMatchScheduleID) ? 1 : 0);
					goto IL_054b;
				default:
					_scheduleID = data;
					num = ((isLastQualifying && !hasReachedLastQualifying) ? 4 : 15);
					break;
				case 4:
					num4 = ((requiredWinningPoints > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0503;
				case 6:
					((GameObject)(gameObject4)).Active((((byte)num6)) != 0);
					((TMP_Text)(((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((700100), (((byte)(0))) != 0)), (requiredWinningPoints)));
					((TMP_Text)(((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI_1)).text = (string)(_defaultCurrentText);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComLockRectTransform)).gameObject)).Active(((isDifficultyLockSchedule ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComWinRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComLoseRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComCurrentRectTransform_1)).gameObject)).Active((((byte)(0))) != 0);
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data));
					if (cCultivationSchedule == null)
					{
						text2 = string.Empty;
						goto IL_053d;
					}
					num = 2;
					break;
				case 2:
					text2 = YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarBattleName));
					goto IL_053d;
				case 7:
					gameObject = gameObject2;
					num2 = (((isDifficultyLockSchedule ? 1 : 0) == 0) ? 1 : 0);
					goto IL_052d;
				case 16:
				{
					flag = (byte)num5 != 0;
					GameObject gameObject3 = ((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTipsRectTransform)).gameObject;
					if (flag)
					{
						gameObject2 = gameObject3;
						num = 7;
					}
					else
					{
						gameObject2 = gameObject3;
						num = 5;
					}
					break;
				}
				case 14:
					((GameProgressItem)(this)).ApplyScriptTypeState((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule));
					flag3 = data < matchScheduleID;
					flag4 = data == matchScheduleID;
					flag5 = data > matchScheduleID;
					if (isLastQualifying & hasReachedLastQualifying & flag4)
					{
						num = 0;
						break;
					}
					goto IL_03f1;
				case 9:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 13;
						break;
					}
					goto IL_04a9;
				case 11:
				{
					bool flag2 = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComSelectedRectTransform)).gameObject)).Active(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					num = ((flag3 | flag4) ? 8 : 17);
					break;
				}
				case 5:
					gameObject = gameObject2;
					num2 = 0;
					goto IL_052d;
				case 17:
					{
						((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTapsRectTransform)).gameObject)).Active((((byte)ExprUtility.Or((isDifficultyLockSchedule ? 1 : 0), (flag ? 1 : 0)))) != 0);
						return;
					}
					IL_0503:
					num5 = num4;
					num = 16;
					break;
					IL_03f1:
					num = 3;
					break;
					IL_052d:
					num6 = num2;
					gameObject4 = gameObject;
					num = 6;
					break;
					IL_053d:
					obj = text2;
					num = 9;
					break;
					IL_04a9:
					num = 14;
					break;
					IL_054b:
					num3 = num7;
					num = 11;
					break;
				}
			}
		}

		private void ApplyScriptTypeState(cfg.Cultivation.CCultivationSchedule scheduleCfg)
		{
			if (scheduleCfg == null)
			{
				return;
			}
			int num = 5;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 2:
				{
					UIStateBinder uIStateBinder4 = ((GameProgressItemBase)(this)).u_ComGameProgressItemUIStateBinder;
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type != (cfg.Cultivation.EScriptType)(1))
					{
						uIStateBinder3 = uIStateBinder4;
						num = 1;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 3;
					}
					break;
				}
				case 0:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(scheduleCfg)).ScriptID));
					if (cCultivationScript == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!(UnityEngine.Object)(((GameProgressItemBase)(this)).u_ComGameProgressItemUIStateBinder) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_0101;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0101;
				case 4:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_0101:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 4;
					break;
				}
			}
		}

		private void ResultHandling(int data, bool isCurrent)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTapsRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComLoseRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTapsRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComCurrentRectTransform_1)).gameObject)).Active((((byte)(1))) != 0);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTapsRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComWinRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComTapsRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
				EnumFightResult enumFightResult = ((CultivationArchiveComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp())).GetMatchResultInScheduleHistory((data));
				((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComWinRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComLoseRectTransform)).gameObject)).Active((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComCurrentRectTransform_1)).gameObject)).Active((((byte)(0))) != 0);
				switch (enumFightResult)
				{
				case EnumFightResult.EFightResultDeuce:
					num = (isCurrent ? 2 : 0);
					break;
				case EnumFightResult.EFightResultLose:
				case EnumFightResult.EFightResultPerfectLose:
					num = 3;
					break;
				case EnumFightResult.EFightResultWin:
				case EnumFightResult.EFightResultPerfectWin:
					num = 1;
					break;
				default:
					return;
				}
			}
		}

		private string Competition_Type(cfg.Cultivation.EScheduleType scheduleCfgType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((scheduleCfgType != (cfg.Cultivation.EScheduleType)3) ? 3 : 2);
					break;
				case 2:
					return Lang.GetText((300234), (((byte)(0))) != 0);
				default:
					num = ((scheduleCfgType == (cfg.Cultivation.EScheduleType)(1)) ? 4 : 0);
					break;
				case 4:
					return Lang.GetText((300235), (((byte)(0))) != 0);
				case 3:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((1084808722), (1352396667))));
					UIHelper.ShowTips((string)("未检测出比赛"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return "";
				}
				}
			}
		}

		public RectTransform GetRect(int data, int nextMatchRoundID, int matchScheduleID)
		{
						goto __obf_state_903_default;
			__obf_state_903_1:
				((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComArrowSpeicialRectTransform)).gameObject)).Active((((byte)(0))) != 0);
				goto IL_0046;
			__obf_state_903_default:
				((GameObject)(((UnityEngine.Component)(((GameProgressItemBase)(this)).u_ComArrowSpeicialRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				if (data == matchScheduleID)
				{
					goto __obf_state_903_1;
				}
				goto IL_0046;
			__obf_state_903_0:
				{
					return ((GameProgressItemBase)(this)).u_ComArrowRectTransform;
				}
			IL_0046:
				goto __obf_state_903_0;


		}

		public void SetOnClcik(Action<int> snapToSelectCalendarItem)
		{
			onClick = snapToSelectCalendarItem;
		}
	}
}
