namespace VGame.YIUI.Common
{
	public abstract class Item_TeamInfoBoardBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickBoardAction>d__41 : IAsyncStateMachine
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
							goto IL_0054;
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
							goto IL_0054;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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

		public const string PkgName = "Common";

		public const string ResName = "Item_TeamInfoBoard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_TeamInfoBoard.prefab";

		public UIButton u_ComLeagueRatingUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_Score { get; private set; }

		public Image u_ComImg_TeamLogoImage { get; private set; }

		public RectTransform u_ComBtn_tipRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComTeamBoardUIButton { get; private set; }

		public Item_Common_Rating u_UIItem_Common_Rating { get; private set; }

		public UITaskEventP0 u_EventClickBoard { get; private set; }

		protected UITaskEventHandleP0 u_EventClickBoardHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamInfoBoardBase)(this)).u_ComLeagueRatingUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComLeagueRatingUIButton")));
			((Item_TeamInfoBoardBase)(this)).u_ComTxt_Score = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Score")));
			((Item_TeamInfoBoardBase)(this)).u_ComImg_TeamLogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TeamLogoImage")));
			((Item_TeamInfoBoardBase)(this)).u_ComBtn_tipRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_tipRectTransform")));
			((Item_TeamInfoBoardBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
			((Item_TeamInfoBoardBase)(this)).u_ComTeamBoardUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTeamBoardUIButton")));
			((Item_TeamInfoBoardBase)(this)).u_EventClickBoard = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickBoard")));
			((Item_TeamInfoBoardBase)(this)).u_EventClickBoardHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_TeamInfoBoardBase)(this)).u_EventClickBoard)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickBoardAction))));
			((Item_TeamInfoBoardBase)(this)).u_UIItem_Common_Rating = (Item_Common_Rating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Common_Rating>((string)("Item_Common_Rating")));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_TeamInfoBoardBase)(this)).u_EventClickBoard)).Remove((UITaskEventHandleP0)(((Item_TeamInfoBoardBase)(this)).u_EventClickBoardHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickBoardAction>d__41))]
		protected unsafe virtual ETTask OnEventClickBoardAction()
		{
			<OnEventClickBoardAction>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
