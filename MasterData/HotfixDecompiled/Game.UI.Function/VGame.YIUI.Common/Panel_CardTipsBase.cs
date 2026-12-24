namespace VGame.YIUI.Common
{
	public abstract class Panel_CardTipsBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAsyncCloseAction>d__97 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0041;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
							num2 = 2;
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

		public const string PkgName = "Common";

		public const string ResName = "Panel_CardTips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Panel_CardTips.prefab";

		public Animator u_ComReflectionCardDetailViewAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_BasicTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_BasicContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SeniorTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SeniorContentTextMeshProUGUI { get; private set; }

		public Image u_ComLineImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTxt_NameRectTransform { get; private set; }

		public RectTransform u_ComTxt_LevelRectTransform { get; private set; }

		public RectTransform u_ComImg_PointRectTransform { get; private set; }

		public RectTransform u_ComImg_IconRectTransform { get; private set; }

		public RectTransform u_ComTxt_SeniorContentRectTransform { get; private set; }

		public RectTransform u_ComTxt_BasicContentRectTransform { get; private set; }

		public RectTransform u_ComItem_BasicContentTextRectTransform { get; private set; }

		public RectTransform u_ComPnl_ContentRectTransform { get; private set; }

		public RectTransform u_ComTxt_SpecialTitleRectTransform { get; private set; }

		public RectTransform u_ComItem_TokenIconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionContentTextMeshProUGUI { get; private set; }

		public UIDataValueString u_DataItemDesc { get; private set; }

		public Item_BasicContentText u_UIItem_BasicContentText { get; private set; }

		public UITaskEventP0 u_EventAsyncClose { get; private set; }

		protected UITaskEventHandleP0 u_EventAsyncCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_CardTipsBase)(this)).u_ComReflectionCardDetailViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComReflectionCardDetailViewAnimator")));
			((Panel_CardTipsBase)(this)).u_ComTxt_BasicTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BasicTitleTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BasicContentTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SeniorTitleTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SeniorContentTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComLineImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLineImage")));
			((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardDescTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComTxt_NameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_NameRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_LevelRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComImg_PointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PointRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComImg_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_IconRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_SeniorContentRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_BasicContentRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComItem_BasicContentTextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_BasicContentTextRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_ContentRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComTxt_SpecialTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_SpecialTitleRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComItem_TokenIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_TokenIconRectTransform")));
			((Panel_CardTipsBase)(this)).u_ComTxt_ConditionTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionTitleTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionContentTextMeshProUGUI")));
			((Panel_CardTipsBase)(this)).u_DataItemDesc = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataItemDesc")));
			((Panel_CardTipsBase)(this)).u_EventAsyncClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventAsyncClose")));
			((Panel_CardTipsBase)(this)).u_EventAsyncCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Panel_CardTipsBase)(this)).u_EventAsyncClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventAsyncCloseAction))));
			((Panel_CardTipsBase)(this)).u_UIItem_BasicContentText = (Item_BasicContentText)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_BasicContentText>((string)("Item_BasicContentText")));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Panel_CardTipsBase)(this)).u_EventAsyncClose)).Remove((UITaskEventHandleP0)(((Panel_CardTipsBase)(this)).u_EventAsyncCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventAsyncCloseAction>d__97))]
		protected unsafe virtual ETTask OnEventAsyncCloseAction()
		{
			<OnEventAsyncCloseAction>d__97 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
