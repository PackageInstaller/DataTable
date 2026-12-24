namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_SkillStatistics_Skill : Item_SkillStatistics_SkillBase
	{
		private SkillRecordData _data;

		protected override void Initialize()
		{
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

		protected override void OnEventClickAction()
		{
			Panel_SmallTipsPanel panel_SmallTipsPanel = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData = default;
						goto __obf_state_344_default;
			__obf_state_344_1:
				if (((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).TryRefreshSkillDetail((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData)))
				{
					return;
				}
				goto IL_003e;
			__obf_state_344_4:
				if (!(UnityEngine.Object)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage) == (UnityEngine.Object)(null))
				{
					goto __obf_state_344_3;
				}
				return;
			__obf_state_344_default:
				if (_data != null)
				{
					goto __obf_state_344_2;
				}
				return;
			__obf_state_344_3:
				panel_SmallTipsPanelData = new Panel_SmallTipsPanelData
				{
					target = ((Graphic)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage)).rectTransform,
					title = _data.Name,
					desc = NumericSkillDescription.GetText((_data.NumericSkillId), (NumericSkillDescriptionKind)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0),
					corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525)),
					dir = (TipsAlignDir)5,
					offset = new Vector2(1270270880, 1270270880),
					useSkillDetail = ((byte)(1) != 0),
					allowClickThrough = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
					trySwitchOnMaskClick = (Vector2 screenPosition) => Item_SkillStatistics_Skill.TrySwitchSkillTips((RectTransform)(((Graphic)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage)).rectTransform), (screenPosition))
				};
				panel_SmallTipsPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<Panel_SmallTipsPanel>();
				if (panel_SmallTipsPanel != null)
				{
					goto __obf_state_344_1;
				}
				goto IL_003e;
			__obf_state_344_2:
				if (_data.NumericSkillId != 0)
				{
					goto __obf_state_344_4;
				}
				return;
			__obf_state_344_5:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			IL_003e:
				goto __obf_state_344_5;


		}

		private unsafe static bool TrySwitchSkillTips(RectTransform currentTrigger, Vector2 screenPosition)
		{
			int num = 3;
			GameObject gameObject = default;
			PVPBattleRecordDetailsPanel pVPBattleRecordDetailsPanel = default;
			GameObject gameObject2 = default;
			int num2 = default;
			List<RaycastResult> list = default;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			PointerEventData pointerEventData = default;
			UIBindCDETable uIBindCDETable = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 15:
					if ((UnityEngine.Object)(currentTrigger) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01d5;
				case 9:
					if (((Transform)(((GameObject)(gameObject)).transform)).IsChildOf((Transform)(pVPBattleRecordDetailsPanel.OwnerRectTransform)))
					{
						num = 0;
						break;
					}
					goto IL_02a0;
				case 0:
					gameObject2 = ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(gameObject));
					if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_02a0;
				case 1:
					num = ((num2 < list.Count) ? 2 : 8);
					break;
				case 12:
					obj = null;
					goto IL_03a6;
				case 2:
				{
					RaycastResult raycastResult = list[num2];
					gameObject = ((RaycastResult*)((nint)(&raycastResult)))->gameObject;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02a0;
				}
				case 10:
				{
					PointerEventData pointerEventData2 = new PointerEventData(eventSystem);
					((PointerEventData)(pointerEventData2)).position = (screenPosition);
					pointerEventData = pointerEventData2;
					list = new List<RaycastResult>();
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list));
					num2 = 0;
					goto IL_01c9;
				}
				case 11:
					num2 += 1;
					goto IL_01c9;
				case 16:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 5:
				{
					UIBindCDETable uIBindCDETable2 = ((GameObject)(gameObject2)).GetComponentInParent<UIBindCDETable>();
					if ((object)uIBindCDETable2 == null)
					{
						uIBindCDETable = uIBindCDETable2;
						num = 12;
					}
					else
					{
						uIBindCDETable = uIBindCDETable2;
						num = 6;
					}
					break;
				}
				case 17:
					item_SkillStatistics_Skill = obj2 as Item_SkillStatistics_Skill;
					if (item_SkillStatistics_Skill != null)
					{
						num = 21;
						break;
					}
					goto IL_00d7;
				case 7:
					if (!(UnityEngine.Object)(((GameObject)(gameObject2)).transform) == (UnityEngine.Object)(currentTrigger))
					{
						num = 19;
						break;
					}
					goto IL_012c;
				case 18:
					return (byte)(0) != 0;
				case 20:
					ExecuteEvents.Execute((GameObject)(gameObject2), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IPointerClickHandler>)(ExecuteEvents.pointerClickHandler));
					return (byte)(1) != 0;
				case 21:
					if (!(UnityEngine.Object)(item_SkillStatistics_Skill.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_00d7;
				default:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					pVPBattleRecordDetailsPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVPBattleRecordDetailsPanel>();
					if (!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null) && pVPBattleRecordDetailsPanel != null)
					{
						num = 4;
						break;
					}
					goto IL_025b;
				case 13:
					if (((GameObject)(item_SkillStatistics_Skill.OwnerGameObject)).activeInHierarchy)
					{
						num = 20;
						break;
					}
					goto IL_00d7;
				case 19:
					if (((Transform)(((GameObject)(gameObject2)).transform)).IsChildOf((Transform)(currentTrigger)))
					{
						goto IL_012c;
					}
					goto IL_01d5;
				case 4:
					if (!(UnityEngine.Object)(pVPBattleRecordDetailsPanel.OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_025b;
				case 6:
					obj = uIBindCDETable.UIBase;
					goto IL_03a6;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_03a6:
					obj2 = obj;
					num = 17;
					break;
					IL_025b:
					num = 14;
					break;
					IL_01d5:
					num = 5;
					break;
					IL_012c:
					num = 18;
					break;
					IL_02a0:
					num = 11;
					break;
					IL_00d7:
					num = 16;
					break;
					IL_01c9:
					num = 1;
					break;
				}
			}
		}

		public void SetData(SkillRecordData data)
		{
			int num = 10;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill5 = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill7 = default;
			int num6 = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill2 = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill4 = default;
			int num4 = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill9 = default;
			int num9 = default;
			Item_SkillStatistics_Skill item_SkillStatistics_Skill3 = default;
			int num3 = default;
			while (true)
			{
				Item_SkillStatistics_Skill item_SkillStatistics_Skill6;
				int num5;
				Item_SkillStatistics_Skill item_SkillStatistics_Skill8;
				int num7;
				Item_SkillStatistics_Skill item_SkillStatistics_Skill;
				int num2;
				int num8;
				switch (num)
				{
				case 1:
					item_SkillStatistics_Skill6 = item_SkillStatistics_Skill5;
					num5 = 0;
					goto IL_02c4;
				case 5:
					((Item_SkillStatistics_SkillBase)(item_SkillStatistics_Skill7)).ApplyStateSkillType((Item_SkillStatistics_SkillBase.ESkillType)(num6));
					if (!data.IsUltimate)
					{
						item_SkillStatistics_Skill2 = this;
						num = 14;
					}
					else
					{
						item_SkillStatistics_Skill2 = this;
						num = 11;
					}
					break;
				case 8:
					((Item_SkillStatistics_SkillBase)(this)).ApplyStateIsNull((Item_SkillStatistics_SkillBase.EIsNull)(1));
					((GameObject)(((UnityEngine.Component)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 4:
					item_SkillStatistics_Skill8 = item_SkillStatistics_Skill4;
					num7 = 0;
					goto IL_0323;
				case 3:
					if (num4 == 0)
					{
						item_SkillStatistics_Skill4 = this;
						num = 2;
					}
					else
					{
						item_SkillStatistics_Skill4 = this;
						num = 4;
					}
					break;
				case 9:
					((Item_SkillStatistics_SkillBase)(item_SkillStatistics_Skill9)).ApplyStateIsUltimateSkill((Item_SkillStatistics_SkillBase.EIsUltimateSkill)(num9));
					num = (data.IsActive ? 0 : 15);
					break;
				case 13:
					item_SkillStatistics_Skill6 = item_SkillStatistics_Skill5;
					num5 = 1;
					goto IL_02c4;
				case 11:
					item_SkillStatistics_Skill = item_SkillStatistics_Skill2;
					num2 = 0;
					goto IL_02ed;
				case 15:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02fc;
				case 2:
					item_SkillStatistics_Skill8 = item_SkillStatistics_Skill4;
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0323;
				case 6:
					((ETTask)(((Image)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 0:
					num8 = ((data.UseCount > 0) ? 1 : 0);
					goto IL_02fc;
				default:
					_data = data;
					num = ((data == null) ? 8 : 7);
					break;
				case 7:
					((Item_SkillStatistics_SkillBase)(this)).ApplyStateIsNull((Item_SkillStatistics_SkillBase.EIsNull)(0));
					if (!data.IsActive)
					{
						item_SkillStatistics_Skill5 = this;
						num = 13;
					}
					else
					{
						item_SkillStatistics_Skill5 = this;
						num = 1;
					}
					break;
				case 12:
				{
					((Item_SkillStatistics_SkillBase)(item_SkillStatistics_Skill3)).ApplyStateIsActivate((Item_SkillStatistics_SkillBase.EIsActivate)(num3));
					((TMP_Text)(((Item_SkillStatistics_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.UseCount.ToString());
					bool flag = (string.IsNullOrEmpty(data.Icon) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 6;
						break;
					}
					return;
				}
				case 14:
					{
						item_SkillStatistics_Skill = item_SkillStatistics_Skill2;
						num2 = 1;
						goto IL_02ed;
					}
					IL_02c4:
					num6 = num5;
					item_SkillStatistics_Skill7 = item_SkillStatistics_Skill6;
					num = 5;
					break;
					IL_0323:
					num3 = num7;
					item_SkillStatistics_Skill3 = item_SkillStatistics_Skill8;
					num = 12;
					break;
					IL_02fc:
					num4 = num8;
					num = 3;
					break;
					IL_02ed:
					num9 = num2;
					item_SkillStatistics_Skill9 = item_SkillStatistics_Skill;
					num = 9;
					break;
				}
			}
		}
	}
}
