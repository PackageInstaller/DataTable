namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_ScheduleSubTrainingOption : Item_ScheduleSubTrainingOptionBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass55_0
		{
			public IReadOnlyList<int> rewardBonuses;

			public IReadOnlyList<CultivationScheduleRewardData> rewards;

			public int highestRewardIndex;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAvatarsAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubTrainingOption <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (item_ScheduleSubTrainingOption._avatarMatchVersion = ExprUtility.Add((item_ScheduleSubTrainingOption._avatarMatchVersion), (1)));
						item_ScheduleSubTrainingOption._avatarsMatching = (byte)(1) != 0;
						item_ScheduleSubTrainingOption._avatarsReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 2);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0155;
							case 3:
								yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__2 == item_ScheduleSubTrainingOption._avatarMatchVersion)
								{
									num2 = 4;
									break;
								}
								goto end_IL_00b3;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								item_ScheduleSubTrainingOption._avatarsReady = yIUIAsyncMatchResult == (YIUIAsyncMatchResult)(0);
								goto end_IL_00b3;
							default:
								{
									eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(cfg.ip_character.IPCharacterEnum, bool, bool)>)(item_ScheduleSubTrainingOption._characterIPs), (PooledUIElementCollection<Item_ScheduleList_Head_Small>)(item_ScheduleSubTrainingOption._heads), (Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>)(new Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>(item_ScheduleSubTrainingOption.SetAvatarInfo)), (RectTransform)(((Item_ScheduleSubTrainingOptionBase)(item_ScheduleSubTrainingOption)).u_ComHeadYIUIMatchUIElementSlot.rectTransform), (item_ScheduleSubTrainingOption._contentCancellation)))).GetAwaiter();
									if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
									{
										num2 = 1;
										break;
									}
									goto IL_0155;
								}
								IL_0155:
								num2 = 3;
								break;
							}
							continue;
							end_IL_00b3:
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								item_ScheduleSubTrainingOption._avatarsMatching = (byte)(0) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (<version>5__2 == item_ScheduleSubTrainingOption._avatarMatchVersion)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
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
		private struct <MatchRewardsAsync>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IReadOnlyList<int> rewardBonuses;

			public IReadOnlyList<CultivationScheduleRewardData> rewards;

			public Item_ScheduleSubTrainingOption <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = <>4__this;
				try
				{
					<>c__DisplayClass55_0 CS$<>8__locals14 = default;
					if (num != 0)
					{
						int num2 = 3;
						int num5 = default;
						int num4 = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							case 5:
								num5 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00e7;
							case 4:
								num2 = ((num5 < CS$<>8__locals14.rewards.Count) ? 6 : 0);
								continue;
							case 1:
								CS$<>8__locals14.highestRewardIndex = num5;
								num4 = num3;
								goto IL_00ff;
							case 7:
								if (CS$<>8__locals14.highestRewardIndex >= 0)
								{
									num2 = 2;
									continue;
								}
								goto IL_010b;
							default:
								CS$<>8__locals14 = new <>c__DisplayClass55_0();
								CS$<>8__locals14.rewardBonuses = rewardBonuses;
								CS$<>8__locals14.rewards = rewards;
								CS$<>8__locals14.highestRewardIndex = -1;
								num4 = -2147483648;
								num5 = 0;
								goto IL_00e7;
							case 6:
								num3 = GetRewardAmount((num5));
								if (CS$<>8__locals14.rewards[num5] != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_00ff;
							case 2:
								{
									if (num3 <= num4)
									{
										goto IL_00ff;
									}
									goto IL_010b;
								}
								IL_00e7:
								num2 = 4;
								continue;
								IL_010b:
								num2 = 1;
								continue;
								IL_00ff:
								num2 = 5;
								continue;
							}
							break;
						}
						<version>5__2 = (item_ScheduleSubTrainingOption._rewardMatchVersion += 1);
						item_ScheduleSubTrainingOption._rewardsMatching = (byte)(1) != 0;
						item_ScheduleSubTrainingOption._rewardsReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 4);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationScheduleRewardData>)(CS$<>8__locals14.rewards), (PooledUIElementCollection<Item_SubTrainingOptionReward>)(item_ScheduleSubTrainingOption._rewardItems), (Action<CultivationScheduleRewardData, Item_SubTrainingOptionReward, int>)(new Action<CultivationScheduleRewardData, Item_SubTrainingOptionReward, int>(SetRewardInfo)), (RectTransform)(((Item_ScheduleSubTrainingOptionBase)(item_ScheduleSubTrainingOption)).u_ComSlot_List2_Content_1YIUIMatchUIElementSlot.rectTransform), (item_ScheduleSubTrainingOption._contentCancellation)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_02f5;
							case 3:
								yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__2 == item_ScheduleSubTrainingOption._rewardMatchVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							case 2:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02f5;
							case 0:
								item_ScheduleSubTrainingOption._rewardsReady = yIUIAsyncMatchResult == (YIUIAsyncMatchResult)(0);
								break;
							case 1:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_02f5:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								item_ScheduleSubTrainingOption._rewardsMatching = (byte)(0) != 0;
								break;
							case 0:
								if (<version>5__2 == item_ScheduleSubTrainingOption._rewardMatchVersion)
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleSubTrainingOption <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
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
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubTrainingOption_Hide"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0116:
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

		private const string showAnimation = "UI_Item_ScheduleSubTrainingOption_Show";

		private const string hideAnimation = "UI_Item_ScheduleSubTrainingOption_Hide";

		private List<(cfg.ip_character.IPCharacterEnum, bool, bool)> _characterIPs = new List<(cfg.ip_character.IPCharacterEnum, bool, bool)>();

		private CultivationTrainingData _trainingData;

		private PooledUIElementCollection<Item_ScheduleList_Head_Small> _heads;

		private PooledUIElementCollection<Item_SubTrainingOptionReward> _rewardItems;

		private bool _isPreparingContent;

		private CancellationToken _contentCancellation;

		private int _avatarMatchVersion;

		private int _rewardMatchVersion;

		private bool _avatarsMatching;

		private bool _rewardsMatching;

		private bool _avatarsReady;

		private bool _rewardsReady;

		private const string SelectShow = "UI_Item_ScheduleSubTrainingOption_Pressed";

		private Action<CultivationTrainingData> _clickCallback;

		private UnityEngine.Animation _animation;

		private ScheduleFreePanelTween _freeTween;

		public new UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public bool IsContentMatching
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _rewardsMatching;
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((!_avatarsMatching) ? 2 : 1);
				}
			}
		}

		public bool IsContentReady
		{
			get
			{
								goto __obf_state_752_default;
				__obf_state_752_0:
					if (_rewardsReady)
					{
						goto __obf_state_752_2;
					}
					goto IL_0030;
				__obf_state_752_default:
					if (_avatarsReady)
					{
						goto __obf_state_752_0;
					}
					goto IL_0030;
				__obf_state_752_2:
					return (((Item_ScheduleSubTrainingOption)(this)).IsContentMatching ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_752_3:
					{
						return (byte)(0) != 0;
					}
				IL_0030:
					goto __obf_state_752_3;


			}
		}

		private CultivationCharacterData _character => ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTraining)));
			((Item_ScheduleSubTrainingOption)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UnityEngine.Component)(OwnerRectTransform)).GetComponent<UIAnimationAdapter>());
			_animation = ((UnityEngine.Component)(((Item_ScheduleSubTrainingOption)(this)).u_ComUIAnimationAdapter)).GetOrAddComponent<UnityEngine.Animation>();
			UnityEngine.Animation animation = ((UnityEngine.Component)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComUIAnimationAdapter_Free)).GetOrAddComponent<UnityEngine.Animation>();
			_freeTween = new ScheduleFreePanelTween(OwnerRectTransform, ((Item_ScheduleSubTrainingOptionBase)(this)).u_ComPanel_FreeRectTransform, ((Item_ScheduleSubTrainingOptionBase)(this)).u_ComUIAnimationAdapter_Free, animation, ((Item_ScheduleSubTrainingOptionBase)(this)).u_ComItem_ScheduleSubTrainingOptionVerticalLayoutGroup, FireSubOptionHeightChange);
			_heads = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScheduleList_Head_Small>((UIBase)(this), (ExprUtility.Add((2018297415), (-2018297411))));
			_rewardItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SubTrainingOptionReward>((UIBase)(this), (ExprUtility.Add((2018297415), (-2018297411))));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComClickUIButton.btnAudioId = 1669952157 ^ 0x638907D7;
		}

		protected override void OnDestroy()
		{
			int num = 1;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((ScheduleFreePanelTween)(scheduleFreePanelTween)).Complete();
					return;
				}
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickTraining)));
				ScheduleFreePanelTween freeTween = _freeTween;
				if (freeTween == null)
				{
					scheduleFreePanelTween = freeTween;
					num = 0;
				}
				else
				{
					scheduleFreePanelTween = freeTween;
					num = 2;
				}
			}
		}

		protected override void OnEnable()
		{
			((Item_ScheduleSubTrainingOption)(this)).RegisterEvents();
			((Item_ScheduleSubTrainingOption)(this)).PlayShowAnimation();
		}

		protected override void OnDisable()
		{
			int num = 2;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ScheduleFreePanelTween)(scheduleFreePanelTween)).Complete();
					return;
				}
				((Item_ScheduleSubTrainingOption)(this)).UnRegisterEvents();
				_avatarMatchVersion = ExprUtility.Add((_avatarMatchVersion), (1));
				_rewardMatchVersion += 1;
				_avatarsMatching = (byte)(0) != 0;
				_rewardsMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_avatarsReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_rewardsReady = (byte)(0) != 0;
				_isPreparingContent = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_contentCancellation = default;
				ScheduleFreePanelTween freeTween = _freeTween;
				if (freeTween == null)
				{
					scheduleFreePanelTween = freeTween;
					num = 0;
				}
				else
				{
					scheduleFreePanelTween = freeTween;
					num = 1;
				}
			}
		}

		private void RegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(OnCharacterPressureChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void UnRegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(OnCharacterPressureChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			string[] array = default;
			int result2 = default;
			int result = default;
						goto __obf_state_753_default;
			__obf_state_753_1:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_753_6;
			__obf_state_753_9:
				if (_trainingData != null)
				{
					goto __obf_state_753_8;
				}
				return;
			__obf_state_753_2:
				if (!int.TryParse(array[0].Trim(), out result2))
				{
					return;
				}
				goto __obf_state_753_4;
			__obf_state_753_4:
				if (!int.TryParse(array[1].Trim(), out result))
				{
					return;
				}
				goto __obf_state_753_9;
			__obf_state_753_5:
				array = evt.Param.Trim().Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)(0));
				if (array.Length != 2)
				{
					return;
				}
				goto __obf_state_753_2;
			__obf_state_753_6:
				if (evt.Type != (EGuideSpecialTargetType)2002)
				{
					return;
				}
				goto __obf_state_753_5;
			__obf_state_753_8:
				if (((CultivationTrainingData)(_trainingData)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)result2)
				{
					return;
				}
				goto __obf_state_753_7;
			__obf_state_753_7:
				if (((CultivationTrainingData)(_trainingData)).ScheduleSubType == result)
				{
					goto __obf_state_753_0;
				}
				return;
			__obf_state_753_default:
				if (_isPreparingContent)
				{
					return;
				}
				goto __obf_state_753_1;
			__obf_state_753_0:
				evt.Result = OwnerRectTransform;
				return;


		}

		public void SetContentPreparing(bool preparing, CancellationToken cancellationToken = default(CancellationToken))
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_isPreparingContent = preparing;
					_contentCancellation = cancellationToken;
					if (preparing)
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Animation)(_animation)).Stop();
					return;
				}
				num = 0;
			}
		}

		public void ShowPreparedContent()
		{
			_isPreparingContent = (byte)(0) != 0;
			_contentCancellation = default;
			((Item_ScheduleSubTrainingOption)(this)).PlayShowAnimation();
		}

		private void PlayShowAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isPreparingContent)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubTrainingOption)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubTrainingOption_Show"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__38))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickTraining()
		{
			int num = 0;
			Action<CultivationTrainingData> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				default:
					if (!((CultivationCharacterData)(((Item_ScheduleSubTrainingOption)(this))._character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(_trainingData)).ScheduleType), (((CultivationTrainingData)(_trainingData)).ScheduleID)))
					{
						num = 2;
						break;
					}
					goto IL_00b8;
				case 2:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = ZString.Concat((string)("CultivationSubOption"), ((int)((CultivationTrainingData)(_trainingData)).ScheduleType), (string)(","), (((CultivationTrainingData)(_trainingData)).ScheduleSubType))
					}));
					goto IL_00b8;
				case 4:
				{
					Action<CultivationTrainingData> clickCallback = _clickCallback;
					if (clickCallback == null)
					{
						action = clickCallback;
						num = 3;
					}
					else
					{
						action = clickCallback;
						num = 1;
					}
					break;
				}
				case 1:
					{
						action(_trainingData);
						return;
					}
					IL_00b8:
					num = 4;
					break;
				}
			}
		}

		public void Update(CultivationTrainingData trainingData, Action<CultivationTrainingData> clickCallback)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter() != null && trainingData != null) ? 0 : 1);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					_clickCallback = clickCallback;
					_trainingData = trainingData;
					((Item_ScheduleSubTrainingOption)(this)).UpdateEntryState();
					((UIStateBinder)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTrainingTypeStateBinder)).ApplyState((((CultivationTrainingData)(trainingData)).ScheduleSubType));
					return;
				}
			}
		}

		private void UpdateEntryState()
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdateRewards();
			((Item_ScheduleSubTrainingOption)(this)).UpdateLabel();
			((Item_ScheduleSubTrainingOption)(this)).UpdatePressure();
			((Item_ScheduleSubTrainingOption)(this)).UpdateAvatars();
			((Item_ScheduleSubTrainingOption)(this)).UpdateSelected(((((Item_ScheduleSubTrainingOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubTrainingOption)(this)).UpdateFree();
		}

		public void UpdateEnable(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComImg_DisableMaskRectTransform)).gameObject)).Active(((((enable ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateSelected(bool selected)
		{
			int num = 3;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleSubTrainingOption)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleSubTrainingOption_Pressed"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				case 0:
					if (!_isPreparingContent)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy && !flag)
					{
						num = 0;
						continue;
					}
					return;
				}
				bool flag2 = ((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).activeInHierarchy;
				flag = ((UnityEngine.Animation)(_animation)).IsPlaying((string)("UI_Item_ScheduleSubTrainingOption_Show"));
				((GameObject)(((UnityEngine.Component)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
				if (selected && !flag2)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateFree()
		{
			int num = 2;
			ScheduleFreePanelTween scheduleFreePanelTween3 = default;
			int num5 = default;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				ScheduleFreePanelTween scheduleFreePanelTween2;
				int num4;
				int num6;
				switch (num)
				{
				case 1:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d3;
				case 4:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num4 = num5;
					num6 = (((_isPreparingContent ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00d3;
				case 3:
				{
					bool flag = ((Item_ScheduleSubTrainingOption)(this)).SetFreeInfo();
					ScheduleFreePanelTween freeTween = _freeTween;
					bool flag2 = flag;
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num5 = (flag2 ? 1 : 0);
						scheduleFreePanelTween3 = freeTween;
						num = 4;
					}
					else
					{
						num5 = (flag2 ? 1 : 0);
						scheduleFreePanelTween3 = freeTween;
						num = 1;
					}
					break;
				}
				default:
					if (((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter() != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					{
						((ScheduleFreePanelTween)(scheduleFreePanelTween)).Apply((((byte)num2)) != 0, (((byte)num3)) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00d3:
					num3 = num6;
					num2 = num4;
					scheduleFreePanelTween = scheduleFreePanelTween2;
					num = 0;
					break;
				}
			}
		}

		private void FireSubOptionHeightChange()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private bool SetFreeInfo()
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			int num2 = default;
			int num4 = default;
			CTbCharacterFavourSchedule cTbCharacterFavourSchedule = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
					num5 = (CultivationViewUtil.IsScheduleFreeTry((CultivationCharacterData)(cultivationCharacterData), (IScheduleDetailData)(_trainingData)) ? 1 : 0);
					if (num5 != 0)
					{
						num2 = num5;
						num = 2;
						break;
					}
					goto IL_0190;
				case 0:
					num5 = num4;
					Log.Error((string)(ZString.Format((string)("[CultivationSchedule][SubTrainingOption] TbCharacterFavourSchedule 未配置，IP：{0}，日程类型：{1}"), (cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))))));
					goto IL_0190;
				case 4:
				{
					int result = num4;
					((TMP_Text)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI)).text = (string)(Lang.GetText((((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)).TextID), (((byte)(0))) != 0));
					return (byte)result != 0;
				}
				case 2:
				{
					int num3 = num2;
					((ETTask)(((Image)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComU_Free_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					cTbCharacterFavourSchedule = ((TbCharacterFavourSchedule)(((Tables)(CfgManager.tables)).TbCharacterFavourSchedule)).Get((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
					if (cTbCharacterFavourSchedule != null)
					{
						num4 = num3;
						num = 4;
					}
					else
					{
						num4 = num3;
						num = 0;
					}
					break;
				}
				case 3:
					{
						return (byte)num2 != 0;
					}
					IL_0190:
					num2 = num5;
					num = 3;
					break;
				}
			}
		}

		private unsafe bool IsEnable()
		{
			int num = 0;
			CultivationTrainingData cultivationTrainingData = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			int num3 = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationRestData cultivationRestData = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)(0) != 0;
				case 3:
					cultivationTrainingData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationTrainingData>((num3));
					num = ((cultivationTrainingData == null) ? 4 : 20);
					break;
				default:
					cultivationCharacterData = ((Item_ScheduleSubTrainingOption)(this))._character;
					if (cultivationCharacterData != null)
					{
						num = 6;
						break;
					}
					goto IL_020f;
				case 11:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)(8), (-1), out cultivationCharacterScheduleLockData))
					{
						num = 19;
						break;
					}
					goto IL_024b;
				case 15:
					if (!((CultivationScriptComponent)(cultivationScriptComponent)).IsPressureReachMaxWhenSchedule((CultivationCharacterData)(cultivationCharacterData), (cfg.Cultivation.ECharacterScheduleType)(4)))
					{
						num = 18;
						break;
					}
					goto IL_02c8;
				case 2:
				{
					int num2 = ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8));
					cultivationRestData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationRestData>((num2));
					if (cultivationRestData != null)
					{
						num = 11;
						break;
					}
					goto IL_024b;
				}
				case 17:
					return (byte)(0) != 0;
				case 9:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num3 = ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4));
					num = ((num3 != ((CultivationTrainingData)(_trainingData)).ScheduleID) ? 7 : 16);
					break;
				}
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return ((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData)).ScheduleType), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData);
				case 6:
					if (_trainingData != null)
					{
						num = 9;
						break;
					}
					goto IL_020f;
				case 1:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(_trainingData)).ScheduleType), (((CultivationTrainingData)(_trainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						num = 12;
						break;
					}
					goto IL_0341;
				case 18:
					if (((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(cultivationCharacterData)))
					{
						num = 5;
						break;
					}
					goto IL_02c8;
				case 5:
					if (((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
					{
						num = 2;
						break;
					}
					goto IL_00f0;
				case 16:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)(4), (-1), out cultivationCharacterScheduleLockData))
					{
						num = 1;
						break;
					}
					goto IL_0341;
				case 7:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(4), out cultivationCharacterScheduleLockData))
					{
						num = 21;
						break;
					}
					goto IL_02c8;
				case 10:
					return (byte)(0) != 0;
				case 21:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(_trainingData)).ScheduleType), (((CultivationTrainingData)(_trainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						num = 15;
						break;
					}
					goto IL_02c8;
				case 19:
					if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationRestData)(cultivationRestData)).ScheduleType), (((CultivationRestData)(cultivationRestData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						goto IL_00f0;
					}
					goto IL_024b;
				case 12:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(cultivationCharacterData));
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_00f0:
					num = ((num3 != 0) ? 3 : 8);
					break;
					IL_020f:
					num = 10;
					break;
					IL_02c8:
					num = 14;
					break;
					IL_0341:
					num = 13;
					break;
					IL_024b:
					num = 17;
					break;
				}
			}
		}

		public bool IsSelected()
		{
			return ((CultivationCharacterData)(((Item_ScheduleSubTrainingOption)(this))._character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4)) == ((CultivationTrainingData)(_trainingData)).ScheduleID;
		}

		private void UpdatePressureText(int pressure)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = pressure.ToString();
					goto IL_0070;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("+{0}"), (pressure));
					goto IL_0070;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0070:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					continue;
				}
				TextMeshProUGUI textMeshProUGUI4 = ((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTxt_Pressure;
				if (pressure <= 0)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}

		private void UpdateLabel()
		{
			CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp();
			((UIBase)(((Item_ScheduleSubTrainingOptionBase)(this)).u_UIItem_Schedule_Option_Label)).SetActive(((((CultivationArchiveComponent)(cultivationArchiveComponent)).IsCharacterScheduledInLastHistory((cfg.ip_character.IPCharacterEnum)((int)((Item_ScheduleSubTrainingOption)(this))._character.IP), (((CultivationTrainingData)(_trainingData)).ScheduleID)).Item2 ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateAvatars()
		{
			switch (0)
			{
			}
			CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
			_characterIPs.Clear();
			using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
			{
				CultivationCharacterData current = default;
				while (true)
				{
					IL_00df:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_005a;
							}
							num = 0;
							continue;
						default:
							current = enumerator.Current;
							if (((CultivationCharacterData)(current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(4), (((CultivationTrainingData)(_trainingData)).ScheduleID)))
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							_characterIPs.Add((current.IP, (byte)(0) != 0, (byte)(0) != 0));
							break;
						}
						goto IL_00df;
						continue;
						end_IL_005a:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			((ETTask)(((Item_ScheduleSubTrainingOption)(this)).MatchAvatarsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchAvatarsAsync>d__52))]
		private unsafe ETTask MatchAvatarsAsync()
		{
			<MatchAvatarsAsync>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetAvatarInfo((cfg.ip_character.IPCharacterEnum, bool, bool) data, Item_ScheduleList_Head_Small item, int index)
		{
			((Item_ScheduleList_Head_Small)(item)).Update((cfg.ip_character.IPCharacterEnum)((int)data.Item1), ((data.Item2 ? ((byte)1) : ((byte)0))) != 0, ((data.Item3 ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateRewards()
		{
			IReadOnlyList<CultivationScheduleRewardData> readOnlyList = default;
						goto __obf_state_754_default;
			__obf_state_754_default:
				readOnlyList = ((CultivationTrainingData)(_trainingData)).RewardList;
				if (readOnlyList != null)
				{
					goto __obf_state_754_3;
				}
				goto IL_004e;
			__obf_state_754_3:
				if (readOnlyList.Count != 0)
				{
					goto __obf_state_754_2;
				}
				goto IL_004e;
			__obf_state_754_0:
				((ETTask)(((Item_ScheduleSubTrainingOption)(this)).MatchRewardsAsync((IReadOnlyList<CultivationScheduleRewardData>)(Array.Empty<CultivationScheduleRewardData>()), (IReadOnlyList<int>)(null)))).Coroutine();
				return;
			__obf_state_754_2:
				{
					List<int> list = ((CultivationSnapshotComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SnapshotComp())).GetPreviewRewardBonus((IScheduleDetailData)(_trainingData), (Func<CultivationScheduleRewardData, bool>)(null));
					((ETTask)(((Item_ScheduleSubTrainingOption)(this)).MatchRewardsAsync((IReadOnlyList<CultivationScheduleRewardData>)(readOnlyList), (IReadOnlyList<int>)(list)))).Coroutine();
					return;
				}
			IL_004e:
				goto __obf_state_754_0;


		}

		[AsyncStateMachine(typeof(<MatchRewardsAsync>d__55))]
		private unsafe ETTask MatchRewardsAsync(IReadOnlyList<CultivationScheduleRewardData> rewards, IReadOnlyList<int> rewardBonuses)
		{
			<MatchRewardsAsync>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.rewards = rewards;
			obj.rewardBonuses = rewardBonuses;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdatePressure()
		{
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetEditingCharacter();
			int num = ((CultivationSnapshotComponent)(((CultivationComponent)(cultivationComponent)).SnapshotComp())).GetPressureBonus((IScheduleDetailData)(_trainingData), (CultivationCharacterData)(cultivationCharacterData));
			((Item_ScheduleSubTrainingOption)(this)).UpdatePressureText((num));
		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Item_ScheduleSubTrainingOption)(this)).UpdateEntryState();
					return;
				case 2:
					((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 4:
					if ((evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(8)))
					{
						goto IL_0099;
					}
					return;
				case 1:
					if (!(evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						num = 4;
						break;
					}
					goto IL_0099;
				default:
					{
						num = ((evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))) ? 3 : 1);
						break;
					}
					IL_0099:
					num = 2;
					break;
				}
			}
		}

		private void OnCharacterScheduleLockChanged(Evt_CultivationCharacterScheduleLockChanged evt)
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_ScheduleSubTrainingOption)(this)).UpdateFree();
		}

		private void OnRefreshScheduleRewardBonus(Evt_UI_CultivationUpdateScheduleRewardBonus evt)
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdateRewards();
		}

		private void OnRefreshSchedulePressuresBonus(Evt_UI_CultivationUpdateSchedulePressureBonus evt)
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdatePressure();
			((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnCharacterPressureChanged(Evt_CultivationCharacterPressureChanged evt)
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			((Item_ScheduleSubTrainingOption)(this)).UpdateEnable(((((Item_ScheduleSubTrainingOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
