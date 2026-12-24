namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorPanelController
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			public DragItemSlot slot;

			public BattleTeamEditorPanelController <>4__this;

			internal void <SetupTeamDrag>b__0(DragItem d)
			{
				((BattleTeamEditorPanelController)(<>4__this)).OnRoleMoveInRange((DragItem)(d), (DragItemSlot)(slot));
			}

			internal void <SetupTeamDrag>b__1(DragItem d)
			{
				((BattleTeamEditorPanelController)(<>4__this)).OnRoleLeaveRange((DragItem)(d), (DragItemSlot)(slot));
			}

			internal void <SetupTeamDrag>b__2(DragItem d)
			{
				((BattleTeamEditorPanelController)(<>4__this)).OnRoleReleaseInRange((DragItem)(d), (DragItemSlot)(slot));
			}
		}

		private const int Play_ui_battle_move_member_drag = 30073;

		private const int Play_ui_battle_move_member_put = 30074;

		private const int Play_ui_battle_common_twinkle_single = 30070;

		private const int Play_ui_battle_restraint_state = 30184;

		private readonly IBattleTeamEditorNodes _nodes;

		private readonly IBattleTeamEditorDataSource _dataSource;

		private readonly string _switchAnimHash;

		private BattleTeamEditorPageData _pageData;

		private int _dragStartSlotIdx;

		private int _dragTargetSlotIdx;

		private int _dragRoleIndex;

		private bool _forbidOnStageBlocked;

		private bool _roleShowPending;

		private DragItemSlot _dragHoverSlot;

		private readonly Dictionary<DragItem, BattleTeamEditorRoleData> _roleByItem;

		private readonly Dictionary<DragItemSlot, BattleTeamEditorRoleData> _roleBySlot;

		private readonly Dictionary<DragItem, RectTransform> _dragReturnParents;

		public BattleTeamEditorFlow Flow { get; }

		public System.Action OnDataChanged { get; set; }

		public Action<bool> OnStrategyDetailsRequested { get; set; }

		public Func<int, int, int, int, bool> QueryForbidOnStage { get; set; }

		public System.Action OnForbidOnStageDrag { get; set; }

		public System.Action OnCloseRequested { get; set; }

		public BattleTeamEditorPanelController(IBattleTeamEditorNodes nodes, IBattleTeamEditorDataSource dataSource)
		{
			int num = 4;
			IBattleTeamEditorNodes nodes2 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController2 = default;
			IBattleTeamEditorDataSource dataSource2 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new System.ArgumentNullException("nodes");
				default:
					_switchAnimHash = "UI_Item_Role_Big_Switch";
					_dragStartSlotIdx = -1;
					_dragTargetSlotIdx = -1;
					_dragRoleIndex = -1;
					_roleByItem = new Dictionary<DragItem, BattleTeamEditorRoleData>();
					_roleBySlot = new Dictionary<DragItemSlot, BattleTeamEditorRoleData>();
					_dragReturnParents = new Dictionary<DragItem, RectTransform>();
					base..ctor();
					if (nodes == null)
					{
						nodes2 = nodes;
						battleTeamEditorPanelController2 = this;
						num = 3;
					}
					else
					{
						nodes2 = nodes;
						battleTeamEditorPanelController2 = this;
						num = 8;
					}
					break;
				case 2:
					((IBattleTeamEditorNodes)(_nodes)).MyStrategy.OnOpenStrategyDetails = (bool isMine) =>
					{
						int num2 = 2;
						Action<bool> action = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								Action<bool> action2 = ((BattleTeamEditorPanelController)(this)).OnStrategyDetailsRequested;
								if (action2 == null)
								{
									action = action2;
									num2 = 0;
								}
								else
								{
									action = action2;
									num2 = 1;
								}
								break;
							}
							case 0:
								return;
							case 1:
								action(isMine);
								return;
							}
						}
					};
					goto IL_00c3;
				case 0:
					throw new System.ArgumentNullException("dataSource");
				case 1:
					if (((IBattleTeamEditorNodes)(_nodes)).EnemyStrategy != null)
					{
						num = 5;
						break;
					}
					goto IL_00fe;
				case 8:
					battleTeamEditorPanelController2._nodes = nodes2;
					if (dataSource == null)
					{
						dataSource2 = dataSource;
						battleTeamEditorPanelController = this;
						num = 0;
					}
					else
					{
						dataSource2 = dataSource;
						battleTeamEditorPanelController = this;
						num = 7;
					}
					break;
				case 5:
					((IBattleTeamEditorNodes)(_nodes)).EnemyStrategy.OnOpenStrategyDetails = (bool isMine) =>
					{
						int num2 = 0;
						Action<bool> action = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								return;
							default:
							{
								Action<bool> action2 = ((BattleTeamEditorPanelController)(this)).OnStrategyDetailsRequested;
								if (action2 == null)
								{
									action = action2;
									num2 = 2;
								}
								else
								{
									action = action2;
									num2 = 1;
								}
								break;
							}
							case 1:
								action(isMine);
								return;
							}
						}
					};
					goto IL_00fe;
				case 7:
					battleTeamEditorPanelController._dataSource = dataSource2;
					if (((IBattleTeamEditorNodes)(_nodes)).MyStrategy != null)
					{
						num = 2;
						break;
					}
					goto IL_00c3;
				case 6:
					{
						Flow = new BattleTeamEditorFlow(() =>
						{
							int num2 = 1;
							System.Action action = default;
							while (true)
							{
								switch (num2)
								{
								default:
								{
									((VGameAudioManager)(VGameAudioManager.Instance)).PlayBtnClick();
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((10029), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
									System.Action action2 = ((BattleTeamEditorPanelController)(this)).OnCloseRequested;
									if (action2 == null)
									{
										action = action2;
										num2 = 2;
									}
									else
									{
										action = action2;
										num2 = 0;
									}
									break;
								}
								case 2:
									return;
								case 0:
									action();
									return;
								}
							}
						});
						((BattleTeamEditorPanelController)(this)).Flow.SetCountDownText = (string text) =>
						{
							int num2 = 0;
							TextMeshProUGUI textMeshProUGUI = default;
							while (true)
							{
								switch (num2)
								{
								default:
								{
									TextMeshProUGUI textMeshProUGUI2 = ((IBattleTeamEditorNodes)(_nodes)).CountdownText;
									if ((object)textMeshProUGUI2 == null)
									{
										textMeshProUGUI = textMeshProUGUI2;
										num2 = 2;
									}
									else
									{
										textMeshProUGUI = textMeshProUGUI2;
										num2 = 1;
									}
									break;
								}
								case 2:
									return;
								case 1:
									((TMP_Text)(textMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									return;
								}
							}
						};
						((BattleTeamEditorPanelController)(this)).Flow.GetCountDownTotalTime = () =>
						{
							int num2 = 4;
							float? num3 = default;
							float? num4 = default;
							BattleTeamEditorPageData battleTeamEditorPageData = default;
							while (true)
							{
								float? num5;
								switch (num2)
								{
								case 1:
									num3 = num4;
									if (!num3.HasValue)
									{
										return -652000555;
									}
									num2 = 3;
									break;
								case 2:
									num5 = null;
									goto IL_007d;
								case 0:
									num5 = battleTeamEditorPageData.CountDownTime;
									goto IL_007d;
								default:
								{
									BattleTeamEditorPageData pageData = _pageData;
									if (pageData == null)
									{
										battleTeamEditorPageData = pageData;
										num2 = 2;
									}
									else
									{
										battleTeamEditorPageData = pageData;
										num2 = 0;
									}
									break;
								}
								case 3:
									{
										return num3.GetValueOrDefault();
									}
									IL_007d:
									num4 = num5;
									num2 = 1;
									break;
								}
							}
						};
						((BattleTeamEditorPanelController)(this)).Flow.GetPageData = () => _pageData;
						return;
					}
					IL_00c3:
					num = 1;
					break;
					IL_00fe:
					num = 6;
					break;
				}
			}
		}

		public void OnOpen(BattleTeamEditorPageData pageData)
		{
			int num = 2;
			BattleTeamEditorFlow battleTeamEditorFlow3 = default;
			BattleTeamEditorFlow battleTeamEditorFlow = default;
			int num2 = default;
			while (true)
			{
				BattleTeamEditorFlow battleTeamEditorFlow2;
				int num3;
				switch (num)
				{
				case 3:
					battleTeamEditorFlow2 = battleTeamEditorFlow3;
					num3 = (pageData.IsInBattle ? 1 : 0);
					goto IL_00a3;
				case 1:
					battleTeamEditorFlow2 = battleTeamEditorFlow3;
					num3 = 0;
					goto IL_00a3;
				case 0:
					{
						((BattleTeamEditorFlow)(battleTeamEditorFlow)).EnableCloseCountDown((((byte)num2)) != 0);
						return;
					}
					IL_00a3:
					num2 = num3;
					battleTeamEditorFlow = battleTeamEditorFlow2;
					num = 0;
					continue;
				}
				_pageData = pageData;
				((BattleTeamEditorPanelController)(this)).Render();
				((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).PageData = (BattleTeamEditorPageData)(pageData);
				((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).OnOpen((BattleTeamEditorPageData)(pageData));
				BattleTeamEditorFlow battleTeamEditorFlow4 = ((BattleTeamEditorPanelController)(this)).Flow;
				if (pageData != null)
				{
					battleTeamEditorFlow3 = battleTeamEditorFlow4;
					num = 3;
				}
				else
				{
					battleTeamEditorFlow3 = battleTeamEditorFlow4;
					num = 1;
				}
			}
		}

		public void Refresh(BattleTeamEditorPageData pageData)
		{
			_pageData = pageData;
			((BattleTeamEditorPanelController)(this)).Render();
			((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).PageData = (BattleTeamEditorPageData)(pageData);
		}

		public void OnEnable()
		{
			((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).OnEnable();
		}

		public void OnDisable()
		{
			((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).OnDisable();
		}

		public void Update()
		{
			((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).Update();
		}

		public void Dispose()
		{
						goto __obf_state_971_default;
			__obf_state_971_0:
				if (((IBattleTeamEditorNodes)(_nodes)).EnemyStrategy != null)
				{
					goto __obf_state_971_1;
				}
				return;
			__obf_state_971_default:
				((BattleTeamEditorFlow)(((BattleTeamEditorPanelController)(this)).Flow)).Dispose();
				((BattleTeamEditorPanelController)(this)).OnStrategyDetailsRequested = (Action<bool>)(null);
				((BattleTeamEditorPanelController)(this)).QueryForbidOnStage = (Func<int, int, int, int, bool>)(null);
				((BattleTeamEditorPanelController)(this)).OnForbidOnStageDrag = (System.Action)(null);
				_roleByItem.Clear();
				_roleBySlot.Clear();
				_dragReturnParents.Clear();
				if (((IBattleTeamEditorNodes)(_nodes)).MyStrategy != null)
				{
					goto __obf_state_971_2;
				}
				goto IL_00b9;
			__obf_state_971_2:
				((IBattleTeamEditorNodes)(_nodes)).MyStrategy.OnOpenStrategyDetails = null;
				goto IL_00b9;
			__obf_state_971_1:
				{
					((IBattleTeamEditorNodes)(_nodes)).EnemyStrategy.OnOpenStrategyDetails = null;
					return;
				}
			IL_00b9:
				goto __obf_state_971_0;


		}

		private unsafe void Render()
		{
			int num = 15;
			Item_StrategySet item_StrategySet3 = default;
			int num8 = default;
			bool flag2 = default;
			int num5 = default;
			int num11 = default;
			Item_StrategySet item_StrategySet = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				int num7;
				int num9;
				int num10;
				switch (num)
				{
				case 7:
					num6 = 0;
					goto IL_0506;
				case 18:
					num6 = ((_pageData.EnemyTeam.Roles.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0506;
				case 14:
				{
					BattleTeamEditorPanelController.RenderBigRole((Item_Role_Big)(((IBattleTeamEditorNodes)(_nodes)).MyBigRole), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (0))), ref _roleShowPending);
					BattleTeamEditorPanelController.RenderSmallRole((Item_Role_Small)(((IBattleTeamEditorNodes)(_nodes)).MySmallRole2), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (1))), ref _roleShowPending);
					BattleTeamEditorPanelController.RenderSmallRole((Item_Role_Small)(((IBattleTeamEditorNodes)(_nodes)).MySmallRole3), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.MyTeam), (2))), ref _roleShowPending);
					BattleTeamEditorPanelController.RenderBigRole((Item_Role_Big)(((IBattleTeamEditorNodes)(_nodes)).EnemyBigRole), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (ExprUtility.Multiply((-1691519837), (0))))), ref _roleShowPending);
					BattleTeamEditorPanelController.RenderSmallRole((Item_Role_Small)(((IBattleTeamEditorNodes)(_nodes)).EnemySmallRole2), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (1))), ref _roleShowPending);
					BattleTeamEditorPanelController.RenderSmallRole((Item_Role_Small)(((IBattleTeamEditorNodes)(_nodes)).EnemySmallRole3), (BattleTeamEditorRoleData)(BattleTeamEditorPanelController.GetRole((BattleTeamEditorTeamData)(_pageData.EnemyTeam), (2))), ref _roleShowPending);
					Item_StrategySet item_StrategySet2 = ((IBattleTeamEditorNodes)(_nodes)).MyStrategy;
					if (item_StrategySet2 == null)
					{
						item_StrategySet3 = item_StrategySet2;
						num = 8;
					}
					else
					{
						item_StrategySet3 = item_StrategySet2;
						num = 0;
					}
					break;
				}
				case 16:
					num7 = num8;
					num9 = 0;
					goto IL_0557;
				case 9:
					flag2 = (byte)num5 != 0;
					if ((UnityEngine.Object)(((IBattleTeamEditorNodes)(_nodes)).MyDetailWidget) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_04e1;
				case 11:
				{
					int num12 = num11;
					Item_StrategySet item_StrategySet4 = ((IBattleTeamEditorNodes)(_nodes)).EnemyStrategy;
					if (item_StrategySet4 == null)
					{
						item_StrategySet = item_StrategySet4;
						num8 = num12;
						num = 16;
					}
					else
					{
						item_StrategySet = item_StrategySet4;
						num8 = num12;
						num = 19;
					}
					break;
				}
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-926940469), (-272048968))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_034b;
				case 5:
					((GameObject)(((UnityEngine.Component)(((IBattleTeamEditorNodes)(_nodes)).MyDetailWidget)).gameObject)).SetActive(((_pageData.showMyTeamDetail ? ((byte)1) : ((byte)0))) != 0);
					goto IL_04e1;
				case 0:
					num10 = (((Item_StrategySet)(item_StrategySet3)).SetData((BattleTeamEditorStrategyData)(_pageData.MyStrategy), (BattleTeamEditorStrategyData)(_pageData.EnemyStrategy)) ? 1 : 0);
					goto IL_052c;
				default:
					if (_pageData == null)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					num10 = 0;
					goto IL_052c;
				case 13:
					((GameObject)(((UnityEngine.Component)(((IBattleTeamEditorNodes)(_nodes)).EnemyDetailWidget)).gameObject)).SetActive(((_pageData.showEnemyTeamDetail ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0061;
				case 10:
					if ((UnityEngine.Object)(((IBattleTeamEditorNodes)(_nodes)).EnemyNotObtained) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0079;
				case 6:
					((GameObject)(((UnityEngine.Component)(((IBattleTeamEditorNodes)(_nodes)).EnemyNotObtained)).gameObject)).SetActive(((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0079;
				case 4:
					if ((UnityEngine.Object)(((IBattleTeamEditorNodes)(_nodes)).EnemyDetailWidget) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0061;
				case 19:
					num7 = num8;
					num9 = (((Item_StrategySet)(item_StrategySet)).SetData((BattleTeamEditorStrategyData)(_pageData.EnemyStrategy), (BattleTeamEditorStrategyData)(_pageData.MyStrategy)) ? 1 : 0);
					goto IL_0557;
				case 1:
					if (_pageData.EnemyTeam != null)
					{
						num = 17;
						break;
					}
					goto IL_0071;
				case 17:
					if (_pageData.EnemyTeam.Roles != null)
					{
						num = 18;
						break;
					}
					goto IL_0071;
				case 3:
				{
					int num2 = num3;
					bool flag = (byte)num4 != 0;
					if (ExprUtility.Or((num2), (flag ? 1 : 0)) != 0)
					{
						num = 12;
						break;
					}
					goto IL_034b;
				}
				case 2:
					{
						((BattleTeamEditorPanelController)(this)).SetupTeamDrag();
						return;
					}
					IL_04e1:
					num = 4;
					break;
					IL_0071:
					num = 7;
					break;
					IL_0557:
					num4 = num9;
					num3 = num7;
					num = 3;
					break;
					IL_0079:
					num = 14;
					break;
					IL_0061:
					num = 10;
					break;
					IL_052c:
					num11 = num10;
					num = 11;
					break;
					IL_034b:
					num = 2;
					break;
					IL_0506:
					num5 = num6;
					num = 9;
					break;
				}
			}
		}

		private static BattleTeamEditorRoleData GetRole(BattleTeamEditorTeamData team, int index)
		{
			if (team != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (index >= 0)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						if (index < team.Roles.Count)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						return team.Roles[index];
					}
					break;
				}
			}
			return null;
		}

		private unsafe static void RenderBigRole(Item_Role_Big item, BattleTeamEditorRoleData data, ref bool roleShowPending)
		{
			if (item == null)
			{
				return;
			}
			int num = 5;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					BattleTeamEditorPanelController.TryReplayShow((GameObject)(item.OwnerGameObject), (UIBase)(item), ref roleShowPending);
					num = ((!data.IsUnlocked) ? 4 : 3);
					break;
				case 7:
					if (num3 < ((Item_Role_BigBase)(item)).Item_SliderList.Count)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					if (num2 < ((Item_Role_BigBase)(item)).Item_SliderList.Count)
					{
						num = 10;
						break;
					}
					return;
				case 0:
					((Item_Role_Big)(item)).HideSlider((num3));
					num3 += 1;
					goto IL_0067;
				case 1:
					num2 += 1;
					goto IL_011b;
				case 9:
					((GameObject)(item.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					((Item_Role_Big)(item)).ResetVisualState();
					num = ((data == null) ? 9 : 11);
					break;
				case 4:
					((Item_Role_Big)(item)).SetNumText((string)(data.Index.ToString()));
					((Item_Role_Big)(item)).SetCampState(((((data.IsMine ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Big)(item)).SetUnlockState((((byte)(0))) != 0);
					num3 = 0;
					goto IL_0067;
				case 8:
				{
					BattleTeamEditorAttributeData battleTeamEditorAttributeData = data.Attributes[num2];
					((Item_Role_Big)(item)).SetSliderData((num2), (string)(battleTeamEditorAttributeData.Name), (string)(battleTeamEditorAttributeData.ValueText), (battleTeamEditorAttributeData.FillAmount), ((battleTeamEditorAttributeData.IsMax ? ((byte)1) : ((byte)0))) != 0, (cfg.numeric.ENumericId)((int)battleTeamEditorAttributeData.NumericId));
					goto IL_00a7;
				}
				case 2:
					((Item_Role_Big)(item)).HideSlider((num2));
					goto IL_00a7;
				case 3:
					((Item_Role_Big)(item)).SetHeadIndex((data.Index - (1)));
					((Item_Role_Big)(item)).SetInBattle(((data.IsInBattle ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Big)(item)).SetData((data.ConfigId), (data.GuardPercent), (((byte)(0))) != 0);
					((Item_Role_Big)(item)).SetNumText((string)(data.Index.ToString()));
					((Item_Role_Big)(item)).SetCampState(((((data.IsMine ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Big)(item)).SetUnlockState(((data.IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
					num2 = 0;
					goto IL_011b;
				case 10:
					{
						num = ((num2 >= data.Attributes.Count) ? 2 : 8);
						break;
					}
					IL_0067:
					num = 7;
					break;
					IL_00a7:
					num = 1;
					break;
					IL_011b:
					num = 6;
					break;
				}
			}
		}

		private unsafe static void RenderSmallRole(Item_Role_Small item, BattleTeamEditorRoleData data, ref bool roleShowPending)
		{
			if (item == null)
			{
				return;
			}
			int num = 11;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					BattleTeamEditorAttributeData battleTeamEditorAttributeData = data.Attributes[num2];
					Item_Slider item_Slider = ((Item_Role_SmallBase)(item)).Item_SliderList[num2];
					((GameObject)(item_Slider.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_Slider)(item_Slider)).SetData((string)(battleTeamEditorAttributeData.Name), (string)(battleTeamEditorAttributeData.ValueText), (battleTeamEditorAttributeData.FillAmount), ((battleTeamEditorAttributeData.IsMax ? ((byte)1) : ((byte)0))) != 0, (cfg.numeric.ENumericId)((int)battleTeamEditorAttributeData.NumericId));
					goto IL_0198;
				}
				case 10:
					((GameObject)(((Item_Role_SmallBase)(item)).Item_SliderList[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0198;
				default:
					((Item_Role_Small)(item)).ResetVisualState();
					num = ((data == null) ? 9 : 4);
					break;
				case 4:
					BattleTeamEditorPanelController.TryReplayShow((GameObject)(item.OwnerGameObject), (UIBase)(item), ref roleShowPending);
					num = (data.IsUnlocked ? 6 : 2);
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0175;
				case 1:
					if (num3 >= ((Item_Role_SmallBase)(item)).Item_SliderList.Count)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					num = ((num2 >= data.Attributes.Count) ? 10 : 0);
					break;
				case 5:
					((GameObject)(((Item_Role_SmallBase)(item)).Item_SliderList[num3].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 += 1;
					goto IL_0101;
				case 3:
					if (num2 < ((Item_Role_SmallBase)(item)).Item_SliderList.Count)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					((Item_Role_Small)(item)).SetNumText((string)(data.Index.ToString()));
					((Item_Role_Small)(item)).SetCampState(((((data.IsMine ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Small)(item)).SetUnlockState((((byte)(0))) != 0);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0101;
				case 6:
					((Item_Role_Small)(item)).SetHeadIndex((data.Index - (1)));
					((Item_Role_Small)(item)).SetInBattle(((data.IsInBattle ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Small)(item)).SetData((data.ConfigId), (data.GuardPercent), (data.ManaValue));
					((Item_Role_Small)(item)).BindBattleUnit((data.UnitId), ((data.IsForbidOnStage ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Small)(item)).SetNumText((string)(data.Index.ToString()));
					((Item_Role_Small)(item)).SetCampState(((((data.IsMine ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Role_Small)(item)).SetUnlockState(((data.IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
					num2 = 0;
					goto IL_0175;
				case 9:
					{
						((GameObject)(item.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0198:
					num = 8;
					break;
					IL_0101:
					num = 1;
					break;
					IL_0175:
					num = 3;
					break;
				}
			}
		}

		private static void TryReplayShow(GameObject go, UIBase item, ref bool roleShowPending)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((GameObject)(go)).activeInHierarchy) ? 3 : 1);
					break;
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null) || item == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					roleShowPending = (byte)(1) != 0;
					return;
				case 4:
				{
					bool flag = (((GameObject)(go)).activeInHierarchy ? 1 : 0) == 0;
					((GameObject)(go)).SetActive((((byte)(1))) != 0);
					if (flag)
					{
						num = 2;
						break;
					}
					return;
				}
				case 1:
					((ETTask)(((UIBase)(item)).PlayByAnimEventShow())).Coroutine();
					return;
				}
			}
		}

		public void ReplayPendingRoleShow()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_roleShowPending)
					{
						return;
					}
					break;
				case 1:
					_roleShowPending = (byte)(0) != 0;
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).MyBigRole));
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).MySmallRole2));
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).MySmallRole3));
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).EnemyBigRole));
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).EnemySmallRole2));
					BattleTeamEditorPanelController.ReplayRoleShow((UIBase)(((IBattleTeamEditorNodes)(_nodes)).EnemySmallRole3));
					return;
				}
				num = 1;
			}
		}

		private static void ReplayRoleShow(UIBase item)
		{
			object obj = item?.OwnerGameObject;
						goto __obf_state_972_default;
			__obf_state_972_default:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_972_1;
				}
				return;
			__obf_state_972_1:
				if (!((GameObject)(item.OwnerGameObject)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_972_2;
			__obf_state_972_2:
				((ETTask)(((UIBase)(item)).PlayByAnimEventShow())).Coroutine();
				return;


		}

		private void SetupTeamDrag()
		{
			int num = 30;
			DragItem dragItem = default;
			List<BattleTeamEditorRoleData> list = default;
			int num7 = default;
			DragItem[] array23 = default;
			DragItem[] array22 = default;
			int num13 = default;
			object obj13 = default;
			Item_Role_Small item_Role_Small3 = default;
			int num6 = default;
			DragItem[] array9 = default;
			DragItem[] array7 = default;
			DragItemSlot[] array10 = default;
			DragItem curItem = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData = default;
			object obj6 = default;
			<>c__DisplayClass54_0 obj3 = default;
			DragItem[] array11 = default;
			DragItem[] array2 = default;
			DragItem[] array3 = default;
			int num2 = default;
			object obj = default;
			Item_Role_Small item_Role_Small2 = default;
			int num4 = default;
			DragItem[] array4 = default;
			DragItem[] array5 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData = default;
			object obj5 = default;
			bool flag = default;
			int num15 = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			DragItem[] array13 = default;
			DragItem[] array15 = default;
			int num9 = default;
			Item_Role_Big item_Role_Big2 = default;
			object obj11 = default;
			RectTransform viewPort = default;
			DragItem[] array17 = default;
			DragItem[] array18 = default;
			int num10 = default;
			object obj10 = default;
			while (true)
			{
				object obj7;
				int num14;
				object obj8;
				object obj4;
				DragItem[] array20;
				DragItem[] array21;
				int num12;
				object obj12;
				DragItem[] array6;
				DragItem[] array8;
				int num5;
				object obj2;
				DragItem[] array12;
				DragItem[] array14;
				int num8;
				object obj9;
				switch (num)
				{
				case 33:
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointDown)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnRolePointDown)));
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnStartDrag)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnRoleDragStart)));
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnRolePointUp)));
					goto IL_0343;
				case 16:
					_dragReturnParents[dragItem] = ((Transform)(((UnityEngine.Component)(dragItem)).transform)).parent as RectTransform;
					goto IL_07ed;
				case 12:
					obj7 = list[num7];
					break;
				case 19:
				{
					DragItem[] array24 = array23;
					array22[num13] = (DragItem)obj13;
					int num16 = ExprUtility.Xor((-2097817526), (-2097817525));
					Item_Role_Small item_Role_Small4 = ((IBattleTeamEditorNodes)(_nodes)).MySmallRole2;
					if (item_Role_Small4 == null)
					{
						item_Role_Small3 = item_Role_Small4;
						num6 = num16;
						array9 = array24;
						array7 = array24;
						num = 22;
					}
					else
					{
						item_Role_Small3 = item_Role_Small4;
						num6 = num16;
						array9 = array24;
						array7 = array24;
						num = 15;
					}
					continue;
				}
				default:
					array10 = ((IBattleTeamEditorNodes)(_nodes)).MyTeamSlots;
					if ((UnityEngine.Object)(((IBattleTeamEditorNodes)(_nodes)).TeamDragGroup) == (UnityEngine.Object)(null) || array10 == null)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					num14 = ((UnityEngine.Object)(dragItem) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_090d;
				case 6:
					curItem.bCanDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					curItem.curSlot = null;
					((UnityEventBase)(((DragItem)(curItem)).OnStartDrag)).RemoveAllListeners();
					((UnityEventBase)(((DragItem)(curItem)).OnPointDown)).RemoveAllListeners();
					((UnityEventBase)(((DragItem)(curItem)).OnPointUp)).RemoveAllListeners();
					goto IL_03b5;
				case 28:
					obj8 = null;
					goto IL_083d;
				case 32:
					battleTeamEditorRoleData = (BattleTeamEditorRoleData)obj6;
					_roleBySlot[obj3.slot] = battleTeamEditorRoleData;
					if (!(UnityEngine.Object)(dragItem) == (UnityEngine.Object)(null))
					{
						num = 26;
						continue;
					}
					goto IL_0343;
				case 20:
					obj4 = array11[num7];
					goto IL_08ff;
				case 27:
				{
					DragItem[] array = array2;
					array3[num2] = (DragItem)obj;
					int num3 = 2;
					Item_Role_Small item_Role_Small = ((IBattleTeamEditorNodes)(_nodes)).MySmallRole3;
					if (item_Role_Small == null)
					{
						item_Role_Small2 = item_Role_Small;
						num4 = num3;
						array4 = array;
						array5 = array;
						num = 24;
					}
					else
					{
						item_Role_Small2 = item_Role_Small;
						num4 = num3;
						array4 = array;
						array5 = array;
						num = 31;
					}
					continue;
				}
				case 18:
					obj8 = battleTeamEditorTeamData.Roles;
					goto IL_083d;
				case 21:
					if (num7 < list.Count)
					{
						num = 3;
						continue;
					}
					goto IL_01f4;
				case 31:
					array20 = array5;
					array21 = array4;
					num12 = num4;
					obj12 = ((Item_Role_SmallBase)(item_Role_Small2)).u_ComFloatDragItem;
					goto IL_08eb;
				case 10:
					dragItem = (DragItem)obj5;
					if (list != null)
					{
						num = 21;
						continue;
					}
					goto IL_01f4;
				case 9:
					num7 += 1;
					goto IL_07f9;
				case 11:
					flag = (byte)num15 != 0;
					if (!flag)
					{
						obj7 = null;
						break;
					}
					num = 12;
					continue;
				case 25:
				{
					BattleTeamEditorTeamData myTeam = battleTeamEditorPageData.MyTeam;
					if (myTeam == null)
					{
						battleTeamEditorTeamData = myTeam;
						num = 34;
					}
					else
					{
						battleTeamEditorTeamData = myTeam;
						num = 18;
					}
					continue;
				}
				case 17:
					num14 = 0;
					goto IL_090d;
				case 22:
					array6 = array7;
					array8 = array9;
					num5 = num6;
					obj2 = null;
					goto IL_08af;
				case 0:
					array12 = array13;
					array14 = array15;
					num8 = num9;
					obj9 = ((Item_Role_BigBase)(item_Role_Big2)).u_ComFloatDragItem;
					goto IL_0873;
				case 34:
					obj8 = null;
					goto IL_083d;
				case 24:
					array20 = array5;
					array21 = array4;
					num12 = num4;
					obj12 = null;
					goto IL_08eb;
				case 5:
					obj3 = new <>c__DisplayClass54_0();
					obj3.<>4__this = this;
					obj3.slot = array10[num7];
					if (!(UnityEngine.Object)(obj3.slot) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0343;
				case 1:
				{
					list = (List<BattleTeamEditorRoleData>)obj11;
					viewPort = ((UnityEngine.Component)(((IBattleTeamEditorNodes)(_nodes)).TeamDragGroup)).transform as RectTransform;
					DragItem[] array19 = new DragItem[3];
					int num11 = 0;
					Item_Role_Big item_Role_Big = ((IBattleTeamEditorNodes)(_nodes)).MyBigRole;
					if (item_Role_Big == null)
					{
						item_Role_Big2 = item_Role_Big;
						num9 = num11;
						array15 = array19;
						array13 = array19;
						num = 8;
					}
					else
					{
						item_Role_Big2 = item_Role_Big;
						num9 = num11;
						array15 = array19;
						array13 = array19;
						num = 0;
					}
					continue;
				}
				case 4:
					dragItem.curSlot = null;
					goto IL_0343;
				case 13:
				{
					DragItem[] array16 = array17;
					array18[num10] = (DragItem)obj10;
					array11 = array16;
					_roleByItem.Clear();
					_roleBySlot.Clear();
					num7 = 0;
					goto IL_07f9;
				}
				case 8:
					array12 = array13;
					array14 = array15;
					num8 = num9;
					obj9 = null;
					goto IL_0873;
				case 7:
					curItem = obj3.slot.curItem;
					if ((UnityEngine.Object)(curItem) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_03b5;
				case 23:
					obj3.slot.curItem = null;
					obj3.slot.bCanReleaseItem = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UnityEventBase)(((DragItemSlot)(obj3.slot)).OnItemMoveInRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(obj3.slot)).OnItemLeaveRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(obj3.slot)).OnItemReleaseInRange)).RemoveAllListeners();
					if (num7 < array11.Length)
					{
						num = 20;
						continue;
					}
					obj4 = null;
					goto IL_08ff;
				case 2:
				{
					BattleTeamEditorPageData pageData = _pageData;
					if (pageData == null)
					{
						battleTeamEditorPageData = pageData;
						num = 28;
					}
					else
					{
						battleTeamEditorPageData = pageData;
						num = 25;
					}
					continue;
				}
				case 14:
					_roleByItem[dragItem] = battleTeamEditorRoleData;
					dragItem.curSlot = obj3.slot;
					dragItem.Group = ((IBattleTeamEditorNodes)(_nodes)).TeamDragGroup;
					obj3.slot.curItem = dragItem;
					obj3.slot.Group = ((IBattleTeamEditorNodes)(_nodes)).TeamDragGroup;
					obj3.slot.ViewPort = viewPort;
					obj3.slot.bCanReleaseItem = flag;
					obj3.slot.SlotArea = ((UnityEngine.Component)(obj3.slot)).transform as RectTransform;
					obj3.slot.ItemSlot = _dragReturnParents[dragItem];
					((UnityEvent<DragItem>)(((DragItemSlot)(obj3.slot)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj3.<SetupTeamDrag>b__0)));
					((UnityEvent<DragItem>)(((DragItemSlot)(obj3.slot)).OnItemLeaveRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj3.<SetupTeamDrag>b__1)));
					((UnityEvent<DragItem>)(((DragItemSlot)(obj3.slot)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj3.<SetupTeamDrag>b__2)));
					((UnityEventBase)(((DragItem)(dragItem)).OnStartDrag)).RemoveAllListeners();
					((UnityEventBase)(((DragItem)(dragItem)).OnPointDown)).RemoveAllListeners();
					((UnityEventBase)(((DragItem)(dragItem)).OnPointUp)).RemoveAllListeners();
					if (flag)
					{
						num = 33;
						continue;
					}
					goto IL_0343;
				case 29:
					if (num7 < array10.Length)
					{
						num = 5;
						continue;
					}
					return;
				case 15:
					array6 = array7;
					array8 = array9;
					num5 = num6;
					obj2 = ((Item_Role_SmallBase)(item_Role_Small3)).u_ComFloatDragItem;
					goto IL_08af;
				case 26:
					{
						dragItem.bCanDrag = flag;
						dragItem.MoveX = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						dragItem.MoveY = (byte)(0) != 0;
						dragItem.bCopyOnDrag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						dragItem.extraObj = battleTeamEditorRoleData;
						if (!_dragReturnParents.ContainsKey(dragItem))
						{
							num = 16;
							continue;
						}
						goto IL_07ed;
					}
					IL_0343:
					num = 9;
					continue;
					IL_08ff:
					obj5 = obj4;
					num = 10;
					continue;
					IL_083d:
					obj11 = obj8;
					num = 1;
					continue;
					IL_03b5:
					num = 23;
					continue;
					IL_0873:
					obj13 = obj9;
					num13 = num8;
					array22 = array14;
					array23 = array12;
					num = 19;
					continue;
					IL_08af:
					obj = obj2;
					num2 = num5;
					array3 = array8;
					array2 = array6;
					num = 27;
					continue;
					IL_090d:
					num15 = num14;
					num = 11;
					continue;
					IL_07f9:
					num = 29;
					continue;
					IL_07ed:
					num = (flag ? 14 : 4);
					continue;
					IL_08eb:
					obj10 = obj12;
					num10 = num12;
					array18 = array21;
					array17 = array20;
					num = 13;
					continue;
					IL_01f4:
					num = 17;
					continue;
				}
				obj6 = obj7;
				num = 32;
			}
		}

		private void OnRoleDragStart(DragItem dragItem)
		{
			int num = 3;
			int num2 = default;
			DragItemSlot[] array = default;
			DragItemSlot dragItemSlot = default;
			BattleTeamEditorRoleData value = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					if (num2 >= array.Length)
					{
						goto IL_00bc;
					}
					num = 4;
					break;
				case 10:
					obj = null;
					goto IL_01c2;
				case 0:
					num2 += 1;
					goto IL_00c7;
				case 8:
					obj = dragItemSlot.curItem;
					goto IL_01c2;
				case 4:
				{
					DragItemSlot obj3 = array[num2];
					if ((object)obj3 == null)
					{
						dragItemSlot = obj3;
						num = 10;
					}
					else
					{
						dragItemSlot = obj3;
						num = 8;
					}
					break;
				}
				case 7:
					_dragRoleIndex = value.Index - (1);
					return;
				case 1:
					num = ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(dragItem) ? 2 : 0);
					break;
				case 2:
					_dragStartSlotIdx = num2;
					_dragTargetSlotIdx = num2;
					goto IL_00bc;
				case 5:
					if (_roleBySlot.TryGetValue(array[_dragStartSlotIdx], out value) && value != null)
					{
						num = 7;
						break;
					}
					return;
				default:
					_dragStartSlotIdx = -1;
					_dragTargetSlotIdx = -1;
					_dragRoleIndex = -1;
					_dragHoverSlot = null;
					_forbidOnStageBlocked = (byte)(0) != 0;
					array = ((IBattleTeamEditorNodes)(_nodes)).MyTeamSlots;
					num2 = 0;
					goto IL_00c7;
				case 6:
					{
						if (_dragStartSlotIdx >= 0)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_00c7:
					num = 9;
					break;
					IL_01c2:
					obj2 = obj;
					num = 1;
					break;
					IL_00bc:
					num = 6;
					break;
				}
			}
		}

		private void OnRolePointDown(DragItem dragItem)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30073), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private unsafe void OnRoleMoveInRange(DragItem dragItem, DragItemSlot targetSlot)
		{
			object obj = dragItem?.curSlot;
			int num = 1;
			Func<int, int, int, int, bool> func = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController2 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData2 = default;
			object obj2 = default;
			object obj3 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData = default;
			DragItemSlot dragItemSlot = default;
			int num3 = default;
			int num5 = default;
			int num6 = default;
			int num2 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController3 = default;
			int forbidOnStageBlocked = default;
			while (true)
			{
				BattleTeamEditorPanelController battleTeamEditorPanelController;
				int num4;
				switch (num)
				{
				case 6:
				{
					_dragTargetSlotIdx = -1;
					_dragHoverSlot = targetSlot;
					Func<int, int, int, int, bool> func2 = ((BattleTeamEditorPanelController)(this)).QueryForbidOnStage;
					if (func2 == null)
					{
						func = func2;
						battleTeamEditorPanelController2 = this;
						num = 2;
					}
					else
					{
						func = func2;
						battleTeamEditorPanelController2 = this;
						num = 12;
					}
					break;
				}
				case 8:
				{
					battleTeamEditorRoleData2 = (BattleTeamEditorRoleData)obj2;
					obj3 = (_roleBySlot.TryGetValue(targetSlot, out var value2) ? value2 : null);
					num = 3;
					break;
				}
				case 0:
				{
					obj2 = (_roleByItem.TryGetValue(dragItem, out var value) ? value : null);
					num = 8;
					break;
				}
				case 3:
					battleTeamEditorRoleData = (BattleTeamEditorRoleData)obj3;
					if (battleTeamEditorRoleData2 != null && battleTeamEditorRoleData != null)
					{
						num = 9;
						break;
					}
					return;
				case 11:
					if (((BattleTeamEditorPanelController)(this)).TryGetSlotIndex((DragItemSlot)(dragItemSlot), out num3))
					{
						num = 5;
						break;
					}
					return;
				case 9:
					num5 = ExprUtility.Subtract((battleTeamEditorRoleData2.Index), (1));
					num6 = battleTeamEditorRoleData.Index - (1);
					num = (((IBattleTeamEditorDataSource)(_dataSource)).CanMoveMyTeamMember((num5), (num6), (num3), (num2)) ? 4 : 6);
					break;
				case 7:
					if ((UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(targetSlot))
					{
						return;
					}
					num = 11;
					break;
				case 5:
					if (!((BattleTeamEditorPanelController)(this)).TryGetSlotIndex((DragItemSlot)(targetSlot), out num2))
					{
						return;
					}
					num = 0;
					break;
				case 10:
					battleTeamEditorPanelController3._forbidOnStageBlocked = (byte)forbidOnStageBlocked != 0;
					return;
				case 2:
					battleTeamEditorPanelController = battleTeamEditorPanelController2;
					num4 = 0;
					goto IL_0257;
				case 12:
					battleTeamEditorPanelController = battleTeamEditorPanelController2;
					num4 = (func(num5, num6, num3, num2) ? 1 : 0);
					goto IL_0257;
				default:
					dragItemSlot = (DragItemSlot)obj;
					if ((UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 4:
					{
						_forbidOnStageBlocked = (byte)(0) != 0;
						_dragTargetSlotIdx = num2;
						_dragHoverSlot = targetSlot;
						return;
					}
					IL_0257:
					forbidOnStageBlocked = num4;
					battleTeamEditorPanelController3 = battleTeamEditorPanelController;
					num = 10;
					break;
				}
			}
		}

		private void OnRoleLeaveRange(DragItem dragItem, DragItemSlot targetSlot)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_dragTargetSlotIdx = -1;
					_dragHoverSlot = null;
					_forbidOnStageBlocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				if ((UnityEngine.Object)(_dragHoverSlot) == (UnityEngine.Object)(targetSlot))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnRoleReleaseInRange(DragItem dragItem, DragItemSlot targetSlot)
		{
			object obj = dragItem?.curSlot;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleTeamEditorPanelController)(this)).OnRoleMoveInRange((DragItem)(dragItem), (DragItemSlot)(targetSlot));
					return;
				}
				if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(targetSlot))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private bool TryGetSlotIndex(DragItemSlot slot, out int index)
		{
			int num = 2;
			DragItemSlot[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(slot)) ? 7 : 6);
					continue;
				case 5:
					num = ((num2 < array.Length) ? 1 : 3);
					continue;
				case 7:
					num2 += 1;
					goto IL_0075;
				case 4:
					return (byte)(0) != 0;
				case 6:
					index = num2;
					return (byte)(1) != 0;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0075;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0075:
					num = 5;
					continue;
				}
				index = -1;
				array = ((IBattleTeamEditorNodes)(_nodes)).MyTeamSlots;
				num = ((!(UnityEngine.Object)(slot) == (UnityEngine.Object)(null) && array != null) ? 0 : 4);
			}
		}

		private void OnRolePointUp(DragItem dragItem)
		{
			int num = 15;
			System.Action action = default;
			System.Action action2 = default;
			int dragRoleIndex = default;
			int dragTargetSlotIdx = default;
			Item_Role_Big item_Role_Big = default;
			bool flag = default;
			bool flag2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 16:
					return;
				case 4:
					action();
					return;
				case 10:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-956771539), (956801613))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					System.Action action3 = ((BattleTeamEditorPanelController)(this)).OnDataChanged;
					if (action3 == null)
					{
						action2 = action3;
						num = 6;
					}
					else
					{
						action2 = action3;
						num = 13;
					}
					break;
				}
				case 14:
				{
					bool flag3 = ((IBattleTeamEditorDataSource)(_dataSource)).TryMoveMyTeamMember((dragRoleIndex), (dragTargetSlotIdx));
					((BattleTeamEditorPanelController)(this)).ResetDragState();
					num = (flag3 ? 10 : 9);
					break;
				}
				case 8:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0404;
				case 1:
					dragRoleIndex = _dragRoleIndex;
					dragTargetSlotIdx = _dragTargetSlotIdx;
					num = ((_dragStartSlotIdx != 0) ? 0 : 8);
					break;
				case 5:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1641628041), (1701034566))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 13:
					action2();
					goto case 6;
				case 17:
					((Item_Role_Big)(item_Role_Big)).PlayAnime((string)(_switchAnimHash));
					if (dragTargetSlotIdx == 0)
					{
						num = 5;
						break;
					}
					return;
				case 3:
				{
					System.Action action4 = ((BattleTeamEditorPanelController)(this)).OnForbidOnStageDrag;
					if (action4 == null)
					{
						action = action4;
						num = 16;
					}
					else
					{
						action = action4;
						num = 4;
					}
					break;
				}
				default:
					num = (_forbidOnStageBlocked ? 18 : 11);
					break;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03da;
				case 9:
					((BattleTeamEditorPanelController)(this)).Render();
					return;
				case 21:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03da;
				case 7:
					item_Role_Big = ((IBattleTeamEditorNodes)(_nodes)).MyBigRole;
					if (item_Role_Big != null)
					{
						num = 17;
						break;
					}
					return;
				case 2:
					((BattleTeamEditorPanelController)(this)).ResetDragState();
					if (!flag)
					{
						return;
					}
					num = 3;
					break;
				case 19:
					flag2 = (byte)num5 != 0;
					num = ((_dragStartSlotIdx == dragTargetSlotIdx) ? 12 : 14);
					break;
				case 20:
					if (_dragTargetSlotIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_02db;
				case 18:
					num = ((_dragRoleIndex >= 0) ? 23 : 21);
					break;
				case 22:
					flag = (byte)num4 != 0;
					if (_dragRoleIndex >= 0)
					{
						num = 20;
						break;
					}
					goto IL_02db;
				case 23:
					num3 = ((_dragTargetSlotIdx < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_03da;
				case 6:
					if (flag2)
					{
						num = 7;
						break;
					}
					return;
				case 12:
					((BattleTeamEditorPanelController)(this)).ResetDragState();
					return;
				case 0:
					{
						num2 = ((dragTargetSlotIdx == 0) ? 1 : 0);
						goto IL_0404;
					}
					IL_02db:
					num = 2;
					break;
					IL_0404:
					num5 = num2;
					num = 19;
					break;
					IL_03da:
					num4 = num3;
					num = 22;
					break;
				}
			}
		}

		private void ResetDragState()
		{
			_dragStartSlotIdx = -1;
			_dragTargetSlotIdx = -1;
			_dragRoleIndex = -1;
			_forbidOnStageBlocked = (byte)(0) != 0;
		}
	}
}
