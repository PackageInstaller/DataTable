namespace VGame.YIUI.Common
{
	public sealed class StyleViewComponent : StyleViewComponentBase
	{
		[Flags]
		public enum StyleViewState
		{
			Normal = 0,
			ShowStyle = 2,
			SkillList = 4,
			ShowSkill = 8
		}

		public class EStateChangeEvent : UnityEvent<StyleViewState>
		{
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass56_0
		{
			public StyleViewComponent <>4__this;

			public bool bOn;

			public int configID;

			public int style;

			public bool bLock;

			internal void <ShowStyleDetail>b__0()
			{
				((StyleViewComponent)(<>4__this)).ShowStyleDetail(((bOn ? ((byte)1) : ((byte)0))) != 0, (configID), (style), ((bLock ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_0
		{
			public StyleViewComponent <>4__this;

			public int selectedSkillID;

			internal void <ShowSkillList>b__0()
			{
				((StyleViewComponent)(<>4__this)).ShowSkillList((selectedSkillID));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass63_0
		{
			public StyleViewComponent <>4__this;

			public CNumericSkill conf;

			internal void <OnSkillListItemClicked>b__0()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((StyleViewComponent)(<>4__this)).OnSkillListItemClicked((CNumericSkill)(conf));
						return;
					default:
						num = (<>4__this.state.HasFlag((StyleViewState)ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 1);
						break;
					case 1:
						((StyleViewComponent)(<>4__this)).ShowSkillList((((CNumericSkill)(conf)).Id));
						return;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StyleViewComponent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StyleViewComponent CS$<>8__locals12 = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 15, 
						3 => 5, 
						2 => 11, 
						1 => 22, 
						_ => 8, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						default:
							num2 = (((StyleViewComponent)(CS$<>8__locals12)).IsPopupClosing ? 17 : 6);
							break;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03be;
						case 17:
							CS$<>8__locals12.pendingPopupClick = () =>
							{
								((ETTask)(((StyleViewComponent)(CS$<>8__locals12)).Close())).Coroutine();
							};
							goto end_IL_0034;
						case 21:
							eTTask = ((ETTask)(((StyleViewComponent)(CS$<>8__locals12)).CloseSkillDetail((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_03f1;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 12:
							num2 = (CS$<>8__locals12.state.HasFlag((StyleViewState)2) ? 18 : 19);
							break;
						case 10:
							eTTask = ((ETTask)(((StyleViewComponent)(CS$<>8__locals12)).CloseDoublePopups())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								break;
							}
							goto IL_03be;
						case 14:
							if (CS$<>8__locals12.state.HasFlag((StyleViewState)(4)))
							{
								num2 = 10;
								break;
							}
							goto IL_02d7;
						case 18:
							eTTask = ((ETTask)(((StyleViewComponent)(CS$<>8__locals12)).CloseStyleDetail((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_02b3;
						case 0:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 6:
							if (CS$<>8__locals12.state.HasFlag((StyleViewState)8))
							{
								num2 = 14;
								break;
							}
							goto IL_02d7;
						case 3:
							num2 = ((!CS$<>8__locals12.state.HasFlag((StyleViewState)8)) ? 12 : 21);
							break;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f1;
						case 19:
							if (CS$<>8__locals12.state.HasFlag((StyleViewState)(4)))
							{
								num2 = 16;
								break;
							}
							goto end_IL_0034;
						case 16:
							eTTask = ((ETTask)(((StyleViewComponent)(CS$<>8__locals12)).CloseSkillList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_00f2;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02b3;
							}
							IL_00f2:
							num2 = 13;
							break;
							IL_03f1:
							num2 = 9;
							break;
							IL_02b3:
							num2 = 1;
							break;
							IL_02d7:
							num2 = 3;
							break;
							IL_03be:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0034:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnime>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StyleViewComponent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StyleViewComponent styleViewComponent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							styleViewComponent.pendingPopupClick = null;
							eTTask = ((ETTask)(((UIBase)(styleViewComponent)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0062:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePopup>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask animation;

			public StyleViewComponent <>4__this;

			public StyleViewState popup;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StyleViewComponent styleViewComponent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 11);
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (animation != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_011d;
						case 1:
							if (animation != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 8:
							((StyleViewComponent)(styleViewComponent)).RemoveState((StyleViewComponent.StyleViewState)((int)popup));
							if (popup == (StyleViewState)(4))
							{
								num2 = 7;
								continue;
							}
							goto IL_0145;
						case 4:
							styleViewComponent.closingPopupCount += ExprUtility.Xor((-2097817526), (-2097817525));
							eTTask = ((ETTask)(animation)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01b3;
						case 7:
							((Group_StyleSkillList)(((StyleViewComponentBase)(styleViewComponent)).u_UIGroup_StyleSkillList)).SetSelectedSkill((-1));
							goto IL_0145;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							action();
							break;
						case 10:
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b3;
						case 2:
						{
							System.Action pendingPopupClick = styleViewComponent.pendingPopupClick;
							styleViewComponent.pendingPopupClick = null;
							if (pendingPopupClick == null)
							{
								action = pendingPopupClick;
								num2 = 10;
							}
							else
							{
								action = pendingPopupClick;
								num2 = 6;
							}
							continue;
						}
						case 0:
							if ((styleViewComponent.closingPopupCount = ExprUtility.Subtract((styleViewComponent.closingPopupCount), (1))) == 0)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								goto IL_011d;
							}
							IL_0145:
							num2 = 1;
							continue;
							IL_011d:
							num2 = 8;
							continue;
							IL_01b3:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private int vType;

		private List<int> styleList = new List<int>();

		private int curStyle;

		private int? previewStyle;

		private StyleViewState state;

		private int curWillpower;

		private VGame.Battle.Model.TeamExtraBuildData extraBuildData;

		private bool forceUnlockAll;

		private List<int> limitUnlockStyleIds;

		private int curDetailStyle = -1;

		private bool curDetailLocked;

		private int curDetailSkillID = -1;

		private int closingPopupCount;

		private System.Action pendingPopupClick;

		private TeamSaveData teamSaveData;

		private Action<int, int> onStyleChanged;

		private const int Play_ui_batttle_common_tab_switch_midle = 30054;

		private const int Play_ui_battle_common_select_middle = 30052;

		private const int Play_ui_battle_common_select_small = 30061;

		[SerializeField]
		private EStateChangeEvent m_OnStateChange = new EStateChangeEvent();

		private bool isLeft;

		private StyleViewType viewType;

		private Button closeButton;

		public bool bShowDetail;

		private int _addWillpower;

		private int DisplayStyle
		{
			get
			{
				int num = 0;
				int? num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return curStyle;
					case 1:
						return num2.GetValueOrDefault();
					}
					num2 = previewStyle;
					num = (num2.HasValue ? 1 : 2);
				}
			}
		}

		private bool IsPopupClosing => closingPopupCount > 0;

		private bool bInBattle
		{
			get
			{
								goto __obf_state_1324_default;
				__obf_state_1324_1:
					return viewType == (StyleViewType)3;
				__obf_state_1324_default:
					if (viewType != StyleViewType.BattlePrepare)
					{
						goto __obf_state_1324_3;
					}
					goto IL_002c;
				__obf_state_1324_3:
					if (viewType != (StyleViewType)(1))
					{
						goto __obf_state_1324_1;
					}
					goto IL_002c;
				__obf_state_1324_0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_002c:
					goto __obf_state_1324_0;


			}
		}

		public EStateChangeEvent OnStateChange
		{
			get
			{
				return m_OnStateChange;
			}
			set
			{
				m_OnStateChange = value;
			}
		}

		protected override void Initialize()
		{
			((UIBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Btn_Battle_CommonBig)(((Pnl_StyleDetailBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).u_UIBtn_Battle_CommonBig)).SetOnClick((System.Action)(new System.Action(ActivateStyle)));
			((UIBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).SetActive((((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CloseStyleViewComponentPop>)(new Action<Evt_UI_CloseStyleViewComponentPop>(OnCharacterDetailsSwitchView)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((UIBase)(this)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
		}

		protected override void OnDisable()
		{
			pendingPopupClick = null;
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CloseStyleViewComponentPop>)(new Action<Evt_UI_CloseStyleViewComponentPop>(OnCharacterDetailsSwitchView)));
		}

		public void InitSetting(bool isLeft, StyleViewType type = StyleViewType.BattlePrepare, Button closeButton = null, Action<int, int> onStyleChanged = null)
		{
			int num = 10;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					((GameObject)(((UnityEngine.Component)(((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UIBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).SetActive((((byte)(0))) != 0);
					((UIStateBinder)(((Group_StyleSkillListBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).u_ComColors)).ApplyState((3));
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(0));
					rectTransform = ((UnityEngine.Component)(this.closeButton)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 7:
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(-1826365787, 184897054));
					return;
				case 4:
					this.onStyleChanged = onStyleChanged;
					((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).InitPos(((isLeft ? ((byte)1) : ((byte)0))) != 0);
					num = type switch
					{
						StyleViewType.CharacterDetail => 3, 
						StyleViewType.BoardEditor => 9, 
						StyleViewType.BattlePrepare => 2, 
						StyleViewType.CultivationSchedule => 5, 
						StyleViewType.PVPSelect => 8, 
						_ => 1, 
					};
					break;
				case 1:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((1));
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 3:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((0));
					((GameObject)(((UnityEngine.Component)(((StyleViewComponentBase)(this)).u_ComImg_BgProceduralImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(0));
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					this.isLeft = isLeft;
					viewType = type;
					this.closeButton = closeButton;
					if ((UnityEngine.Object)(this.closeButton) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0148;
				case 2:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((1));
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(2));
					return;
				case 8:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((1));
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(2));
					if ((UnityEngine.Object)(((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 9:
					((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState((2));
					((Group_StyleSkillCardBase)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard)).ApplyStateType((Group_StyleSkillCardBase.EType)(1));
					return;
				case 0:
					{
						this.closeButton = ((StyleViewComponentBase)(this)).u_ComCloseButton;
						goto IL_0148;
					}
					IL_0148:
					num = 4;
					break;
				}
			}
		}

		public void SetData(int configId, TeamSaveData teamSaveData = null, VGame.Battle.Model.TeamExtraBuildData extraData = null, int willpower = int.MaxValue, int addWillpower = 0, bool forceUnlockAll = false, IList<int> limitUnlockStyles = null)
		{
			int num = 3;
			List<int> value = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((styleList.Count <= 0) ? 5 : 8);
					break;
				case 2:
					styleList.AddRange(value);
					goto IL_005d;
				case 8:
					((StyleViewComponent)(this)).SetCurStyle((styleList[0]));
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_010b;
				case 5:
					Log.Warning((string)(ZString.Format((string)("SetData: styleList is empty,vType: {vType}暂未配置"), (vType))));
					return;
				case 10:
				{
					vType = configId;
					curWillpower = willpower;
					_addWillpower = addWillpower;
					this.teamSaveData = teamSaveData;
					extraBuildData = extraData;
					this.forceUnlockAll = forceUnlockAll;
					((StyleViewComponent)(this)).SetLimitUnlockStyles((IList<int>)(limitUnlockStyles));
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					styleList.Clear();
					if (((TeamPresetComponent)(teamPresetComponent)).styleList.TryGetValue(vType, out value))
					{
						num = 2;
						break;
					}
					goto IL_005d;
				}
				case 9:
					if ((UnityEngine.Object)(((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_010b;
				default:
					pendingPopupClick = null;
					if (viewType == (StyleViewType)3)
					{
						num = 9;
						break;
					}
					goto IL_010b;
				case 6:
					((StyleViewComponent)(this)).CloseSkillPopupsImmediate();
					goto IL_01df;
				case 1:
					((Group_StyleSkillList)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).SetSelectedSkill((-1));
					previewStyle = null;
					state = (StyleViewState)(0);
					((StyleViewComponent)(this)).CheckState();
					if (viewType == (StyleViewType)3)
					{
						num = 6;
						break;
					}
					goto IL_01df;
				case 0:
					{
						((StyleViewComponent)(this)).SetCurStyle((((StyleViewComponent)(this)).ResolveOpenStyle((configId))));
						return;
					}
					IL_01df:
					num = 10;
					break;
					IL_005d:
					num = ((teamSaveData != null) ? 0 : 7);
					break;
					IL_010b:
					num = 1;
					break;
				}
			}
		}

		private unsafe int ResolveOpenStyle(int configId)
		{
			CCharacter cCharacter = default;
			int result = default;
						goto __obf_state_1325_default;
			__obf_state_1325_4:
				return ((VGame.Battle.Model.TeamExtraBuildData)(extraBuildData)).GetFirstUnlockedStyleId(((int)((CCharacter)(cCharacter)).IpId), (configId));
			__obf_state_1325_3:
				if (extraBuildData != null)
				{
					goto __obf_state_1325_4;
				}
				goto IL_002e;
			__obf_state_1325_1:
				if (((TeamSaveData)(teamSaveData)).TryGetCharacterStoredStyle((configId), (teamSaveData.selectBoardIdx), out result))
				{
					return result;
				}
				goto IL_0036;
			__obf_state_1325_default:
				if (teamSaveData != null)
				{
					goto __obf_state_1325_1;
				}
				goto IL_0036;
			__obf_state_1325_5:
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configId));
				if (cCharacter != null)
				{
					goto __obf_state_1325_3;
				}
				goto IL_002e;
			__obf_state_1325_2:
				{
					return 0;
				}
			IL_002e:
				goto __obf_state_1325_2;
			IL_0036:
				goto __obf_state_1325_5;


		}

		[AsyncStateMachine(typeof(<CloseAnime>d__44))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetForceUnlockAll(bool unlockAll)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (forceUnlockAll == unlockAll)
					{
						return;
					}
					break;
				case 0:
					forceUnlockAll = unlockAll;
					((StyleViewComponent)(this)).Refresh();
					return;
				}
				num = 0;
			}
		}

		public void RefreshWillpower(int willpower)
		{
			curWillpower = willpower;
			((Group_StyleSkillList)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).SetData((vType), (((StyleViewComponent)(this)).DisplayStyle), (curWillpower), (Action<int>)(new Action<int>(ShowSkillList)), (_addWillpower), (((viewType == (StyleViewType)(4)) ? ((byte)1) : ((byte)0))) != 0, ((((((StyleViewComponent)(this)).bInBattle ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetCurStyle(int styleID)
		{
			CCharacterStyle cCharacterStyle = default;
						goto __obf_state_1326_default;
			__obf_state_1326_default:
				curStyle = styleID;
				cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((vType), (curStyle));
				if (cCharacterStyle != null)
				{
					goto __obf_state_1326_1;
				}
				goto IL_0022;
			__obf_state_1326_1:
				((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).SetTag((EStyleTag)((int)((CCharacterStyle)(cCharacterStyle)).Tag));
				((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).SetTag((EStyleTag)((int)((CCharacterStyle)(cCharacterStyle)).Tag));
				goto IL_0022;
			__obf_state_1326_0:
				{
					((StyleViewComponent)(this)).Refresh();
					return;
				}
			IL_0022:
				goto __obf_state_1326_0;


		}

		private void Refresh()
		{
			StyleViewComponent styleViewComponent2 = default;
			int num16 = default;
			int num14 = default;
			Action<bool, int, int, bool> action3 = default;
			int num12 = default;
			List<bool> list6 = default;
			int num10 = default;
			List<int> list4 = default;
			int num8 = default;
			Group_StyleSkillCard group_StyleSkillCard3 = default;
			StyleViewComponent styleViewComponent = default;
			Group_StyleSkillCard group_StyleSkillCard = default;
			int num2 = default;
			List<int> list = default;
			int num3 = default;
			List<bool> list2 = default;
			int num4 = default;
			Action<bool, int, int, bool> action = default;
			int num5 = default;
			int? num6 = default;
			while (true)
			{
				StyleViewComponent styleViewComponent3;
				int num17;
				Group_StyleSkillCard group_StyleSkillCard2;
				int num7;
				List<int> list3;
				int num9;
				List<bool> list5;
				int num11;
				Action<bool, int, int, bool> action2;
				int num13;
				int? num15;
				switch (num)
				{
				case 0:
				{
					styleViewComponent2.bShowDetail = (byte)num16 != 0;
					Group_StyleSkillCard group_StyleSkillCard4 = ((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard;
					int num18 = vType;
					List<int> list7 = styleList;
					int num19 = curStyle;
					List<bool> list8 = ((StyleViewComponent)(this)).BuildIsUnlockList();
					bool flag = bShowDetail;
					Action<bool, int, int, bool> action4 = ShowStyleDetail;
					bool flag2 = (((StyleViewComponent)(this)).bInBattle ? 1 : 0) == 0;
					if (!((StyleViewComponent)(this)).IsStyleDetailHasBtn())
					{
						num14 = (flag2 ? 1 : 0);
						action3 = action4;
						num12 = (flag ? 1 : 0);
						list6 = list8;
						num10 = num19;
						list4 = list7;
						num8 = num18;
						group_StyleSkillCard3 = group_StyleSkillCard4;
						num = 6;
					}
					else
					{
						num14 = (flag2 ? 1 : 0);
						action3 = action4;
						num12 = (flag ? 1 : 0);
						list6 = list8;
						num10 = num19;
						list4 = list7;
						num8 = num18;
						group_StyleSkillCard3 = group_StyleSkillCard4;
						num = 3;
					}
					break;
				}
				case 1:
					styleViewComponent3 = styleViewComponent;
					num17 = ((viewType == (StyleViewType)2) ? 1 : 0);
					goto IL_0128;
				case 6:
					group_StyleSkillCard2 = group_StyleSkillCard3;
					num7 = num8;
					list3 = list4;
					num9 = num10;
					list5 = list6;
					num11 = num12;
					action2 = action3;
					num13 = num14;
					num15 = null;
					goto IL_016c;
				case 2:
					styleViewComponent3 = styleViewComponent;
					num17 = 1;
					goto IL_0128;
				default:
					if (state == StyleViewState.Normal)
					{
						styleViewComponent = this;
						num = 1;
					}
					else
					{
						styleViewComponent = this;
						num = 2;
					}
					break;
				case 3:
					group_StyleSkillCard2 = group_StyleSkillCard3;
					num7 = num8;
					list3 = list4;
					num9 = num10;
					list5 = list6;
					num11 = num12;
					action2 = action3;
					num13 = num14;
					num15 = ((StyleViewComponent)(this)).DisplayStyle;
					goto IL_016c;
				case 5:
					{
						((Group_StyleSkillCard)(group_StyleSkillCard)).SetStyleList((num2), (List<int>)(list), (num3), (List<bool>)(list2), (((byte)num4)) != 0, (Action<bool, int, int, bool>)(action), (((byte)num5)) != 0, (num6), (((viewType == (StyleViewType)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0, (((viewType == (StyleViewType)2) ? ((byte)1) : ((byte)0))) != 0);
						((StyleViewComponent)(this)).RefreshWillpower((curWillpower));
						return;
					}
					IL_0128:
					num16 = num17;
					styleViewComponent2 = styleViewComponent3;
					num = 0;
					break;
					IL_016c:
					num6 = num15;
					num5 = num13;
					action = action2;
					num4 = num11;
					list2 = list5;
					num3 = num9;
					list = list3;
					num2 = num7;
					group_StyleSkillCard = group_StyleSkillCard2;
					num = 5;
					break;
				}
			}
		}

		private void SetLimitUnlockStyles(IList<int> limitUnlockStyles)
		{
			int num = ((limitUnlockStyles == null) ? 6 : 7);
			int num2 = default;
			int num3 = default;
						goto __obf_state_1327_4;
			__obf_state_1327_7:
				if (limitUnlockStyleIds == null)
				{
					goto __obf_state_1327_1;
				}
				goto IL_0044;
			__obf_state_1327_0:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_010f;
			__obf_state_1327_1:
				limitUnlockStyleIds = new List<int>(limitUnlockStyles.Count);
				goto IL_0044;
			__obf_state_1327_5:
				limitUnlockStyleIds.Clear();
				num2 = 0;
				goto IL_010f;
			__obf_state_1327_default:
				limitUnlockStyleIds = null;
				return;
			__obf_state_1327_8:
				limitUnlockStyleIds.Add(num3);
				goto IL_0080;
			__obf_state_1327_2:
				num3 = limitUnlockStyles[num2];
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1327_4;
				}
				goto IL_0080;
			__obf_state_1327_4:
				if (!limitUnlockStyleIds.Contains(num3))
				{
					goto __obf_state_1327_8;
				}
				goto IL_0080;
			__obf_state_1327_3:
				{
					if (num2 < limitUnlockStyles.Count)
					{
						goto __obf_state_1327_2;
					}
					return;
				}
			IL_010f:
				goto __obf_state_1327_3;
			IL_0044:
				goto __obf_state_1327_5;
			IL_0080:
				goto __obf_state_1327_0;


		}

		private bool IsStyleLimitedUnlock(int styleId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return limitUnlockStyleIds.Contains(styleId);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((limitUnlockStyleIds != null) ? 1 : 2);
			}
		}

		private List<bool> BuildIsUnlockList()
		{
			int num = 8;
			int num8 = default;
			List<bool> list = default;
			int num2 = default;
			int num3 = default;
			BattleCharacterData battleCharacterData = default;
			CCharacter cCharacter = default;
			int num7 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num8 = 0;
					goto IL_0252;
				case 0:
					list.Add(((StyleViewComponent)(this)).IsStyleLimitedUnlock((styleList[num2])));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_013b;
				case 1:
					if (num8 >= styleList.Count)
					{
						return list;
					}
					num = 16;
					continue;
				case 11:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_03e0;
				case 19:
					if (num3 >= styleList.Count)
					{
						return list;
					}
					num = ((battleCharacterData == null) ? 15 : 20);
					continue;
				case 2:
					num4 = (int)((CCharacter)(cCharacter)).IpId;
					goto IL_041b;
				case 20:
					list.Add(((BattleCharacterData)(battleCharacterData)).IsStyleUnlockInBattleCharacter((styleList[num3])));
					goto IL_023a;
				case 7:
					num2 = 0;
					goto IL_013b;
				case 15:
					list.Add((byte)(1) != 0);
					goto IL_023a;
				case 16:
					list.Add((byte)(1) != 0);
					num8 += 1;
					goto IL_0252;
				case 10:
					if (teamSaveData.dataSource == (ESaveDataSource)(1))
					{
						goto IL_01be;
					}
					goto IL_02c8;
				case 17:
					if (num7 >= styleList.Count)
					{
						return list;
					}
					num = 14;
					continue;
				case 22:
					num = ((extraBuildData != null) ? 3 : 5);
					continue;
				case 13:
					if (num2 < styleList.Count)
					{
						num = 0;
						continue;
					}
					return list;
				case 9:
					num6 = num5;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c1;
				case 6:
					num = ((limitUnlockStyleIds == null) ? 12 : 7);
					continue;
				case 14:
					list.Add(((VGame.Battle.Model.TeamExtraBuildData)(extraBuildData)).IsCharacterStyleUnlock((num6), (vType), (styleList[num7])));
					num7 += 1;
					goto IL_00c1;
				case 12:
					if (!forceUnlockAll)
					{
						num = 18;
						continue;
					}
					goto IL_01be;
				case 5:
					battleCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetBattleCharacterData((vType));
					num3 = 0;
					goto IL_03e0;
				case 21:
					num4 = 0;
					goto IL_041b;
				case 18:
					if (teamSaveData != null)
					{
						num = 10;
						continue;
					}
					goto IL_02c8;
				case 3:
					{
						cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((vType));
						num = ((cCharacter != null) ? 2 : 21);
						continue;
					}
					IL_023a:
					num = 11;
					continue;
					IL_041b:
					num5 = num4;
					num = 9;
					continue;
					IL_00c1:
					num = 17;
					continue;
					IL_0252:
					num = 1;
					continue;
					IL_013b:
					num = 13;
					continue;
					IL_03e0:
					num = 19;
					continue;
					IL_01be:
					num = 4;
					continue;
					IL_02c8:
					num = 22;
					continue;
				}
				list = new List<bool>(styleList.Count);
				if (viewType != (StyleViewType)(4))
				{
					num = 6;
					continue;
				}
				return list;
			}
		}

		private void CheckState()
		{
			int num = 1;
			StyleViewComponent styleViewComponent3 = default;
			StyleViewComponent styleViewComponent = default;
			int num2 = default;
			while (true)
			{
				StyleViewComponent styleViewComponent2;
				int num3;
				switch (num)
				{
				case 6:
					((GameObject)(((UnityEngine.Component)(closeButton)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0072;
				case 0:
					if (state == StyleViewState.Normal)
					{
						styleViewComponent3 = this;
						num = 3;
					}
					else
					{
						styleViewComponent3 = this;
						num = 4;
					}
					break;
				default:
					num = ((state == StyleViewState.Normal) ? 6 : 5);
					break;
				case 3:
					styleViewComponent2 = styleViewComponent3;
					num3 = ((viewType == (StyleViewType)2) ? 1 : 0);
					goto IL_0138;
				case 5:
					((UnityEventBase)(((Button)(closeButton)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(closeButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
					{
						((ETTask)(((StyleViewComponent)(this)).Close())).Coroutine();
					})));
					((GameObject)(((UnityEngine.Component)(closeButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0072;
				case 4:
					styleViewComponent2 = styleViewComponent3;
					num3 = 1;
					goto IL_0138;
				case 2:
					{
						styleViewComponent.bShowDetail = (byte)num2 != 0;
						return;
					}
					IL_0138:
					num2 = num3;
					styleViewComponent = styleViewComponent2;
					num = 2;
					break;
					IL_0072:
					num = 0;
					break;
				}
			}
		}

		private void AddState(StyleViewState state)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (this.state.HasFlag(state) ? 1 : 2);
					break;
				case 2:
					this.state |= state;
					((UnityEvent<StyleViewComponent.StyleViewState>)(m_OnStateChange)).Invoke((StyleViewComponent.StyleViewState)((int)this.state));
					((StyleViewComponent)(this)).CheckState();
					return;
				case 1:
					((StyleViewComponent)(this)).CheckState();
					return;
				}
			}
		}

		private void RemoveState(StyleViewState state)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.state.HasFlag(state))
					{
						break;
					}
					return;
				case 1:
					this.state &= (StyleViewState)ExprUtility.Not(((int)state));
					((UnityEvent<StyleViewComponent.StyleViewState>)(m_OnStateChange)).Invoke((StyleViewComponent.StyleViewState)((int)this.state));
					((StyleViewComponent)(this)).CheckState();
					return;
				}
				num = 1;
			}
		}

		private void SelectStyle(int configID, int style)
		{
			int num = 8;
			Action<int, int> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 1:
					if (!((StyleViewComponent)(this)).IsStyleLimitedUnlock((style)))
					{
						return;
					}
					goto IL_008c;
				case 7:
				{
					TeamSaveData teamSaveData = this.teamSaveData;
					int selectBoardIdx = this.teamSaveData.selectBoardIdx;
					TraceRt.ViewEnter((480530896));
					((TeamSaveData)(teamSaveData)).SetCharacterCurStyle((configID), (style), (selectBoardIdx));
					TraceRt.ViewExit();
					goto IL_0105;
				}
				default:
					if (limitUnlockStyleIds != null)
					{
						num = 1;
						break;
					}
					goto IL_008c;
				case 6:
					if (configID == vType)
					{
						num = 2;
						break;
					}
					goto IL_0081;
				case 0:
					((StyleViewComponent)(this)).SetCurStyle((style));
					if (this.teamSaveData != null)
					{
						num = 7;
						break;
					}
					goto IL_0105;
				case 2:
					if (style == curStyle)
					{
						return;
					}
					goto IL_0081;
				case 5:
				{
					Action<int, int> action2 = onStyleChanged;
					if (action2 == null)
					{
						action = action2;
						num = 3;
					}
					else
					{
						action = action2;
						num = 4;
					}
					break;
				}
				case 4:
					{
						action(configID, style);
						return;
					}
					IL_008c:
					num = 6;
					break;
					IL_0105:
					num = 5;
					break;
					IL_0081:
					num = 0;
					break;
				}
			}
		}

		private void ShowStyleDetail(bool bOn, int configID, int style, bool bLock)
		{
			int num = 3;
			<>c__DisplayClass56_0 obj = default;
			CCharacterStyle cCharacterStyle = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					previewStyle = obj.style;
					((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).SetTag((EStyleTag)((int)((CCharacterStyle)(cCharacterStyle)).Tag));
					((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).SetTag((EStyleTag)((int)((CCharacterStyle)(cCharacterStyle)).Tag));
					((StyleViewComponent)(this)).RefreshActivationButton((((obj.style == curStyle) ? ((byte)1) : ((byte)0))) != 0, ((obj.bLock ? ((byte)1) : ((byte)0))) != 0);
					((StyleViewComponent)(this)).Refresh();
					goto IL_01c2;
				case 4:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillList())).Coroutine();
					goto IL_01ac;
				case 8:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((obj.configID), (obj.style));
					if (flag)
					{
						num = 13;
						continue;
					}
					goto IL_01c2;
				case 11:
					if (state.HasFlag((StyleViewState)8))
					{
						num = 5;
						continue;
					}
					goto IL_0343;
				case 9:
					if (state.HasFlag((StyleViewState)2))
					{
						num = 1;
						continue;
					}
					goto IL_016a;
				case 1:
					if (curDetailStyle == obj.style)
					{
						num = 7;
						continue;
					}
					goto IL_016a;
				case 16:
					pendingPopupClick = obj.<ShowStyleDetail>b__0;
					return;
				case 0:
					flag = ((StyleViewComponent)(this)).IsStyleDetailHasBtn();
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto IL_01ee;
				case 12:
					((StyleViewComponent)(this)).SelectStyle((obj.configID), (obj.style));
					goto IL_01ee;
				case 15:
					if (state.HasFlag((StyleViewState)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 4;
						continue;
					}
					goto IL_01ac;
				case 7:
					((ETTask)(((StyleViewComponent)(this)).CloseStyleDetail((((byte)(1))) != 0))).Coroutine();
					return;
				case 10:
					num = (((StyleViewComponent)(this)).IsPopupClosing ? 16 : 9);
					continue;
				case 5:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(0))) != 0))).Coroutine();
					goto IL_0343;
				case 2:
					if (!obj.bLock)
					{
						num = 12;
						continue;
					}
					goto IL_01ee;
				case 14:
					if (obj.style >= 0)
					{
						num = 10;
						continue;
					}
					return;
				case 6:
					{
						((StyleViewComponent)(this)).PlaceSecondBesideFirst((RectTransform)(OwnerRectTransform), (RectTransform)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail.OwnerRectTransform));
						((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).RefreshView((CCharacterStyle)(cCharacterStyle), (string)("StyleViewComponent"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).Show();
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						curDetailStyle = obj.style;
						((StyleViewComponent)(this)).AddState((StyleViewComponent.StyleViewState)(2));
						return;
					}
					IL_01ac:
					num = 0;
					continue;
					IL_0343:
					num = 15;
					continue;
					IL_01ee:
					num = 8;
					continue;
					IL_01c2:
					num = 6;
					continue;
					IL_016a:
					num = 11;
					continue;
				}
				obj = new <>c__DisplayClass56_0();
				obj.<>4__this = this;
				obj.bOn = bOn;
				obj.configID = configID;
				obj.style = style;
				obj.bLock = bLock;
				if (obj.bOn)
				{
					num = 14;
					continue;
				}
				return;
			}
		}

		private void ActivateStyle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					if (curDetailStyle == curStyle)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					if (curDetailStyle < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!state.HasFlag((StyleViewState)2))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					num = ((!curDetailLocked) ? 5 : 1);
					break;
				case 1:
				{
					string text = Lang.GetText((300865), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((137066400));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					((StyleViewComponent)(this)).SelectStyle((vType), (curDetailStyle));
					((StyleViewComponent)(this)).RefreshActivationButton((((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void RefreshActivationButton(bool isActive, bool isLocked)
		{
			int num = 0;
			Btn_Battle_CommonBig btn_Battle_CommonBig5 = default;
			Btn_Battle_CommonBig btn_Battle_CommonBig7 = default;
			Btn_Battle_CommonBig btn_Battle_CommonBig2 = default;
			Btn_Battle_CommonBig btn_Battle_CommonBig3 = default;
			int num2 = default;
			while (true)
			{
				Btn_Battle_CommonBig btn_Battle_CommonBig4;
				Btn_Battle_CommonBig btn_Battle_CommonBig6;
				int num3;
				switch (num)
				{
				case 2:
					btn_Battle_CommonBig4 = btn_Battle_CommonBig5;
					btn_Battle_CommonBig6 = btn_Battle_CommonBig7;
					num3 = 300824;
					goto IL_0083;
				case 3:
					btn_Battle_CommonBig4 = btn_Battle_CommonBig5;
					btn_Battle_CommonBig6 = btn_Battle_CommonBig7;
					num3 = ExprUtility.Multiply((-513689309), (1292114067));
					goto IL_0083;
				case 1:
					{
						Btn_Battle_CommonBig btn_Battle_CommonBig = btn_Battle_CommonBig2;
						((Btn_Battle_CommonBig)(btn_Battle_CommonBig3)).SetText((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						((Btn_Battle_CommonBig)(btn_Battle_CommonBig)).SetGray((((byte)ExprUtility.Or((isActive ? 1 : 0), (isLocked ? 1 : 0)))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_0083:
					num2 = num3;
					btn_Battle_CommonBig3 = btn_Battle_CommonBig6;
					btn_Battle_CommonBig2 = btn_Battle_CommonBig4;
					num = 1;
					continue;
				}
				Btn_Battle_CommonBig btn_Battle_CommonBig8 = ((Pnl_StyleDetailBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).u_UIBtn_Battle_CommonBig;
				curDetailLocked = isLocked;
				if (!isActive)
				{
					btn_Battle_CommonBig7 = btn_Battle_CommonBig8;
					btn_Battle_CommonBig5 = btn_Battle_CommonBig8;
					num = 2;
				}
				else
				{
					btn_Battle_CommonBig7 = btn_Battle_CommonBig8;
					btn_Battle_CommonBig5 = btn_Battle_CommonBig8;
					num = 3;
				}
			}
		}

		private bool IsStyleDetailHasBtn()
		{
			StyleViewType styleViewType = default;
						goto __obf_state_1328_default;
			__obf_state_1328_default:
				styleViewType = viewType;
				if (styleViewType != (StyleViewType)2)
				{
					goto __obf_state_1328_3;
				}
				goto IL_0064;
			__obf_state_1328_3:
				if (styleViewType == (StyleViewType)(4))
				{
					goto IL_0064;
				}
				goto __obf_state_1328_2;
			__obf_state_1328_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1328_2:
				{
					return (byte)(1) != 0;
				}
			IL_0064:
				goto __obf_state_1328_0;


		}

		private void ShowSkillList(int selectedSkillID)
		{
			int num = 11;
			bool flag = default;
			CNumericSkill cNumericSkill = default;
			<>c__DisplayClass60_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					flag = StyleViewComponent.HasSkillDetail((CNumericSkill)(cNumericSkill));
					if (state.HasFlag((StyleViewState)(4)))
					{
						num = 7;
						break;
					}
					goto IL_00c3;
				case 2:
					if (state.HasFlag((StyleViewState)8))
					{
						num = 14;
						break;
					}
					goto IL_011c;
				default:
					obj = new <>c__DisplayClass60_0();
					obj.<>4__this = this;
					obj.selectedSkillID = selectedSkillID;
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((obj.selectedSkillID));
					if (viewType == (StyleViewType)(1))
					{
						num = 4;
						break;
					}
					goto IL_015e;
				case 4:
					if (!((StyleViewComponent)(this)).IsDisplayedStyleSkill((CNumericSkill)(cNumericSkill)))
					{
						return;
					}
					goto IL_015e;
				case 6:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillList())).Coroutine();
					return;
				case 10:
					((StyleViewComponent)(this)).ShowSkillDetail((CNumericSkill)(cNumericSkill));
					return;
				case 14:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(1))) != 0))).Coroutine();
					goto IL_011c;
				case 7:
					if (((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).CurSelectedSkillID != obj.selectedSkillID)
					{
						goto IL_00c3;
					}
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_0450;
				case 3:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(1))) != 0))).Coroutine();
					return;
				case 1:
					if (state.HasFlag((StyleViewState)8))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					((StyleViewComponent)(this)).PlaceSecondBesideFirst((RectTransform)(OwnerRectTransform), (RectTransform)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList.OwnerRectTransform));
					((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).SetData((vType), (((StyleViewComponent)(this)).DisplayStyle), (curWillpower), (obj.selectedSkillID), (((viewType == (StyleViewType)2) ? ((byte)1) : ((byte)0))) != 0, (Action<CNumericSkill>)(new Action<CNumericSkill>(OnSkillListItemClicked)), (_addWillpower), ((((((StyleViewComponent)(this)).bInBattle ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).Show();
					((StyleViewComponent)(this)).AddState((StyleViewComponent.StyleViewState)(4));
					((Group_StyleSkillList)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).SetSelectedSkill((((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).CurSelectedSkillID));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleShowSkillDetail
					{
						PopSlot = ((StyleViewComponentBase)(this)).u_UIPnl_StyleList.OwnerRectTransform
					}));
					if (flag)
					{
						num = 13;
						break;
					}
					goto IL_016a;
				case 12:
					if (curDetailSkillID != obj.selectedSkillID)
					{
						goto IL_00c3;
					}
					goto IL_0450;
				case 13:
					if (((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).CurSelectedSkillID == obj.selectedSkillID)
					{
						num = 10;
						break;
					}
					goto IL_016a;
				case 0:
					if (state.HasFlag((StyleViewState)2))
					{
						num = 15;
						break;
					}
					goto IL_0096;
				case 15:
					((ETTask)(((StyleViewComponent)(this)).CloseStyleDetail((((byte)(1))) != 0))).Coroutine();
					goto IL_0096;
				case 16:
					pendingPopupClick = obj.<ShowSkillList>b__0;
					return;
				case 9:
					{
						num = (((StyleViewComponent)(this)).IsPopupClosing ? 16 : 8);
						break;
					}
					IL_0096:
					num = 5;
					break;
					IL_015e:
					num = 9;
					break;
					IL_016a:
					num = 1;
					break;
					IL_00c3:
					if (!flag)
					{
						num = 0;
						break;
					}
					goto IL_0096;
					IL_011c:
					num = 6;
					break;
					IL_0450:
					num = 2;
					break;
				}
			}
		}

		private static bool HasSkillDetail(CNumericSkill conf)
		{
			int num;
			if (conf != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0035;
			IL_0008:
			object value = default;
			switch (num)
			{
			case 1:
				return (string.IsNullOrEmpty((string)value) ? 1 : 0) == 0;
			}
			obj = ((CNumericSkill)(conf)).VideoPath;
			goto IL_0035;
			IL_0035:
			value = obj;
			num = 1;
			goto IL_0008;
		}

		private bool IsDisplayedStyleSkill(CNumericSkill skill)
		{
			int num;
			if (skill != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CNumericSkill)(skill)).StyleID == ((StyleViewComponent)(this)).DisplayStyle;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (((CNumericSkill)(skill)).VTypeID != vType)
				{
					break;
				}
				num = 1;
			}
			goto IL_0029;
		}

		private void OnSkillListItemClicked(CNumericSkill conf)
		{
			int num = 7;
			<>c__DisplayClass63_0 obj = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass63_0();
					obj.<>4__this = this;
					obj.conf = conf;
					flag = viewType == (StyleViewType)(1);
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_00d0;
				case 6:
					if (state.HasFlag((StyleViewState)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					pendingPopupClick = obj.<OnSkillListItemClicked>b__0;
					return;
				case 3:
					if (!StyleViewComponent.HasSkillDetail((CNumericSkill)(obj.conf)))
					{
						num = 2;
						break;
					}
					goto IL_0186;
				case 0:
					((Group_StyleSkillList)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).SetSelectedSkill((((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).CurSelectedSkillID));
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_0186;
				case 1:
					num = (((StyleViewComponent)(this)).IsPopupClosing ? 4 : 0);
					break;
				case 5:
					if (!((StyleViewComponent)(this)).IsDisplayedStyleSkill((CNumericSkill)(obj.conf)))
					{
						return;
					}
					goto IL_00d0;
				case 2:
					if (!state.HasFlag((StyleViewState)8))
					{
						return;
					}
					goto IL_0186;
				case 8:
					{
						((StyleViewComponent)(this)).ShowSkillDetail((CNumericSkill)(obj.conf));
						return;
					}
					IL_00d0:
					num = 1;
					break;
					IL_0186:
					num = 8;
					break;
				}
			}
		}

		private void ShowSkillDetail(CNumericSkill conf)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (state.HasFlag((StyleViewState)(4)) ? 3 : 2);
					break;
				case 6:
					if (state.HasFlag((StyleViewState)2))
					{
						num = 8;
						break;
					}
					goto IL_0094;
				case 4:
					if (state.HasFlag((StyleViewState)8))
					{
						num = 0;
						break;
					}
					goto IL_0039;
				case 0:
					if (curDetailSkillID == ((CNumericSkill)(conf)).Id)
					{
						num = 5;
						break;
					}
					goto IL_0039;
				case 7:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(1))) != 0))).Coroutine();
					return;
				case 2:
					((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(1))) != 0))).Coroutine();
					return;
				case 3:
					((ETTask)(((StyleViewComponent)(this)).CloseDoublePopups())).Coroutine();
					return;
				default:
					num = (StyleViewComponent.HasSkillDetail((CNumericSkill)(conf)) ? 4 : 7);
					break;
				case 8:
					((ETTask)(((StyleViewComponent)(this)).CloseStyleDetail((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					goto IL_0094;
				case 1:
					{
						((StyleViewComponent)(this)).PlaceSecondBesideFirst((RectTransform)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList.OwnerRectTransform), (RectTransform)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail.OwnerRectTransform));
						((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).RefreshView((CNumericSkill)(conf), (string)("StyleViewComponent"));
						((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).Show();
						curDetailSkillID = ((CNumericSkill)(conf)).Id;
						((StyleViewComponent)(this)).AddState((StyleViewComponent.StyleViewState)(8));
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleShowSkillDetail
						{
							PopSlot = ((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail.OwnerRectTransform
						}));
						return;
					}
					IL_0039:
					num = 6;
					break;
					IL_0094:
					num = 1;
					break;
				}
			}
		}

		private ETTask CloseStyleDetail(bool waitAnim = true)
		{
			int num = 0;
			StyleViewComponent styleViewComponent3 = default;
			int num4 = default;
			StyleViewComponent styleViewComponent = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				StyleViewComponent styleViewComponent2;
				int num3;
				object obj2;
				switch (num)
				{
				case 2:
					styleViewComponent2 = styleViewComponent3;
					num3 = num4;
					obj2 = null;
					goto IL_006e;
				case 3:
					styleViewComponent2 = styleViewComponent3;
					num3 = num4;
					obj2 = ((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).Hide();
					goto IL_006e;
				case 1:
					{
						return ((StyleViewComponent)(styleViewComponent)).ClosePopup((StyleViewComponent.StyleViewState)(num2), (ETTask)(obj));
					}
					IL_006e:
					obj = obj2;
					num2 = num3;
					styleViewComponent = styleViewComponent2;
					num = 1;
					continue;
				}
				curDetailStyle = -1;
				int num5 = 2;
				if (!waitAnim)
				{
					num4 = num5;
					styleViewComponent3 = this;
					num = 2;
				}
				else
				{
					num4 = num5;
					styleViewComponent3 = this;
					num = 3;
				}
			}
		}

		private ETTask CloseSkillList()
		{
			return ((StyleViewComponent)(this)).ClosePopup((StyleViewComponent.StyleViewState)(4), (ETTask)(((Pnl_StyleList)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).Hide()));
		}

		private ETTask CloseSkillDetail(bool waitAnim = true)
		{
			int num = 2;
			StyleViewComponent styleViewComponent3 = default;
			int num4 = default;
			StyleViewComponent styleViewComponent = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				StyleViewComponent styleViewComponent2;
				int num3;
				object obj2;
				switch (num)
				{
				case 1:
					styleViewComponent2 = styleViewComponent3;
					num3 = num4;
					obj2 = null;
					goto IL_006e;
				case 3:
					styleViewComponent2 = styleViewComponent3;
					num3 = num4;
					obj2 = ((Pnl_StyleDetail)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).Hide();
					goto IL_006e;
				case 0:
					{
						return ((StyleViewComponent)(styleViewComponent)).ClosePopup((StyleViewComponent.StyleViewState)(num2), (ETTask)(obj));
					}
					IL_006e:
					obj = obj2;
					num2 = num3;
					styleViewComponent = styleViewComponent2;
					num = 0;
					continue;
				}
				curDetailSkillID = -1;
				int num5 = 8;
				if (!waitAnim)
				{
					num4 = num5;
					styleViewComponent3 = this;
					num = 1;
				}
				else
				{
					num4 = num5;
					styleViewComponent3 = this;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClosePopup>d__68))]
		private unsafe ETTask ClosePopup(StyleViewState popup, ETTask animation)
		{
			<ClosePopup>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.popup = popup;
			obj.animation = animation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe ETTask CloseDoublePopups()
		{
			switch (0)
			{
			default:
			{
				List<ETTask> list = default;
				VGame.Core.Pool.PooledObject<List<ETTask>> pooledObject = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
				try
				{
					int num = 1;
					ETTask result = default;
					while (true)
					{
						ETTask eTTask;
						switch (num)
						{
						case 3:
							eTTask = ETTaskHelper.WaitAll((List<ETTask>)(list));
							goto IL_0135;
						case 4:
							if (list.Count == 0)
							{
								eTTask = ETTask.CompletedTask;
								goto IL_0135;
							}
							num = 3;
							break;
						case 0:
							if (state.HasFlag((StyleViewState)(4)))
							{
								num = 6;
								break;
							}
							goto IL_00fe;
						case 5:
							list.Add(((StyleViewComponent)(this)).CloseSkillDetail((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
							goto IL_0114;
						default:
							if (state.HasFlag((StyleViewState)8))
							{
								num = 5;
								break;
							}
							goto IL_0114;
						case 6:
							list.Add(((StyleViewComponent)(this)).CloseSkillList());
							goto IL_00fe;
						case 2:
							{
								return result;
							}
							IL_0114:
							num = 0;
							break;
							IL_0135:
							result = eTTask;
							num = 2;
							break;
							IL_00fe:
							num = 4;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void CloseSkillPopupsImmediate()
		{
						goto __obf_state_1329_default;
			__obf_state_1329_1:
				((UIBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail)).SetActive((((byte)(0))) != 0);
				goto IL_00a2;
			__obf_state_1329_2:
				((UIBase)(((StyleViewComponentBase)(this)).u_UIPnl_StyleList)).SetActive((((byte)(0))) != 0);
				goto IL_0079;
			__obf_state_1329_default:
				pendingPopupClick = null;
				curDetailSkillID = -1;
				curDetailStyle = -1;
				if (((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail != null)
				{
					goto __obf_state_1329_1;
				}
				goto IL_00a2;
			__obf_state_1329_6:
				((Group_StyleSkillList)(((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList)).SetSelectedSkill((-1));
				goto IL_0097;
			__obf_state_1329_5:
				if (((StyleViewComponentBase)(this)).u_UIPnl_StyleList != null)
				{
					goto __obf_state_1329_2;
				}
				goto IL_0079;
			__obf_state_1329_3:
				if (((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList != null)
				{
					goto __obf_state_1329_6;
				}
				goto IL_0097;
			__obf_state_1329_4:
				{
					state = (StyleViewState)(0);
					((StyleViewComponent)(this)).CheckState();
					return;
				}
			IL_0079:
				goto __obf_state_1329_3;
			IL_0097:
				goto __obf_state_1329_4;
			IL_00a2:
				goto __obf_state_1329_5;


		}

		[AsyncStateMachine(typeof(<Close>d__71))]
		private unsafe ETTask Close()
		{
			<Close>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlaceSecondBesideFirst(GameObject first, GameObject second)
		{
						goto __obf_state_1330_default;
			__obf_state_1330_default:
				if (!(UnityEngine.Object)(first) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1330_2;
				}
				return;
			__obf_state_1330_2:
				if ((UnityEngine.Object)(second) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1330_0;
			__obf_state_1330_0:
				{
					RectTransform rectTransform = ((GameObject)(first)).transform as RectTransform;
					RectTransform rectTransform2 = ((GameObject)(second)).transform as RectTransform;
					((StyleViewComponent)(this)).PlaceSecondBesideFirst((RectTransform)(rectTransform), (RectTransform)(rectTransform2));
					return;
				}


		}

		private unsafe void PlaceSecondBesideFirst(RectTransform first, RectTransform second)
		{
			int num = 3;
			RectTransform rectTransform4 = default;
			RectTransform rectTransform6 = default;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform8 = default;
			float num4 = default;
			Vector3 vector3 = default;
			RectTransform rectTransform2 = default;
			float num2 = default;
			while (true)
			{
				RectTransform rectTransform9;
				Rect rect;
				float num5;
				RectTransform rectTransform5;
				float num3;
				switch (num)
				{
				case 2:
					rectTransform9 = rectTransform4;
					rect = ((RectTransform)(first)).rect;
					num5 = ((Rect*)((nint)(&rect)))->xMax;
					goto IL_019a;
				case 6:
					rectTransform9 = rectTransform4;
					rect = ((RectTransform)(first)).rect;
					num5 = ((Rect*)((nint)(&rect)))->xMin;
					goto IL_019a;
				case 5:
					if ((UnityEngine.Object)(second) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 0:
					rectTransform5 = rectTransform6;
					rect = ((RectTransform)(second)).rect;
					num3 = ((Rect*)((nint)(&rect)))->xMin;
					goto IL_01c6;
				case 9:
					rectTransform3 = ((Transform)(second)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 4:
				{
					RectTransform rectTransform7 = rectTransform8;
					float x3 = num4;
					rect = ((RectTransform)(first)).rect;
					vector3 = ((Transform)(rectTransform7)).TransformPoint((new Vector3(x3, ((Rect*)((nint)(&rect)))->center.y, 1913848805)));
					if (!isLeft)
					{
						rectTransform6 = second;
						num = 1;
					}
					else
					{
						rectTransform6 = second;
						num = 0;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(first) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 1:
					rectTransform5 = rectTransform6;
					rect = ((RectTransform)(second)).rect;
					num3 = ((Rect*)((nint)(&rect)))->xMax;
					goto IL_01c6;
				case 8:
					if (!isLeft)
					{
						rectTransform4 = first;
						num = 6;
					}
					else
					{
						rectTransform4 = first;
						num = 2;
					}
					break;
				case 7:
					{
						RectTransform rectTransform = rectTransform2;
						float x = num2;
						rect = ((RectTransform)(second)).rect;
						Vector3 vector = ((Transform)(rectTransform)).TransformPoint((new Vector3(x, ((Rect*)((nint)(&rect)))->center.y, 1913848805)));
						Vector3 vector2 = ((Transform)(rectTransform3)).InverseTransformPoint((vector3));
						Vector3 vector4 = ((Transform)(rectTransform3)).InverseTransformPoint((vector));
						float x2 = vector2.x - vector4.x;
						((Transform)(second)).localPosition = ((((Transform)(second)).localPosition) + (new Vector3(x2, 1913848805, 1913848805)));
						return;
					}
					IL_01c6:
					num2 = num3;
					rectTransform2 = rectTransform5;
					num = 7;
					break;
					IL_019a:
					num4 = num5;
					rectTransform8 = rectTransform9;
					num = 4;
					break;
				}
			}
		}

		private void OnCharacterDetailsSwitchView(Evt_UI_CloseStyleViewComponentPop evt)
		{
						goto __obf_state_1331_default;
			__obf_state_1331_default:
				pendingPopupClick = null;
				if (state.HasFlag((StyleViewState)8))
				{
					goto __obf_state_1331_5;
				}
				goto IL_0075;
			__obf_state_1331_2:
				((ETTask)(((StyleViewComponent)(this)).CloseSkillList())).Coroutine();
				return;
			__obf_state_1331_1:
				((ETTask)(((StyleViewComponent)(this)).CloseStyleDetail((((byte)(1))) != 0))).Coroutine();
				goto IL_007d;
			__obf_state_1331_4:
				if (state.HasFlag((StyleViewState)(4)))
				{
					goto __obf_state_1331_2;
				}
				return;
			__obf_state_1331_5:
				((ETTask)(((StyleViewComponent)(this)).CloseSkillDetail((((byte)(1))) != 0))).Coroutine();
				goto IL_0075;
			__obf_state_1331_0:
				{
					if (state.HasFlag((StyleViewState)2))
					{
						goto __obf_state_1331_1;
					}
					goto IL_007d;
				}
			IL_0075:
				goto __obf_state_1331_0;
			IL_007d:
				goto __obf_state_1331_4;


		}
	}
}
