namespace VGame.YIUI.BattleStatistics
{
	public sealed class BattleStatisticsCharacterSkillGroup : BattleStatisticsCharacterSkillGroupBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<SkillCountInfo> <>9__12_0;

			internal int <SetData>b__12_0(SkillCountInfo a, SkillCountInfo b)
			{
				return a.ID.CompareTo(b.ID);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public PanelMgr panelMgr;

			public RectTransform trigger;

			internal bool <ShowItemTips>b__0(Vector2 screenPosition)
			{
				int num = 3;
				BattleStatisticsPanel battleStatisticsPanel = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 2:
						obj2 = battleStatisticsPanel.OwnerRectTransform;
						goto IL_005a;
					case 1:
						obj2 = null;
						goto IL_005a;
					case 0:
						{
							return BattleStatisticsCharacterSkillGroup.TrySwitchItemTips((RectTransform)(obj), (RectTransform)(trigger), (screenPosition));
						}
						IL_005a:
						obj = obj2;
						num = 0;
						continue;
					}
					BattleStatisticsPanel battleStatisticsPanel2 = ((PanelMgr)(panelMgr)).GetPanel<BattleStatisticsPanel>();
					if (battleStatisticsPanel2 == null)
					{
						battleStatisticsPanel = battleStatisticsPanel2;
						num = 1;
					}
					else
					{
						battleStatisticsPanel = battleStatisticsPanel2;
						num = 2;
					}
				}
			}
		}

		private readonly List<SkillCountInfo> _skillCountInfos = new List<SkillCountInfo>();

		private readonly List<SkillCountInfo> _passiveCountInfos = new List<SkillCountInfo>();

		private readonly List<Item_SkillBar_Skill> _passiveItems = new List<Item_SkillBar_Skill>();

		protected override void Initialize()
		{
			switch (0)
			{
			default:
			{
				List<Item_SkillBar_Skill>.Enumerator enumerator = ((BattleStatisticsCharacterSkillGroupBase)(this)).Item_SkillBar_SkillList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						Item_SkillBar_Skill current = enumerator.Current;
						((Item_SkillBar_Skill)(current)).SetTeam((((byte)(0))) != 0);
						((Item_SkillBar_Skill)(current)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(ShowSkillTips)), (System.Action)(null));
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
		}

		private void ShowSkillTips(RectTransform anchor, string name, string description)
		{
			BattleStatisticsCharacterSkillGroup.ShowItemTips((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = anchor,
				title = name,
				desc = description,
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)5,
				offset = new Vector2(1270270880, 1270270880)
			}));
		}

		internal static void ShowItemTips(Panel_SmallTipsPanelData data)
		{
			int num = 0;
			int num3 = default;
			Panel_SmallTipsPanel panel_SmallTipsPanel = default;
			<>c__DisplayClass5_0 obj = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (num3 != 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					num2 = (((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).TryRefreshSkillDetail((Panel_SmallTipsPanelData)(data)) ? 1 : 0);
					goto IL_00ea;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ea;
				case 1:
					{
						((ETTask)(((PanelMgr)(obj.panelMgr)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(data), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00ea:
					num3 = num2;
					num = 4;
					continue;
				}
				obj = new <>c__DisplayClass5_0();
				obj.panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
				obj.trigger = data.target;
				data.useSkillDetail = (byte)(1) != 0;
				data.allowClickThrough = (byte)(0) != 0;
				data.trySwitchOnMaskClick = obj.<ShowItemTips>b__0;
				Panel_SmallTipsPanel panel_SmallTipsPanel2 = ((PanelMgr)(obj.panelMgr)).GetPanel<Panel_SmallTipsPanel>();
				if (panel_SmallTipsPanel2 == null)
				{
					panel_SmallTipsPanel = panel_SmallTipsPanel2;
					num = 3;
				}
				else
				{
					panel_SmallTipsPanel = panel_SmallTipsPanel2;
					num = 2;
				}
			}
		}

		private unsafe static bool TrySwitchItemTips(RectTransform settlementRoot, RectTransform currentTrigger, Vector2 screenPosition)
		{
			int num = 2;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			List<RaycastResult> list = default;
			Button button2 = default;
			BattleStatisticsBuffTokenItem battleStatisticsBuffTokenItem = default;
			UIBindCDETable uIBindCDETable = default;
			Button button = default;
			GameObject gameObject = default;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			UIBase uIBase = default;
			object obj2 = default;
			RaycastResult current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_002d;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(settlementRoot)).gameObject)).activeInHierarchy)
					{
						num = 4;
						break;
					}
					goto IL_002d;
				default:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					if (!(UnityEngine.Object)(settlementRoot) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_002d;
				case 0:
					return (byte)(0) != 0;
				case 3:
					{
						PointerEventData pointerEventData = new PointerEventData(eventSystem);
						((PointerEventData)(pointerEventData)).position = (screenPosition);
						PointerEventData pointerEventData2 = pointerEventData;
						VGame.Core.Pool.PooledObject<List<RaycastResult>> pooledObject = VGame.Core.Pool.ListPool<RaycastResult>.Get(out list);
						try
						{
							switch (0)
							{
							default:
							{
								((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData2), (List<RaycastResult>)(list));
								List<RaycastResult>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02bd:
										num = 4;
										while (true)
										{
											object obj;
											switch (num)
											{
											case 3:
												button2 = ((BattleStatisticsBuffTokenItem)(battleStatisticsBuffTokenItem)).TipsButton;
												goto IL_0167;
											case 9:
												obj = uIBindCDETable.UIBase;
												goto IL_041e;
											case 12:
												obj = null;
												goto IL_041e;
											case 14:
												if (!(UnityEngine.Object)(((UnityEngine.Component)(button)).gameObject) != (UnityEngine.Object)(gameObject))
												{
													num = 18;
													continue;
												}
												goto IL_03ba;
											case 0:
												((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).Invoke();
												return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											case 4:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00ff;
												}
												num = 13;
												continue;
											case 8:
												return (byte)(0) != 0;
											case 15:
												button2 = ((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComClickYIUIButton;
												goto IL_0167;
											case 18:
												if (((Behaviour)(button)).isActiveAndEnabled)
												{
													num = 6;
													continue;
												}
												goto IL_03ba;
											case 11:
												button = button2;
												if (!(UnityEngine.Object)(button) == (UnityEngine.Object)(null))
												{
													num = 14;
													continue;
												}
												goto IL_03ba;
											case 2:
												battleStatisticsBuffTokenItem = uIBase as BattleStatisticsBuffTokenItem;
												if (battleStatisticsBuffTokenItem == null)
												{
													button2 = null;
													goto IL_0167;
												}
												num = 3;
												continue;
											case 6:
												if (((Selectable)(button)).IsInteractable())
												{
													num = 0;
													continue;
												}
												goto IL_03ba;
											case 1:
												uIBase = (UIBase)obj2;
												item_SkillBar_Skill = uIBase as Item_SkillBar_Skill;
												num = ((item_SkillBar_Skill != null) ? 15 : 2);
												continue;
											case 7:
											{
												UIBindCDETable uIBindCDETable2 = ((GameObject)(gameObject)).GetComponentInParent<UIBindCDETable>();
												if ((object)uIBindCDETable2 == null)
												{
													uIBindCDETable = uIBindCDETable2;
													num = 12;
												}
												else
												{
													uIBindCDETable = uIBindCDETable2;
													num = 9;
												}
												continue;
											}
											case 10:
												num = ((UnityEngine.Object)(((GameObject)(gameObject)).transform) == (UnityEngine.Object)(currentTrigger) ? 16 : 7);
												continue;
											case 5:
												if (((Transform)(((GameObject)(((RaycastResult*)((nint)(&current)))->gameObject)).transform)).IsChildOf((Transform)(settlementRoot)))
												{
													num = 17;
													continue;
												}
												break;
											case 17:
												gameObject = ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(((RaycastResult*)((nint)(&current)))->gameObject));
												if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
												{
													num = 10;
													continue;
												}
												break;
											case 16:
												return (byte)(0) != 0;
											default:
												{
													current = enumerator.Current;
													if (!(UnityEngine.Object)(((RaycastResult*)((nint)(&current)))->gameObject) == (UnityEngine.Object)(null))
													{
														num = 5;
														continue;
													}
													break;
												}
												IL_041e:
												obj2 = obj;
												num = 1;
												continue;
												IL_0167:
												num = 11;
												continue;
												IL_03ba:
												num = 8;
												continue;
											}
											goto IL_02bd;
											continue;
											end_IL_00ff:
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
								return 0 switch
								{
									_ => (byte)(0) != 0, 
								};
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_002d:
					num = 0;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetEmpty()
		{
			((BattleStatisticsCharacterSkillGroupBase)(this)).ApplyStateSwitchStatus((BattleStatisticsCharacterSkillGroupBase.ESwitchStatus)(1));
		}

		public void SetData(CharacterSkillCountInfo characterSkillCountInfo, bool isWin)
		{
			switch (0)
			{
			default:
			{
				((BattleStatisticsCharacterSkillGroupBase)(this)).ApplyStateSwitchStatus((BattleStatisticsCharacterSkillGroupBase.ESwitchStatus)(0));
				VGame.ModelView.CharacterInfo characterInfo = characterSkillCountInfo.CharacterInfo;
				((BattleStatisticsCharacterItem)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIBattleStatisticsCharacterItem)).SetData((characterInfo.CharacterId), (characterInfo.TeamNum), ((isWin ? ((byte)1) : ((byte)0))) != 0);
				((BattleStatisticsBuffTokenGroup)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIBattleStatisticsBuffTokenGroup)).SetData((List<VGame.ModelView.BuffTokenCountInfo>)(characterSkillCountInfo.BuffTokenCountInfos));
				_skillCountInfos.Clear();
				_passiveCountInfos.Clear();
				List<SkillCountInfo>.Enumerator enumerator = characterSkillCountInfo.SkillCountInfos.GetEnumerator();
				int num;
				try
				{
					CharacterPassiveSkill characterPassiveSkill = default;
					CNumericSkill cNumericSkill = default;
					SkillCountInfo current = default;
					while (true)
					{
						IL_00d9:
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 8:
								if (((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)(4))
								{
									break;
								}
								goto IL_0185;
							case 9:
								characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel)) as CharacterPassiveSkill;
								if (characterPassiveSkill != null)
								{
									num = 7;
									continue;
								}
								break;
							case 4:
								_passiveCountInfos.Add(current);
								break;
							case 7:
								num = ((((CharacterPassiveSkill)(characterPassiveSkill)).SkillType == (ECharacterPassiveType)3) ? 4 : 1);
								continue;
							case 3:
								_skillCountInfos.Add(current);
								break;
							case 1:
								if (((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)5)
								{
									num = 8;
									continue;
								}
								goto IL_0185;
							case 6:
								if (!enumerator.MoveNext())
								{
									goto end_IL_00a5;
								}
								num = 0;
								continue;
							default:
								current = enumerator.Current;
								if (current.State != (ESettlementSkillState)3)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								cNumericSkill = BattleStatisticsCharacterSkillGroup.GetSkillConfig((SkillCountInfo)(current));
								num = ((cNumericSkill != null) ? 9 : 5);
								continue;
							case 5:
								{
									Log.Warning((string)(ZString.Format((string)("[BattleStatisticsSkillDebug]角色={0} 配置缺失 NumericSkillId={1} PSkillID={2}"), (characterInfo.CharacterId), (current.NumericSkillId), (current.ID))));
									break;
								}
								IL_0185:
								num = 3;
								continue;
							}
							goto IL_00d9;
							continue;
							end_IL_00a5:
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
				Comparison<SkillCountInfo> comparison = default;
				List<SkillCountInfo> list = default;
				while (true)
				{
					List<SkillCountInfo> list2;
					Comparison<SkillCountInfo> comparison2;
					switch (num)
					{
					default:
						_skillCountInfos.Sort(BattleSettleUtils.CompareCharacterSkillStatistics);
						list2 = _passiveCountInfos;
						comparison2 = <>c.<>9__12_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list = list2;
							num = 2;
							break;
						}
						goto IL_0304;
					case 2:
						list2 = list;
						comparison2 = (<>c.<>9__12_0 = (SkillCountInfo a, SkillCountInfo b) => a.ID.CompareTo(b.ID));
						goto IL_0304;
					case 0:
						{
							list.Sort(comparison);
							YIUIMatchUIElementHelper.MatchUIElement((List<SkillCountInfo>)(_skillCountInfos), (List<Item_SkillBar_Skill>)(((BattleStatisticsCharacterSkillGroupBase)(this)).Item_SkillBar_SkillList), (Func<int, Item_SkillBar_Skill>)(new Func<int, Item_SkillBar_Skill>(CreateSkillItem)), (Action<SkillCountInfo, Item_SkillBar_Skill, int>)(new Action<SkillCountInfo, Item_SkillBar_Skill, int>(SetSkillData)), (RectTransform)(null));
							YIUIMatchUIElementHelper.MatchUIElement((List<SkillCountInfo>)(_passiveCountInfos), (List<Item_SkillBar_Skill>)(_passiveItems), (Func<int, Item_SkillBar_Skill>)(new Func<int, Item_SkillBar_Skill>(CreatePassiveItem)), (Action<SkillCountInfo, Item_SkillBar_Skill, int>)(new Action<SkillCountInfo, Item_SkillBar_Skill, int>(SetPassiveData)), (RectTransform)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComContentYIUIMatchUIElementSlot.rectTransform));
							((BattleStatisticsCharacterSkillGroup)(this)).ApplySkillShowDelay();
							((ETTask)(((UIBase)(this)).PlayByAnimEventShow())).Coroutine();
							return;
						}
						IL_0304:
						comparison = comparison2;
						list = list2;
						num = 0;
						break;
					}
				}
			}
			}
		}

		private unsafe void ApplySkillShowDelay()
		{
			int num = 1;
			YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComLoopScrollHorizontalYIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out yIUIMultipleElementAnimEventSetting))
					{
						return;
					}
					break;
				case 0:
				{
					List<Item_SkillBar_Skill>.Enumerator enumerator = ((BattleStatisticsCharacterSkillGroupBase)(this)).Item_SkillBar_SkillList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							Item_SkillBar_Skill current = enumerator.Current;
							int num2 = ExprUtility.Add((yIUIMultipleElementAnimEventSetting.DelayFrame), (((Transform)(current.OwnerRectTransform)).GetSiblingIndex() * yIUIMultipleElementAnimEventSetting.IntervalFrame));
							((UIBase)(current)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (num2));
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
				num = 0;
			}
		}

		private static CNumericSkill GetSkillConfig(SkillCountInfo info)
		{
			int num = 2;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num4 = info.ID;
					goto IL_0044;
				default:
					if (info.NumericSkillId != 0)
					{
						num4 = info.NumericSkillId;
						goto IL_0044;
					}
					num = 1;
					break;
				case 0:
					{
						int num2 = num3;
						return ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((num2));
					}
					IL_0044:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private Item_SkillBar_Skill CreateSkillItem(int idx)
		{
			Item_SkillBar_Skill item_SkillBar_Skill = YIUIFactory.Instantiate<Item_SkillBar_Skill>((RectTransform)(((Transform)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill.OwnerRectTransform)).parent as RectTransform));
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTeam((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(ShowSkillTips)), (System.Action)(null));
			return item_SkillBar_Skill;
		}

		private static string GetStatusSuffix(SkillCountInfo info, bool isPassive)
		{
			ESettlementSkillState state = default;
						goto __obf_state_984_default;
			__obf_state_984_1:
				if (state == (ESettlementSkillState)2)
				{
					goto __obf_state_984_0;
				}
				goto IL_0078;
			__obf_state_984_default:
				state = info.State;
				if (state != (ESettlementSkillState)(1))
				{
					goto __obf_state_984_1;
				}
				if (!isPassive)
				{
					goto __obf_state_984_3;
				}
				goto IL_0078;
			__obf_state_984_0:
				return "（未解锁）";
			__obf_state_984_2:
				return "（未触发）";
			__obf_state_984_3:
				{
					if (info.Count <= 0)
					{
						goto __obf_state_984_2;
					}
					goto IL_0078;
				}
			IL_0078:
				return string.Empty;


		}

		private void SetSkillData(SkillCountInfo info, Item_SkillBar_Skill item, int idx)
		{
			CNumericSkill cNumericSkill = BattleStatisticsCharacterSkillGroup.GetSkillConfig((SkillCountInfo)(info));
			CharacterPassiveSkill characterPassiveSkill = (CharacterPassiveSkill)((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel));
			((Transform)(item.OwnerRectTransform)).SetSiblingIndex((idx));
			((Item_SkillBar_Skill)(item)).SetData((new Item_SkillBar_SkillData
			{
				ID = ((CNumericSkill)(cNumericSkill)).PSkillID,
				Icon = ((CNumericSkill)(cNumericSkill)).Icon,
				Name = ((CNumericSkill)(cNumericSkill)).Name + BattleStatisticsCharacterSkillGroup.GetStatusSuffix((SkillCountInfo)(info), (((byte)(0))) != 0),
				NumericSkillId = ((CNumericSkill)(cNumericSkill)).Id,
				DescriptionKind = (NumericSkillDescriptionKind)ExprUtility.Xor((-2097817526), (-2097817525)),
				Cnt = info.Count,
				Level = ((CNumericSkill)(cNumericSkill)).PSkillLevel,
				EChangeSkillType = ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType,
				isLock = (((info.Count > 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))),
				suppressLockTipsSuffix = ((byte)(1) != 0)
			}), (((byte)(0))) != 0);
		}

		private Item_SkillBar_Skill CreatePassiveItem(int idx)
		{
			Item_SkillBar_Skill item_SkillBar_Skill = YIUIFactory.Instantiate<Item_SkillBar_Skill>((RectTransform)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComContentYIUIMatchUIElementSlot.rectTransform));
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTeam((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTipsCallback((Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(ShowSkillTips)), (System.Action)(null));
			return item_SkillBar_Skill;
		}

		private void SetPassiveData(SkillCountInfo info, Item_SkillBar_Skill item, int idx)
		{
			CNumericSkill cNumericSkill = BattleStatisticsCharacterSkillGroup.GetSkillConfig((SkillCountInfo)(info));
			((Transform)(item.OwnerRectTransform)).SetSiblingIndex((idx));
			((Item_SkillBar_Skill)(item)).SetData((new Item_SkillBar_SkillData
			{
				ID = ((CNumericSkill)(cNumericSkill)).PSkillID,
				Icon = ((CNumericSkill)(cNumericSkill)).Icon,
				Name = ((CNumericSkill)(cNumericSkill)).Name + BattleStatisticsCharacterSkillGroup.GetStatusSuffix((SkillCountInfo)(info), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0),
				NumericSkillId = ((CNumericSkill)(cNumericSkill)).Id,
				DescriptionKind = (NumericSkillDescriptionKind)ExprUtility.Xor((-2097817526), (-2097817525)),
				Cnt = ExprUtility.Multiply((-1691519837), (0)),
				Level = ((CNumericSkill)(cNumericSkill)).PSkillLevel,
				EChangeSkillType = (ECharacterPassiveType)3,
				isLock = (((info.State == (ESettlementSkillState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0),
				suppressLockTipsSuffix = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			}), (((byte)(0))) != 0);
		}
	}
}
