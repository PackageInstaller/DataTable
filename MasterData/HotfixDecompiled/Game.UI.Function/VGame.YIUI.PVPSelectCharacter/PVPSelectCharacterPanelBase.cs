namespace VGame.YIUI.PVPSelectCharacter
{
	public abstract class PVPSelectCharacterPanelBase : BasePanel
	{
		public enum EExpand
		{
			Expand,
			Shrink,
			Confirmed
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventSelectCharacterAction>d__154 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0066;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0066;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0066:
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

		public const string PkgName = "PVPSelectCharacter";

		public const string ResName = "PVPSelectCharacterPanel";

		public const string ResLoadPath = "VGameUI/PVPSelectCharacter/Prefabs/PVPSelectCharacterPanel.prefab";

		public static string Item_Character = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_Character.prefab";

		public static string Item_PvpAttribute = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_PvpAttribute.prefab";

		public static string Item_State = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_State.prefab";

		public static string PVPCharacterItem = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/PVPCharacterItem.prefab";

		public static string Item_StyleCardSmall_2Path = "VGameUI/Common/Prefabs/Item/Item_StyleCardSmall_2.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Xor((-2097817526), (-2097817525));

		public UIStateBinder u_ComExpand { get; private set; }

		public UIAnimationAdapter u_ComPVPSelectCharacterPanelUIAnimationAdapter { get; private set; }

		public YIUIMatchUIElementSlot u_ComCharacterListYIUIMatchUIElementSlot { get; private set; }

		public VGameToggleGroup u_ComCharacterListVGameToggleGroup { get; private set; }

		public UIButton u_ComClose_StyleViewButton { get; private set; }

		public YIUIMatchUIElementSlot u_ComItems_1YIUIMatchUIElementSlot { get; private set; }

		public VGameToggleGroup u_ComItems_ListVGameToggleGroup { get; private set; }

		public RectTransform u_ComPnl_BtnOpenRectTransform { get; private set; }

		public RectTransform u_ComStatViewRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter_1 { get; private set; }

		public UIButton u_ComBtn_HlepUIButton { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter_2 { get; private set; }

		public UIButton u_ComBtn_HlepUIButton_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter_3 { get; private set; }

		public UIButton u_ComBtn_HlepUIButton_2 { get; private set; }

		public YIUIMatchUIElementSlot u_ComList_ResistanceStatsYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPnl_StyleViewRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public Item_Inbattle_SideTab u_UITab_stat { get; private set; }

		public Item_Inbattle_SideTab u_UITab_type { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public List<Item_Inbattle_SideTab> Item_Inbattle_SideTabList { get; private set; }

		public UIEventP0 u_EventOpenSkillDetail { get; private set; }

		protected UIEventHandleP0 u_EventOpenSkillDetailHandle { get; private set; }

		public UITaskEventP0 u_EventSelectCharacter { get; private set; }

		protected UITaskEventHandleP0 u_EventSelectCharacterHandle { get; private set; }

		public UIEventP0 u_EventCloseStyleView { get; private set; }

		protected UIEventHandleP0 u_EventCloseStyleViewHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Character);
			lstRes.Add(Item_PvpAttribute);
			lstRes.Add(Item_State);
			lstRes.Add(PVPCharacterItem);
			lstRes.Add(Item_StyleCardSmall_2Path);
		}

		protected sealed override void UIBind()
		{
			((PVPSelectCharacterPanelBase)(this)).u_ComExpand = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComExpand")));
			((PVPSelectCharacterPanelBase)(this)).u_ComPVPSelectCharacterPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPVPSelectCharacterPanelUIAnimationAdapter")));
			((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComCharacterListYIUIMatchUIElementSlot")));
			((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComCharacterListVGameToggleGroup")));
			((PVPSelectCharacterPanelBase)(this)).u_ComClose_StyleViewButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClose_StyleViewButton")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItems_1YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComItems_1YIUIMatchUIElementSlot")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComItems_ListVGameToggleGroup")));
			((PVPSelectCharacterPanelBase)(this)).u_ComPnl_BtnOpenRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_BtnOpenRectTransform")));
			((PVPSelectCharacterPanelBase)(this)).u_ComStatViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStatViewRectTransform")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HlepUIButton")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter_2")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[ExprUtility.Multiply((-1691519837), (0))] = ((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_1 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HlepUIButton_1")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_3 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter_3")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_3;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_2 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HlepUIButton_2")));
			((PVPSelectCharacterPanelBase)(this)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComList_ResistanceStatsYIUIMatchUIElementSlot")));
			((PVPSelectCharacterPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((PVPSelectCharacterPanelBase)(this)).u_ComPnl_StyleViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_StyleViewRectTransform")));
			((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((PVPSelectCharacterPanelBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((PVPSelectCharacterPanelBase)(this)).u_EventOpenSkillDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenSkillDetail")));
			((PVPSelectCharacterPanelBase)(this)).u_EventOpenSkillDetailHandle = (UIEventHandleP0)(((UIEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventOpenSkillDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenSkillDetailAction))));
			((PVPSelectCharacterPanelBase)(this)).u_EventSelectCharacter = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventSelectCharacter")));
			((PVPSelectCharacterPanelBase)(this)).u_EventSelectCharacterHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventSelectCharacter)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventSelectCharacterAction))));
			((PVPSelectCharacterPanelBase)(this)).u_EventCloseStyleView = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseStyleView")));
			((PVPSelectCharacterPanelBase)(this)).u_EventCloseStyleViewHandle = (UIEventHandleP0)(((UIEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventCloseStyleView)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseStyleViewAction))));
			((PVPSelectCharacterPanelBase)(this)).u_UITab_stat = (Item_Inbattle_SideTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Inbattle_SideTab>((string)("Tab_stat")));
			((PVPSelectCharacterPanelBase)(this)).u_UITab_type = (Item_Inbattle_SideTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Inbattle_SideTab>((string)("Tab_type")));
			((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StyleViewComponent>((string)("StyleViewComponent")));
			((PVPSelectCharacterPanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
			((PVPSelectCharacterPanelBase)(this)).Item_Inbattle_SideTabList = (List<Item_Inbattle_SideTab>)(new List<Item_Inbattle_SideTab>(2)
			{
				((PVPSelectCharacterPanelBase)(this)).u_UITab_stat,
				((PVPSelectCharacterPanelBase)(this)).u_UITab_type
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventOpenSkillDetail)).Remove((UIEventHandleP0)(((PVPSelectCharacterPanelBase)(this)).u_EventOpenSkillDetailHandle));
			((UITaskEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventSelectCharacter)).Remove((UITaskEventHandleP0)(((PVPSelectCharacterPanelBase)(this)).u_EventSelectCharacterHandle));
			((UIEventP0)(((PVPSelectCharacterPanelBase)(this)).u_EventCloseStyleView)).Remove((UIEventHandleP0)(((PVPSelectCharacterPanelBase)(this)).u_EventCloseStyleViewHandle));
		}

		protected virtual void OnEventOpenSkillDetailAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventSelectCharacterAction>d__154))]
		protected unsafe virtual ETTask OnEventSelectCharacterAction()
		{
			<OnEventSelectCharacterAction>d__154 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventCloseStyleViewAction()
		{
		}

		public virtual void ApplyStateExpand(EExpand stateEnum)
		{
			((UIStateBinder)(((PVPSelectCharacterPanelBase)(this)).u_ComExpand)).ApplyState(((int)stateEnum));
		}
	}
}
