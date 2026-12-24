namespace VGame.YIUI.DungeonPrep
{
	public sealed class TeamView : TeamViewBase, IYIUIOpen<TeamViewOpenArgs>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass41_0
		{
			public Dictionary<cfg.Cultivation.ESpecialityType, int> specialityTotal;

			internal void <UpdateSpecialitiesAsync>b__0(cfg.Cultivation.ESpecialityType type, Item_OptionCard item, int idx)
			{
				((Item_OptionCard)(item)).Update((cfg.Cultivation.ESpecialityType)((int)type), (specialityTotal[type]));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass59_0
		{
			public TeamView <>4__this;

			public int slotIndex;

			internal void <RegisterTeamRoleDrag>b__0(PointerEventData e)
			{
				((TeamView)(<>4__this)).OnRoleBeginDrag((slotIndex), (PointerEventData)(e));
			}

			internal void <RegisterTeamRoleDrag>b__1(PointerEventData e)
			{
				((TeamView)(<>4__this)).OnRoleDrag((slotIndex), (PointerEventData)(e));
			}

			internal void <RegisterTeamRoleDrag>b__2(PointerEventData e)
			{
				((TeamView)(<>4__this)).OnRoleEndDrag((slotIndex), (PointerEventData)(e));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureTeamRoleSlotsAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamView CS$<>8__locals8 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num3 = default;
					int[] array = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							num2 = ((yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed) ? 2 : 6);
							continue;
						case 6:
							Log.Warning((string)("[TeamView] 角色位创建未完成：" + yIUIAsyncMatchResult));
							break;
						case 8:
							num2 = ((num3 >= array.Length) ? 4 : 5);
							continue;
						case 4:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(array), (PooledUIElementCollection<Item_Dungeon_TeamRole>)(CS$<>8__locals8._teamRoleItems), (Action<int, Item_Dungeon_TeamRole, int>)((Action<int, Item_Dungeon_TeamRole, int>)((int idx, Item_Dungeon_TeamRole item, int i) =>
							{
								((UnityEngine.Object)(item.OwnerGameObject)).name = (string)("Item_TeamRole_" + (i + ExprUtility.Xor((-2097817526), (-2097817525))));
								((UIBase)(CS$<>8__locals8)).AddUIBase((string)(((UnityEngine.Object)(item.OwnerGameObject)).name), (UIBase)(item));
								((TeamView)(CS$<>8__locals8)).RegisterTeamRoleDrag((Item_Dungeon_TeamRole)(item), (i));
							})), (RectTransform)(((TeamViewBase)(CS$<>8__locals8)).u_ComSlot_RoleListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0143;
						case 5:
							array[num3] = num3;
							num3 += 1;
							goto IL_01ab;
						default:
							if (!CS$<>8__locals8._teamRoleSlotsReady)
							{
								num2 = 9;
								continue;
							}
							break;
						case 9:
							array = new int[ExprUtility.Add((2018297415), (-2018297411))];
							num3 = 0;
							goto IL_01ab;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								CS$<>8__locals8._teamRoleSlotsReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								((TeamView)(CS$<>8__locals8)).RefreshCore((List<IPCharacterData>)(CS$<>8__locals8._currentCharacters), (((byte)(1))) != 0);
								break;
							}
							IL_01ab:
							num2 = 8;
							continue;
							IL_0143:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamViewOpenArgs args;

			public TeamView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamView teamView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019f;
						case 3:
							teamView.OnTeamChanged = args.OnTeamChanged;
							teamView._onFixedRoleClick = args.OnFixedRoleClick;
							teamView._teamID = args.TeamID;
							((TeamView)(teamView)).SetEditable(((args.Editable ? ((byte)1) : ((byte)0))) != 0);
							((TeamView)(teamView)).RefreshCore((List<IPCharacterData>)(args.Characters), (((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_019f;
						default:
							num2 = ((args != null) ? 3 : 2);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_019f:
							num2 = 5;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamView teamView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TeamView)(teamView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ab;
						default:
							num2 = ((num != (1)) ? 0 : 7);
							continue;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_team_switch"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((TeamView)(teamView)).EnsureTeamRoleSlotsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_018b;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ab:
							num2 = 1;
							continue;
							IL_018b:
							num2 = 4;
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
		private struct <UpdateSpecialitiesAsync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamView <>4__this;

			public List<IPCharacterData> characters;

			public bool playShow;

			private RectTransform <slot>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamView teamView = <>4__this;
				try
				{
					<>c__DisplayClass41_0 obj = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						obj = new <>c__DisplayClass41_0();
						obj.specialityTotal = new Dictionary<cfg.Cultivation.ESpecialityType, int>();
						List<cfg.Cultivation.ESpecialityType>.Enumerator enumerator = teamView._specialityData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_008a:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto end_IL_0079;
									}
									cfg.Cultivation.ESpecialityType current = enumerator.Current;
									obj.specialityTotal[current] = 0;
									goto IL_008a;
									continue;
									end_IL_0079:
									break;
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
								default:
									if (num < 0)
									{
										goto IL_00e6;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_00e6:
								num2 = 0;
							}
						}
						num2 = 1;
						IPCharacterData current2 = default;
						object obj2 = default;
						KeyValuePair<int, int> current3 = default;
						cfg.Cultivation.ESpecialityType key2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (characters != null)
								{
									goto IL_0130;
								}
								break;
							case 0:
							{
								List<IPCharacterData>.Enumerator enumerator2 = characters.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator2.MoveNext())
											{
												break;
											}
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												default:
													current2 = enumerator2.Current;
													obj2 = current2?.Specialities;
													num2 = 0;
													continue;
												case 0:
													if (obj2 != null)
													{
														num2 = 2;
														continue;
													}
													break;
												case 2:
												{
													Dictionary<int, int>.Enumerator enumerator3 = current2.Specialities.GetEnumerator();
													try
													{
														while (true)
														{
															IL_024d:
															num2 = 2;
															while (true)
															{
																switch (num2)
																{
																default:
																	current3 = enumerator3.Current;
																	key2 = (cfg.Cultivation.ESpecialityType)current3.Key;
																	if (obj.specialityTotal.ContainsKey(key2))
																	{
																		num2 = 0;
																		continue;
																	}
																	break;
																case 2:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_01d7;
																	}
																	num2 = 1;
																	continue;
																case 0:
																{
																	Dictionary<cfg.Cultivation.ESpecialityType, int> dictionary = obj.specialityTotal;
																	cfg.Cultivation.ESpecialityType key = key2;
																	dictionary[key] = ExprUtility.Add((dictionary[key]), (current3.Value));
																	break;
																}
																}
																goto IL_024d;
																continue;
																end_IL_01d7:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_02b0;
																}
																break;
															case 1:
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_02b0:
															num2 = 1;
														}
													}
													break;
												}
												}
												break;
											}
											continue;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_0302;
											}
											break;
										case 1:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0302:
										num2 = 1;
									}
								}
								break;
							}
							}
							break;
							IL_0130:
							num2 = 0;
						}
						num2 = 4;
					}
					else
					{
						num2 = 0;
					}
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a1;
						case 2:
						{
							YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (playShow && yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 1;
								break;
							}
							goto end_IL_033b;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_OptionCard>)(teamView._specialityItems), (RectTransform)(<slot>5__2), (UIAnimationAdapter.UIAnimEvent)(0));
							goto end_IL_033b;
						default:
							{
								<slot>5__2 = ((TeamViewBase)(teamView)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform;
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.ESpecialityType>)(teamView._specialityData), (PooledUIElementCollection<Item_OptionCard>)(teamView._specialityItems), (Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)(new Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>(obj.<UpdateSpecialitiesAsync>b__0)), (RectTransform)(<slot>5__2), (default)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_03a1;
							}
							IL_03a1:
							num2 = 2;
							break;
						}
						continue;
						end_IL_033b:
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
					<slot>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<slot>5__2 = null;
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

		private const string DefaultTeamName = "队伍";

		private const int HelpTitleTextID = 300776;

		private const int HelpTipsTextID = 300777;

		private const string SfxOpen = "Play_ui_system_team_switch";

		private readonly List<cfg.Cultivation.ESpecialityType> _specialityData = new List<cfg.Cultivation.ESpecialityType>(CultivationViewUtil.SpecialityOrder);

		private PooledUIElementCollection<Item_OptionCard> _specialityItems;

		private readonly List<CommissionRewardText> _rewardRows = new List<CommissionRewardText>();

		private PooledUIElementCollection<Item_Reward_Text> _rewardItems;

		private List<IPCharacterData> _currentCharacters = new List<IPCharacterData>();

		public Action<List<IPCharacterData>> OnTeamChanged;

		private bool _editable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private System.Action _onFixedRoleClick;

		private int _teamID;

		private PooledUIElementCollection<Item_Dungeon_TeamRole> _teamRoleItems;

		private bool _teamRoleSlotsReady;

		private const int InvalidSlotIndex = -1;

		private const int DragLayerSortingOrder = 10000;

		private int _dragSourceIndex = -1;

		private int _dragEndFrame = -1;

		private RectTransform _dragNormalRect;

		private RectTransform _dragOriginParent;

		private int _dragOriginSiblingIndex = -1;

		private Vector2 _dragOriginAnchoredPos;

		private Vector3 _dragOriginScale;

		private Vector3 _dragGrabOffset;

		private RectTransform _dragLayer;

		protected override void Initialize()
		{
			_rewardItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Reward_Text>((UIBase)(this));
			_specialityItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_OptionCard>((UIBase)(this));
			_teamRoleItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Dungeon_TeamRole>((UIBase)(this));
			((TeamView)(this)).SetEditable((((byte)(1))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((TeamView)(this)).CancelDrag();
		}

		protected override void OnDestroy()
		{
			((TeamView)(this)).CancelDrag();
			OnTeamChanged = null;
			_onFixedRoleClick = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		public unsafe ETTask<bool> OnOpen(TeamViewOpenArgs args)
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__21))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBtnHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((TeamViewBase)(this)).u_ComBtn_HelpRectTransform,
				title = Lang.GetText((300776), (((byte)(0))) != 0),
				desc = Lang.GetText((0x3EF6D892 ^ 1056067195), (((byte)(0))) != 0),
				corner = (TipsAlignCorner)3,
				dir = (TipsAlignDir)3,
				pivotOnVisualCorner = ((byte)(1) != 0)
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
			((TeamView)(this)).ApplyTeamRoleClick();
		}

		public void Refresh(List<IPCharacterData> characters)
		{
			((TeamView)(this)).RefreshCore((List<IPCharacterData>)(characters), (((byte)(0))) != 0);
		}

		private void RefreshCore(List<IPCharacterData> characters, bool playShow)
		{
			int num = 1;
			TeamView teamView3 = default;
			TeamView teamView = default;
			List<IPCharacterData> currentCharacters = default;
			while (true)
			{
				TeamView teamView2;
				List<IPCharacterData> list;
				switch (num)
				{
				case 2:
					teamView2 = teamView3;
					list = new List<IPCharacterData>();
					goto IL_005a;
				case 0:
					teamView2 = teamView3;
					list = new List<IPCharacterData>(characters);
					goto IL_005a;
				case 3:
					{
						teamView._currentCharacters = currentCharacters;
						((TeamView)(this)).UpdateTeamRoles((List<IPCharacterData>)(characters), ((playShow ? ((byte)1) : ((byte)0))) != 0);
						((TeamView)(this)).UpdateTeamInfo((List<IPCharacterData>)(characters), ((playShow ? ((byte)1) : ((byte)0))) != 0);
						((TeamView)(this)).UpdateDetailsInfo((List<IPCharacterData>)(characters));
						((TeamView)(this)).RefreshCommissionRunningTips();
						return;
					}
					IL_005a:
					currentCharacters = list;
					teamView = teamView2;
					num = 3;
					continue;
				}
				((TeamView)(this)).CancelDrag();
				if (characters == null)
				{
					teamView3 = this;
					num = 2;
				}
				else
				{
					teamView3 = this;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureTeamRoleSlotsAsync>d__26))]
		private unsafe ETTask EnsureTeamRoleSlotsAsync()
		{
			<EnsureTeamRoleSlotsAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenTeamPanel()
		{
						goto __obf_state_676_default;
			__obf_state_676_default:
				if (CommissionPrepUtil.IsRunning())
				{
					return;
				}
				goto __obf_state_676_2;
			__obf_state_676_1:
				if (((TeamView)(this)).IsDragJustEnded())
				{
					return;
				}
				goto __obf_state_676_0;
			__obf_state_676_2:
				if (_dragSourceIndex == -1)
				{
					goto __obf_state_676_1;
				}
				return;
			__obf_state_676_0:
				{
					int maxTeamCount = TeamView.ResolveMaxTeamCount();
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterCreatTeamPanel, CharacterCreatTeamParam>((CharacterCreatTeamParam)(new CharacterCreatTeamParam
					{
						InitialTeam = _currentCharacters,
						MaxTeamCount = maxTeamCount,
						OnComplete = OnTeamEditComplete
					}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}


		}

		private void OnTeamEditComplete(List<IPCharacterData> team)
		{
			int num = 1;
			Action<List<IPCharacterData>> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(team);
					return;
				}
				team = TeamView.TrimTeamForCommission((List<IPCharacterData>)(team));
				((TeamView)(this)).Refresh((List<IPCharacterData>)(team));
				Action<List<IPCharacterData>> onTeamChanged = OnTeamChanged;
				if (onTeamChanged == null)
				{
					action = onTeamChanged;
					num = 2;
				}
				else
				{
					action = onTeamChanged;
					num = 0;
				}
			}
		}

		private static int ResolveMaxTeamCount()
		{
			ScenarioComponent scenarioComponent = default;
						goto __obf_state_677_default;
			__obf_state_677_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent != null)
				{
					goto __obf_state_677_0;
				}
				goto IL_001a;
			__obf_state_677_0:
				if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
				{
					return TeamEntity.MaxMemberCnt;
				}
				goto IL_001a;
			__obf_state_677_1:
				{
					return 4;
				}
			IL_001a:
				goto __obf_state_677_1;


		}

		private static List<IPCharacterData> TrimTeamForCommission(List<IPCharacterData> team)
		{
			if (team == null)
			{
				team = new List<IPCharacterData>();
			}
			ScenarioComponent scenarioComponent = default;
						goto __obf_state_678_default;
			__obf_state_678_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent != null)
				{
					goto __obf_state_678_1;
				}
				goto IL_004a;
			__obf_state_678_1:
				if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
				{
					goto __obf_state_678_0;
				}
				goto IL_004a;
			__obf_state_678_0:
				if (team.Count > TeamEntity.MaxMemberCnt)
				{
					goto __obf_state_678_2;
				}
				goto IL_004a;
			__obf_state_678_2:
				{
					return team.GetRange(0, TeamEntity.MaxMemberCnt);
				}
			IL_004a:
				return team;


		}

		public void RefreshCommissionRunningTips()
		{
			((TeamView)(this)).ApplyTeamRoleClick();
			((TeamView)(this)).UpdateDetailsInfo((List<IPCharacterData>)(_currentCharacters));
			CommissionPrepUtil.ApplyCountDown((RectTransform)(((TeamViewBase)(this)).u_ComCountDownTipsRectTransform), (Tips_Commission_CountDown)(((TeamViewBase)(this)).u_UITips_Commission_CountDown));
		}

		private void ApplyTeamRoleClick()
		{
			int num = 9;
			int num2 = default;
			System.Action action = default;
			object obj2 = default;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					if (num2 >= ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems)).Count)
					{
						return;
					}
					num = 10;
					continue;
				case 6:
					obj = new System.Action(OpenTeamPanel);
					break;
				case 11:
					action = (System.Action)obj2;
					if (_teamRoleItems == null)
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).RefreshCommissionMask();
					num = (TeamView.IsCommissionLockedSlot((num2)) ? 4 : 3);
					continue;
				case 2:
					num2 = 0;
					goto IL_0075;
				case 5:
					num = ((!_editable) ? 0 : 6);
					continue;
				default:
					if (CommissionPrepUtil.IsRunning())
					{
						obj = null;
						break;
					}
					num = 5;
					continue;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0075;
				case 4:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetClickAction((System.Action)(new System.Action(ShowCommissionSlotLimitTips)));
					goto IL_006d;
				case 3:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetClickAction((System.Action)(action));
					goto IL_006d;
				case 0:
					obj = _onFixedRoleClick;
					break;
				case 10:
					{
						item_Dungeon_TeamRole = ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems))[(num2)];
						if (item_Dungeon_TeamRole != null)
						{
							num = 7;
							continue;
						}
						goto IL_006d;
					}
					IL_0075:
					num = 8;
					continue;
					IL_006d:
					num = 1;
					continue;
				}
				obj2 = obj;
				num = 11;
			}
		}

		private static bool IsCommissionLockedSlot(int slotIndex)
		{
			ScenarioComponent scenarioComponent = default;
						goto __obf_state_679_default;
			__obf_state_679_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent != null)
				{
					goto __obf_state_679_1;
				}
				goto IL_0026;
			__obf_state_679_2:
				return ((slotIndex < TeamEntity.MaxMemberCnt) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			__obf_state_679_1:
				if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
				{
					goto __obf_state_679_2;
				}
				goto IL_0026;
			__obf_state_679_0:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_679_0;


		}

		private static void ShowCommissionSlotLimitTips()
		{
			string text = Lang.GetText((ExprUtility.Add((1772848249), (-1772547507))), (((byte)(0))) != 0);
			int num = 0;
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((212625831));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		private void UpdateTeamRoles(List<IPCharacterData> characters, bool playShow)
		{
			int num;
			if (characters == null)
			{
				num = 10;
				goto IL_0008;
			}
			int num2 = characters.Count;
			goto IL_0209;
			IL_0209:
			int num3 = num2;
			num = 3;
			goto IL_0008;
			IL_0008:
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetEditable(((_editable ? ((byte)1) : ((byte)0))) != 0);
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetEmpty((((byte)(0))) != 0);
					goto IL_01fe;
				case 3:
					num5 = num3;
					if (_teamRoleItems == null)
					{
						return;
					}
					num = 1;
					continue;
				case 8:
					num = ((num4 < num5) ? 2 : 7);
					continue;
				case 6:
					num4 += 1;
					goto IL_00a7;
				case 9:
					if (num4 >= ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems)).Count)
					{
						return;
					}
					num = 5;
					continue;
				case 0:
					((GameObject)(((UnityEngine.Component)(item_Dungeon_TeamRole.OwnerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = (TeamView.IsCommissionLockedSlot((num4)) ? 4 : 8);
					continue;
				case 5:
					item_Dungeon_TeamRole = ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems))[(num4)];
					if (item_Dungeon_TeamRole != null)
					{
						num = 0;
						continue;
					}
					goto IL_01fe;
				case 2:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetData((IPCharacterData)(characters[num4]), (((num4 == 0) ? ((byte)1) : ((byte)0))) != 0, ((playShow ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01fe;
				case 4:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetEditable((((byte)(1))) != 0);
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetEmpty((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01fe;
				case 1:
					{
						num4 = 0;
						goto IL_00a7;
					}
					IL_01fe:
					num = 6;
					continue;
					IL_00a7:
					num = 9;
					continue;
				}
				break;
			}
			num2 = ExprUtility.Multiply((-1691519837), (0));
			goto IL_0209;
		}

		private void UpdateTeamInfo(List<IPCharacterData> characters, bool playShow)
		{
			((TeamView)(this)).UpdateTeamName((List<IPCharacterData>)(characters));
			((ETTask)(((TeamView)(this)).UpdateSpecialitiesAsync((List<IPCharacterData>)(characters), ((playShow ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		private void UpdateTeamName(List<IPCharacterData> characters)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TeamView)(this)).SetLogoVisible((((byte)(1))) != 0);
					if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComImg_LogoImage) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((TeamView)(this)).SetLogoVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
				{
					string text2;
					(text2, text) = ((TeamView)(this)).GetTeamNameAndIcon((List<IPCharacterData>)(characters));
					((TeamView)(this)).SetTeamName((string)(text2));
					num = ((!string.IsNullOrEmpty(text)) ? 0 : 3);
					break;
				}
				case 1:
					((ETTask)(((Image)(((TeamViewBase)(this)).u_ComImg_LogoImage)).SetImageSpriteByIconStr((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
			}
		}

		private (string TeamName, string TeamIcon) GetTeamNameAndIcon(List<IPCharacterData> characters)
		{
			string text = default;
			string item = default;
						goto __obf_state_680_default;
			__obf_state_680_1:
				(text, item) = CultivationUtil.GetTeamNameConfig((_teamID));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_680_2;
				}
				goto IL_0055;
			__obf_state_680_2:
				return (TeamName: text, TeamIcon: item);
			__obf_state_680_default:
				if (_teamID > 0)
				{
					goto __obf_state_680_1;
				}
				goto IL_0055;
			__obf_state_680_0:
				{
					return CultivationViewUtil.GetTeamDisplayInfo((List<IPCharacterData>)(characters), (string)("队伍"), (((byte)(0))) != 0);
				}
			IL_0055:
				goto __obf_state_680_0;


		}

		private void SetTeamName(string teamName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(teamName);
					return;
				}
				if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void SetLogoVisible(bool visible)
		{
						goto __obf_state_681_default;
			__obf_state_681_2:
				if (((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComImg_LogoImage)).gameObject)).activeSelf != visible)
				{
					goto __obf_state_681_1;
				}
				return;
			__obf_state_681_default:
				if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComImg_LogoImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_681_2;
				}
				return;
			__obf_state_681_1:
				((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComImg_LogoImage)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		[AsyncStateMachine(typeof(<UpdateSpecialitiesAsync>d__41))]
		private unsafe ETTask UpdateSpecialitiesAsync(List<IPCharacterData> characters, bool playShow)
		{
			<UpdateSpecialitiesAsync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.characters = characters;
			obj.playShow = playShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateDetailsInfo(List<IPCharacterData> characters)
		{
			int num = 2;
			bool flag2 = default;
			int num6 = default;
			ScenarioComponent scenarioComponent = default;
			bool flag = default;
			int num2 = default;
			IPCharacterData iPCharacterData = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			int num3 = default;
			while (true)
			{
				int num5;
				int num4;
				switch (num)
				{
				case 15:
					if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI_1) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0181;
				case 10:
					flag2 = (byte)num6 != 0;
					num = ((characters != null) ? 1 : 5);
					break;
				case 11:
					num5 = 0;
					goto IL_040b;
				case 0:
					num5 = (((ScenarioComponent)(scenarioComponent)).IsMatchCommission() ? 1 : 0);
					goto IL_040b;
				case 9:
					((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComDetailsInfoRectTransform)).gameObject)).SetActive((((flag | flag2) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0158;
				case 5:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0419;
				case 19:
					num2 = LeaderStatusPreviewHelper.GetPreviewLeaderStatusId((cfg.ip_character.IPCharacterEnum)((int)iPCharacterData.IP));
					goto IL_028f;
				case 18:
					if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComTxt_ContentTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 14:
					if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComImg_IconImage) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0207;
				case 16:
					((TeamView)(this)).RefreshRightDetail(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					num = ((flag2 || !flag) ? 17 : 7);
					break;
				case 1:
					num4 = ((characters.Count > 0) ? 1 : 0);
					goto IL_0419;
				case 4:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num2));
					if (cCultivationStatus == null)
					{
						return;
					}
					num = 14;
					break;
				case 13:
					((TMP_Text)(((TeamViewBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).DescriptionTextID))), (((byte)(1))) != 0);
					return;
				case 6:
					((TMP_Text)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI_1)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID)));
					goto IL_0181;
				default:
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					num = ((scenarioComponent != null) ? 0 : 11);
					break;
				case 7:
					((TeamView)(this)).ClearLeaderStatus();
					iPCharacterData = characters[0];
					num2 = iPCharacterData.LeaderStatusID;
					if (num2 <= 0)
					{
						num = 19;
						break;
					}
					goto IL_028f;
				case 3:
					flag = (byte)num3 != 0;
					if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComDetailsInfoRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0158;
				case 12:
					((Graphic)(((TeamViewBase)(this)).u_ComImg_IconImage)).color = (Color.white);
					((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(((TeamViewBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0207;
				case 8:
					if (num2 > 0)
					{
						num = 4;
						break;
					}
					return;
				case 17:
					{
						((TeamView)(this)).ClearLeaderStatus();
						return;
					}
					IL_028f:
					num = 8;
					break;
					IL_0419:
					num3 = num4;
					num = 3;
					break;
					IL_0158:
					num = 16;
					break;
					IL_040b:
					num6 = num5;
					num = 10;
					break;
					IL_0207:
					num = 15;
					break;
					IL_0181:
					num = 18;
					break;
				}
			}
		}

		private void RefreshRightDetail(bool isMatchCommission)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				default:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((TeamViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					if (!isMatchCommission)
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 0;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 1;
					}
					continue;
				}
				case 4:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComBonusRectTransform)).gameObject)).SetActive(((((isMatchCommission ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComRewardRectTransform)).gameObject)).SetActive(((isMatchCommission ? ((byte)1) : ((byte)0))) != 0);
					if (isMatchCommission)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((300748), (((byte)(0))) != 0);
					break;
				case 0:
					textMeshProUGUI = textMeshProUGUI2;
					text = "养成状态加成";
					break;
				case 2:
					((TeamView)(this)).RefreshCommissionRewardList();
					return;
				}
				obj = text;
				textMeshProUGUI3 = textMeshProUGUI;
				num = 4;
			}
		}

		private void RefreshCommissionRewardList()
		{
			int num = 3;
			cfg.Cultivation.CCultivationCommissionOutput cCultivationCommissionOutput = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0113;
				default:
				{
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					int num6 = ((CultivationStartupData)(scenarioComponent.StartupData)).ScriptID;
					int num7 = TeamView.GetCommissionOutputDifficulty((ScenarioComponent)(scenarioComponent), (num6));
					cCultivationCommissionOutput = ((cfg.Cultivation.TbCultivationCommissionOutput)(((Tables)(CfgManager.tables)).TbCultivationCommissionOutput)).Get((num6), (num7));
					num = ((cCultivationCommissionOutput != null) ? 2 : 5);
					break;
				}
				case 0:
					num2 = num5;
					num3 = 0;
					if (cCultivationCommissionOutput != null)
					{
						num = 4;
						break;
					}
					goto IL_00b1;
				case 2:
					num4 = ((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).DurabilityGet;
					goto IL_0113;
				case 4:
					num3 = ((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).ApplyProtocolCardExpGainBoost((((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).GiveAssistCardExp));
					goto IL_00b1;
				case 1:
					{
						_rewardRows.Clear();
						_rewardRows.Add(new CommissionRewardText(Lang.GetText((300749), (((byte)(0))) != 0), num2.ToString()));
						_rewardRows.Add(new CommissionRewardText(Lang.GetText((300750), (((byte)(0))) != 0), num3.ToString()));
						_rewardRows.Add(new CommissionRewardText(Lang.GetText((300751), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), string.Empty));
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CommissionRewardText>)(_rewardRows), (PooledUIElementCollection<Item_Reward_Text>)(_rewardItems), (Action<CommissionRewardText, Item_Reward_Text, int>)(new Action<CommissionRewardText, Item_Reward_Text, int>(SetRewardTextItem)), (RectTransform)(((TeamViewBase)(this)).u_ComContentRectTransform), (default)))).Coroutine();
						return;
					}
					IL_0113:
					num5 = num4;
					num = 0;
					break;
					IL_00b1:
					num = 1;
					break;
				}
			}
		}

		private static int GetCommissionOutputDifficulty(ScenarioComponent scenario, int scriptID)
		{
			CommissionSettlementPreviewReward commissionSettlementPreviewReward = default;
						goto __obf_state_682_default;
			__obf_state_682_2:
				if (((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).Difficulty > 0)
				{
					goto __obf_state_682_0;
				}
				goto IL_006e;
			__obf_state_682_default:
				commissionSettlementPreviewReward = ((ScenarioComponent)(scenario)).GetCommissionReward((scriptID));
				if (commissionSettlementPreviewReward != null)
				{
					goto __obf_state_682_2;
				}
				goto IL_006e;
			__obf_state_682_0:
				return ((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).Difficulty;
			__obf_state_682_3:
				{
					return ((CultivationStartupData)(scenario.StartupData)).Difficulty;
				}
			IL_006e:
				goto __obf_state_682_3;


		}

		private void SetRewardTextItem(CommissionRewardText data, Item_Reward_Text item, int idx)
		{
			((Item_Reward_Text)(item)).SetData((string)(data.Title), (string)(data.Value), (Item_Reward_TextBase.ETextColot)(0));
		}

		private void ClearLeaderStatus()
		{
						goto __obf_state_683_default;
			__obf_state_683_4:
				((TMP_Text)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI_1)).text = (string)(string.Empty);
				goto IL_005c;
			__obf_state_683_3:
				if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI_1) != (UnityEngine.Object)(null))
				{
					goto __obf_state_683_4;
				}
				goto IL_005c;
			__obf_state_683_default:
				if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComImg_IconImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_683_0;
				}
				goto IL_007e;
			__obf_state_683_2:
				if ((UnityEngine.Object)(((TeamViewBase)(this)).u_ComTxt_ContentTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_683_5;
				}
				return;
			__obf_state_683_5:
				((TMP_Text)(((TeamViewBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(string.Empty);
				return;
			__obf_state_683_0:
				{
					((GameObject)(((UnityEngine.Component)(((TeamViewBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_007e;
				}
			IL_005c:
				goto __obf_state_683_2;
			IL_007e:
				goto __obf_state_683_3;


		}

		private void RegisterTeamRoleDrag(Item_Dungeon_TeamRole item, int slotIndex)
		{
			int num = 1;
			GameObject ownerGameObject = default;
			DragCallback dragCallback = default;
			<>c__DisplayClass59_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(item.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					ownerGameObject = item.OwnerGameObject;
					dragCallback = ((GameObject)(ownerGameObject)).GetComponent<DragCallback>();
					if ((UnityEngine.Object)(dragCallback) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_007b;
				case 0:
					dragCallback = ((GameObject)(ownerGameObject)).AddComponent<DragCallback>();
					goto IL_007b;
				case 3:
					{
						((DragCallback)(dragCallback)).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamRoleDrag>b__0)));
						((DragCallback)(dragCallback)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamRoleDrag>b__1)));
						((DragCallback)(dragCallback)).SetOnEndDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamRoleDrag>b__2)));
						return;
					}
					IL_007b:
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass59_0();
				obj.<>4__this = this;
				obj.slotIndex = slotIndex;
				if (item != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void OnRoleBeginDrag(int slotIndex, PointerEventData eventData)
		{
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
						goto __obf_state_684_default;
			__obf_state_684_2:
				item_Dungeon_TeamRole = ((TeamView)(this)).GetTeamRoleItem((slotIndex));
				if (item_Dungeon_TeamRole == null)
				{
					return;
				}
				goto __obf_state_684_3;
			__obf_state_684_3:
				if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(item_Dungeon_TeamRole)).u_ComNormalRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_684_1;
			__obf_state_684_default:
				if (_dragSourceIndex == -1)
				{
					goto __obf_state_684_4;
				}
				return;
			__obf_state_684_4:
				if (((TeamView)(this)).CanDragRole((slotIndex)))
				{
					goto __obf_state_684_2;
				}
				return;
			__obf_state_684_1:
				_dragSourceIndex = slotIndex;
				((TeamView)(this)).LiftNormalContent((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole), (PointerEventData)(eventData));
				((TeamView)(this)).UpdateDraggedContentPosition((PointerEventData)(eventData));
				return;


		}

		private void OnRoleDrag(int slotIndex, PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_dragSourceIndex != slotIndex)
					{
						return;
					}
					break;
				case 1:
					((TeamView)(this)).UpdateDraggedContentPosition((PointerEventData)(eventData));
					return;
				}
				num = 1;
			}
		}

		private void OnRoleEndDrag(int slotIndex, PointerEventData eventData)
		{
			int num2 = default;
			int dragSourceIndex = default;
						goto __obf_state_685_default;
			__obf_state_685_default:
				if (_dragSourceIndex == slotIndex)
				{
					goto __obf_state_685_2;
				}
				return;
			__obf_state_685_2:
				num2 = ((TeamView)(this)).HitRoleIndex((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), (slotIndex));
				dragSourceIndex = _dragSourceIndex;
				((TeamView)(this)).FinishDrag();
				if (num2 == -1)
				{
					return;
				}
				goto __obf_state_685_1;
			__obf_state_685_1:
				((TeamView)(this)).SwapTeamRoles((dragSourceIndex), (num2));
				return;


		}

		private bool CanDragRole(int slotIndex)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((TeamView)(this)).IsRoleSlotOccupied((slotIndex))) ? 2 : 4);
					break;
				case 4:
					return ((_currentCharacters.Count < 2) ? 1 : 0) == 0;
				default:
					num = ((!_editable) ? 3 : 1);
					break;
				case 1:
					num = ((!CommissionPrepUtil.IsRunning()) ? 5 : 9);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = (DungeonNewbieGuide.IsFirstEnterRunning ? 10 : 6);
					break;
				case 6:
					num = ((!TeamView.IsCommissionLockedSlot((slotIndex))) ? 0 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private bool IsRoleSlotOccupied(int slotIndex)
		{
						goto __obf_state_686_default;
			__obf_state_686_2:
				return _currentCharacters[slotIndex] != null;
			__obf_state_686_default:
				if (_currentCharacters != null)
				{
					goto __obf_state_686_3;
				}
				goto IL_003c;
			__obf_state_686_3:
				if (slotIndex >= 0)
				{
					goto __obf_state_686_0;
				}
				goto IL_003c;
			__obf_state_686_0:
				if (slotIndex < _currentCharacters.Count)
				{
					goto __obf_state_686_2;
				}
				goto IL_003c;
			__obf_state_686_1:
				{
					return (byte)(0) != 0;
				}
			IL_003c:
				goto __obf_state_686_1;


		}

		private Item_Dungeon_TeamRole GetTeamRoleItem(int slotIndex)
		{
						goto __obf_state_687_default;
			__obf_state_687_3:
				if (slotIndex >= 0)
				{
					goto __obf_state_687_0;
				}
				goto IL_005d;
			__obf_state_687_default:
				if (_teamRoleItems != null)
				{
					goto __obf_state_687_3;
				}
				goto IL_005d;
			__obf_state_687_0:
				if (slotIndex < ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems)).Count)
				{
					goto __obf_state_687_1;
				}
				goto IL_005d;
			__obf_state_687_1:
				{
					return ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems))[(slotIndex)];
				}
			IL_005d:
				return null;


		}

		private int HitRoleIndex(Vector2 screenPos, Camera cam, int sourceIndex)
		{
			int num2 = default;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
						goto __obf_state_688_default;
			__obf_state_688_9:
				num2 = 0;
				goto IL_013a;
			__obf_state_688_2:
				item_Dungeon_TeamRole = ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems))[(num2)];
				if (item_Dungeon_TeamRole != null)
				{
					goto __obf_state_688_4;
				}
				goto IL_00d1;
			__obf_state_688_default:
				if (_teamRoleItems == null)
				{
					return -1;
				}
				goto __obf_state_688_9;
			__obf_state_688_3:
				if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(item_Dungeon_TeamRole.OwnerRectTransform), (screenPos), (Camera)(cam)))
				{
					goto __obf_state_688_5;
				}
				goto IL_00d1;
			__obf_state_688_0:
				if (num2 != sourceIndex)
				{
					goto __obf_state_688_2;
				}
				goto IL_00d1;
			__obf_state_688_7:
				if (num2 < ((PooledUIElementCollection<Item_Dungeon_TeamRole>)(_teamRoleItems)).Count)
				{
					goto __obf_state_688_0;
				}
				return -1;
			__obf_state_688_8:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_013a;
			__obf_state_688_5:
				if (TeamView.IsCommissionLockedSlot((num2)))
				{
					return -1;
				}
				goto __obf_state_688_1;
			__obf_state_688_4:
				if (!(UnityEngine.Object)(item_Dungeon_TeamRole.OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_688_3;
				}
				goto IL_00d1;
			__obf_state_688_1:
				{
					if (((TeamView)(this)).IsRoleSlotOccupied((num2)))
					{
						return num2;
					}
					return -1;
				}
			IL_013a:
				goto __obf_state_688_7;
			IL_00d1:
				goto __obf_state_688_8;


		}

		private void SwapTeamRoles(int a, int b)
		{
			int num = 4;
			List<IPCharacterData> list = default;
			Action<List<IPCharacterData>> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				default:
					if (!((TeamView)(this)).IsRoleSlotOccupied((a)))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (!((TeamView)(this)).IsRoleSlotOccupied((b)))
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					list = new List<IPCharacterData>(_currentCharacters);
					List<IPCharacterData> list2 = list;
					List<IPCharacterData> list3 = list;
					IPCharacterData iPCharacterData = list[b];
					IPCharacterData iPCharacterData2 = list[a];
					IPCharacterData iPCharacterData3 = (list2[a] = iPCharacterData);
					iPCharacterData3 = (list3[b] = iPCharacterData2);
					_currentCharacters = new List<IPCharacterData>(list);
					((TeamView)(this)).RefreshRoleSlot((a));
					((TeamView)(this)).RefreshRoleSlot((b));
					((TeamView)(this)).UpdateDetailsInfo((List<IPCharacterData>)(_currentCharacters));
					Action<List<IPCharacterData>> onTeamChanged = OnTeamChanged;
					if (onTeamChanged == null)
					{
						action = onTeamChanged;
						num = 3;
					}
					else
					{
						action = onTeamChanged;
						num = 5;
					}
					break;
				}
				case 2:
					if (a == b)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					action(TeamView.TrimTeamForCommission((List<IPCharacterData>)(list)));
					return;
				}
			}
		}

		private void RefreshRoleSlot(int slotIndex)
		{
			int num = 0;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
			while (true)
			{
				switch (num)
				{
				default:
					item_Dungeon_TeamRole = ((TeamView)(this)).GetTeamRoleItem((slotIndex));
					if (item_Dungeon_TeamRole == null)
					{
						return;
					}
					break;
				case 1:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole)).SetData((IPCharacterData)(_currentCharacters[slotIndex]), (((slotIndex == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private unsafe void LiftNormalContent(Item_Dungeon_TeamRole item, PointerEventData eventData)
		{
			RectTransform rectTransform = default;
			Vector3 vector = default;
						goto __obf_state_689_default;
			__obf_state_689_default:
				rectTransform = (_dragNormalRect = ((Item_Dungeon_TeamRoleBase)(item)).u_ComNormalRectTransform);
				_dragOriginParent = ((Transform)(rectTransform)).parent as RectTransform;
				_dragOriginSiblingIndex = ((Transform)(rectTransform)).GetSiblingIndex();
				_dragOriginAnchoredPos = ((RectTransform)(rectTransform)).anchoredPosition;
				_dragOriginScale = ((Transform)(rectTransform)).localScale;
				_dragGrabOffset = Vector3.zero;
				if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)(OwnerRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
				{
					goto __obf_state_689_0;
				}
				goto IL_00e3;
			__obf_state_689_0:
				_dragGrabOffset = (((Transform)(rectTransform)).position) - (vector);
				goto IL_00e3;
			__obf_state_689_2:
				{
					((TeamView)(this)).EnsureDragLayer();
					((GameObject)(((UnityEngine.Component)(_dragLayer)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Transform)(rectTransform)).SetParent((Transform)(_dragLayer), (((byte)(1))) != 0);
					((Transform)(rectTransform)).SetAsLastSibling();
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_Dungeon_TeamRole)(item)).SetDragEmpty((((byte)(1))) != 0);
					return;
				}
			IL_00e3:
				goto __obf_state_689_2;


		}

		private unsafe void UpdateDraggedContentPosition(PointerEventData eventData)
		{
			Vector3 vector = default;
						goto __obf_state_690_default;
			__obf_state_690_default:
				if (!(UnityEngine.Object)(_dragNormalRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_690_1;
				}
				return;
			__obf_state_690_1:
				if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)(OwnerRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
				{
					goto __obf_state_690_0;
				}
				return;
			__obf_state_690_0:
				((Transform)(_dragNormalRect)).position = ((vector) + (_dragGrabOffset));
				return;


		}

		private void RestoreDraggedContent()
		{
			int num = 1;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole3 = default;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole2 = default;
			while (true)
			{
				Item_Dungeon_TeamRole item_Dungeon_TeamRole4;
				switch (num)
				{
				case 6:
					((Item_Dungeon_TeamRole)(item_Dungeon_TeamRole3)).SetDragEmpty((((byte)(0))) != 0);
					goto case 4;
				case 8:
					item_Dungeon_TeamRole4 = item_Dungeon_TeamRole2;
					if ((UnityEngine.Object)(_dragOriginParent) != (UnityEngine.Object)(null))
					{
						item_Dungeon_TeamRole2 = item_Dungeon_TeamRole4;
						num = 2;
						break;
					}
					goto IL_01c0;
				case 2:
				{
					item_Dungeon_TeamRole4 = item_Dungeon_TeamRole2;
					RectTransform dragNormalRect = _dragNormalRect;
					((Transform)(dragNormalRect)).SetParent((Transform)(_dragOriginParent), (((byte)(0))) != 0);
					((Transform)(dragNormalRect)).SetSiblingIndex((_dragOriginSiblingIndex));
					((RectTransform)(dragNormalRect)).anchoredPosition = (_dragOriginAnchoredPos);
					((Transform)(dragNormalRect)).localScale = (_dragOriginScale);
					Vector3 vector = ((Transform)(dragNormalRect)).localPosition;
					((Transform)(dragNormalRect)).localPosition = (new Vector3(vector.x, vector.y, 1913848805));
					((GameObject)(((UnityEngine.Component)(dragNormalRect)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_01c0;
				}
				default:
					item_Dungeon_TeamRole4 = ((TeamView)(this)).GetTeamRoleItem((_dragSourceIndex));
					if ((UnityEngine.Object)(_dragNormalRect) != (UnityEngine.Object)(null))
					{
						item_Dungeon_TeamRole2 = item_Dungeon_TeamRole4;
						num = 8;
						break;
					}
					goto IL_01c0;
				case 3:
					if ((UnityEngine.Object)(_dragLayer) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0176;
				case 4:
					num = 3;
					break;
				case 0:
				{
					Item_Dungeon_TeamRole item_Dungeon_TeamRole = item_Dungeon_TeamRole2;
					if (item_Dungeon_TeamRole == null)
					{
						item_Dungeon_TeamRole3 = item_Dungeon_TeamRole;
						num = 4;
					}
					else
					{
						item_Dungeon_TeamRole3 = item_Dungeon_TeamRole;
						num = 6;
					}
					break;
				}
				case 5:
					((GameObject)(((UnityEngine.Component)(_dragLayer)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0176;
				case 7:
					{
						_dragNormalRect = null;
						_dragOriginParent = null;
						_dragOriginSiblingIndex = -1;
						_dragGrabOffset = Vector3.zero;
						return;
					}
					IL_01c0:
					item_Dungeon_TeamRole2 = item_Dungeon_TeamRole4;
					num = 0;
					break;
					IL_0176:
					num = 7;
					break;
				}
			}
		}

		private void EnsureDragLayer()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_dragLayer) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					System.Type[] array = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					GameObject gameObject = new GameObject("TeamRoleDragLayer", array);
					((GameObject)(gameObject)).layer = (((GameObject)(OwnerGameObject)).layer);
					_dragLayer = (RectTransform)((GameObject)(gameObject)).transform;
					((Transform)(_dragLayer)).SetParent((Transform)(OwnerRectTransform), (((byte)(0))) != 0);
					((RectTransform)(_dragLayer)).anchorMin = (Vector2.zero);
					((RectTransform)(_dragLayer)).anchorMax = (Vector2.one);
					((RectTransform)(_dragLayer)).offsetMin = (Vector2.zero);
					((RectTransform)(_dragLayer)).offsetMax = (Vector2.zero);
					((Transform)(_dragLayer)).SetAsLastSibling();
					Canvas canvas = ((GameObject)(gameObject)).AddComponent<Canvas>();
					((Canvas)(canvas)).overrideSorting = (((byte)(1))) != 0;
					((Canvas)(canvas)).sortingOrder = (10000);
					((Canvas)(canvas)).additionalShaderChannels = (AdditionalCanvasShaderChannels)(ExprUtility.Or(((int)((Canvas)(canvas)).additionalShaderChannels), (7)));
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		private void FinishDrag()
		{
			((TeamView)(this)).RestoreDraggedContent();
			_dragSourceIndex = -1;
			_dragEndFrame = Time.frameCount;
		}

		private void CancelDrag()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_dragSourceIndex == -1)
					{
						return;
					}
					break;
				case 1:
					((TeamView)(this)).FinishDrag();
					return;
				}
				num = 1;
			}
		}

		private bool IsDragJustEnded()
		{
			return _dragEndFrame == Time.frameCount;
		}
	}
}
