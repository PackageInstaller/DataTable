namespace VGame.YIUI.DungeonSummary
{
	public abstract class Item_Summary_TabBase : BaseComponent
	{
		public enum ETabType
		{
			Record,
			Space,
			Challenge,
			Assist
		}

		public enum EIsCompelete
		{
			Yes,
			No
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__73 : IAsyncStateMachine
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
							goto IL_009a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009a:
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

		public const string PkgName = "DungeonSummary";

		public const string ResName = "Item_Summary_Tab";

		public const string ResLoadPath = "VGameUI/DungeonSummary/Prefabs/DependentRes/Item_Summary_Tab.prefab";

		public UIStateBinder u_ComTabType { get; private set; }

		public UIStateBinder u_ComIsCompelete { get; private set; }

		public UIAnimationAdapter u_ComItem_Summary_TabUIAnimationAdapter { get; private set; }

		public YIUIButton u_ComNodeYIUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_Record { get; private set; }

		public TextMeshProUGUI u_ComTxt_ScoreTextMeshProUGUI_Record { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_Space { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_Space { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_Challenge { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_Assist_1 { get; private set; }

		public RectTransform u_ComRankRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI_Assist_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_1TextMeshProUGUI_Assist_2 { get; private set; }

		public RectTransform u_ComRank_1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI_Assist_2 { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Summary_TabBase)(this)).u_ComTabType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabType")));
			((Item_Summary_TabBase)(this)).u_ComIsCompelete = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsCompelete")));
			((Item_Summary_TabBase)(this)).u_ComItem_Summary_TabUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Summary_TabUIAnimationAdapter")));
			((Item_Summary_TabBase)(this)).u_ComNodeYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComNodeYIUIButton")));
			((Item_Summary_TabBase)(this)).u_ComTxt_TitleTextMeshProUGUI_Record = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_Record")));
			((Item_Summary_TabBase)(this)).u_ComTxt_ScoreTextMeshProUGUI_Record = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ScoreTextMeshProUGUI_Record")));
			((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Space = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_Space")));
			((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Space = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_Space")));
			((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Challenge = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_Challenge")));
			((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Assist_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_Assist_1")));
			((Item_Summary_TabBase)(this)).u_ComRankRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRankRectTransform")));
			((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI_Assist_1")));
			((Item_Summary_TabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI_Assist_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_1TextMeshProUGUI_Assist_2")));
			((Item_Summary_TabBase)(this)).u_ComRank_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRank_1RectTransform")));
			((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI_Assist_2")));
			((Item_Summary_TabBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((Item_Summary_TabBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_Summary_TabBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_Summary_TabBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((Item_Summary_TabBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__73))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateTabType(ETabType stateEnum)
		{
			((UIStateBinder)(((Item_Summary_TabBase)(this)).u_ComTabType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsCompelete(EIsCompelete stateEnum)
		{
			((UIStateBinder)(((Item_Summary_TabBase)(this)).u_ComIsCompelete)).ApplyState(((int)stateEnum));
		}
	}
}
