namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailsPopup : BattleDetailsPopupBase, IYIUIUpdate
	{
		private sealed class TokenBuffData : Item_Buff_SkillData
		{
			public ETokenType Type;
		}

		private struct BuffSortItem
		{
			public long Handler;

			public int Id;

			public int Level;

			public EBuffViewState ViewState;

			public bool IsTeam;
		}

		private struct SkillGroupBucket
		{
			public CNumericSkill LowestConf;

			public CNumericSkill HighestConf;

			public ECharacterPassiveType SkillType;

			public int OwnedMaxLevel;

			public CNumericSkill OwnedConf;

			public int UnlockedMaxLevel;

			public CNumericSkill UnlockedConf;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass41_0
		{
			public int request;

			public BattleDetailsPopup <>4__this;

			public RectTransform pressRect;

			public Scene scene;

			public int idx;

			public TokenBuffData token;

			internal void <ShowBuffTips>b__0(string title, string text)
			{
				int num = 2;
				TokenBuffData tokenBuffData = default;
				Scene scene2 = default;
				Scene scene3 = default;
				Scene scene5 = default;
				object obj2 = default;
				ETokenType? eTokenType3 = default;
				while (true)
				{
					ETokenType? eTokenType;
					Scene scene4;
					object obj;
					switch (num)
					{
					case 0:
					{
						TokenBuffData obj3 = <>4__this._buffDatas[idx] as TokenBuffData;
						if (obj3 == null)
						{
							tokenBuffData = obj3;
							num = 9;
						}
						else
						{
							tokenBuffData = obj3;
							num = 3;
						}
						break;
					}
					case 13:
					{
						Scene scene = this.scene;
						Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene2 = clientScene;
							scene3 = scene;
							num = 1;
						}
						else
						{
							scene2 = clientScene;
							scene3 = scene;
							num = 5;
						}
						break;
					}
					case 11:
						if (scene5 == obj2)
						{
							num = 0;
							break;
						}
						return;
					case 3:
						eTokenType = tokenBuffData.Type;
						goto IL_0238;
					case 7:
						if ((UnityEngine.Object)(pressRect) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						return;
					case 10:
						((BattleDetailsPopup)(<>4__this)).ShowTips((RectTransform)(pressRect), (string)(title), (string)(text), (((byte)(0))) != 0);
						return;
					default:
						if (request == _tokenTipRequest)
						{
							num = 4;
							break;
						}
						return;
					case 4:
						if (!<>4__this._closing)
						{
							num = 7;
							break;
						}
						return;
					case 12:
						if (((GameObject)(((UnityEngine.Component)(pressRect)).gameObject)).activeInHierarchy)
						{
							num = 13;
							break;
						}
						return;
					case 1:
						scene4 = scene3;
						obj = null;
						goto IL_020f;
					case 6:
					{
						ETokenType? eTokenType2 = eTokenType3;
						ETokenType eTokenType4 = token.Type;
						if (ExprUtility.And(((eTokenType2.GetValueOrDefault() == eTokenType4) ? 1 : 0), (eTokenType2.HasValue ? 1 : 0)) != 0)
						{
							num = 8;
							break;
						}
						return;
					}
					case 5:
						scene4 = scene3;
						obj = ((Scene)(scene2)).CurrentScene();
						goto IL_020f;
					case 8:
						if (!string.IsNullOrEmpty(text))
						{
							num = 10;
							break;
						}
						return;
					case 9:
						{
							eTokenType = null;
							goto IL_0238;
						}
						IL_020f:
						obj2 = obj;
						scene5 = scene4;
						num = 11;
						break;
						IL_0238:
						eTokenType3 = eTokenType;
						num = 6;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FreashAllInfo>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDetailsPopup <>4__this;

			public int headIndex;

			private int <selectIdx>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDetailsPopup battleDetailsPopup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 8);
					Item_Corebox_Inbattle item_Corebox_Inbattle3 = default;
					int num4 = default;
					System.Action action = default;
					ETTask eTTask = default;
					Item_Corebox_Inbattle item_Corebox_Inbattle2 = default;
					while (true)
					{
						Item_Corebox_Inbattle item_Corebox_Inbattle;
						int num3;
						switch (num2)
						{
						case 9:
						{
							((Item_Corebox_Inbattle)(item_Corebox_Inbattle3)).SetData((num4));
							System.Action hideTipCallback = battleDetailsPopup._hideTipCallback;
							if (hideTipCallback == null)
							{
								action = hideTipCallback;
								num2 = 6;
							}
							else
							{
								action = hideTipCallback;
								num2 = 7;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (((VGameToggleGroup)(((BattleDetailsPopupBase)(battleDetailsPopup)).u_ComSlot_TabsVGameToggleGroup)).SelectedIndex != <selectIdx>5__2)
							{
								break;
							}
							num2 = 10;
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!((GameObject)(battleDetailsPopup.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 3;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						default:
						{
							((BattleDetailsPopup)(battleDetailsPopup)).RefreshTabs();
							<selectIdx>5__2 = ((BattleDetailsPopup)(battleDetailsPopup)).ClampSelectIndex((headIndex));
							((VGameToggleGroup)(((BattleDetailsPopupBase)(battleDetailsPopup)).u_ComSlot_TabsVGameToggleGroup)).SetSelectedIndex((<selectIdx>5__2));
							Item_Corebox_Inbattle item_Corebox_Inbattle4 = ((BattleDetailsPopupBase)(battleDetailsPopup)).u_UIItem_Corebox_Inbattle;
							if (battleDetailsPopup._source == null)
							{
								item_Corebox_Inbattle2 = item_Corebox_Inbattle4;
								num2 = 5;
							}
							else
							{
								item_Corebox_Inbattle2 = item_Corebox_Inbattle4;
								num2 = 11;
							}
							continue;
						}
						case 5:
							item_Corebox_Inbattle = item_Corebox_Inbattle2;
							num3 = 0;
							goto IL_0273;
						case 6:
							num2 = 0;
							continue;
						case 7:
							action();
							goto case 6;
						case 11:
							item_Corebox_Inbattle = item_Corebox_Inbattle2;
							num3 = ((TeamMemberDataSource)(battleDetailsPopup._source)).BoardId;
							goto IL_0273;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0078;
						case 10:
							{
								((VGameToggleGroup)(((BattleDetailsPopupBase)(battleDetailsPopup)).u_ComSlot_TabsVGameToggleGroup)).SetSelectedIndex((<selectIdx>5__2));
								break;
							}
							IL_0273:
							num4 = num3;
							item_Corebox_Inbattle3 = item_Corebox_Inbattle;
							num2 = 9;
							continue;
							IL_0078:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDetailsPopup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDetailsPopup battleDetailsPopup = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_009b;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							battleDetailsPopup._closing = (byte)(1) != 0;
							break;
						case 0:
							if (!((UIBase)(battleDetailsPopup)).ActiveSelf)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						default:
							if (battleDetailsPopup._closing)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						}
						goto IL_009b;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_009b:
					try
					{
						num2 = ((num != 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_012b;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((UIAnimationAdapter)(((BattleDetailsPopupBase)(battleDetailsPopup)).u_ComBattleDetailsPopupUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_012b;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									((UIBase)(battleDetailsPopup)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									break;
								}
								IL_012b:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								battleDetailsPopup._closing = (byte)(0) != 0;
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
					end_IL_002b:;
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

		private TeamMemberDataSource _source;

		private MemberView _curView;

		private bool _isEnemy;

		private EBattleIntelType _enemyUnlockStatus = (EBattleIntelType)-1;

		private readonly HashSet<int> _lockedIndices = new HashSet<int>();

		private List<Item_InBattle_TopTab> _tabItems = new List<Item_InBattle_TopTab>();

		private List<Item_InBattle_TopTabData> _tabDatas = new List<Item_InBattle_TopTabData>();

		private List<Item_Buff_Skill> _buffItems = new List<Item_Buff_Skill>();

		private List<Item_Buff_SkillData> _buffDatas = new List<Item_Buff_SkillData>();

		private readonly List<BuffSortItem> _buffSort = new List<BuffSortItem>();

		private static readonly Comparison<BuffSortItem> BuffSort = CompareBuff;

		private List<Item_FeatureIcon_Small> _featureItems = new List<Item_FeatureIcon_Small>();

		private List<Item_FeatureIcon_SmallData> _featureDatas = new List<Item_FeatureIcon_SmallData>();

		private readonly List<int> _featureIds = new List<int>();

		private List<Item_SkillBar_SkillData> _skillDatas = new List<Item_SkillBar_SkillData>();

		private readonly Dictionary<cfg.numeric.ENumericId, FP> _liveAttrDic = new Dictionary<cfg.numeric.ENumericId, FP>();

		private const int MaxFeatureCount = 18;

		private const int MaxBuffCount = 6;

		private static readonly Item_InBattle_SideTabData[] SideTabDatas;

		private const int DynamicRefreshFrameInterval = 3;

		private int _dynamicRefreshFrameCounter;

		private Action<RectTransform, string, string, bool> _pressShowTipCallback;

		private System.Action _hideTipCallback;

		private static int _tokenTipRequest;

		private int curPage;

		private bool _ownedSkillReady;

		private const int Play_ui_battle_common_tab_switch_midle = 30054;

		private const int FixedSkillSlotCount = 8;

		private bool _closing;

		protected override void Initialize()
		{
			((VGameToggleGroup)(((BattleDetailsPopupBase)(this)).u_ComSlot_TabsVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnTabSelectionChanged)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleDetailsPopupBase)(this)).u_ComBtn_ClickFeatureUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ShowFeatureTips)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleDetailsPopupBase)(this)).u_ComBtn_Close_FeatureTipUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(HideFeatureTips)));
			((Item_StyleCardSmall_2)(((BattleDetailsPopupBase)(this)).u_UIItem_StyleCardSmall_2)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(ShowStyleTips)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			_tokenTipRequest += 1;
			((BattleDetailsPopup)(this)).HideFeatureTips();
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleDetailsPopupBase)(this)).u_ComBtn_ClickFeatureUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(ShowFeatureTips)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleDetailsPopupBase)(this)).u_ComBtn_Close_FeatureTipUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(HideFeatureTips)));
		}

		public void SetShowTipCallback(Action<RectTransform, string, string, bool> pressShowTipCallback)
		{
			_pressShowTipCallback = pressShowTipCallback;
		}

		public void SetHideTipCallback(System.Action hideTipCallback)
		{
			_hideTipCallback = hideTipCallback;
		}

		public void Show(TeamMemberDataSource source, bool isEnemy, int page = 0, int headIndex = -1)
		{
			switch (0)
			{
			}
			_tokenTipRequest = ExprUtility.Add((_tokenTipRequest), (1));
			((BattleDetailsPopup)(this)).HideFeatureTips();
			_source = source;
			_isEnemy = isEnemy;
			((BattleDetailsPopup)(this)).RefreshEnemyUnlockStatus();
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((BattleDetailsPopup)(this)).ClearBuffList();
			((BattleDetailsPopup)(this)).InitFixedSkillTips();
			((Item_InBattle_SideTabGroup)(((BattleDetailsPopupBase)(this)).u_UIItem_InBattle_SideTabGroup)).Init(((_isEnemy ? ((byte)1) : ((byte)0))) != 0, (IList<Item_InBattle_SideTabData>)(SideTabDatas), (page), (Action<int>)(new Action<int>(OnSideTabChanged)));
			List<VGameToggle>.Enumerator enumerator = ((VGameToggleGroup)(((Item_InBattle_SideTabGroupBase)(((BattleDetailsPopupBase)(this)).u_UIItem_InBattle_SideTabGroup)).u_ComItem_InBattle_SideTabGroupVGameToggleGroup)).VGameToggles.GetEnumerator();
			try
			{
				while (true)
				{
					IL_011f:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_00e3;
							}
							num = 1;
							continue;
						}
						enumerator.Current.btnAudioId = 30054;
						goto IL_011f;
						continue;
						end_IL_00e3:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ETTask)(((BattleDetailsPopup)(this)).FreashAllInfo((headIndex)))).Coroutine();
			((BattleDetailsPopup)(this)).ApplyPage((page));
			((ETTask)(((UIAnimationAdapter)(((BattleDetailsPopupBase)(this)).u_ComBattleDetailsPopupUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void OnSideTabChanged(int idx)
		{
			((BattleDetailsPopup)(this)).SetPage((idx));
		}

		private void InitFixedSkillTips()
		{
			int num = 1;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTeam(((_isEnemy ? ((byte)1) : ((byte)0))) != 0);
					((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(ShowSkillTips)), (System.Action)(_hideTipCallback));
					goto IL_0025;
				case 2:
					if (num2 < ((BattleDetailsPopupBase)(this)).Item_SkillBar_SkillList.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					num2 += 1;
					break;
				case 4:
					item_SkillBar_Skill = ((BattleDetailsPopupBase)(this)).Item_SkillBar_SkillList[num2];
					if (item_SkillBar_Skill != null)
					{
						num = 3;
						continue;
					}
					goto IL_0025;
				default:
					{
						num2 = 0;
						break;
					}
					IL_0025:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		private void RefreshEnemyUnlockStatus()
		{
			int num = 5;
			DungeonComponent dungeonComponent = default;
			BattleDetailsPopup battleDetailsPopup3 = default;
			BattleDetailsPopup battleDetailsPopup = default;
			int enemyUnlockStatus = default;
			while (true)
			{
				BattleDetailsPopup battleDetailsPopup2;
				int num2;
				switch (num)
				{
				case 4:
					_enemyUnlockStatus = (EBattleIntelType)-1;
					return;
				case 3:
					dungeonComponent = ((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>();
					if (dungeonComponent == null)
					{
						battleDetailsPopup3 = this;
						num = 0;
					}
					else
					{
						battleDetailsPopup3 = this;
						num = 1;
					}
					break;
				default:
					num = (_isEnemy ? 3 : 4);
					break;
				case 0:
					battleDetailsPopup2 = battleDetailsPopup3;
					num2 = -1;
					goto IL_00b1;
				case 1:
					battleDetailsPopup2 = battleDetailsPopup3;
					num2 = (int)((DungeonComponent)(dungeonComponent)).GetEnemyInfoUnlockStatus().Item1;
					goto IL_00b1;
				case 2:
					{
						battleDetailsPopup._enemyUnlockStatus = (EBattleIntelType)enemyUnlockStatus;
						return;
					}
					IL_00b1:
					enemyUnlockStatus = num2;
					battleDetailsPopup = battleDetailsPopup2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<FreashAllInfo>d__38))]
		private unsafe ETTask FreashAllInfo(int headIndex)
		{
			<FreashAllInfo>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.headIndex = headIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowSkillTips(RectTransform pressRect, string name, string desc)
		{
			((BattleDetailsPopup)(this)).ShowTips((RectTransform)(pressRect), (string)(name), (string)(desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void ShowStyleTips(RectTransform pressRect, string name, string desc)
		{
			((BattleDetailsPopup)(this)).ShowTips((RectTransform)(pressRect), (string)(name), (string)(desc), (((byte)(1))) != 0);
		}

		private void ShowBuffTips(int idx, RectTransform pressRect, string name, string desc)
		{
			int num = 7;
			System.Action action = default;
			<>c__DisplayClass41_0 obj = default;
			MemberView curView = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					action();
					goto case 4;
				case 0:
				{
					obj.request = (_tokenTipRequest += 1);
					System.Action hideTipCallback = _hideTipCallback;
					if (hideTipCallback == null)
					{
						action = hideTipCallback;
						num = 4;
					}
					else
					{
						action = hideTipCallback;
						num = 6;
					}
					break;
				}
				default:
				{
					obj = new <>c__DisplayClass41_0();
					obj.<>4__this = this;
					obj.pressRect = pressRect;
					obj.idx = idx;
					Item_Buff_SkillData item_Buff_SkillData = _buffDatas[obj.idx];
					obj.token = item_Buff_SkillData as TokenBuffData;
					if (obj.token != null)
					{
						num = 3;
						break;
					}
					goto IL_00d6;
				}
				case 2:
					curView = _curView;
					if (curView == null)
					{
						return;
					}
					num = 1;
					break;
				case 4:
					num = 2;
					break;
				case 3:
					if (desc.IndexOf("@(args:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_00d6;
				case 5:
					((BattleDetailsPopup)(this)).ShowTips((RectTransform)(obj.pressRect), (string)(name), (string)(desc), (((byte)(0))) != 0);
					return;
				case 1:
					{
						obj.scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
						TokenTipsDescription.Request((Scene)(obj.scene), (curView.LiveLogicId), (curView.LiveTeamId), (ETokenType)((int)obj.token.Type), (Action<string, string>)(new Action<string, string>(obj.<ShowBuffTips>b__0)));
						return;
					}
					IL_00d6:
					num = 5;
					break;
				}
			}
		}

		private void ShowTips(RectTransform pressRect, string name, string desc, bool isSkill)
		{
			int num = 1;
			Action<RectTransform, string, string, bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(pressRect, name, desc, isSkill);
					return;
				}
				_tokenTipRequest += 1;
				Action<RectTransform, string, string, bool> pressShowTipCallback = _pressShowTipCallback;
				if (pressShowTipCallback == null)
				{
					action = pressShowTipCallback;
					num = 2;
				}
				else
				{
					action = pressShowTipCallback;
					num = 0;
				}
			}
		}

		private void RefreshTabs()
		{
			int num = 21;
			int num4 = default;
			int num6 = default;
			CCharacter cCharacter = default;
			object obj4 = default;
			MemberView memberView = default;
			string name = default;
			bool flag = default;
			int num8 = default;
			int num5 = default;
			int num2 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			object obj = default;
			while (true)
			{
				int num3;
				object obj2;
				object obj3;
				int num7;
				switch (num)
				{
				case 12:
					num = ((num4 >= num6) ? 10 : 9);
					break;
				case 20:
					num3 = ((TeamMemberDataSource)(_source)).MemberCount;
					goto IL_03ca;
				case 0:
					cCharacter = (CCharacter)obj4;
					if (cCharacter != null)
					{
						num = 5;
						break;
					}
					obj2 = null;
					goto IL_03f4;
				case 14:
					memberView = ((TeamMemberDataSource)(_source)).GetMember((num4));
					if (memberView == null)
					{
						obj3 = null;
						goto IL_03e6;
					}
					num = 17;
					break;
				case 9:
					num = ((!_isEnemy) ? 16 : 3);
					break;
				case 6:
					name = string.Empty;
					if (flag)
					{
						num = 14;
						break;
					}
					goto IL_026b;
				case 13:
					flag = (byte)num8 != 0;
					if (!flag)
					{
						num = 18;
						break;
					}
					goto IL_0277;
				case 10:
					YIUIMatchUIElementHelper.MatchUIElement((List<Item_InBattle_TopTabData>)(_tabDatas), (List<Item_InBattle_TopTab>)(_tabItems), (Func<int, Item_InBattle_TopTab>)(new Func<int, Item_InBattle_TopTab>(CreateTab)), (Action<Item_InBattle_TopTabData, Item_InBattle_TopTab, int>)(new Action<Item_InBattle_TopTabData, Item_InBattle_TopTab, int>(SetTabData)), (RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_TabsYIUIMatchUIElementSlot.rectTransform));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0374;
				case 18:
					((HashSet<int>)(_lockedIndices)).Add((num4));
					goto IL_0277;
				case 1:
					num6 = num2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008c;
				case 3:
					num7 = (BattleDetailsPopup.IsEnemyCharacterUnlocked((EBattleIntelType)((int)_enemyUnlockStatus), (ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525)))))) ? 1 : 0);
					goto IL_03d8;
				case 4:
					num3 = 0;
					goto IL_03ca;
				case 8:
					name = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
					goto IL_026b;
				case 19:
					_tabDatas.Add(new Item_InBattle_TopTabData
					{
						Index = num4,
						Unlocked = flag,
						Name = name
					});
					num4 += 1;
					goto IL_008c;
				case 16:
					num7 = 1;
					goto IL_03d8;
				case 7:
					((UIBase)(_tabItems[num5])).SetActive((((num5 < _tabDatas.Count) ? ((byte)1) : ((byte)0))) != 0);
					num5 += 1;
					goto IL_0374;
				case 2:
					num = ((num5 >= _tabItems.Count) ? 11 : 7);
					break;
				case 5:
					obj2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
					goto IL_03f4;
				case 17:
					obj3 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((memberView.ConfigId));
					goto IL_03e6;
				default:
					_tabDatas.Clear();
					((HashSet<int>)(_lockedIndices)).Clear();
					num = ((_source != null) ? 20 : 4);
					break;
				case 15:
					cIPCharacter = (cfg.ip_character.CIPCharacter)obj;
					if (cIPCharacter != null)
					{
						num = 8;
						break;
					}
					goto IL_026b;
				case 11:
					{
						((VGameToggleGroup)(((BattleDetailsPopupBase)(this)).u_ComSlot_TabsVGameToggleGroup)).RefreshButtons();
						List<VGameToggle>.Enumerator enumerator = ((VGameToggleGroup)(((BattleDetailsPopupBase)(this)).u_ComSlot_TabsVGameToggleGroup)).VGameToggles.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								enumerator.Current.btnAudioId = 30054;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_03ca:
					num2 = num3;
					num = 1;
					break;
					IL_03f4:
					obj = obj2;
					num = 15;
					break;
					IL_03e6:
					obj4 = obj3;
					num = 0;
					break;
					IL_03d8:
					num8 = num7;
					num = 13;
					break;
					IL_008c:
					num = 12;
					break;
					IL_0374:
					num = 2;
					break;
					IL_0277:
					num = 6;
					break;
					IL_026b:
					num = 19;
					break;
				}
			}
		}

		private int ClampSelectIndex(int headIndex)
		{
			int num = 3;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (headIndex < num3)
					{
						return headIndex;
					}
					goto IL_007b;
				case 6:
					num3 = num4;
					num = ((num3 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 5);
					break;
				case 4:
					num2 = ((TeamMemberDataSource)(_source)).MemberCount;
					goto IL_00ec;
				default:
					num = ((_source == null) ? 7 : 4);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 5:
					if (headIndex >= 0)
					{
						num = 2;
						break;
					}
					goto IL_007b;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ec;
				case 1:
					{
						return 0;
					}
					IL_007b:
					num = 1;
					break;
					IL_00ec:
					num4 = num2;
					num = 6;
					break;
				}
			}
		}

		private Item_InBattle_TopTab CreateTab(int idx)
		{
			return YIUIFactory.Instantiate<Item_InBattle_TopTab>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_TabsYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetTabData(Item_InBattle_TopTabData data, Item_InBattle_TopTab item, int idx)
		{
			((Item_InBattle_TopTab)(item)).SetData((Item_InBattle_TopTabData)(data));
		}

		private void OnTabSelectionChanged(int idx)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					_tokenTipRequest += ExprUtility.Xor((-2097817526), (-2097817525));
					((BattleDetailsPopup)(this)).HideFeatureTips();
					if (_source == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num = ((!((HashSet<int>)(_lockedIndices)).Contains((idx))) ? 2 : 1);
					break;
				case 1:
					_curView = null;
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPanel_EmptyRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_AttrRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_SpecificRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((BattleDetailsPopup)(this)).SetHealthVisible((((byte)(0))) != 0);
					((BattleDetailsPopup)(this)).ClearBuffList();
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPanel_EmptyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_SpecificRectTransform)).gameObject)).SetActive((((curPage == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_AttrRectTransform)).gameObject)).SetActive((((curPage == (1)) ? ((byte)1) : ((byte)0))) != 0);
					((BattleDetailsPopup)(this)).OnSelectMember((MemberView)(((TeamMemberDataSource)(_source)).GetMember((idx))));
					return;
				}
			}
		}

		private void OnSelectMember(MemberView view)
		{
			if (view == null)
			{
				return;
			}
			int num = 0;
			int num4 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num13 = default;
			int num14 = default;
			int num9 = default;
			int num6 = default;
			int num17 = default;
			object obj2 = default;
			int num11 = default;
			int num8 = default;
			while (true)
			{
				int num3;
				object obj;
				int num16;
				int num5;
				int num15;
				int num2;
				int num7;
				switch (num)
				{
				case 3:
				{
					num3 = num4;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((156165242));
					obj = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					goto IL_0353;
				}
				default:
					_curView = view;
					num = ((view.LiveLogicId != 0) ? 14 : 5);
					break;
				case 19:
					num16 = ((battleWorldSnapshot != null) ? 1 : 0);
					goto IL_0389;
				case 17:
				{
					int num12 = num13;
					((BattleDetailsPopup)(this)).FreshSkill((MemberView)(view), (BattleWorldSnapshot)(battleWorldSnapshot));
					((BattleDetailsPopup)(this)).FreshFeatures((BattleWorldSnapshot)(battleWorldSnapshot));
					((BattleDetailsPopup)(this)).FreshNameInfo((MemberView)(view));
					((Item_StyleCardSmall_2)(((BattleDetailsPopupBase)(this)).u_UIItem_StyleCardSmall_2)).RefreshData((view.ConfigId), (view.StyleId), (0), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ToggleGroup)(null), (Action<bool, int, int, bool>)(null), (((byte)(0))) != 0, (null), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (num12 != 0)
					{
						num14 = num12;
						num = 15;
					}
					else
					{
						num14 = num12;
						num = 10;
					}
					break;
				}
				case 16:
				{
					int num18 = num9;
					((BattleDetailsPopup)(this)).RefreshHealth((BattleWorldSnapshot)(battleWorldSnapshot), (MemberView)(view));
					if (num18 != 0)
					{
						num = 18;
						break;
					}
					goto IL_01a5;
				}
				case 18:
					((BattleDetailsPopup)(this)).FreshBuff((BattleWorldSnapshot)(battleWorldSnapshot), (MemberView)(view));
					((BattleDetailsPopup)(this)).RefreshDynamicSkillData((BattleWorldSnapshot)(battleWorldSnapshot), (view.LiveLogicId));
					goto IL_01a5;
				case 9:
					num = ((num6 == 0) ? 7 : 19);
					break;
				case 12:
					num5 = num6;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((view.LiveLogicId)) < 0)
					{
						num6 = num5;
						num = 11;
						break;
					}
					goto IL_037c;
				case 10:
					num15 = num14;
					((BattleDetailValueGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(view.AttrDic));
					((BattleDetailResistGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(view.AttrDic));
					goto IL_03b0;
				case 13:
					num5 = num17;
					battleWorldSnapshot = (BattleWorldSnapshot)obj2;
					if (battleWorldSnapshot != null)
					{
						num6 = num5;
						num = 12;
						break;
					}
					goto IL_037c;
				case 7:
					num16 = 0;
					goto IL_0389;
				case 15:
					num15 = num14;
					((BattleDetailsPopup)(this)).BuildLiveAttrDic((BattleWorldSnapshot)(battleWorldSnapshot), (view.LiveLogicId));
					((BattleDetailValueGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(_liveAttrDic));
					((BattleDetailResistGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(_liveAttrDic));
					goto IL_03b0;
				case 14:
					num2 = (((uint)view.LiveTeamId > (uint)(0)) ? 1 : 0);
					goto IL_032d;
				case 1:
					num7 = num9;
					((BattleDetailsPopup)(this)).ClearBuffList();
					goto IL_03ca;
				case 4:
				{
					int num10 = num11;
					if (num10 == 0)
					{
						num4 = num10;
						num = 2;
					}
					else
					{
						num4 = num10;
						num = 3;
					}
					break;
				}
				case 6:
					num7 = num8;
					if (num7 == 0)
					{
						num9 = num7;
						num = 1;
						break;
					}
					goto IL_03ca;
				case 11:
					num5 = num6;
					battleWorldSnapshot = null;
					goto IL_037c;
				case 2:
					num3 = num4;
					obj = null;
					goto IL_0353;
				case 5:
					num2 = 0;
					goto IL_032d;
				case 8:
					{
						((BattleDetailsPopup)(this)).ApplySkillDatasToUI((((byte)(1))) != 0);
						_dynamicRefreshFrameCounter = ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_01a5:
					num = 8;
					break;
					IL_03ca:
					num9 = num7;
					num = 16;
					break;
					IL_032d:
					num11 = num2;
					num = 4;
					break;
					IL_03b0:
					num8 = num15;
					num = 6;
					break;
					IL_0353:
					obj2 = obj;
					num17 = num3;
					num = 13;
					break;
					IL_037c:
					num6 = num5;
					num = 9;
					break;
					IL_0389:
					num13 = num16;
					num = 17;
					break;
				}
			}
		}

		private void BuildLiveAttrDic(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			CCharacterAttrShowConf current = default;
			cfg.numeric.ENumericId eNumericId = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					if (num2 < 0)
					{
						return;
					}
					break;
				case 1:
				{
					int numericStart = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).NumericStart;
					_liveAttrDic.Clear();
					List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 2:
									_liveAttrDic[((CCharacterAttrShowConf)(current)).Numeric] = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric));
									eNumericId = ((CCharacterAttrShowConf)(current)).Numeric - (1);
									if ((int)eNumericId > 0)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (!_liveAttrDic.ContainsKey(eNumericId))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									_liveAttrDic[eNumericId] = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)eNumericId));
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void ClearBuffList()
		{
			_buffDatas.Clear();
			((BattleDetailsPopup)(this)).RefreshBuffItems();
		}

		private void RefreshBuffItems()
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((_buffDatas.Count < 6) ? 2 : 0);
						continue;
					case 0:
						YIUIMatchUIElementHelper.MatchUIElement((List<Item_Buff_SkillData>)(_buffDatas), (List<Item_Buff_Skill>)(_buffItems), (Func<int, Item_Buff_Skill>)(new Func<int, Item_Buff_Skill>(CreateBuff)), (Action<Item_Buff_SkillData, Item_Buff_Skill, int>)(new Action<Item_Buff_SkillData, Item_Buff_Skill, int>(SetBuffData)), (RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_BuffYIUIMatchUIElementSlot.rectTransform));
						return;
					}
					break;
				}
				_buffDatas.Add(null);
			}
		}

		private void SetHealthVisible(bool visible)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIBase)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void RefreshHealth(BattleWorldSnapshot snapshot, MemberView view)
		{
			int num = 11;
			int num16 = default;
			int num5 = default;
			FP value = default;
			int num4 = default;
			int num13 = default;
			int num2 = default;
			int num3 = default;
			int num15 = default;
			int num7 = default;
			int num11 = default;
			int num10 = default;
			int num12 = default;
			while (true)
			{
				int num17;
				int num14;
				int num6;
				int num8;
				switch (num)
				{
				case 10:
					num17 = num16;
					num5 = ((FP*)((nint)(&value)))->AsInt();
					num4 = num5;
					goto IL_02a6;
				case 9:
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_005c;
				case 15:
					num17 = num16;
					if (view.AttrDic.TryGetValue((cfg.numeric.ENumericId)(11), out value))
					{
						num16 = num17;
						num = 10;
						break;
					}
					goto IL_02a6;
				case 7:
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0234;
				case 1:
					((BattleDetailsPopup)(this)).SetHealthVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 12:
					num17 = num13;
					if (view.AttrDic != null)
					{
						num16 = num17;
						num = 15;
						break;
					}
					goto IL_02a6;
				default:
					if (((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup != null)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					num14 = (((TeamMemberDataSource)(_source)).TryGetTeamHp((BattleWorldSnapshot)(snapshot), out num2, out num3) ? 1 : 0);
					goto IL_0234;
				case 2:
				{
					int num18 = num15;
					num4 = 0;
					num5 = 0;
					if (snapshot == null)
					{
						num7 = num18;
						num = 4;
					}
					else
					{
						num7 = num18;
						num = 3;
					}
					break;
				}
				case 5:
				{
					num17 = num13;
					ref BattleWorldUnit reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num11));
					FP fP = reference.Guard;
					num4 = ((FP*)((nint)(&fP)))->AsInt();
					fP = reference.GuardMax;
					num5 = ((FP*)((nint)(&fP)))->AsInt();
					goto IL_02a6;
				}
				case 3:
					num6 = num7;
					num8 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((view.LiveLogicId));
					goto IL_025e;
				case 13:
					if (num16 == 0)
					{
						num = 9;
						break;
					}
					goto IL_005c;
				case 14:
				{
					int num9 = num10;
					num11 = num12;
					if (num11 >= 0)
					{
						num13 = num9;
						num = 5;
					}
					else
					{
						num13 = num9;
						num = 12;
					}
					break;
				}
				case 0:
					num2 = 0;
					num3 = 0;
					num = ((_source == null) ? 7 : 8);
					break;
				case 4:
					num6 = num7;
					num8 = -1;
					goto IL_025e;
				case 6:
					{
						((BattleDetailsPopup)(this)).SetHealthVisible((((byte)(1))) != 0);
						((BattleDetailHealthGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup)).SetHealthInfo((num2), (num3), (num4), (num5));
						return;
					}
					IL_005c:
					num = 6;
					break;
					IL_0234:
					num15 = num14;
					num = 2;
					break;
					IL_025e:
					num12 = num8;
					num10 = num6;
					num = 14;
					break;
					IL_02a6:
					num16 = num17;
					num = 13;
					break;
				}
			}
		}

		private void FreshBuff(BattleWorldSnapshot snapshot, MemberView view)
		{
			int num = 8;
			int num3 = default;
			int num12 = default;
			int num4 = default;
			int num5 = default;
			int num11 = default;
			int num7 = default;
			int num8 = default;
			CToken current = default;
			int num2 = default;
			CToken cToken = default;
			CBuffView cBuffView = default;
			BuffSortItem buffSortItem = default;
			int num9 = default;
			while (true)
			{
				int num10;
				switch (num)
				{
				case 7:
					num3 = num12;
					num4 = -1;
					if (num5 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0150;
				case 3:
					num11 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((view.LiveLogicId));
					num5 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((view.LiveTeamId));
					if (num11 < 0)
					{
						num10 = -1;
						goto IL_01ef;
					}
					num = 5;
					break;
				case 5:
					num10 = ((BattleWorldSnapshot)(snapshot)).UnitAt((num11)).NumericStart;
					goto IL_01ef;
				case 2:
				{
					ref BattleWorldTeam reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num5));
					num4 = reference.NumericStart;
					((BattleDetailsPopup)(this)).AppendBuffSort((BattleWorldSnapshot)(snapshot), (reference.BuffStart), (reference.BuffCount), (((byte)(1))) != 0);
					goto IL_0150;
				}
				case 0:
					num7 = 0;
					num8 = 0;
					if (num11 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0138;
				case 6:
					((BattleDetailsPopup)(this)).RefreshBuffItems();
					return;
				case 4:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num11));
					((BattleDetailsPopup)(this)).AppendBuffSort((BattleWorldSnapshot)(snapshot), (battleWorldUnit.BuffStart), (battleWorldUnit.BuffCount), (((byte)(0))) != 0);
					num7 = battleWorldUnit.TokenStateStart;
					num8 = battleWorldUnit.TokenStateCount;
					goto IL_0138;
				}
				default:
					_buffDatas.Clear();
					_buffSort.Clear();
					num = ((snapshot == null || view == null) ? 6 : 3);
					break;
				case 1:
					{
						_buffSort.Sort(BuffSort);
						List<CToken>.Enumerator enumerator = ((TbToken)(((Tables)(CfgManager.tables)).TbToken)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0262:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CToken)(current)).State == 0)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										if (_buffDatas.Count >= 6)
										{
											goto end_IL_023b;
										}
										num = 2;
										continue;
									case 5:
										num2 = BattleDetailsPopup.TokenHold((BattleWorldSnapshot)(snapshot), (num3), (num4), (cfg.numeric.ENumericId)((int)((CToken)(current)).HoldNum));
										if (num2 > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 6;
											continue;
										}
										break;
									case 6:
									{
										int num6 = ((BattleWorldSnapshot)(snapshot)).TokenState((num7), (num8), (ETokenType)((int)((CToken)(current)).Type));
										cToken = ((ETokenType)((int)((CToken)(current)).Type)).GetTokenCfg((num6));
										if (cToken != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									case 2:
										if (num5 >= 0)
										{
											num = 5;
											continue;
										}
										goto end_IL_023b;
									case 0:
										_buffDatas.Add(new TokenBuffData
										{
											Icon = ((CToken)(cToken)).Icon,
											num = num2,
											Name = ((CToken)(cToken)).Name,
											Desc = ((CToken)(cToken)).Desc,
											Type = ((CToken)(current)).Type
										});
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_023b;
									}
									goto IL_0262;
									continue;
									end_IL_023b:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 6:
								if (_buffDatas.Count < 6)
								{
									num = 4;
									break;
								}
								goto IL_048c;
							case 1:
								cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((buffSortItem.Id), (buffSortItem.Level));
								if (cBuffView != null)
								{
									num = 7;
									break;
								}
								goto IL_057f;
							case 4:
								buffSortItem = _buffSort[num9];
								if (buffSortItem.ViewState != (EBuffViewState)2)
								{
									num = 1;
									break;
								}
								goto IL_057f;
							case 7:
								_buffDatas.Add(new Item_Buff_SkillData
								{
									Icon = ((CBuffView)(cBuffView)).Icon,
									num = ExprUtility.Xor((-2097817526), (-2097817525)),
									Name = ((CBuffView)(cBuffView)).Name,
									Desc = ((CBuffView)(cBuffView)).Desc
								});
								goto IL_057f;
							case 2:
								num9 += 1;
								goto IL_0466;
							case 5:
								if (num9 < _buffSort.Count)
								{
									num = 6;
									break;
								}
								goto IL_048c;
							default:
								num9 = 0;
								goto IL_0466;
							case 3:
								{
									((BattleDetailsPopup)(this)).RefreshBuffItems();
									return;
								}
								IL_057f:
								num = 2;
								break;
								IL_0466:
								num = 5;
								break;
								IL_048c:
								num = 3;
								break;
							}
						}
					}
					IL_01ef:
					num12 = num10;
					num = 7;
					break;
					IL_0150:
					num = 0;
					break;
					IL_0138:
					num = 1;
					break;
				}
			}
		}

		private void AppendBuffSort(BattleWorldSnapshot snapshot, int start, int count, bool isTeam)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					ref BattleWorldBuff reference = ref ((BattleWorldSnapshot)(snapshot)).BuffAt((ExprUtility.Add((start), (num2))));
					_buffSort.Add(new BuffSortItem
					{
						Handler = reference.Handler,
						Id = reference.BuffId,
						Level = reference.Level,
						ViewState = reference.ViewState,
						IsTeam = isTeam
					});
					num2 += 1;
					break;
				}
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 2;
			}
		}

		private unsafe static int TokenHold(BattleWorldSnapshot snapshot, int unitNumeric, int teamNumeric, cfg.numeric.ENumericId hold)
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 1:
				{
					int num4 = num3;
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((teamNumeric), (cfg.numeric.ENumericId)((int)hold));
					num3 = num4 + ((FP*)((nint)(&fP)))->AsInt();
					break;
				}
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (unitNumeric >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					if (teamNumeric >= 0)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						int num2 = num3;
						fP = ((BattleWorldSnapshot)(snapshot)).Numeric((unitNumeric), (cfg.numeric.ENumericId)((int)hold));
						num3 = ExprUtility.Add((num2), (((FP*)((nint)(&fP)))->AsInt()));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num3;
		}

		private static int CompareBuff(BuffSortItem a, BuffSortItem b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!a.IsTeam)
					{
						return -1;
					}
					num = 3;
					break;
				case 3:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				default:
					num = ((a.IsTeam != b.IsTeam) ? 6 : 5);
					break;
				case 5:
					num = ((a.Handler >= b.Handler) ? 2 : 4);
					break;
				case 2:
					if (a.Handler > b.Handler)
					{
						return -1;
					}
					num = 1;
					break;
				case 4:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		private Item_Buff_Skill CreateBuff(int idx)
		{
			Item_Buff_Skill item_Buff_Skill = YIUIFactory.Instantiate<Item_Buff_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_BuffYIUIMatchUIElementSlot.rectTransform));
			((Item_Buff_Skill)(item_Buff_Skill)).SetTipsCallback((Action<RectTransform, string, string>)((Action<RectTransform, string, string>)((RectTransform pressRect, string name, string desc) =>
			{
				((BattleDetailsPopup)(this)).ShowBuffTips((idx), (RectTransform)(pressRect), (string)(name), (string)(desc));
			})));
			return item_Buff_Skill;
		}

		private void SetBuffData(Item_Buff_SkillData data, Item_Buff_Skill item, int idx)
		{
			((Item_Buff_Skill)(item)).SetData((Item_Buff_SkillData)(data));
		}

		private void FreshSkill(MemberView view, BattleWorldSnapshot snapshot)
		{
			int num = 6;
			TeamPresetComponent teamPresetComponent = default;
			List<CNumericSkill> value = default;
			BattleDetailsPopup battleDetailsPopup4 = default;
			BattleDetailsPopup battleDetailsPopup = default;
			int ownedSkillReady = default;
			CNumericSkill current = default;
			SkillGroupBucket value2 = default;
			ECharacterPassiveType eCharacterPassiveType = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			int num3 = default;
			ref BattleWorldUnit reference2 = default;
			ref BattleWorldSkill reference = default;
			SkillGroupBucket value4 = default;
			CNumericSkill value5 = default;
			int num2 = default;
			bool flag = default;
			CNumericSkill cNumericSkill = default;
			CNumericSkill cNumericSkill3 = default;
			SkillGroupBucket value3 = default;
			Item_SkillBar_SkillData item = default;
			while (true)
			{
				BattleDetailsPopup battleDetailsPopup3;
				BattleDetailsPopup battleDetailsPopup2;
				int num4;
				switch (num)
				{
				case 5:
					if (!((TeamPresetComponent)(teamPresetComponent)).numericSkillList.TryGetValue(new Vector2_Int(view.ConfigId, view.StyleId), out value) || value == null)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					battleDetailsPopup3 = battleDetailsPopup4;
					if (view.LiveLogicId != 0)
					{
						battleDetailsPopup4 = battleDetailsPopup3;
						num = 1;
						break;
					}
					goto IL_00e8;
				case 1:
					battleDetailsPopup2 = battleDetailsPopup4;
					num4 = ((snapshot != null) ? 1 : 0);
					goto IL_00f6;
				case 3:
					battleDetailsPopup._ownedSkillReady = (byte)ownedSkillReady != 0;
					_skillDatas.Clear();
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent != null)
					{
						num = 5;
						break;
					}
					return;
				default:
					battleDetailsPopup3 = this;
					if (view != null)
					{
						battleDetailsPopup4 = battleDetailsPopup3;
						num = 0;
						break;
					}
					goto IL_00e8;
				case 2:
					battleDetailsPopup2 = battleDetailsPopup4;
					num4 = 1;
					goto IL_00f6;
				case 4:
					{
						Dictionary<int, SkillGroupBucket> dictionary = new Dictionary<int, SkillGroupBucket>();
						Dictionary<long, CNumericSkill> dictionary2 = new Dictionary<long, CNumericSkill>();
						List<CNumericSkill>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0182:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 15:
										Log.Warning((string)(ZString.Format((string)("[BattleDetailsPopup]技能类型识别失败 PSkillID={0} PSkillLevel={1} vType={2} style={3}"), (((CNumericSkill)(current)).PSkillID), (((CNumericSkill)(current)).PSkillLevel), (view.ConfigId), (view.StyleId))));
										break;
									case 0:
										if (((CNumericSkill)(current)).PSkillID != 0)
										{
											num = 1;
											continue;
										}
										break;
									case 19:
										if (((CNumericSkill)(current)).PSkillLevel > value2.UnlockedMaxLevel)
										{
											goto IL_02a2;
										}
										goto IL_02f1;
									case 14:
										num = ((!dictionary.TryGetValue(((CNumericSkill)(current)).PSkillID, out value2)) ? 7 : 2);
										continue;
									case 2:
										if (((CNumericSkill)(current)).PSkillLevel < ((CNumericSkill)(value2.LowestConf)).PSkillLevel)
										{
											num = 4;
											continue;
										}
										goto IL_045b;
									case 7:
										value2 = new SkillGroupBucket
										{
											LowestConf = current,
											HighestConf = current,
											SkillType = eCharacterPassiveType
										};
										goto IL_028a;
									case 4:
										value2.LowestConf = current;
										goto IL_045b;
									case 13:
										value2.UnlockedMaxLevel = ((CNumericSkill)(current)).PSkillLevel;
										value2.UnlockedConf = current;
										goto IL_02f1;
									case 17:
										if (eCharacterPassiveType != (ECharacterPassiveType)6)
										{
											break;
										}
										goto IL_0224;
									case 18:
										if (eCharacterPassiveType != (ECharacterPassiveType)5)
										{
											num = 16;
											continue;
										}
										goto IL_0224;
									case 1:
										characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(current)).PSkillID), (((CNumericSkill)(current)).PSkillLevel)) as CharacterPassiveSkill;
										num = ((characterPassiveSkill == null) ? 15 : 10);
										continue;
									case 11:
										dictionary[((CNumericSkill)(current)).PSkillID] = value2;
										dictionary2[BattleDetailsPopup.SkillConfKey((((CNumericSkill)(current)).PSkillID), (((CNumericSkill)(current)).PSkillLevel))] = current;
										break;
									case 8:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0126;
									case 6:
										if (value2.UnlockedConf != null)
										{
											num = 19;
											continue;
										}
										goto IL_02a2;
									case 16:
										if (eCharacterPassiveType != (ECharacterPassiveType)ExprUtility.Add((2018297415), (-2018297411)))
										{
											num = 17;
											continue;
										}
										goto IL_0224;
									case 5:
										if (((CNumericSkill)(current)).PSkillLevel > ((CNumericSkill)(value2.HighestConf)).PSkillLevel)
										{
											num = 12;
											continue;
										}
										goto IL_028a;
									case 10:
										eCharacterPassiveType = ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType;
										if (eCharacterPassiveType != (ECharacterPassiveType)3)
										{
											num = 18;
											continue;
										}
										goto IL_0224;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 12:
										value2.HighestConf = current;
										goto IL_028a;
									case 9:
										{
											if (((CNumericSkill)(current)).UnlockValue <= view.Willpower)
											{
												num = 6;
												continue;
											}
											goto IL_02f1;
										}
										IL_028a:
										num = 9;
										continue;
										IL_02f1:
										num = 11;
										continue;
										IL_045b:
										num = 5;
										continue;
										IL_02a2:
										num = 13;
										continue;
										IL_0224:
										num = 14;
										continue;
									}
									goto IL_0182;
									continue;
									end_IL_0126:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (view.LiveLogicId != 0)
								{
									num = 10;
									break;
								}
								goto IL_0624;
							case 3:
								if (num3 < reference2.SkillCount)
								{
									num = 0;
									break;
								}
								goto IL_0624;
							case 4:
								num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0708;
							case 9:
								if (reference.Level > value4.OwnedMaxLevel)
								{
									num = 8;
									break;
								}
								goto IL_055f;
							case 8:
								dictionary2.TryGetValue(BattleDetailsPopup.SkillConfKey((reference.SkillId), (reference.Level)), out value5);
								if (value5 != null)
								{
									num = 7;
									break;
								}
								goto IL_055f;
							case 10:
								num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((view.LiveLogicId));
								if (num2 >= 0)
								{
									num = 11;
									break;
								}
								goto IL_0624;
							default:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								if (snapshot != null)
								{
									num = 5;
									break;
								}
								goto IL_0624;
							case 6:
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								if (dictionary.TryGetValue(reference.SkillId, out value4))
								{
									num = 9;
									break;
								}
								goto IL_055f;
							case 0:
								reference = ref ((BattleWorldSnapshot)(snapshot)).SkillAt((ExprUtility.Add((reference2.SkillStart), (num3))));
								if (reference.SourceType == (EPSkillSourceType)3)
								{
									num = 6;
									break;
								}
								goto IL_055f;
							case 7:
								value4.OwnedMaxLevel = reference.Level;
								value4.OwnedConf = value5;
								dictionary[reference.SkillId] = value4;
								goto IL_055f;
							case 11:
								reference2 = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0708;
							case 2:
								{
									Dictionary<int, SkillGroupBucket>.Enumerator enumerator2 = dictionary.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0834:
											num = 4;
											while (true)
											{
												CNumericSkill cNumericSkill2;
												switch (num)
												{
												case 0:
													goto IL_078f;
												case 5:
													cNumericSkill = cNumericSkill3;
													num = ((cNumericSkill != null) ? 2 : 1);
													continue;
												case 6:
													cNumericSkill2 = value3.UnlockedConf;
													break;
												case 4:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0767;
													}
													num = 3;
													continue;
												case 1:
													item = SkillBarData.ToSkillData((CNumericSkill)(value3.LowestConf), (ECharacterPassiveType)((int)value3.SkillType), (((byte)(0))) != 0);
													item.isLock = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
													goto IL_0840;
												default:
													value3 = enumerator2.Current.Value;
													if (!flag)
													{
														num = 6;
														continue;
													}
													cNumericSkill2 = value3.OwnedConf;
													break;
												case 2:
													{
														item = SkillBarData.ToSkillData((CNumericSkill)(cNumericSkill), (ECharacterPassiveType)((int)value3.SkillType), (((byte)(0))) != 0);
														item.isLock = (byte)(0) != 0;
														goto IL_0840;
													}
													IL_0840:
													num = 0;
													continue;
												}
												cNumericSkill3 = cNumericSkill2;
												num = 5;
												continue;
												IL_078f:
												_skillDatas.Add(item);
												goto IL_0834;
												continue;
												end_IL_0767:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											_skillDatas.RemoveRange(8, _skillDatas.Count - 8);
											return;
										default:
											if (_skillDatas.Count != 8)
											{
												num = 1;
												break;
											}
											return;
										case 1:
											Log.Error((string)(ZString.Format((string)("[BattleDetailsPopup]技能数量异常 期望={0} 实际={1} vType={2} style={3}"), (8), (_skillDatas.Count), (view.ConfigId), (view.StyleId))));
											if (_skillDatas.Count > 8)
											{
												num = 0;
												break;
											}
											return;
										}
									}
								}
								IL_055f:
								num = 4;
								break;
								IL_0708:
								num = 3;
								break;
								IL_0624:
								num = 2;
								break;
							}
						}
					}
					IL_00f6:
					ownedSkillReady = num4;
					battleDetailsPopup = battleDetailsPopup2;
					num = 3;
					break;
					IL_00e8:
					battleDetailsPopup4 = battleDetailsPopup3;
					num = 2;
					break;
				}
			}
		}

		private static long SkillConfKey(int pskillId, int level)
		{
			return ((long)pskillId << 32) | (uint)level;
		}

		private static int SortOrderOfSkillType(ECharacterPassiveType t)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 1;
				case 2:
					return 0;
				case 0:
					return 99;
				}
				switch (t - 3)
				{
				case ECharacterPassiveType.Other:
					num = 2;
					break;
				case ECharacterPassiveType.State:
					return 2;
				case ECharacterPassiveType.Chess:
					num = 1;
					break;
				case ECharacterPassiveType.Passive:
					return 3;
				default:
					num = 0;
					break;
				}
			}
		}

		private void ApplySkillDatasToUI(bool instant = false)
		{
			int num = 0;
			int num2 = default;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_0099;
				case 3:
					((UIBase)(item_SkillBar_Skill)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00ce;
				case 1:
					((UIBase)(item_SkillBar_Skill)).SetActive((((byte)(1))) != 0);
					((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetData((_skillDatas[num2]), ((instant ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ce;
				case 6:
					if (num2 >= count)
					{
						return;
					}
					num = 2;
					break;
				default:
					count = ((BattleDetailsPopupBase)(this)).Item_SkillBar_SkillList.Count;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0099;
				case 5:
					num = ((num2 < _skillDatas.Count) ? 1 : 3);
					break;
				case 2:
					{
						item_SkillBar_Skill = ((BattleDetailsPopupBase)(this)).Item_SkillBar_SkillList[num2];
						if (item_SkillBar_Skill != null)
						{
							num = 5;
							break;
						}
						goto IL_00ce;
					}
					IL_00ce:
					num = 4;
					break;
					IL_0099:
					num = 6;
					break;
				}
			}
		}

		private unsafe void RefreshDynamicSkillData(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot == null)
			{
				return;
			}
			int num2 = default;
			Item_SkillBar_SkillData value = default;
			ref BattleWorldUnit reference = default;
			int num3 = default;
			bool silenced = default;
			bool flag = default;
			SkillBarData.Runtime runtime = default;
						goto __obf_state_174_default;
			__obf_state_174_8:
				if (num2 >= _skillDatas.Count)
				{
					return;
				}
				goto __obf_state_174_7;
			__obf_state_174_5:
				_skillDatas[num2] = value;
				goto IL_00ad;
			__obf_state_174_9:
				reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3));
				if (!SkillBarData.HasRuntimeSkills((BattleWorldSnapshot)(snapshot), (reference.SkillStart), (reference.SkillCount)))
				{
					return;
				}
				goto __obf_state_174_3;
			__obf_state_174_default:
				num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
				if (num3 < 0)
				{
					return;
				}
				goto __obf_state_174_9;
			__obf_state_174_11:
				value.isSilenced = silenced;
				if (value.ID != 0)
				{
					goto __obf_state_174_4;
				}
				goto IL_02aa;
			__obf_state_174_2:
				value.isSilenced = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				value.isInsufficient = (byte)(0) != 0;
				_skillDatas[num2] = value;
				goto IL_00ad;
			__obf_state_174_3:
				silenced = reference.Silenced;
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num2 = 0;
				goto IL_00b9;
			__obf_state_174_12:
				if (value.isLock)
				{
					goto IL_01b9;
				}
				goto __obf_state_174_11;
			__obf_state_174_4:
				if (SkillBarData.TryResolve((BattleWorldSnapshot)(snapshot), (reference.SkillStart), (reference.SkillCount), (value.ID), (value.Level), out runtime))
				{
					goto __obf_state_174_0;
				}
				goto IL_02aa;
			__obf_state_174_0:
				value.isInsufficient = runtime.AttrInsufficient;
				goto IL_01d1;
			__obf_state_174_7:
				value = _skillDatas[num2];
				if (value.EChangeSkillType != (ECharacterPassiveType)3)
				{
					goto __obf_state_174_12;
				}
				goto IL_01b9;
			__obf_state_174_1:
				flag = (byte)(1) != 0;
				Log.Warning((string)(ZString.Format((string)("[BattleDetailsPopup]技能运行时数据缺失 logicId={0} PSkillID={1} PSkillLevel={2} vType={3} 技能槽={4}"), (logicId), (value.ID), (value.Level), (reference.ConfigId), (reference.SkillCount))));
				goto IL_01d1;
			__obf_state_174_10:
				{
					num2 += 1;
					goto IL_00b9;
				}
			IL_00ad:
				goto __obf_state_174_10;
			IL_01b9:
				goto __obf_state_174_2;
			IL_00b9:
				goto __obf_state_174_8;
			IL_02aa:
				if (!flag)
				{
					goto __obf_state_174_1;
				}
				goto IL_01d1;
			IL_01d1:
				goto __obf_state_174_5;


		}

		private void FreshFeatures(BattleWorldSnapshot snapshot)
		{
			int num = 1;
			TeamMemberDataSource teamMemberDataSource = default;
			List<int> list = default;
			object obj = default;
			int current = default;
			CFeature cFeature = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((TeamMemberDataSource)(teamMemberDataSource)).GetFeatureIds((BattleWorldSnapshot)(snapshot));
					goto IL_0090;
				case 0:
					list = (List<int>)obj;
					if (list != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					obj2 = null;
					goto IL_0090;
				default:
				{
					_featureDatas.Clear();
					_featureIds.Clear();
					TeamMemberDataSource source = _source;
					if (source == null)
					{
						teamMemberDataSource = source;
						num = 4;
					}
					else
					{
						teamMemberDataSource = source;
						num = 2;
					}
					continue;
				}
				case 3:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0137:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b1;
										}
										num = 2;
										continue;
									case 3:
										_featureIds.Add(current);
										_featureDatas.Add(new Item_FeatureIcon_SmallData
										{
											Icon = ((CFeature)(cFeature)).Icon,
											Rarity = (int)((CFeature)(cFeature)).Rarity
										});
										break;
									default:
										current = enumerator.Current;
										if (_featureDatas.Count >= 18)
										{
											goto end_IL_00b1;
										}
										num = 1;
										continue;
									case 1:
										cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current));
										if (cFeature != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0137;
									continue;
									end_IL_00b1:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_0090:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_featureDatas.Add(new Item_FeatureIcon_SmallData
					{
						IsEmpty = ((byte)(1) != 0)
					});
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_021f;
				default:
					num2 = _featureDatas.Count;
					goto IL_021f;
				case 2:
					num = ((num2 >= 18) ? 3 : 1);
					break;
				case 3:
					{
						YIUIMatchUIElementHelper.MatchUIElement((List<Item_FeatureIcon_SmallData>)(_featureDatas), (List<Item_FeatureIcon_Small>)(_featureItems), (Func<int, Item_FeatureIcon_Small>)(new Func<int, Item_FeatureIcon_Small>(CreateFeature)), (Action<Item_FeatureIcon_SmallData, Item_FeatureIcon_Small, int>)(new Action<Item_FeatureIcon_SmallData, Item_FeatureIcon_Small, int>(SetFeatureData)), (RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_ListYIUIMatchUIElementSlot.rectTransform));
						return;
					}
					IL_021f:
					num = 2;
					break;
				}
			}
		}

		private FP? FeatureTotalCost()
		{
			int num = 13;
			TeamMemberDataSource teamMemberDataSource = default;
			BattleBuildConf battleBuildConf = default;
			int num6 = default;
			int? num2 = default;
			int? num3 = default;
			while (true)
			{
				int num5;
				int? num4;
				switch (num)
				{
				case 4:
					if (_curView.LiveTeamId != 0)
					{
						num = 0;
						break;
					}
					goto IL_00e5;
				case 7:
				{
					BattleBuildConf battleBuildConf2 = ((TeamMemberDataSource)(teamMemberDataSource)).BattleConf;
					if (battleBuildConf2 == null)
					{
						battleBuildConf = battleBuildConf2;
						num = 8;
					}
					else
					{
						battleBuildConf = battleBuildConf2;
						num = 1;
					}
					break;
				}
				case 2:
					return null;
				case 5:
				{
					TeamMemberDataSource source = _source;
					if (source == null)
					{
						teamMemberDataSource = source;
						num = 9;
					}
					else
					{
						teamMemberDataSource = source;
						num = 7;
					}
					break;
				}
				case 0:
					num = ((_source != null) ? 10 : 12);
					break;
				default:
					if (_curView != null)
					{
						num = 4;
						break;
					}
					goto IL_00e5;
				case 12:
					num5 = 0;
					goto IL_016b;
				case 1:
					num4 = battleBuildConf.TotalCost;
					goto IL_01ac;
				case 11:
					return (FP)(num6);
				case 9:
					num4 = null;
					goto IL_01ac;
				case 10:
					num5 = ((TeamMemberDataSource)(_source)).TotalCost;
					goto IL_016b;
				case 8:
					num4 = null;
					goto IL_01ac;
				case 3:
					num2 = num3;
					num = (num2.HasValue ? 6 : 2);
					break;
				case 6:
					{
						return (FP)(num2.GetValueOrDefault());
					}
					IL_01ac:
					num3 = num4;
					num = 3;
					break;
					IL_016b:
					num6 = num5;
					num = 11;
					break;
					IL_00e5:
					num = 5;
					break;
				}
			}
		}

		private void ShowFeatureTips()
		{
						goto __obf_state_175_default;
			__obf_state_175_default:
				if (_curView != null)
				{
					goto __obf_state_175_2;
				}
				return;
			__obf_state_175_2:
				if (_featureIds.Count != 0)
				{
					goto __obf_state_175_0;
				}
				return;
			__obf_state_175_0:
				{
					HashSet<int> hashSet = ((TeamMemberDataSource)(_source)).GetAgainstWinFeatureIds((IReadOnlyList<int>)(_featureIds));
					((Popup_TeamFeatures)(((BattleDetailsPopupBase)(this)).u_UIPopup_TeamFeatures)).SetData((List<int>)(_featureIds), (HashSet<int>)(hashSet), (((byte)(1))) != 0, (((BattleDetailsPopup)(this)).FeatureTotalCost()));
					((ETTask)(((Popup_TeamFeatures)(((BattleDetailsPopupBase)(this)).u_UIPopup_TeamFeatures)).Show())).Coroutine();
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComBtn_Close_FeatureTipUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30077), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}


		}

		private void HideFeatureTips()
		{
			((ETTask)(((Popup_TeamFeatures)(((BattleDetailsPopupBase)(this)).u_UIPopup_TeamFeatures)).Hide())).Coroutine();
			((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComBtn_Close_FeatureTipUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private Item_FeatureIcon_Small CreateFeature(int idx)
		{
			return YIUIFactory.Instantiate<Item_FeatureIcon_Small>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_ListYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetFeatureData(Item_FeatureIcon_SmallData data, Item_FeatureIcon_Small item, int idx)
		{
			((Item_FeatureIcon_Small)(item)).SetData((Item_FeatureIcon_SmallData)(data));
		}

		private void FreshNameInfo(MemberView view)
		{
			CCharacter cCharacter = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
						goto __obf_state_176_default;
			__obf_state_176_1:
				((BattleDetailNameGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup)).SetVTypeName((string)(((CUnit)(cCharacter)).Name));
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
				if (cIPCharacter != null)
				{
					goto __obf_state_176_0;
				}
				goto IL_0026;
			__obf_state_176_default:
				((BattleDetailNameGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup)).SetName((string)(string.Empty));
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((view.ConfigId));
				if (cCharacter != null)
				{
					goto __obf_state_176_1;
				}
				goto IL_0026;
			__obf_state_176_0:
				((BattleDetailNameGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup)).SetName((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name));
				goto IL_0026;
			__obf_state_176_2:
				{
					((BattleDetailNameGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup)).SetWillpower((view.Willpower));
					((BattleDetailNameGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup)).SetScore((view.TotalScore));
					return;
				}
			IL_0026:
				goto __obf_state_176_2;


		}

		public void OnUpdate()
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_177_default;
			__obf_state_177_5:
				if (_curView.LiveLogicId == 0)
				{
					return;
				}
				goto __obf_state_177_4;
			__obf_state_177_0:
				if (!_ownedSkillReady)
				{
					goto __obf_state_177_6;
				}
				goto IL_009a;
			__obf_state_177_default:
				if (_curView == null)
				{
					return;
				}
				goto __obf_state_177_5;
			__obf_state_177_4:
				_dynamicRefreshFrameCounter = ExprUtility.Add((_dynamicRefreshFrameCounter), (1));
				if (_dynamicRefreshFrameCounter < 3)
				{
					return;
				}
				goto __obf_state_177_1;
			__obf_state_177_7:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((_curView.LiveLogicId)) < 0)
				{
					return;
				}
				goto __obf_state_177_0;
			__obf_state_177_6:
				((BattleDetailsPopup)(this)).FreshSkill((MemberView)(_curView), (BattleWorldSnapshot)(battleWorldSnapshot));
				goto IL_009a;
			__obf_state_177_1:
				{
					_dynamicRefreshFrameCounter = 0;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((408203719));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_177_7;
				}
			__obf_state_177_3:
				{
					((BattleDetailsPopup)(this)).RefreshDynamicSkillData((BattleWorldSnapshot)(battleWorldSnapshot), (_curView.LiveLogicId));
					((BattleDetailsPopup)(this)).ApplySkillDatasToUI((((byte)(0))) != 0);
					((BattleDetailsPopup)(this)).FreshBuff((BattleWorldSnapshot)(battleWorldSnapshot), (MemberView)(_curView));
					((BattleDetailsPopup)(this)).RefreshHealth((BattleWorldSnapshot)(battleWorldSnapshot), (MemberView)(_curView));
					((BattleDetailsPopup)(this)).BuildLiveAttrDic((BattleWorldSnapshot)(battleWorldSnapshot), (_curView.LiveLogicId));
					((BattleDetailValueGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(_liveAttrDic));
					((BattleDetailResistGroup)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup)).SetInfo((Dictionary<cfg.numeric.ENumericId, FP>)(_liveAttrDic));
					return;
				}
			IL_009a:
				goto __obf_state_177_3;


		}

		private void SetPage(int page)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (curPage == page)
					{
						return;
					}
					break;
				case 0:
					((BattleDetailsPopup)(this)).ApplyPage((page));
					return;
				}
				num = 0;
			}
		}

		private void ApplyPage(int page)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((BattleDetailsPopup)(this)).HideFeatureTips();
					curPage = page;
					if (_curView == null)
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_SpecificRectTransform)).gameObject)).SetActive((((page == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleDetailsPopupBase)(this)).u_ComPnl_AttrRectTransform)).gameObject)).SetActive((((page == (1)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static bool IsEnemyCharacterUnlocked(EBattleIntelType unlockStatus, int index)
		{
			int num = 5;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					eBattleIntelType = (EBattleIntelType)16;
					goto IL_004e;
				case 7:
					eBattleIntelType = (EBattleIntelType)32;
					goto IL_004e;
				case 3:
					return (byte)(1) != 0;
				case 6:
					eBattleIntelType = (EBattleIntelType)8;
					goto IL_004e;
				case 2:
					num = (index - (1)) switch
					{
						2 => 7, 
						1 => 1, 
						0 => 6, 
						_ => 4, 
					};
					break;
				default:
					num = ((unlockStatus != (EBattleIntelType)-1) ? 2 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					{
						return ExprUtility.And(((int)unlockStatus), ((int)eBattleIntelType)) == (int)eBattleIntelType;
					}
					IL_004e:
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventClickAttrAction()
		{
		}

		[AsyncStateMachine(typeof(<Hide>d__82))]
		public unsafe ETTask Hide()
		{
			<Hide>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCloseAction()
		{
			((ETTask)(((BattleDetailsPopup)(this)).Hide())).Coroutine();
		}

		protected override void OnEventClickSpecificAction()
		{
		}

		static BattleDetailsPopup()
		{
			Item_InBattle_SideTabData[] array = new Item_InBattle_SideTabData[2];
			array[0] = new Item_InBattle_SideTabData
			{
				Name = "特性",
				Icon = "TabAttr"
			};
			array[1] = new Item_InBattle_SideTabData
			{
				Name = "属性",
				Icon = "TabFeature"
			};
			SideTabDatas = array;
		}
	}
}
