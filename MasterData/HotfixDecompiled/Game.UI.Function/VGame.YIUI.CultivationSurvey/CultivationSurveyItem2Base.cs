namespace VGame.YIUI.CultivationSurvey
{
	public abstract class CultivationSurveyItem2Base : BaseComponent
	{
		public enum ETaskState
		{
			Lock,
			unLcok_inComplete,
			unLcok_OnGoing,
			Completed_Claimable,
			Completed_Claimed
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickReceiveRewardAction>d__82 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0076;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0076:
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

		public const string PkgName = "CultivationSurvey";

		public const string ResName = "CultivationSurveyItem2";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/CultivationSurveyItem2.prefab";

		public UIStateBinder u_ComTaskState { get; private set; }

		public UIAnimationAdapter u_ComCultivationSurveyItem2UIAnimationAdapter { get; private set; }

		public RectTransform u_ComMarkListRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComIcon_InvestigateRectTransform { get; private set; }

		public RectTransform u_ComIcon_ExpiredRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_StateTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGiftIconRectTransform { get; private set; }

		public RectTransform u_ComBtn_GiftRectTransform { get; private set; }

		public SectionItem u_UISectionItem { get; private set; }

		public SectionItem u_UISectionItem_1 { get; private set; }

		public SectionItem u_UISectionItem_2 { get; private set; }

		public SectionItem u_UISectionItem_3 { get; private set; }

		public List<SectionItem> SectionItemList { get; private set; }

		public UIEventP0 u_EventClickRewardPreview { get; private set; }

		protected UIEventHandleP0 u_EventClickRewardPreviewHandle { get; private set; }

		public UITaskEventP0 u_EventClickReceiveReward { get; private set; }

		protected UITaskEventHandleP0 u_EventClickReceiveRewardHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSurveyItem2Base)(this)).u_ComTaskState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTaskState")));
			((CultivationSurveyItem2Base)(this)).u_ComCultivationSurveyItem2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSurveyItem2UIAnimationAdapter")));
			((CultivationSurveyItem2Base)(this)).u_ComMarkListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMarkListRectTransform")));
			((CultivationSurveyItem2Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CultivationSurveyItem2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((CultivationSurveyItem2Base)(this)).u_ComIcon_InvestigateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_InvestigateRectTransform")));
			((CultivationSurveyItem2Base)(this)).u_ComIcon_ExpiredRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_ExpiredRectTransform")));
			((CultivationSurveyItem2Base)(this)).u_ComTxt_StateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StateTextMeshProUGUI")));
			((CultivationSurveyItem2Base)(this)).u_ComGiftIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGiftIconRectTransform")));
			((CultivationSurveyItem2Base)(this)).u_ComBtn_GiftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_GiftRectTransform")));
			((CultivationSurveyItem2Base)(this)).u_EventClickRewardPreview = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickRewardPreview")));
			((CultivationSurveyItem2Base)(this)).u_EventClickRewardPreviewHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSurveyItem2Base)(this)).u_EventClickRewardPreview)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickRewardPreviewAction))));
			((CultivationSurveyItem2Base)(this)).u_EventClickReceiveReward = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickReceiveReward")));
			((CultivationSurveyItem2Base)(this)).u_EventClickReceiveRewardHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CultivationSurveyItem2Base)(this)).u_EventClickReceiveReward)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickReceiveRewardAction))));
			((CultivationSurveyItem2Base)(this)).u_UISectionItem = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem")));
			((CultivationSurveyItem2Base)(this)).u_UISectionItem_1 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_1")));
			((CultivationSurveyItem2Base)(this)).u_UISectionItem_2 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_2")));
			((CultivationSurveyItem2Base)(this)).u_UISectionItem_3 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_3")));
			((CultivationSurveyItem2Base)(this)).SectionItemList = (List<SectionItem>)(new List<SectionItem>(4)
			{
				((CultivationSurveyItem2Base)(this)).u_UISectionItem,
				((CultivationSurveyItem2Base)(this)).u_UISectionItem_1,
				((CultivationSurveyItem2Base)(this)).u_UISectionItem_2,
				((CultivationSurveyItem2Base)(this)).u_UISectionItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSurveyItem2Base)(this)).u_EventClickRewardPreview)).Remove((UIEventHandleP0)(((CultivationSurveyItem2Base)(this)).u_EventClickRewardPreviewHandle));
			((UITaskEventP0)(((CultivationSurveyItem2Base)(this)).u_EventClickReceiveReward)).Remove((UITaskEventHandleP0)(((CultivationSurveyItem2Base)(this)).u_EventClickReceiveRewardHandle));
		}

		protected virtual void OnEventClickRewardPreviewAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickReceiveRewardAction>d__82))]
		protected unsafe virtual ETTask OnEventClickReceiveRewardAction()
		{
			<OnEventClickReceiveRewardAction>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateTaskState(ETaskState stateEnum)
		{
			((UIStateBinder)(((CultivationSurveyItem2Base)(this)).u_ComTaskState)).ApplyState(((int)stateEnum));
		}
	}
}
