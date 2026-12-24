namespace VGame.YIUI.CalendarInterface
{
	public sealed class CalendarItem : CalendarItemBase, ISnapScrollItem
	{
		private readonly struct ViewContext(cfg.Cultivation.EScheduleType scheduleType, cfg.Cultivation.EScriptType scriptType, bool isToday, bool isPassDay, int festivalID)
		{
			public readonly cfg.Cultivation.EScheduleType ScheduleType = scheduleType;

			public readonly cfg.Cultivation.EScriptType ScriptType = scriptType;

			public readonly bool IsToday = isToday;

			public readonly bool IsPassDay = isPassDay;

			public readonly int FestivalID = festivalID;

			public bool IsGirlGroup => ScriptType == (cfg.Cultivation.EScriptType)(1);

			public bool IsMatchDay => CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)ScheduleType));

			public bool IsSpecialDay => ScheduleType == (cfg.Cultivation.EScheduleType)2;

			public unsafe bool IsFestivalDay
			{
				get
				{
										goto __obf_state_887_default;
					__obf_state_887_1:
						if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->IsMatchDay)
						{
							goto __obf_state_887_2;
						}
						goto IL_0054;
					__obf_state_887_default:
						if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->IsSpecialDay)
						{
							goto __obf_state_887_1;
						}
						goto IL_0054;
					__obf_state_887_2:
						return (uint)FestivalID > (uint)(0);
					__obf_state_887_0:
						{
							return (byte)(0) != 0;
						}
					IL_0054:
						goto __obf_state_887_0;


				}
			}

			public unsafe bool IsHolidayStyle
			{
				get
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							return ((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->IsFestivalDay;
						case 0:
							return (byte)(1) != 0;
						}
						num = ((!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->IsSpecialDay) ? 1 : 0);
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass72_0
		{
			public CalendarItem <>4__this;

			public float target;

			internal float <AnimateTo>b__0()
			{
				return <>4__this._p;
			}

			internal void <AnimateTo>b__1(float v)
			{
				<>4__this._p = v;
				((CalendarItem)(<>4__this)).ApplyT((<>4__this._p));
			}

			internal void <AnimateTo>b__2()
			{
				<>4__this._p = target;
				((CalendarItem)(<>4__this)).ApplyT((<>4__this._p));
				((CalendarItem)(<>4__this)).OnTweenComplete((target));
			}
		}

		private const int FriendlyMatchTextID = 300234;

		private const int MatchTextID = 300235;

		private const int EmptyDiaryTextID = 710001;

		private const int NormalName = 300250;

		private const string LoopAnimation = "UI_CalendarItem_Loop_Today";

		private const float ExpandCollapseDuration = 0.2f;

		private float _expandDuration = -300083321;

		private float _collapseDuration = -300083321;

		private const float CollapsedBannerWidth = 127.36f;

		private const float OpenBannerWidth = 600f;

		private const float OpenSlotWidth = 600f;

		private float _collapsedSlotW = 943836882;

		private const float BgListWidthInset = 16f;

		private const float ContentEdgeInset = 42f;

		private const float ConditionTextInset = 45f;

		private const float MatchNameWidthRatio = 0.46f;

		private const float MatchNameRightInset = 73f;

		private LayoutElement _pointLineLe;

		private float _pointLineSlotW;

		private RectTransform _bgListRt;

		private LayoutElement _listLe;

		private LayoutElement _eliminateLe;

		private RectTransform _matchNameRt;

		private RectTransform _leftDayRt;

		private RectTransform _leftDayTodayRt;

		private RectTransform _textEliminateRt;

		private const float BannerHlgSpacing = -16f;

		private const int CollapsedPaddingLeft = 24;

		private const int OpenPaddingLeft = 36;

		private const float SideMarkAlphaFadeEnd = 0.6f;

		private const float ExpandContentFadeStart = 0.45f;

		private const float MatchNameFadeStart = 0.8f;

		private List<Item_CalendarICondition> _itemCalendarIConditions;

		private bool _shouldShowList;

		private bool _shouldShowEliminate;

		private TextMeshProUGUI _textEliminate;

		private bool _isCenter;

		private float _expandedListH = 943836882;

		private float _expandedEliminateH = 943836882;

		private int _wrapGuardState = -1;

		private float _p;

		private Tweener _tTween;

		private static readonly Color DateColorDark = (Color)(new Color32((byte)51, (byte)51, (byte)51, (byte)ExprUtility.Xor((-1274468328), (-1274468121))));

		private static readonly Color DateColorLight = Color.white;

		private Color _dateColorCollapsed = DateColorDark;

		private Color _dateColorExpanded = DateColorDark;

		private ViewContext _ctx;

		private Action<int> _onClickLocate;

		private int _scheduleID;

		private CalendarFocusCoordinator _focusCoordinator;

		private const float SideMarkTxtMinWidthCollapsed = 84f;

		private const float SideMarkTxtMinWidthExpanded = 0f;

		private float _lastSlotW = 943836882;

		private static readonly Vector3[] _corners = new Vector3[4];

		[CompilerGenerated]
		private Action<CalendarItem> m_RootWidthCollapseComplete;

		[CompilerGenerated]
		private Action<CalendarItem> m_RootWidthExpandComplete;

		public Action<float> OnSlotDelta { get; set; }

		public bool IsRootExpanded => _p > 1671585825;

		public bool IsCenterFocused => _isCenter;

		public event Action<CalendarItem> RootWidthCollapseComplete
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<CalendarItem> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_RootWidthCollapseComplete;
						break;
					case 1:
					{
						Action<CalendarItem> action = action2;
						Action<CalendarItem> value2 = (Action<CalendarItem>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_RootWidthCollapseComplete, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<CalendarItem> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<CalendarItem> action2 = action;
						Action<CalendarItem> value2 = (Action<CalendarItem>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_RootWidthCollapseComplete, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_RootWidthCollapseComplete;
						break;
					}
					num = 0;
				}
			}
		}

		public event Action<CalendarItem> RootWidthExpandComplete
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<CalendarItem> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_RootWidthExpandComplete;
						break;
					case 0:
					{
						Action<CalendarItem> action = action2;
						Action<CalendarItem> value2 = (Action<CalendarItem>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_RootWidthExpandComplete, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<CalendarItem> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_RootWidthExpandComplete;
						break;
					case 1:
					{
						Action<CalendarItem> action = action2;
						Action<CalendarItem> value2 = (Action<CalendarItem>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_RootWidthExpandComplete, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 23;
			CalendarItem calendarItem24 = default;
			CalendarItem calendarItem11 = default;
			CalendarItem calendarItem27 = default;
			CalendarItem calendarItem20 = default;
			object pointLineLe = default;
			CalendarItem calendarItem19 = default;
			Transform transform = default;
			CalendarItem calendarItem9 = default;
			CalendarItem calendarItem6 = default;
			object leftDayTodayRt = default;
			CalendarItem calendarItem5 = default;
			CalendarItem calendarItem22 = default;
			object leftDayRt = default;
			CalendarItem calendarItem13 = default;
			object matchNameRt = default;
			CalendarItem calendarItem3 = default;
			CalendarItem calendarItem25 = default;
			object listLe = default;
			CalendarItem calendarItem8 = default;
			CalendarItem calendarItem16 = default;
			CalendarItem calendarItem17 = default;
			object textEliminate = default;
			CalendarItem calendarItem12 = default;
			object eliminateLe = default;
			CalendarItem calendarItem7 = default;
			object bgListRt = default;
			CalendarItem calendarItem = default;
			object textEliminateRt = default;
			while (true)
			{
				CalendarItem calendarItem23;
				object obj8;
				CalendarItem calendarItem10;
				object obj3;
				CalendarItem calendarItem26;
				object obj9;
				CalendarItem calendarItem18;
				object obj6;
				CalendarItem calendarItem14;
				object obj4;
				CalendarItem calendarItem4;
				object obj2;
				CalendarItem calendarItem21;
				object obj7;
				CalendarItem calendarItem2;
				object obj;
				CalendarItem calendarItem15;
				object obj5;
				switch (num)
				{
				case 12:
					calendarItem23 = calendarItem24;
					obj8 = null;
					goto IL_043a;
				case 16:
					calendarItem10 = calendarItem11;
					obj3 = ((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).rectTransform;
					goto IL_0463;
				case 18:
					calendarItem26 = calendarItem27;
					obj9 = null;
					goto IL_03e8;
				case 4:
					calendarItem20._pointLineLe = (LayoutElement)pointLineLe;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComBg_ListCanvasGroup) != (UnityEngine.Object)(null))
					{
						calendarItem27 = this;
						num = 18;
					}
					else
					{
						calendarItem27 = this;
						num = 10;
					}
					continue;
				case 1:
					calendarItem18 = calendarItem19;
					obj6 = ((UnityEngine.Component)(transform)).GetComponent<TextMeshProUGUI>();
					goto IL_0397;
				case 8:
					calendarItem14 = calendarItem9;
					obj4 = ((TMP_Text)(_textEliminate)).rectTransform;
					goto IL_04de;
				case 22:
					calendarItem6._leftDayTodayRt = (RectTransform)leftDayTodayRt;
					if (!(UnityEngine.Object)(_textEliminate) != (UnityEngine.Object)(null))
					{
						calendarItem9 = this;
						num = 7;
					}
					else
					{
						calendarItem9 = this;
						num = 8;
					}
					continue;
				case 21:
					calendarItem4 = calendarItem5;
					obj2 = null;
					goto IL_04b5;
				case 9:
					calendarItem10 = calendarItem11;
					obj3 = null;
					goto IL_0463;
				case 25:
					calendarItem22._leftDayRt = (RectTransform)leftDayRt;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComText_LeftDay_TodayCanvasGroup) != (UnityEngine.Object)(null))
					{
						calendarItem5 = this;
						num = 21;
					}
					else
					{
						calendarItem5 = this;
						num = 2;
					}
					continue;
				case 2:
					calendarItem4 = calendarItem5;
					obj2 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComText_LeftDay_TodayCanvasGroup)).transform as RectTransform;
					goto IL_04b5;
				case 11:
					calendarItem13._matchNameRt = (RectTransform)matchNameRt;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComText_LeftDayTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						calendarItem3 = this;
						num = 13;
					}
					else
					{
						calendarItem3 = this;
						num = 5;
					}
					continue;
				case 3:
					calendarItem25._listLe = (LayoutElement)listLe;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup) != (UnityEngine.Object)(null))
					{
						calendarItem24 = this;
						num = 12;
					}
					else
					{
						calendarItem24 = this;
						num = 14;
					}
					continue;
				case 10:
					calendarItem26 = calendarItem27;
					obj9 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComBg_ListCanvasGroup)).transform as RectTransform;
					goto IL_03e8;
				case 17:
					calendarItem21 = calendarItem8;
					obj7 = null;
					goto IL_0411;
				case 14:
					calendarItem23 = calendarItem24;
					obj8 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup)).GetComponent<LayoutElement>();
					goto IL_043a;
				case 5:
					calendarItem2 = calendarItem3;
					obj = ((TMP_Text)(((CalendarItemBase)(this)).u_ComText_LeftDayTextMeshProUGUI)).rectTransform;
					goto IL_048c;
				case 24:
					calendarItem21 = calendarItem8;
					obj7 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComListCanvasGroup)).GetComponent<LayoutElement>();
					goto IL_0411;
				case 0:
					calendarItem15 = calendarItem16;
					obj5 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComPointLineRectTransform)).GetComponent<LayoutElement>();
					goto IL_03bf;
				case 19:
					calendarItem18 = calendarItem19;
					obj6 = null;
					goto IL_0397;
				case 7:
					calendarItem14 = calendarItem9;
					obj4 = null;
					goto IL_04de;
				case 6:
					calendarItem17._textEliminate = (TextMeshProUGUI)textEliminate;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComPointLineRectTransform) != (UnityEngine.Object)(null))
					{
						calendarItem16 = this;
						num = 15;
					}
					else
					{
						calendarItem16 = this;
						num = 0;
					}
					continue;
				case 15:
					calendarItem15 = calendarItem16;
					obj5 = null;
					goto IL_03bf;
				case 20:
					calendarItem12._eliminateLe = (LayoutElement)eliminateLe;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						calendarItem11 = this;
						num = 9;
					}
					else
					{
						calendarItem11 = this;
						num = 16;
					}
					continue;
				case 26:
					calendarItem7._bgListRt = (RectTransform)bgListRt;
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComListCanvasGroup) != (UnityEngine.Object)(null))
					{
						calendarItem8 = this;
						num = 17;
					}
					else
					{
						calendarItem8 = this;
						num = 24;
					}
					continue;
				case 13:
					calendarItem2 = calendarItem3;
					obj = null;
					goto IL_048c;
				case 27:
					{
						calendarItem._textEliminateRt = (RectTransform)textEliminateRt;
						return;
					}
					IL_04b5:
					leftDayTodayRt = obj2;
					calendarItem6 = calendarItem4;
					num = 22;
					continue;
					IL_0463:
					matchNameRt = obj3;
					calendarItem13 = calendarItem10;
					num = 11;
					continue;
					IL_04de:
					textEliminateRt = obj4;
					calendarItem = calendarItem14;
					num = 27;
					continue;
					IL_03bf:
					pointLineLe = obj5;
					calendarItem20 = calendarItem15;
					num = 4;
					continue;
					IL_048c:
					leftDayRt = obj;
					calendarItem22 = calendarItem2;
					num = 25;
					continue;
					IL_0411:
					listLe = obj7;
					calendarItem25 = calendarItem21;
					num = 3;
					continue;
					IL_0397:
					textEliminate = obj6;
					calendarItem17 = calendarItem18;
					num = 6;
					continue;
					IL_043a:
					eliminateLe = obj8;
					calendarItem12 = calendarItem23;
					num = 20;
					continue;
					IL_03e8:
					bgListRt = obj9;
					calendarItem7 = calendarItem26;
					num = 26;
					continue;
				}
				_itemCalendarIConditions = new List<Item_CalendarICondition>
				{
					((CalendarItemBase)(this)).u_UIItem_CalendarICondition_0,
					((CalendarItemBase)(this)).u_UIItem_CalendarICondition_1,
					((CalendarItemBase)(this)).u_UIItem_CalendarICondition_2
				};
				Transform transform2 = ((Transform)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup)).transform)).Find((string)("Text_Eliminate"));
				if ((object)transform2 == null)
				{
					transform = transform2;
					calendarItem19 = this;
					num = 19;
				}
				else
				{
					transform = transform2;
					calendarItem19 = this;
					num = 1;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			int num = 3;
			CalendarFocusCoordinator calendarFocusCoordinator = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((CalendarFocusCoordinator)(calendarFocusCoordinator)).Unregister((CalendarItem)(this));
					goto case 0;
				case 1:
					((CalendarItem)(this)).KillTTween();
					_isCenter = (byte)(0) != 0;
					((CalendarItem)(this)).StopTodayLoopAnim();
					return;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
				CalendarFocusCoordinator focusCoordinator = _focusCoordinator;
				if (focusCoordinator == null)
				{
					calendarFocusCoordinator = focusCoordinator;
					num = 0;
				}
				else
				{
					calendarFocusCoordinator = focusCoordinator;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			CalendarFocusCoordinator calendarFocusCoordinator = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((CalendarFocusCoordinator)(calendarFocusCoordinator)).Unregister((CalendarItem)(this));
					goto case 0;
				case 2:
					((CalendarItem)(this)).KillTTween();
					_isCenter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((CalendarItem)(this)).StopTodayLoopAnim();
					return;
				}
				CalendarFocusCoordinator focusCoordinator = _focusCoordinator;
				if (focusCoordinator == null)
				{
					calendarFocusCoordinator = focusCoordinator;
					num = 0;
				}
				else
				{
					calendarFocusCoordinator = focusCoordinator;
					num = 3;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_888_default;
			__obf_state_888_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_888_0;
			__obf_state_888_0:
				if (evt.Type != (EGuideSpecialTargetType)(0x5CE20EE2 ^ 1558317371))
				{
					return;
				}
				goto __obf_state_888_2;
			__obf_state_888_1:
				if (_scheduleID != result)
				{
					return;
				}
				goto __obf_state_888_3;
			__obf_state_888_2:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_888_1;
			__obf_state_888_3:
				evt.Result = OwnerRectTransform;
				return;


		}

		public void SetOnClickLocate(Action<int> onClickLocate)
		{
			_onClickLocate = onClickLocate;
		}

		public void SetFocusCoordinator(CalendarFocusCoordinator coordinator)
		{
			int num = 4;
			CalendarFocusCoordinator calendarFocusCoordinator2 = default;
			CalendarFocusCoordinator calendarFocusCoordinator = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					num = 3;
					break;
				default:
				{
					CalendarFocusCoordinator focusCoordinator2 = _focusCoordinator;
					if (focusCoordinator2 == null)
					{
						calendarFocusCoordinator2 = focusCoordinator2;
						num = 0;
					}
					else
					{
						calendarFocusCoordinator2 = focusCoordinator2;
						num = 5;
					}
					break;
				}
				case 5:
					((CalendarFocusCoordinator)(calendarFocusCoordinator2)).Unregister((CalendarItem)(this));
					goto case 0;
				case 3:
				{
					_focusCoordinator = coordinator;
					CalendarFocusCoordinator focusCoordinator = _focusCoordinator;
					if (focusCoordinator == null)
					{
						calendarFocusCoordinator = focusCoordinator;
						num = 1;
					}
					else
					{
						calendarFocusCoordinator = focusCoordinator;
						num = 2;
					}
					break;
				}
				case 2:
					((CalendarFocusCoordinator)(calendarFocusCoordinator)).Register((CalendarItem)(this));
					return;
				}
			}
		}

		public void PrepareAsOpenCenter()
		{
			((CalendarItem)(this)).KillTTween();
			_isCenter = (byte)(1) != 0;
			((CalendarItem)(this)).SetTImmediate((1908845755));
			((CalendarItem)(this)).PlayTodayLoopAnim();
		}

		public void PrepareAsOpenNonCenter()
		{
			((CalendarItem)(this)).KillTTween();
			_isCenter = (byte)(0) != 0;
			((CalendarItem)(this)).SetTImmediate((1913848805));
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = ZString.Concat((string)("CultivationCalendarItemByScheduleID"), (_scheduleID))
					}));
					return;
				case 0:
					num = 4;
					continue;
				case 2:
					action(_scheduleID);
					goto case 0;
				case 4:
					if (_scheduleID == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId)
					{
						num = 3;
						continue;
					}
					return;
				}
				Action<int> onClickLocate = _onClickLocate;
				if (onClickLocate == null)
				{
					action = onClickLocate;
					num = 0;
				}
				else
				{
					action = onClickLocate;
					num = 2;
				}
			}
		}

		public unsafe void SetData(CultivationCalendarDateData data, int curScheduleID, bool isDifficultyLocked)
		{
			int num = ((data == null) ? 21 : 0);
			LayoutElement layoutElement4 = default;
			GameObject gameObject6 = default;
			LayoutElement layoutElement2 = default;
			int num5 = default;
			GameObject gameObject4 = default;
			int num10 = default;
			bool flag = default;
			CalendarItem calendarItem3 = default;
			CalendarItem calendarItem6 = default;
			GameObject gameObject2 = default;
			CalendarItem calendarItem4 = default;
			int num6 = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			GameObject gameObject8 = default;
			int num17 = default;
			LayoutElement layoutElement9 = default;
			LayoutElement layoutElement7 = default;
			LayoutElement layoutElement11 = default;
			LayoutElement layoutElement14 = default;
			int num15 = default;
			LayoutElement layoutElement12 = default;
			int num14 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			LayoutElement layoutElement = default;
			int num4 = default;
			CalendarItem calendarItem = default;
			float num2 = default;
			while (true)
			{
				LayoutElement layoutElement5;
				int num8;
				GameObject gameObject7;
				int num16;
				CalendarItem calendarItem2;
				float num3;
				CalendarItem calendarItem5;
				int num7;
				GameObject gameObject3;
				int num9;
				LayoutElement layoutElement6;
				int num11;
				LayoutElement layoutElement10;
				int num13;
				LayoutElement layoutElement8;
				int num12;
				switch (num)
				{
				case 1:
					layoutElement5 = layoutElement4;
					num8 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0);
					goto IL_07f8;
				case 24:
					gameObject7 = gameObject6;
					num16 = 0;
					goto IL_0748;
				case 14:
				{
					CalendarItem.SetSideMarkActive((LayoutElement)(layoutElement2), (((byte)num5)) != 0);
					LayoutElement layoutElement3 = ((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryLayoutElement;
					if (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsHolidayStyle)
					{
						layoutElement4 = layoutElement3;
						num = 1;
					}
					else
					{
						layoutElement4 = layoutElement3;
						num = 16;
					}
					break;
				}
				case 27:
				{
					((GameObject)(gameObject4)).SetActive((((byte)num10)) != 0);
					GameObject gameObject5 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComImg_Past_Mask_StoryCanvasGroup)).gameObject;
					if (flag)
					{
						gameObject6 = gameObject5;
						num = 29;
					}
					else
					{
						gameObject6 = gameObject5;
						num = 24;
					}
					break;
				}
				case 11:
					calendarItem2 = calendarItem3;
					num3 = 1913848805;
					goto IL_0824;
				case 26:
					calendarItem5 = calendarItem6;
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_06f0;
				case 12:
					gameObject3 = gameObject2;
					num9 = 0;
					goto IL_071c;
				case 9:
				{
					((CalendarItemBase)(calendarItem4)).ApplyStateu_ComCalendarItemUIStateBinder((CalendarItemBase.Eu_ComCalendarItemUIStateBinder)(num6));
					((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComIcon_LockRectTransform)).gameObject)).SetActive(((isDifficultyLocked ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComPointLineRectTransform)).gameObject)).SetActive((((((CalendarItem)(this)).GetDay((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarDate)) == (1)) ? ((byte)1) : ((byte)0))) != 0);
					_pointLineSlotW = ((CalendarItem)(this)).GetPointLineSlotWidth();
					((TMP_Text)(((CalendarItemBase)(this)).u_ComMonthTxtNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}月"), (((CalendarItem)(this)).GetMonth((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarDate)))));
					((TMP_Text)(((CalendarItemBase)(this)).u_ComMonthTxtNum_EnTextMeshProUGUI)).text = (string)(((CalendarItem)(this)).GetMonthEnglish((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarDate)));
					((TMP_Text)(((CalendarItemBase)(this)).u_ComText_LeftDayTextMeshProUGUI)).text = (string)(((CalendarItem)(this)).GetDay((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarDate)).ToString("D2"));
					((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComBg_Cap_CollapsedCanvasGroup)).gameObject)).SetActive(((((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComBg_Cap_Collapsed_StoryCanvasGroup)).gameObject)).SetActive(((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? ((byte)1) : ((byte)0))) != 0);
					flag = _ctx.IsPassDay | isDifficultyLocked;
					GameObject gameObject = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComImg_Past_MaskCanvasGroup)).gameObject;
					if (flag)
					{
						gameObject2 = gameObject;
						num = 2;
					}
					else
					{
						gameObject2 = gameObject;
						num = 12;
					}
					break;
				}
				case 28:
				{
					((GameObject)(gameObject8)).SetActive((((byte)num17)) != 0);
					((CalendarItemBase)(this)).ApplyStateu_ComSelectedUIStateBinder((CalendarItemBase.Eu_ComSelectedUIStateBinder)((int)CalendarItem.GetSelectedState(in *(CalendarItem.ViewContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))));
					((CalendarItem)(this)).ResolveDateColors(in *(CalendarItem.ViewContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)));
					CalendarItem.SetSideMarkActive((LayoutElement)(((CalendarItemBase)(this)).u_ComLSideMark_TodayLayoutElement), ((_ctx.IsToday ? ((byte)1) : ((byte)0))) != 0);
					LayoutElement layoutElement16 = ((CalendarItemBase)(this)).u_ComRSideMark_MatchDayLayoutElement;
					if (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsMatchDay)
					{
						layoutElement9 = layoutElement16;
						num = 25;
					}
					else
					{
						layoutElement9 = layoutElement16;
						num = 5;
					}
					break;
				}
				case 7:
					layoutElement6 = layoutElement7;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07a0;
				case 6:
					Log.LogError((string)("[CalendarItem] 找不到日程配置 ScheduleID={0}"), (data.ScheduleID));
					return;
				case 16:
					layoutElement5 = layoutElement4;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07f8;
				case 29:
					gameObject7 = gameObject6;
					num16 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0);
					goto IL_0748;
				case 15:
					layoutElement10 = layoutElement11;
					num13 = 0;
					goto IL_07cc;
				case 23:
				{
					CalendarItem.SetSideMarkActive((LayoutElement)(layoutElement14), (((byte)num15)) != 0);
					LayoutElement layoutElement15 = ((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryLayoutElement;
					if (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsMatchDay)
					{
						layoutElement11 = layoutElement15;
						num = 4;
					}
					else
					{
						layoutElement11 = layoutElement15;
						num = 15;
					}
					break;
				}
				case 5:
					layoutElement8 = layoutElement9;
					num12 = 0;
					goto IL_0774;
				case 19:
				{
					CalendarItem.SetSideMarkActive((LayoutElement)(layoutElement12), (((byte)num14)) != 0);
					LayoutElement layoutElement13 = ((CalendarItemBase)(this)).u_ComRSideMark_HolidayLayoutElement;
					if (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsHolidayStyle)
					{
						layoutElement7 = layoutElement13;
						num = 10;
					}
					else
					{
						layoutElement7 = layoutElement13;
						num = 7;
					}
					break;
				}
				case 2:
					gameObject3 = gameObject2;
					num9 = (((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0) == 0) ? 1 : 0);
					goto IL_071c;
				case 4:
					layoutElement10 = layoutElement11;
					num13 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0);
					goto IL_07cc;
				case 25:
					layoutElement8 = layoutElement9;
					num12 = (((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0774;
				case 8:
				{
					cfg.Cultivation.EScriptType scriptType = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type;
					_ctx = new ViewContext(data.ScheduleType, scriptType, data.ScheduleID == curScheduleID, data.ScheduleID < curScheduleID, data.FestivalID);
					if (!(_ctx.IsPassDay | isDifficultyLocked))
					{
						calendarItem6 = this;
						num = 17;
					}
					else
					{
						calendarItem6 = this;
						num = 26;
					}
					break;
				}
				case 10:
					layoutElement6 = layoutElement7;
					num11 = (((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsGirlGroup ? 1 : 0) == 0) ? 1 : 0);
					goto IL_07a0;
				case 0:
					_lastSlotW = 943836882;
					_scheduleID = data.ScheduleID;
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data.ScheduleID));
					num = ((cCultivationSchedule == null) ? 6 : 3);
					break;
				case 20:
					Log.LogError((string)("[CalendarItem] 找不到剧本配置 ScriptID={0}"), (((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID));
					return;
				case 3:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID));
					num = ((cCultivationScript != null) ? 8 : 20);
					break;
				default:
					Log.LogError((string)("[CalendarItem] data为空"));
					return;
				case 17:
					calendarItem5 = calendarItem6;
					num7 = 0;
					goto IL_06f0;
				case 22:
					CalendarItem.SetSideMarkActive((LayoutElement)(layoutElement), (((byte)num4)) != 0);
					((CalendarItem)(this)).ApplyTodayMarkVariant(in *(CalendarItem.ViewContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)));
					((CalendarItem)(this)).UpdateWeatherIcon((data.WeatherID));
					((CalendarItem)(this)).UpdateScheduleTexts((CultivationCalendarDateData)(data));
					((CalendarItem)(this)).UpdateListContent((CultivationCalendarDateData)(data));
					((CalendarItem)(this)).TryMeasureExpandedContentHeights();
					((CalendarItem)(this)).TryMeasureCollapsedSlot();
					((CalendarItem)(this)).KillTTween();
					if (!_isCenter)
					{
						calendarItem3 = this;
						num = 11;
					}
					else
					{
						calendarItem3 = this;
						num = 13;
					}
					break;
				case 13:
					calendarItem2 = calendarItem3;
					num3 = 1908845755;
					goto IL_0824;
				case 18:
					{
						((CalendarItem)(calendarItem)).SetTImmediate((num2));
						((CalendarItem)(this)).PlayTodayLoopAnim();
						return;
					}
					IL_07f8:
					num4 = num8;
					layoutElement = layoutElement5;
					num = 22;
					break;
					IL_071c:
					num10 = num9;
					gameObject4 = gameObject3;
					num = 27;
					break;
					IL_06f0:
					num6 = num7;
					calendarItem4 = calendarItem5;
					num = 9;
					break;
					IL_0824:
					num2 = num3;
					calendarItem = calendarItem2;
					num = 18;
					break;
					IL_0774:
					num14 = num12;
					layoutElement12 = layoutElement8;
					num = 19;
					break;
					IL_07cc:
					num5 = num13;
					layoutElement2 = layoutElement10;
					num = 14;
					break;
					IL_07a0:
					num15 = num11;
					layoutElement14 = layoutElement6;
					num = 23;
					break;
					IL_0748:
					num17 = num16;
					gameObject8 = gameObject7;
					num = 28;
					break;
				}
			}
		}

		private unsafe void ResolveDateColors(in ViewContext ctx)
		{
			int num = 7;
			CalendarItem calendarItem3 = default;
			CalendarItem calendarItem6 = default;
			CalendarItem calendarItem4 = default;
			Color dateColorExpanded2 = default;
			CalendarItem calendarItem = default;
			Color dateColorExpanded = default;
			while (true)
			{
				CalendarItem calendarItem5;
				Color color2;
				CalendarItem calendarItem2;
				Color color;
				switch (num)
				{
				case 0:
					_dateColorCollapsed = DateColorDark;
					if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle)
					{
						calendarItem3 = this;
						num = 4;
					}
					else
					{
						calendarItem3 = this;
						num = 6;
					}
					break;
				case 5:
					_dateColorCollapsed = DateColorLight;
					if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsMatchDay)
					{
						calendarItem6 = this;
						num = 1;
					}
					else
					{
						calendarItem6 = this;
						num = 3;
					}
					break;
				case 1:
					calendarItem5 = calendarItem6;
					color2 = DateColorLight;
					goto IL_00dd;
				default:
					num = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsGirlGroup ? 5 : 0);
					break;
				case 3:
					calendarItem5 = calendarItem6;
					color2 = DateColorDark;
					goto IL_00dd;
				case 8:
					calendarItem4._dateColorExpanded = dateColorExpanded2;
					return;
				case 6:
					calendarItem2 = calendarItem3;
					color = DateColorLight;
					goto IL_0104;
				case 4:
					calendarItem2 = calendarItem3;
					color = DateColorDark;
					goto IL_0104;
				case 2:
					{
						calendarItem._dateColorExpanded = dateColorExpanded;
						return;
					}
					IL_0104:
					dateColorExpanded = color;
					calendarItem = calendarItem2;
					num = 2;
					break;
					IL_00dd:
					dateColorExpanded2 = color2;
					calendarItem4 = calendarItem5;
					num = 8;
					break;
				}
			}
		}

		private unsafe static Eu_ComSelectedUIStateBinder GetSelectedState(in ViewContext ctx)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsGirlGroup)
					{
						return (Eu_ComSelectedUIStateBinder)5;
					}
					return (Eu_ComSelectedUIStateBinder)2;
				case 6:
					return (Eu_ComSelectedUIStateBinder)ExprUtility.Multiply((-1691519837), (0));
				case 5:
					num = ((!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsMatchDay) ? 7 : 2);
					break;
				case 0:
					return (Eu_ComSelectedUIStateBinder)(1);
				default:
					num = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle ? 1 : 5);
					break;
				case 7:
					num = ((!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsGirlGroup) ? 6 : 3);
					break;
				case 2:
					if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsGirlGroup)
					{
						num = 0;
						break;
					}
					return (Eu_ComSelectedUIStateBinder)3;
				case 3:
					return (Eu_ComSelectedUIStateBinder)ExprUtility.Add((2018297415), (-2018297411));
				}
			}
		}

		private void UpdateWeatherIcon(int weatherID)
		{
			int num = 1;
			cfg.Cultivation.CWeather cWeather = default;
			while (true)
			{
				switch (num)
				{
				default:
					cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((weatherID));
					num = ((cWeather != null) ? 0 : 2);
					break;
				case 2:
					Log.LogError((string)("[CalendarItem] 天气数据缺失"));
					return;
				case 0:
					((ETTask)(((Image)(((CalendarItemBase)(this)).u_ComIcon_weatherImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CWeather)(cWeather)).Icon), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
			}
		}

		private unsafe void UpdateScheduleTexts(CultivationCalendarDateData data)
		{
			int num = 10;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule2 = default;
			cfg.Cultivation.CFestival cFestival = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).SetText((string)(Lang.GetText((300235), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtTextMeshProUGUI)).SetText((string)(Lang.GetText((300235), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI)).SetText((string)(Lang.GetText((300235), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
					return;
				case 1:
					num = ((!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsFestivalDay) ? 12 : 0);
					break;
				default:
					num = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsSpecialDay ? 11 : 9);
					break;
				case 2:
					((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).SetText((string)(Lang.GetText((300234), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtTextMeshProUGUI)).SetText((string)(Lang.GetText((300234), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI)).SetText((string)(Lang.GetText((300234), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
					return;
				case 5:
					num = ((_ctx.ScheduleType == (cfg.Cultivation.EScheduleType)(1)) ? 7 : 1);
					break;
				case 12:
					cCultivationSchedule2 = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data.ScheduleID));
					if (cCultivationSchedule2 != null)
					{
						num = 8;
						break;
					}
					goto IL_012f;
				case 3:
					((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).SetText((string)(((cfg.Cultivation.CFestival)(cFestival)).Text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComSpecialScheduleDayTxtTextMeshProUGUI)).SetText((string)(((cfg.Cultivation.CFestival)(cFestival)).Text), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_TxtTextMeshProUGUI)).SetText((string)(((cfg.Cultivation.CFestival)(cFestival)).Text), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI)).SetText((string)(((cfg.Cultivation.CFestival)(cFestival)).Text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 8:
				{
					string text2 = YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule2)).Name));
					((TMP_Text)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_TxtTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
					goto IL_012f;
				}
				case 6:
				{
					string text = YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Name));
					((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComSpecialScheduleDayTxtTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_TxtTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
					((TMP_Text)(((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				case 11:
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data.ScheduleID));
					if (cCultivationSchedule == null)
					{
						return;
					}
					num = 6;
					break;
				case 9:
					num = ((_ctx.ScheduleType == (cfg.Cultivation.EScheduleType)3) ? 2 : 5);
					break;
				case 0:
					cFestival = ((cfg.Cultivation.TbFestival)(((Tables)(CfgManager.tables)).TbFestival)).GetOrDefault((data.FestivalID));
					if (cFestival == null)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					{
						((TMP_Text)(((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).SetText((string)(Lang.GetText((300250), (((byte)(0))) != 0)), (((byte)(1))) != 0);
						return;
					}
					IL_012f:
					num = 4;
					break;
				}
			}
		}

		private unsafe void UpdateListContent(CultivationCalendarDateData data)
		{
			int num = 9;
			CalendarItem calendarItem3 = default;
			int shouldShowList = default;
			int num2 = default;
			CalendarItem calendarItem2 = default;
			while (true)
			{
				CalendarItem calendarItem;
				int num3;
				switch (num)
				{
				case 1:
					calendarItem3._shouldShowList = (byte)shouldShowList != 0;
					_shouldShowEliminate = _ctx.IsPassDay;
					if (_shouldShowEliminate)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 6:
					((GameObject)(_itemCalendarIConditions[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00f5;
				case 3:
					if ((UnityEngine.Object)(_textEliminate) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00b0;
				case 8:
					num2 = 0;
					goto IL_0148;
				case 7:
					calendarItem = calendarItem2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 4:
					if (num2 < _itemCalendarIConditions.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					num2 += 1;
					goto IL_0148;
				default:
					if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _ctx)))->IsMatchDay)
					{
						calendarItem2 = this;
						num = 11;
					}
					else
					{
						calendarItem2 = this;
						num = 7;
					}
					continue;
				case 10:
					((GameObject)(_itemCalendarIConditions[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CalendarICondition)(_itemCalendarIConditions[num2])).SetData((CultivationMatchConditionData)(data.MatchConditions[num2]), (cfg.Cultivation.EScriptType)((int)_ctx.ScriptType));
					goto IL_00f5;
				case 11:
					calendarItem = calendarItem2;
					num3 = (_ctx.IsPassDay ? 1 : 0);
					break;
				case 0:
					((TMP_Text)(_textEliminate)).SetText((string)(CalendarItem.GetDiaryText((CultivationCalendarDateData)(data))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00b0;
				case 5:
					{
						num = ((num2 < data.MatchConditions.Count) ? 10 : 6);
						continue;
					}
					IL_00b0:
					num = 8;
					continue;
					IL_00f5:
					num = 2;
					continue;
					IL_0148:
					num = 4;
					continue;
				}
				shouldShowList = num3;
				calendarItem3 = calendarItem;
				num = 1;
			}
		}

		private static string GetDiaryText(CultivationCalendarDateData data)
		{
			int num = 11;
			object obj2 = default;
			object obj3 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			cfg.ip_character.CIPCharacter cIPCharacter2 = default;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num3;
				object obj4;
				switch (num)
				{
				case 3:
					obj = obj2;
					if (obj == null)
					{
						obj3 = obj;
						num = 12;
						break;
					}
					goto IL_020a;
				case 10:
				{
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					if (cIPCharacter == null)
					{
						cIPCharacter2 = cIPCharacter;
						num = 7;
					}
					else
					{
						cIPCharacter2 = cIPCharacter;
						num = 4;
					}
					break;
				}
				case 0:
					num3 = (int)cultivationScheduleHistoryData.ScheduleWatchingCharacter;
					goto IL_01c9;
				case 1:
				{
					CultivationScheduleHistoryData scheduleHistory = data.ScheduleHistory;
					if (scheduleHistory == null)
					{
						cultivationScheduleHistoryData = scheduleHistory;
						num = 9;
					}
					else
					{
						cultivationScheduleHistoryData = scheduleHistory;
						num = 0;
					}
					break;
				}
				case 7:
					obj4 = null;
					goto IL_01f0;
				case 4:
					obj4 = ((cfg.ip_character.CIPCharacter)(cIPCharacter2)).Name;
					goto IL_01f0;
				case 9:
					num3 = 0;
					goto IL_01c9;
				case 13:
				{
					string newValue = (string)obj3;
					return text.Replace("{focus_id}", newValue);
				}
				default:
					num = ((data.DiaryTextID > 0) ? 2 : 5);
					break;
				case 12:
					obj = "";
					goto IL_020a;
				case 6:
					return Lang.GetText((ExprUtility.Multiply((-694226597), (-793681373))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				case 8:
					iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num2;
					num = ((iPCharacterEnum == cfg.ip_character.IPCharacterEnum.None) ? 6 : 10);
					break;
				case 2:
					text = Lang.GetText((data.DiaryTextID), (((byte)(0))) != 0);
					if (text.Contains("{focus_id}"))
					{
						num = 1;
						break;
					}
					return text;
				case 5:
					{
						return Lang.GetText((710001), (((byte)(0))) != 0);
					}
					IL_020a:
					obj3 = obj;
					num = 13;
					break;
					IL_01c9:
					num2 = num3;
					num = 8;
					break;
					IL_01f0:
					obj2 = obj4;
					num = 3;
					break;
				}
			}
		}

		public void OnSnapStateChanged(float centerRatio, bool isCenter)
		{
			int num = 9;
			CalendarItem calendarItem = default;
			float num2 = default;
			CalendarFocusCoordinator calendarFocusCoordinator2 = default;
			CalendarFocusCoordinator calendarFocusCoordinator = default;
			CalendarItem calendarItem2 = default;
			while (true)
			{
				CalendarItem calendarItem3;
				float num3;
				switch (num)
				{
				case 4:
					((CalendarItem)(calendarItem)).AnimateTo((num2));
					((CalendarItem)(this)).PlayTodayLoopAnim();
					return;
				case 1:
				{
					CalendarFocusCoordinator focusCoordinator2 = _focusCoordinator;
					if (focusCoordinator2 == null)
					{
						calendarFocusCoordinator2 = focusCoordinator2;
						num = 6;
					}
					else
					{
						calendarFocusCoordinator2 = focusCoordinator2;
						num = 8;
					}
					break;
				}
				case 5:
					((CalendarFocusCoordinator)(calendarFocusCoordinator)).OnItemLostCenter((CalendarItem)(this));
					goto case 6;
				case 10:
				{
					CalendarFocusCoordinator focusCoordinator = _focusCoordinator;
					if (focusCoordinator == null)
					{
						calendarFocusCoordinator = focusCoordinator;
						num = 7;
					}
					else
					{
						calendarFocusCoordinator = focusCoordinator;
						num = 5;
					}
					break;
				}
				case 2:
					calendarItem3 = calendarItem2;
					num3 = 1908845755;
					goto IL_0160;
				case 3:
					calendarItem3 = calendarItem2;
					num3 = 1913848805;
					goto IL_0160;
				case 6:
				case 7:
					num = 0;
					break;
				case 0:
					if (!isCenter)
					{
						calendarItem2 = this;
						num = 3;
					}
					else
					{
						calendarItem2 = this;
						num = 2;
					}
					break;
				case 8:
					((CalendarFocusCoordinator)(calendarFocusCoordinator2)).OnItemGainedCenter((CalendarItem)(this));
					goto case 6;
				default:
					{
						bool flag = ((_isCenter == isCenter) ? 1 : 0) == 0;
						_isCenter = isCenter;
						if (!flag)
						{
							return;
						}
						num = ((!isCenter) ? 10 : 1);
						break;
					}
					IL_0160:
					num2 = num3;
					calendarItem = calendarItem3;
					num = 4;
					break;
				}
			}
		}

		private void AnimateTo(float target)
		{
			int num = 5;
			<>c__DisplayClass72_0 obj = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 6:
					num4 = _collapseDuration;
					goto IL_011b;
				default:
					obj = new <>c__DisplayClass72_0();
					obj.<>4__this = this;
					obj.target = target;
					((CalendarItem)(this)).KillTTween();
					num = ((!Mathf.Approximately((_p), (obj.target))) ? 7 : 4);
					break;
				case 4:
					((CalendarItem)(this)).SetTImmediate((obj.target));
					return;
				case 7:
					num = ((!(obj.target > 1671585825)) ? 2 : 3);
					break;
				case 2:
					((CalendarItem)(this)).EnterCollapsedState();
					goto IL_008f;
				case 1:
					if (obj.target > _p)
					{
						num4 = _expandDuration;
						goto IL_011b;
					}
					num = 6;
					break;
				case 3:
					((CalendarItem)(this)).EnterExpandedState();
					goto IL_008f;
				case 0:
					{
						float num2 = num3;
						_tTween = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)(new DOGetter<float>(obj.<AnimateTo>b__0)), (DOSetter<float>)(new DOSetter<float>(obj.<AnimateTo>b__1)), (obj.target), (num2)))).SetEase((Ease)(1)))).SetUpdate((((byte)(1))) != 0))).OnComplete((TweenCallback)(new TweenCallback(obj.<AnimateTo>b__2)));
						return;
					}
					IL_008f:
					num = 1;
					break;
					IL_011b:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private void OnTweenComplete(float target)
		{
			int num = 0;
			Action<CalendarItem> action2 = default;
			Action<CalendarItem> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return;
				case 3:
					return;
				case 2:
				{
					((CalendarItem)(this)).EnterCollapsedState();
					Action<CalendarItem> action3 = this.m_RootWidthCollapseComplete;
					if (action3 == null)
					{
						action2 = action3;
						num = 3;
					}
					else
					{
						action2 = action3;
						num = 4;
					}
					break;
				}
				case 4:
					action2(this);
					return;
				case 6:
				{
					Action<CalendarItem> action4 = this.m_RootWidthExpandComplete;
					if (action4 == null)
					{
						action = action4;
						num = 5;
					}
					else
					{
						action = action4;
						num = 1;
					}
					break;
				}
				default:
					num = ((!(target <= 1671585825)) ? 6 : 2);
					break;
				case 1:
					action(this);
					return;
				}
			}
		}

		private void SetTImmediate(float p)
		{
			int num = 10;
			Action<CalendarItem> action3 = default;
			Action<CalendarItem> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_p <= 269102542)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					((CalendarItem)(this)).EnterCollapsedState();
					goto IL_010a;
				default:
					_p = Mathf.Clamp01((p));
					num = ((!(_p <= 1671585825)) ? 9 : 7);
					break;
				case 3:
					return;
				case 9:
					((CalendarItem)(this)).EnterExpandedState();
					goto IL_010a;
				case 1:
					action3(this);
					return;
				case 5:
					return;
				case 8:
				{
					Action<CalendarItem> action4 = this.m_RootWidthCollapseComplete;
					if (action4 == null)
					{
						action = action4;
						num = 5;
					}
					else
					{
						action = action4;
						num = 4;
					}
					break;
				}
				case 0:
					((CalendarItem)(this)).ApplyT((_p));
					num = ((_p >= 1221030169) ? 6 : 2);
					break;
				case 6:
				{
					Action<CalendarItem> action2 = this.m_RootWidthExpandComplete;
					if (action2 == null)
					{
						action3 = action2;
						num = 3;
					}
					else
					{
						action3 = action2;
						num = 1;
					}
					break;
				}
				case 4:
					{
						action(this);
						return;
					}
					IL_010a:
					num = 0;
					break;
				}
			}
		}

		private void ApplyT(float p)
		{
			int num = 1;
			CanvasGroup canvasGroup3 = default;
			float num5 = default;
			CanvasGroup canvasGroup = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				CanvasGroup canvasGroup2;
				float num4;
				switch (num)
				{
				case 0:
					canvasGroup2 = canvasGroup3;
					num4 = 1913848805;
					goto IL_0200;
				case 2:
					canvasGroup2 = canvasGroup3;
					num4 = num5;
					goto IL_0200;
				case 3:
					{
						CalendarItem.SetCanvasAlpha((CanvasGroup)(canvasGroup), (num2));
						CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComText_LeftDayCanvasGroup), (1908845755));
						((CalendarItem)(this)).SetDateColor((Color.LerpUnclamped((_dateColorCollapsed), (_dateColorExpanded), (num3))));
						((CalendarItem)(this)).ApplySideMarkTxtMinWidth((((num3 < -1889653745) ? ((byte)1) : ((byte)0))) != 0);
						((CalendarItem)(this)).ApplySideMark((LayoutElement)(((CalendarItemBase)(this)).u_ComLSideMark_TodayLayoutElement), (CanvasGroup)(((CalendarItemBase)(this)).u_ComLSideMark_TodayCanvasGroup), (num3));
						((CalendarItem)(this)).ApplySideMark((LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDayLayoutElement), (CanvasGroup)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDayCanvasGroup), (num3));
						((CalendarItem)(this)).ApplySideMark((LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_HolidayLayoutElement), (CanvasGroup)(((CalendarItemBase)(this)).u_ComRSideMark_HolidayCanvasGroup), (num3));
						((CalendarItem)(this)).ApplySideMark((LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryLayoutElement), (CanvasGroup)(((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryCanvasGroup), (num3));
						((CalendarItem)(this)).ApplySideMark((LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryLayoutElement), (CanvasGroup)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryCanvasGroup), (num3));
						((CalendarItem)(this)).RebuildCardLayout();
						return;
					}
					IL_0200:
					num2 = num4;
					canvasGroup = canvasGroup2;
					num = 3;
					continue;
				}
				p = Mathf.Clamp01((p));
				_p = p;
				num3 = 1908845755 - Mathf.Pow((ExprUtility.Subtract((1908845755), (p))), (-2146324607));
				((CalendarItem)(this)).ApplyRootSlot((p));
				float num6 = Mathf.Lerp((-311099783), (-18040530), (p));
				((CalendarItem)(this)).ApplyExpandWidths((num6));
				((CalendarItem)(this)).ApplyWrapGuard((p));
				((CalendarItem)(this)).ApplyBannerTextLayout((p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComBg_Cap_CollapsedCanvasGroup), (1908845755 - p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComBg_Cap_Collapsed_StoryCanvasGroup), (1908845755 - p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComBg_Cap_ExpandedCanvasGroup), (p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComBg_ListCanvasGroup), (p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComImg_Past_MaskCanvasGroup), (1908845755 - p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComImg_Past_Mask_StoryCanvasGroup), (ExprUtility.Subtract((1908845755), (p))));
				num5 = CalendarItem.InvLerp((-30929705), (1908845755), (p));
				float num7 = CalendarItem.InvLerp((1852678144), (1908845755), (p));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComText_MatchNameCanvasGroup), (num7));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComListCanvasGroup), (num5));
				CalendarItem.SetCanvasAlpha((CanvasGroup)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup), (num5));
				CanvasGroup canvasGroup4 = ((CalendarItemBase)(this)).u_ComText_LeftDay_TodayCanvasGroup;
				if (!_ctx.IsToday)
				{
					canvasGroup3 = canvasGroup4;
					num = 0;
				}
				else
				{
					canvasGroup3 = canvasGroup4;
					num = 2;
				}
			}
		}

		private void NotifySlotDelta(float slot)
		{
			float num2 = default;
						goto __obf_state_889_default;
			__obf_state_889_4:
				((CalendarItem)(this)).OnSlotDelta(num2);
				goto IL_004c;
			__obf_state_889_0:
				if (((CalendarItem)(this)).OnSlotDelta != null)
				{
					goto __obf_state_889_2;
				}
				goto IL_004c;
			__obf_state_889_2:
				num2 = slot - _lastSlotW;
				if (!Mathf.Approximately((num2), (1913848805)))
				{
					goto __obf_state_889_4;
				}
				goto IL_004c;
			__obf_state_889_default:
				if (_lastSlotW >= 1913848805)
				{
					goto __obf_state_889_0;
				}
				goto IL_004c;
			__obf_state_889_3:
				{
					_lastSlotW = slot;
					return;
				}
			IL_004c:
				goto __obf_state_889_3;


		}

		private void ApplyRootSlot(float p)
		{
			float num4 = default;
			float num3 = default;
			float num2 = default;
			LayoutElement layoutElement = default;
						goto __obf_state_890_default;
			__obf_state_890_4:
				num4 = ExprUtility.Add((-18040530), (_pointLineSlotW));
				num3 = ((_collapsedSlotW > 1913848805) ? _collapsedSlotW : num4);
				goto __obf_state_890_1;
			__obf_state_890_1:
				num2 = Mathf.Lerp((num3), (num4), (p));
				if (!Mathf.Approximately((((LayoutElement)(layoutElement)).preferredWidth), (num2)))
				{
					goto __obf_state_890_0;
				}
				goto IL_0025;
			__obf_state_890_0:
				((LayoutElement)(layoutElement)).preferredWidth = (num2);
				goto IL_0025;
			__obf_state_890_default:
				layoutElement = ((CalendarItemBase)(this)).u_ComCalendarItemLayoutElement;
				if ((UnityEngine.Object)(layoutElement) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_890_4;
			__obf_state_890_3:
				{
					((CalendarItem)(this)).NotifySlotDelta((num2));
					return;
				}
			IL_0025:
				goto __obf_state_890_3;


		}

		private float GetPointLineSlotWidth()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					float num2 = Mathf.Max((((LayoutElement)(_pointLineLe)).minWidth), (((LayoutElement)(_pointLineLe)).preferredWidth));
					if (!(num2 > 1913848805))
					{
						return 1913848805;
					}
					return num2;
				}
				default:
					if (!(UnityEngine.Object)(_pointLineLe) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (((GameObject)(((UnityEngine.Component)(_pointLineLe)).gameObject)).activeSelf)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return 1913848805;
		}

		private void ApplySideMarkTxtMinWidth(bool collapsed)
		{
			float num = ((!collapsed) ? 1913848805 : 1835726761);
			float num3 = default;
						goto __obf_state_891_default;
			__obf_state_891_default:
				num3 = num;
				if ((UnityEngine.Object)(((CalendarItemBase)(this)).u_ComCalendarItemTxtLayoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_891_2;
				}
				goto IL_00af;
			__obf_state_891_0:
				if ((UnityEngine.Object)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtLayoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_891_3;
				}
				return;
			__obf_state_891_2:
				((LayoutElement)(((CalendarItemBase)(this)).u_ComCalendarItemTxtLayoutElement)).minWidth = (num3);
				goto IL_00af;
			__obf_state_891_3:
				{
					((LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtLayoutElement)).minWidth = (num3);
					return;
				}
			IL_00af:
				goto __obf_state_891_0;


		}

		private void EnterCollapsedState()
		{
			((CalendarItem)(this)).SetExpandContentActive((((byte)(0))) != 0);
		}

		private void EnterExpandedState()
		{
			((CalendarItem)(this)).SetExpandContentActive((((byte)(1))) != 0);
		}

		private void TryMeasureCollapsedSlot()
		{
			int num = 8;
			LayoutElement layoutElement = default;
			float num5 = default;
			float num4 = default;
			float num2 = default;
			RectTransform rectTransform = default;
			RectTransform ownerRectTransform = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 0:
					((LayoutElement)(layoutElement)).preferredWidth = (943836882);
					goto IL_0119;
				case 5:
					num5 = num4;
					if ((UnityEngine.Object)(layoutElement) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0119;
				case 6:
					_collapsedSlotW = num2 + ((CalendarItem)(this)).MeasureSideMarkRightOverflow();
					goto IL_00e7;
				case 2:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				default:
					ownerRectTransform = OwnerRectTransform;
					rectTransform = ((CalendarItemBase)(this)).u_ComCardRectTransform;
					if ((UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 9:
					((LayoutElement)(layoutElement)).preferredWidth = (num5);
					return;
				case 3:
					if ((UnityEngine.Object)(layoutElement) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 4:
					num3 = ((LayoutElement)(layoutElement)).preferredWidth;
					goto IL_01c8;
				case 7:
					((CalendarItem)(this)).EnterCollapsedState();
					((CalendarItem)(this)).ApplyT((1913848805));
					layoutElement = ((CalendarItemBase)(this)).u_ComCalendarItemLayoutElement;
					if (!(UnityEngine.Object)(layoutElement) != (UnityEngine.Object)(null))
					{
						num3 = 943836882;
						goto IL_01c8;
					}
					num = 4;
					break;
				case 1:
					{
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
						num2 = LayoutUtility.GetPreferredWidth((RectTransform)(ownerRectTransform));
						if (num2 > 1908845755)
						{
							num = 6;
							break;
						}
						goto IL_00e7;
					}
					IL_00e7:
					num = 3;
					break;
					IL_01c8:
					num4 = num3;
					num = 5;
					break;
					IL_0119:
					num = 1;
					break;
				}
			}
		}

		private void ApplySideMark(LayoutElement mark, CanvasGroup whole, float t)
		{
			float num3 = default;
			float num4 = default;
			float num2 = default;
						goto __obf_state_892_default;
			__obf_state_892_2:
				CalendarItem.SetCanvasAlpha((CanvasGroup)(whole), (num3));
				if (!Mathf.Approximately((((LayoutElement)(mark)).preferredWidth), (num4)))
				{
					goto __obf_state_892_4;
				}
				return;
			__obf_state_892_4:
				((LayoutElement)(mark)).preferredWidth = (num4);
				return;
			__obf_state_892_default:
				if (!((GameObject)(((UnityEngine.Component)(mark)).gameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_892_3;
			__obf_state_892_1:
				num4 = num2;
				num3 = ExprUtility.Subtract((1908845755), (CalendarItem.InvLerp((1913848805), (-1889653745), (t))));
				if (num4 >= 1913848805)
				{
					num3 = 1913848805;
				}
				goto __obf_state_892_2;
			__obf_state_892_3:
				num2 = ((t < -1889653745) ? 943836882 : 1913848805);
				goto __obf_state_892_1;


		}

		private float MeasureSideMarkRightOverflow()
		{
			int num = 1;
			RectTransform ownerRectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					ownerRectTransform = OwnerRectTransform;
					if ((UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 0:
					return Mathf.Max((Mathf.Max((Mathf.Max((Mathf.Max((1913848805), (CalendarItem.MeasureMarkOverflow((RectTransform)(ownerRectTransform), (LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_MatchDayLayoutElement))))), (CalendarItem.MeasureMarkOverflow((RectTransform)(ownerRectTransform), (LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_HolidayLayoutElement))))), (CalendarItem.MeasureMarkOverflow((RectTransform)(ownerRectTransform), (LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryLayoutElement))))), (CalendarItem.MeasureMarkOverflow((RectTransform)(ownerRectTransform), (LayoutElement)(((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryLayoutElement))));
				}
				num = 0;
			}
		}

		private unsafe static float MeasureMarkOverflow(RectTransform rootRt, LayoutElement mark)
		{
			RectTransform rectTransform = default;
						goto __obf_state_893_default;
			__obf_state_893_2:
				rectTransform = ((UnityEngine.Component)(mark)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return 1913848805;
				}
				goto __obf_state_893_0;
			__obf_state_893_default:
				if (!(UnityEngine.Object)(mark) == (UnityEngine.Object)(null))
				{
					goto __obf_state_893_1;
				}
				goto IL_002c;
			__obf_state_893_1:
				if (((GameObject)(((UnityEngine.Component)(mark)).gameObject)).activeSelf)
				{
					goto __obf_state_893_2;
				}
				goto IL_002c;
			__obf_state_893_0:
				{
					float num2 = CalendarItem.GetLocalRight((RectTransform)(rootRt), (RectTransform)(rectTransform));
					float num3 = num2;
					CalendarItem.AccumulateMaxRight((RectTransform)(rootRt), (RectTransform)(rectTransform), ref num3);
					return Mathf.Max((1913848805), (num3 - num2));
				}
			IL_002c:
				return 1913848805;


		}

		private unsafe static void AccumulateMaxRight(RectTransform rootRt, RectTransform node, ref float maxRight)
		{
			int num = 2;
			int num2 = default;
			RectTransform rectTransform = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					rectTransform = ((Transform)(node)).GetChild((num2)) as RectTransform;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_009d;
				case 7:
					num2 += 1;
					break;
				case 3:
					maxRight = num3;
					goto IL_00ce;
				case 1:
					if (num2 >= ((Transform)(node)).childCount)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					num3 = CalendarItem.GetLocalRight((RectTransform)(rootRt), (RectTransform)(rectTransform));
					if (num3 > maxRight)
					{
						num = 3;
						continue;
					}
					goto IL_00ce;
				case 4:
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
					{
						num = 6;
						continue;
					}
					goto IL_009d;
				case 5:
					{
						CalendarItem.AccumulateMaxRight((RectTransform)(rootRt), (RectTransform)(rectTransform), ref maxRight);
						goto IL_009d;
					}
					IL_009d:
					num = 7;
					continue;
					IL_00ce:
					num = 5;
					continue;
				}
				num = 1;
			}
		}

		private static float GetLocalRight(RectTransform rootRt, RectTransform rt)
		{
			float num3 = default;
			int num2 = default;
						goto __obf_state_894_default;
			__obf_state_894_default:
				((RectTransform)(rt)).GetWorldCorners((_corners));
				num3 = 338362722;
				num2 = 0;
				goto IL_0066;
			__obf_state_894_0:
				num2 += 1;
				goto IL_0066;
			__obf_state_894_2:
				{
					float x = ((Transform)(rootRt)).InverseTransformPoint((_corners[num2])).x;
					if (x > num3)
					{
						num3 = x;
					}
					goto __obf_state_894_0;
				}
			__obf_state_894_3:
				{
					if (num2 < 4)
					{
						goto __obf_state_894_2;
					}
					return num3;
				}
			IL_0066:
				goto __obf_state_894_3;


		}

		private void ApplyBannerTextLayout(float p)
		{
			int num = 2;
			float num6 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				float num5;
				float num7;
				float num2;
				switch (num)
				{
				case 1:
					num5 = num6;
					num7 = 1913848805;
					goto IL_00b8;
				case 3:
					num5 = num6;
					num7 = ExprUtility.Add((((RectTransform)(_leftDayRt)).sizeDelta.x), (-350548543));
					goto IL_00b8;
				case 0:
					{
						num2 = num3 + num4;
						CalendarItem.SetAnchoredPosX((RectTransform)(_leftDayTodayRt), (num2));
						CalendarItem.SetAnchoredPosX((RectTransform)(_matchNameRt), (-517960792));
						return;
					}
					IL_00b8:
					num4 = num7;
					num3 = num5;
					num = 0;
					continue;
				}
				num2 = Mathf.RoundToInt((Mathf.Lerp((-1992317619), (1009278557), (p))));
				CalendarItem.SetAnchoredPosX((RectTransform)(_leftDayRt), (num2));
				float num8 = num2;
				if (!(UnityEngine.Object)(_leftDayRt) != (UnityEngine.Object)(null))
				{
					num6 = num8;
					num = 1;
				}
				else
				{
					num6 = num8;
					num = 3;
				}
			}
		}

		private static void SetAnchoredPosX(RectTransform rt, float x)
		{
			Vector2 vector = default;
						goto __obf_state_895_default;
			__obf_state_895_default:
				if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_895_1;
			__obf_state_895_2:
				((RectTransform)(rt)).anchoredPosition = (new Vector2(x, vector.y));
				return;
			__obf_state_895_1:
				vector = ((RectTransform)(rt)).anchoredPosition;
				if (!Mathf.Approximately((vector.x), (x)))
				{
					goto __obf_state_895_2;
				}
				return;


		}

		private void ApplyExpandWidths(float bannerWidth)
		{
			int num = 6;
			int num3 = default;
			Item_CalendarICondition item_CalendarICondition = default;
			float num2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					if (num3 >= _itemCalendarIConditions.Count)
					{
						goto IL_0179;
					}
					num = 2;
					break;
				case 8:
					CalendarItem.SetSizeDeltaX((RectTransform)(((GameObject)(item_CalendarICondition.OwnerGameObject)).transform as RectTransform), (num2));
					if (!(UnityEngine.Object)(((Item_CalendarIConditionBase)(item_CalendarICondition)).u_ComText_ConditionTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_01cf;
					}
					num = 0;
					break;
				case 7:
					num3 += 1;
					goto IL_0053;
				case 5:
					num3 = 0;
					goto IL_0053;
				case 2:
					item_CalendarICondition = _itemCalendarIConditions[num3];
					if (item_CalendarICondition != null)
					{
						num = 8;
						break;
					}
					goto IL_01a6;
				default:
					CalendarItem.SetLayoutWidth((LayoutElement)(((CalendarItemBase)(this)).u_ComBannerLayoutElement), (bannerWidth));
					CalendarItem.ApplyExpandChildWidth((LayoutElement)(_listLe), (bannerWidth));
					CalendarItem.ApplyExpandChildWidth((LayoutElement)(_eliminateLe), (bannerWidth));
					CalendarItem.SetSizeDeltaX((RectTransform)(_bgListRt), (ExprUtility.Subtract((bannerWidth), (1904539547))));
					num2 = ExprUtility.Subtract((bannerWidth), (1835726761));
					CalendarItem.SetSizeDeltaX((RectTransform)(_textEliminateRt), (num2));
					if (_itemCalendarIConditions != null)
					{
						num = 5;
						break;
					}
					goto IL_0179;
				case 0:
					obj2 = ((TMP_Text)(((Item_CalendarIConditionBase)(item_CalendarICondition)).u_ComText_ConditionTextMeshProUGUI)).rectTransform;
					goto IL_01cf;
				case 3:
					CalendarItem.SetSizeDeltaX((RectTransform)(obj), (ExprUtility.Subtract((num2), (497178723))));
					goto IL_01a6;
				case 4:
					{
						CalendarItem.SetSizeDeltaX((RectTransform)(_matchNameRt), (bannerWidth * -602490259));
						return;
					}
					IL_01cf:
					obj = obj2;
					num = 3;
					break;
					IL_0179:
					num = 4;
					break;
					IL_01a6:
					num = 7;
					break;
					IL_0053:
					num = 1;
					break;
				}
			}
		}

		private void TryMeasureExpandedContentHeights()
		{
			int num = 34;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			bool flag = default;
			int num7 = default;
			Item_CalendarICondition item_CalendarICondition = default;
			int num4 = default;
			bool flag2 = default;
			object obj4 = default;
			float num5 = default;
			int num6 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				int num2;
				int num3;
				switch (num)
				{
				case 38:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 44;
						break;
					}
					goto IL_044a;
				case 12:
					if (_shouldShowList)
					{
						num = 1;
						break;
					}
					goto IL_0233;
				case 23:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 35;
						break;
					}
					goto IL_06e7;
				case 26:
					flag = (byte)num7 != 0;
					num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 33 : 42);
					break;
				case 48:
					if ((UnityEngine.Object)(_textEliminate) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_07d9;
				case 45:
					obj2 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup)).gameObject;
					goto IL_0824;
				case 31:
					item_CalendarICondition = _itemCalendarIConditions[num4];
					if (item_CalendarICondition != null)
					{
						num = 37;
						break;
					}
					goto IL_02de;
				case 10:
					((GameObject)(gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_05cc;
				case 4:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0103;
				case 16:
					gameObject = (GameObject)obj4;
					num = ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null) ? 19 : 36);
					break;
				case 15:
					obj3 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComListCanvasGroup)).gameObject;
					goto IL_0816;
				case 33:
					num2 = (((GameObject)(gameObject)).activeSelf ? 1 : 0);
					goto IL_0840;
				case 2:
					CalendarItem.SetSizeDeltaX((RectTransform)(_textEliminateRt), (num5));
					((TMP_Text)(_textEliminate)).enableWordWrapping = (((byte)(1))) != 0;
					goto IL_07d9;
				case 30:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_05cc;
				case 35:
					if (((GameObject)(gameObject2)).activeSelf != flag)
					{
						num = 22;
						break;
					}
					goto IL_06e7;
				case 43:
					if (!_shouldShowEliminate)
					{
						return;
					}
					goto IL_080a;
				case 14:
					flag2 = (byte)num6 != 0;
					if (_shouldShowList)
					{
						num = 4;
						break;
					}
					goto IL_0103;
				case 21:
					Log.LogWarning((string)("[CalendarItem] 展开态 Eliminate 高度预测失败，展开过程可能挤高。ScheduleID={0}"), (_scheduleID));
					return;
				case 29:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_058d;
				case 20:
					num4 += 1;
					goto IL_00f7;
				default:
					_expandedListH = 943836882;
					_expandedEliminateH = 943836882;
					_wrapGuardState = -1;
					if (!_shouldShowList)
					{
						num = 43;
						break;
					}
					goto IL_080a;
				case 28:
					if (_expandedEliminateH <= 1913848805)
					{
						num = 21;
						break;
					}
					return;
				case 7:
					Log.LogWarning((string)("[CalendarItem] 展开态 List 高度预测失败，展开过程可能挤高。ScheduleID={0}"), (_scheduleID));
					goto IL_0233;
				case 3:
					CalendarItem.SetSizeDeltaX((RectTransform)(((GameObject)(item_CalendarICondition.OwnerGameObject)).transform as RectTransform), (num5));
					textMeshProUGUI = ((Item_CalendarIConditionBase)(item_CalendarICondition)).u_ComText_ConditionTextMeshProUGUI;
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02de;
				case 40:
					num5 = 1997616385;
					if (_shouldShowEliminate)
					{
						num = 48;
						break;
					}
					goto IL_07d9;
				case 37:
					if (((GameObject)(item_CalendarICondition.OwnerGameObject)).activeSelf)
					{
						num = 3;
						break;
					}
					goto IL_02de;
				case 24:
					if (_shouldShowEliminate)
					{
						num = 28;
						break;
					}
					return;
				case 13:
					if (((GameObject)(gameObject)).activeSelf != flag2)
					{
						num = 10;
						break;
					}
					goto IL_05cc;
				case 9:
					CalendarItem.SetSizeDeltaX((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform), (num5 - 497178723));
					((TMP_Text)(textMeshProUGUI)).enableWordWrapping = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_02de;
				case 25:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f7;
				case 47:
					if (!(UnityEngine.Object)(((CalendarItemBase)(this)).u_ComListCanvasGroup) != (UnityEngine.Object)(null))
					{
						obj3 = null;
						goto IL_0816;
					}
					num = 15;
					break;
				case 32:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform2));
					_expandedListH = LayoutUtility.GetPreferredHeight((RectTransform)(rectTransform2));
					goto IL_0561;
				case 27:
					if (_shouldShowList)
					{
						num = 5;
						break;
					}
					goto IL_0561;
				case 6:
					if (_shouldShowEliminate)
					{
						num = 38;
						break;
					}
					goto IL_044a;
				case 22:
					((GameObject)(gameObject2)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_06e7;
				case 8:
					if (_shouldShowEliminate)
					{
						num = 29;
						break;
					}
					goto IL_058d;
				case 1:
					if (_expandedListH <= 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_0233;
				case 5:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0561;
				case 17:
					if (_itemCalendarIConditions != null)
					{
						num = 25;
						break;
					}
					goto IL_011f;
				case 44:
					rectTransform = ((GameObject)(gameObject)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 39;
						break;
					}
					goto IL_044a;
				case 11:
					((GameObject)(gameObject2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0103;
				case 19:
					num3 = (((GameObject)(gameObject2)).activeSelf ? 1 : 0);
					goto IL_0832;
				case 18:
					rectTransform2 = ((GameObject)(gameObject2)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_0561;
				case 46:
					gameObject2 = (GameObject)obj;
					if ((UnityEngine.Object)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup) != (UnityEngine.Object)(null))
					{
						num = 45;
						break;
					}
					obj2 = null;
					goto IL_0824;
				case 0:
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_058d;
				case 49:
					if (num4 < _itemCalendarIConditions.Count)
					{
						num = 31;
						break;
					}
					goto IL_011f;
				case 36:
					num3 = 0;
					goto IL_0832;
				case 41:
					if (_shouldShowList)
					{
						num = 17;
						break;
					}
					goto IL_011f;
				case 39:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					_expandedEliminateH = LayoutUtility.GetPreferredHeight((RectTransform)(rectTransform));
					goto IL_044a;
				case 42:
					{
						num2 = 0;
						goto IL_0840;
					}
					IL_044a:
					num = 23;
					break;
					IL_0840:
					num6 = num2;
					num = 14;
					break;
					IL_0832:
					num7 = num3;
					num = 26;
					break;
					IL_0816:
					obj = obj3;
					num = 46;
					break;
					IL_011f:
					num = 47;
					break;
					IL_0233:
					num = 24;
					break;
					IL_0561:
					num = 6;
					break;
					IL_0103:
					num = 8;
					break;
					IL_05cc:
					num = 12;
					break;
					IL_06e7:
					num = 30;
					break;
					IL_02de:
					num = 20;
					break;
					IL_0824:
					obj4 = obj2;
					num = 16;
					break;
					IL_00f7:
					num = 49;
					break;
					IL_058d:
					num = 27;
					break;
					IL_07d9:
					num = 41;
					break;
					IL_080a:
					num = 40;
					break;
				}
			}
		}

		private void ApplyWrapGuard(float p)
		{
			int num = 10;
			Item_CalendarICondition item_CalendarICondition2 = default;
			bool flag = default;
			LayoutElement layoutElement6 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			LayoutElement layoutElement4 = default;
			LayoutElement layoutElement2 = default;
			float num6 = default;
			LayoutElement layoutElement = default;
			float num3 = default;
			while (true)
			{
				object obj2;
				int num8;
				LayoutElement layoutElement3;
				float num7;
				LayoutElement layoutElement5;
				float num9;
				switch (num)
				{
				case 30:
					if ((UnityEngine.Object)(_eliminateLe) != (UnityEngine.Object)(null))
					{
						num = 26;
						break;
					}
					goto IL_00ea;
				case 18:
					obj2 = ((Item_CalendarIConditionBase)(item_CalendarICondition2)).u_ComText_ConditionTextMeshProUGUI;
					goto IL_0430;
				case 12:
				{
					LayoutElement listLe = _listLe;
					if (!flag)
					{
						layoutElement6 = listLe;
						num = 7;
					}
					else
					{
						layoutElement6 = listLe;
						num = 25;
					}
					break;
				}
				case 19:
					if (_expandedEliminateH > 1913848805)
					{
						num = 30;
						break;
					}
					return;
				case 2:
					num8 = 1;
					goto IL_03da;
				case 11:
					textMeshProUGUI = (TextMeshProUGUI)obj;
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_01f1;
				case 16:
					num4 = num5;
					if (num4 == _wrapGuardState)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					num2 = 0;
					goto IL_0163;
				case 17:
					if ((UnityEngine.Object)(_textEliminate) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 9:
					if (num2 >= _itemCalendarIConditions.Count)
					{
						goto IL_036f;
					}
					num = 21;
					break;
				case 14:
					obj2 = null;
					goto IL_0430;
				case 13:
					layoutElement3 = layoutElement4;
					num7 = _expandedEliminateH;
					goto IL_045a;
				case 25:
					layoutElement5 = layoutElement6;
					num9 = 943836882;
					goto IL_0404;
				case 27:
					((TMP_Text)(_textEliminate)).enableWordWrapping = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 6:
					if (_itemCalendarIConditions != null)
					{
						num = 4;
						break;
					}
					goto IL_036f;
				case 26:
				{
					LayoutElement eliminateLe = _eliminateLe;
					if (!flag)
					{
						layoutElement4 = eliminateLe;
						num = 13;
					}
					else
					{
						layoutElement4 = eliminateLe;
						num = 5;
					}
					break;
				}
				case 20:
					num8 = 0;
					goto IL_03da;
				case 7:
					layoutElement5 = layoutElement6;
					num9 = _expandedListH;
					goto IL_0404;
				case 8:
					if (((TMP_Text)(_textEliminate)).enableWordWrapping != flag)
					{
						num = 27;
						break;
					}
					return;
				default:
					if (_expandedListH <= 1913848805)
					{
						num = 15;
						break;
					}
					goto IL_0327;
				case 3:
					_wrapGuardState = num4;
					flag = num4 == (1);
					if (_expandedListH > 1913848805)
					{
						num = 29;
						break;
					}
					goto IL_036f;
				case 22:
					if (((TMP_Text)(textMeshProUGUI)).enableWordWrapping != flag)
					{
						num = 24;
						break;
					}
					goto IL_01f1;
				case 5:
					layoutElement3 = layoutElement4;
					num7 = 943836882;
					goto IL_045a;
				case 28:
					((LayoutElement)(layoutElement2)).minHeight = (num6);
					goto IL_0268;
				case 21:
				{
					Item_CalendarICondition item_CalendarICondition = _itemCalendarIConditions[num2];
					if (item_CalendarICondition == null)
					{
						item_CalendarICondition2 = item_CalendarICondition;
						num = 14;
					}
					else
					{
						item_CalendarICondition2 = item_CalendarICondition;
						num = 18;
					}
					break;
				}
				case 15:
					if (_expandedEliminateH <= 1913848805)
					{
						return;
					}
					goto IL_0327;
				case 29:
					if ((UnityEngine.Object)(_listLe) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0268;
				case 24:
					((TMP_Text)(textMeshProUGUI)).enableWordWrapping = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_01f1;
				case 0:
					((LayoutElement)(layoutElement)).minHeight = (num3);
					goto IL_00ea;
				case 23:
					num2 += 1;
					goto IL_0163;
				case 1:
					{
						num = ((!(p >= 1908845755)) ? 20 : 2);
						break;
					}
					IL_0163:
					num = 9;
					break;
					IL_00ea:
					num = 17;
					break;
					IL_0268:
					num = 6;
					break;
					IL_01f1:
					num = 23;
					break;
					IL_0327:
					num = 1;
					break;
					IL_03da:
					num5 = num8;
					num = 16;
					break;
					IL_0430:
					obj = obj2;
					num = 11;
					break;
					IL_0404:
					num6 = num9;
					layoutElement2 = layoutElement5;
					num = 28;
					break;
					IL_045a:
					num3 = num7;
					layoutElement = layoutElement3;
					num = 0;
					break;
					IL_036f:
					num = 19;
					break;
				}
			}
		}

		private static void SetLayoutWidth(LayoutElement le, float w)
		{
						goto __obf_state_896_default;
			__obf_state_896_default:
				if ((UnityEngine.Object)(le) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_896_0;
			__obf_state_896_0:
				if (!Mathf.Approximately((((LayoutElement)(le)).preferredWidth), (w)))
				{
					goto __obf_state_896_1;
				}
				return;
			__obf_state_896_1:
				((LayoutElement)(le)).preferredWidth = (w);
				return;


		}

		private static void SetSizeDeltaX(RectTransform rt, float w)
		{
			Vector2 vector = default;
						goto __obf_state_897_default;
			__obf_state_897_0:
				((RectTransform)(rt)).sizeDelta = (new Vector2(w, vector.y));
				return;
			__obf_state_897_2:
				w = Mathf.Max((1913848805), (w));
				vector = ((RectTransform)(rt)).sizeDelta;
				if (!Mathf.Approximately((vector.x), (w)))
				{
					goto __obf_state_897_0;
				}
				return;
			__obf_state_897_default:
				if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_897_2;


		}

		private static void ApplyExpandChildWidth(LayoutElement le, float w)
		{
						goto __obf_state_898_default;
			__obf_state_898_2:
				((LayoutElement)(le)).minWidth = (w);
				return;
			__obf_state_898_4:
				((LayoutElement)(le)).preferredWidth = (w);
				goto IL_0071;
			__obf_state_898_0:
				if (!Mathf.Approximately((((LayoutElement)(le)).minWidth), (w)))
				{
					goto __obf_state_898_2;
				}
				return;
			__obf_state_898_3:
				if (!Mathf.Approximately((((LayoutElement)(le)).preferredWidth), (w)))
				{
					goto __obf_state_898_4;
				}
				goto IL_0071;
			__obf_state_898_default:
				{
					if ((UnityEngine.Object)(le) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_898_3;
				}
			IL_0071:
				goto __obf_state_898_0;


		}

		private void RebuildCardLayout()
		{
			RectTransform ownerRectTransform = default;
						goto __obf_state_899_default;
			__obf_state_899_1:
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((CalendarItemBase)(this)).u_ComCardRectTransform));
				return;
			__obf_state_899_2:
				if ((UnityEngine.Object)(((CalendarItemBase)(this)).u_ComCardRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_899_1;
				}
				return;
			__obf_state_899_default:
				ownerRectTransform = OwnerRectTransform;
				if ((UnityEngine.Object)(ownerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_899_0;
				}
				goto IL_0057;
			__obf_state_899_0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_899_2;


		}

		public void SetExpandDeferred(bool deferred)
		{
		}

		public void RequestExpand()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isCenter)
					{
						break;
					}
					return;
				case 1:
					((CalendarItem)(this)).AnimateTo((1908845755));
					return;
				}
				num = 1;
			}
		}

		public void SnapCollapseRootImmediate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_p <= 269102542)
					{
						return;
					}
					break;
				case 0:
					((CalendarItem)(this)).KillTTween();
					((CalendarItem)(this)).SetTImmediate((1913848805));
					return;
				}
				num = 0;
			}
		}

		private void SetExpandContentActive(bool active)
		{
			int num = 10;
			GameObject gameObject3 = default;
			int num8 = default;
			GameObject gameObject8 = default;
			int num13 = default;
			GameObject gameObject6 = default;
			int num4 = default;
			int num7 = default;
			int num6 = default;
			int num2 = default;
			GameObject gameObject2 = default;
			int num10 = default;
			int num11 = default;
			while (true)
			{
				GameObject gameObject5;
				int num12;
				int num3;
				int num5;
				int num14;
				int num15;
				GameObject gameObject4;
				int num9;
				switch (num)
				{
				case 9:
					((GameObject)(gameObject3)).SetActive((((byte)num8)) != 0);
					goto IL_0141;
				case 2:
					((GameObject)(gameObject8)).SetActive((((byte)num13)) != 0);
					return;
				case 1:
					gameObject5 = gameObject6;
					num12 = 0;
					goto IL_0259;
				case 15:
				{
					bool flag2 = ((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup)).gameObject)).activeSelf;
					if (active)
					{
						num4 = (flag2 ? 1 : 0);
						num = 4;
					}
					else
					{
						num4 = (flag2 ? 1 : 0);
						num = 13;
					}
					break;
				}
				case 13:
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0230;
				case 14:
					if (num7 != num6)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					num14 = num2;
					num15 = (_shouldShowList ? 1 : 0);
					goto IL_01e0;
				case 5:
					num14 = num2;
					num15 = 0;
					goto IL_01e0;
				case 7:
				{
					GameObject gameObject7 = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComEliminateCanvasGroup)).gameObject;
					if (active)
					{
						gameObject6 = gameObject7;
						num = 8;
					}
					else
					{
						gameObject6 = gameObject7;
						num = 1;
					}
					break;
				}
				case 8:
					gameObject5 = gameObject6;
					num12 = (_shouldShowEliminate ? 1 : 0);
					goto IL_0259;
				case 11:
					gameObject4 = gameObject2;
					num9 = (_shouldShowList ? 1 : 0);
					goto IL_0207;
				case 3:
					if (num10 != num11)
					{
						num = 12;
						break;
					}
					goto IL_0141;
				case 0:
					gameObject4 = gameObject2;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0207;
				case 4:
					num3 = num4;
					num5 = (_shouldShowEliminate ? 1 : 0);
					goto IL_0230;
				case 12:
				{
					GameObject gameObject = ((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComListCanvasGroup)).gameObject;
					if (active)
					{
						gameObject2 = gameObject;
						num = 11;
					}
					else
					{
						gameObject2 = gameObject;
						num = 0;
					}
					break;
				}
				default:
					{
						bool flag = ((GameObject)(((UnityEngine.Component)(((CalendarItemBase)(this)).u_ComListCanvasGroup)).gameObject)).activeSelf;
						if (active)
						{
							num2 = (flag ? 1 : 0);
							num = 6;
						}
						else
						{
							num2 = (flag ? 1 : 0);
							num = 5;
						}
						break;
					}
					IL_0230:
					num6 = num5;
					num7 = num3;
					num = 14;
					break;
					IL_0141:
					num = 15;
					break;
					IL_0207:
					num8 = num9;
					gameObject3 = gameObject4;
					num = 9;
					break;
					IL_0259:
					num13 = num12;
					gameObject8 = gameObject5;
					num = 2;
					break;
					IL_01e0:
					num11 = num15;
					num10 = num14;
					num = 3;
					break;
				}
			}
		}

		private static void SetSideMarkActive(LayoutElement mark, bool active)
		{
						goto __obf_state_900_default;
			__obf_state_900_0:
				((GameObject)(((UnityEngine.Component)(mark)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_900_2:
				if (((GameObject)(((UnityEngine.Component)(mark)).gameObject)).activeSelf != active)
				{
					goto __obf_state_900_0;
				}
				return;
			__obf_state_900_default:
				if ((UnityEngine.Object)(mark) != (UnityEngine.Object)(null))
				{
					goto __obf_state_900_2;
				}
				return;


		}

		private unsafe void ApplyTodayMarkVariant(in ViewContext ctx)
		{
			int num = 11;
			RectTransform rectTransform19 = default;
			RectTransform rectTransform15 = default;
			RectTransform rectTransform11 = default;
			int num7 = default;
			bool flag = default;
			RectTransform rectTransform5 = default;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform10 = default;
			RectTransform rectTransform17 = default;
			int num10 = default;
			RectTransform rectTransform8 = default;
			int num6 = default;
			RectTransform rectTransform6 = default;
			int num5 = default;
			RectTransform rectTransform = default;
			int num2 = default;
			while (true)
			{
				RectTransform rectTransform13;
				int num8;
				RectTransform rectTransform16;
				int num9;
				RectTransform rectTransform12;
				RectTransform rectTransform2;
				int num3;
				RectTransform rectTransform20;
				int num11;
				RectTransform rectTransform4;
				int num4;
				switch (num)
				{
				case 13:
					rectTransform13 = rectTransform19;
					num8 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle ? 1 : 0);
					goto IL_0249;
				case 7:
					rectTransform16 = rectTransform15;
					num9 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle ? 1 : 0);
					goto IL_02d1;
				case 2:
					rectTransform16 = rectTransform15;
					num9 = 0;
					goto IL_02d1;
				case 5:
					CalendarItem.SetGoActive((UnityEngine.Component)(rectTransform11), (((byte)num7)) != 0);
					rectTransform12 = ((CalendarItemBase)(this)).u_ComTodayMark_StoryRectTransform;
					if (flag)
					{
						rectTransform5 = rectTransform12;
						num = 4;
						break;
					}
					goto IL_0272;
				case 3:
					rectTransform2 = rectTransform3;
					num3 = (((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsMatchDay ? 1 : 0);
					goto IL_02a8;
				case 6:
					rectTransform20 = rectTransform10;
					num11 = 0;
					goto IL_0221;
				case 4:
					rectTransform12 = rectTransform5;
					if (!((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsMatchDay)
					{
						rectTransform5 = rectTransform12;
						num = 14;
						break;
					}
					goto IL_0272;
				case 10:
					rectTransform13 = rectTransform19;
					num8 = 0;
					goto IL_0249;
				case 9:
					rectTransform20 = rectTransform10;
					num11 = (((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0221;
				case 16:
				{
					CalendarItem.SetGoActive((UnityEngine.Component)(rectTransform17), (((byte)num10)) != 0);
					RectTransform rectTransform18 = ((CalendarItemBase)(this)).u_ComTodayMark_HolidayRectTransform;
					if (!flag)
					{
						rectTransform19 = rectTransform18;
						num = 13;
					}
					else
					{
						rectTransform19 = rectTransform18;
						num = 10;
					}
					break;
				}
				case 12:
					rectTransform4 = rectTransform5;
					num4 = 0;
					goto IL_027f;
				case 0:
				{
					CalendarItem.SetGoActive((UnityEngine.Component)(rectTransform8), (((byte)num6)) != 0);
					RectTransform rectTransform14 = ((CalendarItemBase)(this)).u_ComTodayMark_Holiday_StoryRectTransform;
					if (flag)
					{
						rectTransform15 = rectTransform14;
						num = 7;
					}
					else
					{
						rectTransform15 = rectTransform14;
						num = 2;
					}
					break;
				}
				default:
				{
					flag = ((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsGirlGroup;
					RectTransform rectTransform9 = ((CalendarItemBase)(this)).u_ComTodayMark_NormalRectTransform;
					if (!flag)
					{
						rectTransform10 = rectTransform9;
						num = 9;
					}
					else
					{
						rectTransform10 = rectTransform9;
						num = 6;
					}
					break;
				}
				case 8:
				{
					CalendarItem.SetGoActive((UnityEngine.Component)(rectTransform6), (((byte)num5)) != 0);
					RectTransform rectTransform7 = ((CalendarItemBase)(this)).u_ComTodayMark_Match_StoryRectTransform;
					if (flag)
					{
						rectTransform3 = rectTransform7;
						num = 3;
					}
					else
					{
						rectTransform3 = rectTransform7;
						num = 1;
					}
					break;
				}
				case 14:
					rectTransform4 = rectTransform5;
					num4 = (((((CalendarItem.ViewContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ctx)))->IsHolidayStyle ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_027f;
				case 1:
					rectTransform2 = rectTransform3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a8;
				case 15:
					{
						CalendarItem.SetGoActive((UnityEngine.Component)(rectTransform), (((byte)num2)) != 0);
						return;
					}
					IL_02a8:
					num6 = num3;
					rectTransform8 = rectTransform2;
					num = 0;
					break;
					IL_0249:
					num7 = num8;
					rectTransform11 = rectTransform13;
					num = 5;
					break;
					IL_0272:
					rectTransform5 = rectTransform12;
					num = 12;
					break;
					IL_027f:
					num5 = num4;
					rectTransform6 = rectTransform4;
					num = 8;
					break;
					IL_02d1:
					num2 = num9;
					rectTransform = rectTransform16;
					num = 15;
					break;
					IL_0221:
					num10 = num11;
					rectTransform17 = rectTransform20;
					num = 16;
					break;
				}
			}
		}

		private static void SetGoActive(UnityEngine.Component comp, bool active)
		{
						goto __obf_state_901_default;
			__obf_state_901_1:
				if (((GameObject)(((UnityEngine.Component)(comp)).gameObject)).activeSelf != active)
				{
					goto __obf_state_901_0;
				}
				return;
			__obf_state_901_0:
				((GameObject)(((UnityEngine.Component)(comp)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_901_default:
				if ((UnityEngine.Object)(comp) != (UnityEngine.Object)(null))
				{
					goto __obf_state_901_1;
				}
				return;


		}

		private static void SetCanvasAlpha(CanvasGroup cg, float a)
		{
						goto __obf_state_902_default;
			__obf_state_902_2:
				a = Mathf.Clamp01((a));
				if (!Mathf.Approximately((((CanvasGroup)(cg)).alpha), (a)))
				{
					goto __obf_state_902_0;
				}
				return;
			__obf_state_902_default:
				if ((UnityEngine.Object)(cg) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_902_2;
			__obf_state_902_0:
				((CanvasGroup)(cg)).alpha = (a);
				return;


		}

		private void SetDateColor(Color c)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graphic)(textMeshProUGUI)).color = (c);
					return;
				case 0:
					if ((((Graphic)(textMeshProUGUI)).color) != (c))
					{
						num = 1;
						continue;
					}
					return;
				}
				textMeshProUGUI = ((CalendarItemBase)(this)).u_ComText_LeftDayTextMeshProUGUI;
				if ((UnityEngine.Object)(textMeshProUGUI) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		private static float InvLerp(float a, float b, float v)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(v >= b))
					{
						return 1913848805;
					}
					return 1908845755;
				default:
					num = (Mathf.Approximately((a), (b)) ? 2 : 1);
					break;
				case 1:
					return Mathf.Clamp01((ExprUtility.Subtract((v), (a)) / ExprUtility.Subtract((b), (a))));
				}
			}
		}

		private void KillTTween()
		{
			int num = 2;
			Tweener tweener = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((Tween)(tweener)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 1:
					_tTween = null;
					return;
				}
				Tweener tTween = _tTween;
				if (tTween == null)
				{
					tweener = tTween;
					num = 0;
				}
				else
				{
					tweener = tTween;
					num = 3;
				}
			}
		}

		private string GetMonthEnglish(int dateNumber)
		{
			switch (0)
			{
			default:
			{
				int num = ((CalendarItem)(this)).GetMonth((dateNumber));
				return (num - (1)) switch
				{
					8 => "September", 
					1 => "February", 
					7 => "August", 
					0 => "January", 
					6 => "July", 
					10 => "November", 
					9 => "October", 
					4 => "May", 
					11 => "December", 
					2 => "March", 
					5 => "June", 
					3 => "April", 
					_ => "January", 
				};
			}
			}
		}

		private int GetMonth(int dateNumber)
		{
			return dateNumber / (100) % (100);
		}

		private int GetDay(int dateNumber)
		{
			return dateNumber % (100);
		}

		private void PlayTodayLoopAnim()
		{
			((ETTask)(((UIAnimationAdapter)(((CalendarItemBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_CalendarItem_Loop_Today"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
		}

		private void StopTodayLoopAnim()
		{
			((UIAnimationAdapter)(((CalendarItemBase)(this)).u_ComUIAnimationAdapter)).Stop((string)("UI_CalendarItem_Loop_Today"));
		}
	}
}
