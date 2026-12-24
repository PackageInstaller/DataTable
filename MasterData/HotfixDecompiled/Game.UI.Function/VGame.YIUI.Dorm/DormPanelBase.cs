namespace VGame.YIUI.Dorm
{
	public abstract class DormPanelBase : BasePanel
	{
		public enum Ebuttonstatue
		{
			normal,
			select
		}

		public enum EBgColor
		{
			Noraml,
			Select
		}

		public enum Enormalandexpand
		{
			normal,
			expand
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickEnterStoryAction>d__208 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0078;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0078:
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

		public const string PkgName = "Dorm";

		public const string ResName = "DormPanel";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/DormPanel.prefab";

		public static string btnItem = "VGameUI/Dorm/Prefabs/DependentRes/btnItem.prefab";

		public static string Item_UnlockReward = "VGameUI/Dorm/Prefabs/DependentRes/Item_UnlockReward.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string DormitoryViewPath = "VGameUI/Common/Prefabs/DormitoryView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Xor((-2097817526), (-2097817525));

		public Animator u_ComDormPanelAnimator { get; private set; }

		public UIAnimationAdapter u_ComDormPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComTxtPanelRectTransform { get; private set; }

		public RectTransform u_ComNatigationScrollViewRectTransform { get; private set; }

		public RectTransform u_ComNatigationContentRectTransform { get; private set; }

		public RectTransform u_ComPropsScrollViewRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_MaskYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComText_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_AwardListRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComAwardScrollVerticalRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComAwardScrollVerticalLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public RectTransform u_ComImg_IlneRectTransform { get; private set; }

		public UIButton u_ComBtnAddUIButton { get; private set; }

		public UIStateBinder u_ComButtonstatue { get; private set; }

		public UIButton u_ComBtnAwardUIButton { get; private set; }

		public UIStateBinder u_ComBgColor { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_1 { get; private set; }

		public UIStateBinder u_ComBtnCharacterUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CharacterViewYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComClickAreaRectTransform { get; private set; }

		public UIDataValueUInt u_DataLevel { get; private set; }

		public UIDataValueUInt u_DataMaxNum { get; private set; }

		public UIDataValueUInt u_DataNum { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public DormitoryView u_UIDormitoryView { get; private set; }

		public UIEventP0 u_EventClickCharacter { get; private set; }

		protected UIEventHandleP0 u_EventClickCharacterHandle { get; private set; }

		public UIEventP0 u_EventClickNatigation { get; private set; }

		protected UIEventHandleP0 u_EventClickNatigationHandle { get; private set; }

		public UIEventP0 u_EventClickFavorability { get; private set; }

		protected UIEventHandleP0 u_EventClickFavorabilityHandle { get; private set; }

		public UIEventP0 u_EventClickCharacterList { get; private set; }

		protected UIEventHandleP0 u_EventClickCharacterListHandle { get; private set; }

		public UITaskEventP0 u_EventClickEnterStory { get; private set; }

		protected UITaskEventHandleP0 u_EventClickEnterStoryHandle { get; private set; }

		public UIEventP0 u_EventCloseStory { get; private set; }

		protected UIEventHandleP0 u_EventCloseStoryHandle { get; private set; }

		public UIEventP0 u_EventOnAwardList { get; private set; }

		protected UIEventHandleP0 u_EventOnAwardListHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(btnItem);
			lstRes.Add(Item_UnlockReward);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(DormitoryViewPath);
		}

		protected sealed override void UIBind()
		{
			((DormPanelBase)(this)).u_ComDormPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComDormPanelAnimator")));
			((DormPanelBase)(this)).u_ComDormPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDormPanelUIAnimationAdapter")));
			((DormPanelBase)(this)).u_ComTxtPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxtPanelRectTransform")));
			((DormPanelBase)(this)).u_ComNatigationScrollViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNatigationScrollViewRectTransform")));
			((DormPanelBase)(this)).u_ComNatigationContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNatigationContentRectTransform")));
			((DormPanelBase)(this)).u_ComPropsScrollViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPropsScrollViewRectTransform")));
			((DormPanelBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((DormPanelBase)(this)).u_ComUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DormPanelBase)(this)).u_ComSlot_MaskYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_MaskYIUIPrefabSlot")));
			((DormPanelBase)(this)).u_ComText_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TitleTextMeshProUGUI")));
			((DormPanelBase)(this)).u_ComNode_AwardListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_AwardListRectTransform")));
			((DormPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((DormPanelBase)(this)).u_ComUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((DormPanelBase)(this)).u_ComAwardScrollVerticalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAwardScrollVerticalRectTransform")));
			((DormPanelBase)(this)).u_ComAwardScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComAwardScrollVerticalLoopVerticalScrollRect")));
			((DormPanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((DormPanelBase)(this)).u_ComImg_IlneRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_IlneRectTransform")));
			((DormPanelBase)(this)).u_ComBtnAddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnAddUIButton")));
			((DormPanelBase)(this)).u_ComButtonstatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComButtonstatue")));
			((DormPanelBase)(this)).u_ComBtnAwardUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnAwardUIButton")));
			((DormPanelBase)(this)).u_ComBgColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBgColor")));
			((DormPanelBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((DormPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_1")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((DormPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((DormPanelBase)(this)).u_ComBtnCharacterUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnCharacterUIStateBinder")));
			((DormPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((DormPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((DormPanelBase)(this)).u_ComSlot_CharacterViewYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CharacterViewYIUIPrefabSlot")));
			((DormPanelBase)(this)).u_ComClickAreaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickAreaRectTransform")));
			((DormPanelBase)(this)).u_DataLevel = (UIDataValueUInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueUInt>((string)("u_DataLevel")));
			((DormPanelBase)(this)).u_DataMaxNum = (UIDataValueUInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueUInt>((string)("u_DataMaxNum")));
			((DormPanelBase)(this)).u_DataNum = (UIDataValueUInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueUInt>((string)("u_DataNum")));
			((DormPanelBase)(this)).u_EventClickCharacter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCharacter")));
			((DormPanelBase)(this)).u_EventClickCharacterHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventClickCharacter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCharacterAction))));
			((DormPanelBase)(this)).u_EventClickNatigation = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickNatigation")));
			((DormPanelBase)(this)).u_EventClickNatigationHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventClickNatigation)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickNatigationAction))));
			((DormPanelBase)(this)).u_EventClickFavorability = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickFavorability")));
			((DormPanelBase)(this)).u_EventClickFavorabilityHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventClickFavorability)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickFavorabilityAction))));
			((DormPanelBase)(this)).u_EventClickCharacterList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCharacterList")));
			((DormPanelBase)(this)).u_EventClickCharacterListHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventClickCharacterList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCharacterListAction))));
			((DormPanelBase)(this)).u_EventClickEnterStory = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickEnterStory")));
			((DormPanelBase)(this)).u_EventClickEnterStoryHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((DormPanelBase)(this)).u_EventClickEnterStory)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickEnterStoryAction))));
			((DormPanelBase)(this)).u_EventCloseStory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseStory")));
			((DormPanelBase)(this)).u_EventCloseStoryHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventCloseStory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseStoryAction))));
			((DormPanelBase)(this)).u_EventOnAwardList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnAwardList")));
			((DormPanelBase)(this)).u_EventOnAwardListHandle = (UIEventHandleP0)(((UIEventP0)(((DormPanelBase)(this)).u_EventOnAwardList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnAwardListAction))));
			((DormPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((DormPanelBase)(this)).u_UIDormitoryView = (DormitoryView)(YIUIFactory.InstantiateResetToFullScreen<DormitoryView>((RectTransform)(((DormPanelBase)(this)).u_ComSlot_CharacterViewYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIDormitoryView"), (UIBase)(((DormPanelBase)(this)).u_UIDormitoryView));
			((DormPanelBase)(this)).u_ComSlot_CharacterViewYIUIPrefabSlot.rumTimeChildUIBase = ((DormPanelBase)(this)).u_UIDormitoryView;
			((UIBase)(((DormPanelBase)(this)).u_UIDormitoryView)).SetState((StateBindTreeNode)(((DormPanelBase)(this)).u_ComSlot_CharacterViewYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DormPanelBase)(this)).u_EventClickCharacter)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventClickCharacterHandle));
			((UIEventP0)(((DormPanelBase)(this)).u_EventClickNatigation)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventClickNatigationHandle));
			((UIEventP0)(((DormPanelBase)(this)).u_EventClickFavorability)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventClickFavorabilityHandle));
			((UIEventP0)(((DormPanelBase)(this)).u_EventClickCharacterList)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventClickCharacterListHandle));
			((UITaskEventP0)(((DormPanelBase)(this)).u_EventClickEnterStory)).Remove((UITaskEventHandleP0)(((DormPanelBase)(this)).u_EventClickEnterStoryHandle));
			((UIEventP0)(((DormPanelBase)(this)).u_EventCloseStory)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventCloseStoryHandle));
			((UIEventP0)(((DormPanelBase)(this)).u_EventOnAwardList)).Remove((UIEventHandleP0)(((DormPanelBase)(this)).u_EventOnAwardListHandle));
		}

		protected virtual void OnEventClickCharacterAction()
		{
		}

		protected virtual void OnEventClickNatigationAction()
		{
		}

		protected virtual void OnEventClickFavorabilityAction()
		{
		}

		protected virtual void OnEventClickCharacterListAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickEnterStoryAction>d__208))]
		protected unsafe virtual ETTask OnEventClickEnterStoryAction()
		{
			<OnEventClickEnterStoryAction>d__208 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventCloseStoryAction()
		{
		}

		protected virtual void OnEventOnAwardListAction()
		{
		}

		public virtual void ApplyStatebuttonstatue(Ebuttonstatue stateEnum)
		{
			((UIStateBinder)(((DormPanelBase)(this)).u_ComButtonstatue)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBgColor(EBgColor stateEnum)
		{
			((UIStateBinder)(((DormPanelBase)(this)).u_ComBgColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatenormalandexpand(Enormalandexpand stateEnum)
		{
			((UIStateBinder)(((DormPanelBase)(this)).u_ComBtnCharacterUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
