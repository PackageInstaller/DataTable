namespace VGame.YIUI.Lobby
{
	public abstract class HeaderLobbyBase : BaseComponent
	{
		public enum EState
		{
			Normal,
			Vtuber
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventMailClickAction>d__141 : IAsyncStateMachine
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0080;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0080:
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

		public const string PkgName = "Lobby";

		public const string ResName = "HeaderLobby";

		public const string ResLoadPath = "VGameUI/Lobby/Prefabs/HeaderLobby.prefab";

		public Animator u_ComHeaderLobbyViewAnimator { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public Image u_ComImg_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComW_PlayerNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComW_PlayerLevelRectTransform { get; private set; }

		public TextMeshProUGUI u_ComW_LevelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_FunRectTransform { get; private set; }

		public Image u_ComImg_FunImage { get; private set; }

		public RectTransform u_ComImg_NoneFunRectTransform { get; private set; }

		public RectTransform u_ComS_StreamerRectTransform { get; private set; }

		public TextMeshProUGUI u_ComW_PlayerIDTextMeshProUGUI { get; private set; }

		public UIButton u_ComW_TeamBtnUIButton { get; private set; }

		public UIButton u_ComW_StrategyBtnUIButton { get; private set; }

		public RectTransform u_ComW_MoreBtnRectTransform { get; private set; }

		public UIButton u_ComW_MoreBtnUIButton { get; private set; }

		public UIButton u_ComW_AnnounceBtnUIButton { get; private set; }

		public RectTransform u_ComW_ContactBtnRectTransform { get; private set; }

		public UIButton u_ComW_ContactBtnUIButton { get; private set; }

		public UIButton u_ComContackBtnUIButton { get; private set; }

		public RectTransform u_ComW_SettingBtnRectTransform { get; private set; }

		public UIButton u_ComW_SettingBtnUIButton { get; private set; }

		public RectTransform u_ComCurrencyBtnGroupRectTransform { get; private set; }

		public UITaskEventP0 u_EventMailClick { get; private set; }

		protected UITaskEventHandleP0 u_EventMailClickHandle { get; private set; }

		public UIEventP0 u_EventSettingClick { get; private set; }

		protected UIEventHandleP0 u_EventSettingClickHandle { get; private set; }

		public UIEventP0 u_EventMoreClick { get; private set; }

		protected UIEventHandleP0 u_EventMoreClickHandle { get; private set; }

		public UIEventP0 u_EventAnnounceClick { get; private set; }

		protected UIEventHandleP0 u_EventAnnounceClickHandle { get; private set; }

		public UIEventP0 u_EventU_FriendClick { get; private set; }

		protected UIEventHandleP0 u_EventU_FriendClickHandle { get; private set; }

		public UIEventP0 u_EventFansMedalClick { get; private set; }

		protected UIEventHandleP0 u_EventFansMedalClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((HeaderLobbyBase)(this)).u_ComHeaderLobbyViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComHeaderLobbyViewAnimator")));
			((HeaderLobbyBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((HeaderLobbyBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
			((HeaderLobbyBase)(this)).u_ComW_PlayerNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_PlayerNameTextMeshProUGUI")));
			((HeaderLobbyBase)(this)).u_ComW_PlayerLevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_PlayerLevelRectTransform")));
			((HeaderLobbyBase)(this)).u_ComW_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_LevelTextMeshProUGUI")));
			((HeaderLobbyBase)(this)).u_ComImg_FunRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_FunRectTransform")));
			((HeaderLobbyBase)(this)).u_ComImg_FunImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_FunImage")));
			((HeaderLobbyBase)(this)).u_ComImg_NoneFunRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_NoneFunRectTransform")));
			((HeaderLobbyBase)(this)).u_ComS_StreamerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComS_StreamerRectTransform")));
			((HeaderLobbyBase)(this)).u_ComW_PlayerIDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_PlayerIDTextMeshProUGUI")));
			((HeaderLobbyBase)(this)).u_ComW_TeamBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_TeamBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComW_StrategyBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_StrategyBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComW_MoreBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_MoreBtnRectTransform")));
			((HeaderLobbyBase)(this)).u_ComW_MoreBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_MoreBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComW_AnnounceBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_AnnounceBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComW_ContactBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_ContactBtnRectTransform")));
			((HeaderLobbyBase)(this)).u_ComW_ContactBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_ContactBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComContackBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComContackBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComW_SettingBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_SettingBtnRectTransform")));
			((HeaderLobbyBase)(this)).u_ComW_SettingBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_SettingBtnUIButton")));
			((HeaderLobbyBase)(this)).u_ComCurrencyBtnGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCurrencyBtnGroupRectTransform")));
			((HeaderLobbyBase)(this)).u_EventMailClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventMailClick")));
			((HeaderLobbyBase)(this)).u_EventMailClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((HeaderLobbyBase)(this)).u_EventMailClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventMailClickAction))));
			((HeaderLobbyBase)(this)).u_EventSettingClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSettingClick")));
			((HeaderLobbyBase)(this)).u_EventSettingClickHandle = (UIEventHandleP0)(((UIEventP0)(((HeaderLobbyBase)(this)).u_EventSettingClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSettingClickAction))));
			((HeaderLobbyBase)(this)).u_EventMoreClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventMoreClick")));
			((HeaderLobbyBase)(this)).u_EventMoreClickHandle = (UIEventHandleP0)(((UIEventP0)(((HeaderLobbyBase)(this)).u_EventMoreClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventMoreClickAction))));
			((HeaderLobbyBase)(this)).u_EventAnnounceClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAnnounceClick")));
			((HeaderLobbyBase)(this)).u_EventAnnounceClickHandle = (UIEventHandleP0)(((UIEventP0)(((HeaderLobbyBase)(this)).u_EventAnnounceClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAnnounceClickAction))));
			((HeaderLobbyBase)(this)).u_EventU_FriendClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_FriendClick")));
			((HeaderLobbyBase)(this)).u_EventU_FriendClickHandle = (UIEventHandleP0)(((UIEventP0)(((HeaderLobbyBase)(this)).u_EventU_FriendClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_FriendClickAction))));
			((HeaderLobbyBase)(this)).u_EventFansMedalClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventFansMedalClick")));
			((HeaderLobbyBase)(this)).u_EventFansMedalClickHandle = (UIEventHandleP0)(((UIEventP0)(((HeaderLobbyBase)(this)).u_EventFansMedalClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventFansMedalClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((HeaderLobbyBase)(this)).u_EventMailClick)).Remove((UITaskEventHandleP0)(((HeaderLobbyBase)(this)).u_EventMailClickHandle));
			((UIEventP0)(((HeaderLobbyBase)(this)).u_EventSettingClick)).Remove((UIEventHandleP0)(((HeaderLobbyBase)(this)).u_EventSettingClickHandle));
			((UIEventP0)(((HeaderLobbyBase)(this)).u_EventMoreClick)).Remove((UIEventHandleP0)(((HeaderLobbyBase)(this)).u_EventMoreClickHandle));
			((UIEventP0)(((HeaderLobbyBase)(this)).u_EventAnnounceClick)).Remove((UIEventHandleP0)(((HeaderLobbyBase)(this)).u_EventAnnounceClickHandle));
			((UIEventP0)(((HeaderLobbyBase)(this)).u_EventU_FriendClick)).Remove((UIEventHandleP0)(((HeaderLobbyBase)(this)).u_EventU_FriendClickHandle));
			((UIEventP0)(((HeaderLobbyBase)(this)).u_EventFansMedalClick)).Remove((UIEventHandleP0)(((HeaderLobbyBase)(this)).u_EventFansMedalClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventMailClickAction>d__141))]
		protected unsafe virtual ETTask OnEventMailClickAction()
		{
			<OnEventMailClickAction>d__141 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventSettingClickAction()
		{
		}

		protected virtual void OnEventMoreClickAction()
		{
		}

		protected virtual void OnEventAnnounceClickAction()
		{
		}

		protected virtual void OnEventU_FriendClickAction()
		{
		}

		protected virtual void OnEventFansMedalClickAction()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((HeaderLobbyBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
