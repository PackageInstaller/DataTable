namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Item_Tactic : Item_TacticBase
	{
		public TacticInfo tacticData;

		public List<Item_FeatureDesc> tipsDescList = new List<Item_FeatureDesc>();

		private StrategyFeatureTips featureTips;

		protected override void Initialize()
		{
			((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(ExprUtility.Multiply((-1691519837), (0))));
			((Item_Tactic)(this)).EnableRightDragTag((((byte)(1))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((Item_Tactic)(this)).CloseTips();
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(TacticInfo info, BattleBuildConf battleConf)
		{
			((Item_Tactic)(this)).SetData((info), (List<int>)(battleConf.TacticFeatureDic[info.type]), ((FP)(battleConf.TotalCost)));
		}

		public void SetData(TacticInfo info, List<int> featureList, FP? totalLogic = null)
		{
			int num = 7;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num6 = default;
			int num2 = default;
			Item_CoreLogic_Small[] array = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num5;
				int num7;
				switch (num)
				{
				case 9:
					featureTips = new StrategyFeatureTips(((Item_TacticBase)(this)).u_ComTips_PreStrategy_InfoRectTransform, ((Item_TacticBase)(this)).u_ComTipsColumnStrategyTipsColumn, ((Item_TacticBase)(this)).u_ComTipsScrollScrollRect, ((Item_TacticBase)(this)).u_ComTipsDismissButton, tipsDescList);
					goto IL_02b8;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					num5 = num6;
					num7 = 201008;
					goto IL_043e;
				case 8:
					num = ((num2 < featureList.Count) ? 6 : 2);
					continue;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0407;
				case 2:
					((GameObject)(array[num2].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_02ce;
				case 11:
					((GameObject)(array[ExprUtility.Add((2018297415), (-2018297411))].OwnerGameObject)).SetActive((((featureList.Count == array.Length) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_TacticBase)(this)).u_ComItem_OmitRectTransform)).gameObject)).SetActive((((featureList.Count > array.Length) ? ((byte)1) : ((byte)0))) != 0);
					if (featureTips == null)
					{
						num = 9;
						continue;
					}
					goto IL_02b8;
				case 6:
					((GameObject)(array[num2].OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_CoreLogic_Small)(array[num2])).SetData((featureList[num2]));
					goto IL_02ce;
				case 5:
					textMeshProUGUI2 = textMeshProUGUI3;
					num5 = num6;
					num7 = ExprUtility.Multiply((1741785677), (1776142719));
					goto IL_043e;
				case 1:
				{
					((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(num3), (string)(Lang.GetText((num4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_TacticBase)(this)).u_ComTipsDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((Item_RefCardIcon_3)(((Item_TacticBase)(this)).u_UIIcon)).SetData((EAgainstTag)((int)tacticData.type));
					Item_CoreLogic_Small[] array2 = new Item_CoreLogic_Small[5];
					array2[0] = ((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small;
					array2[1] = ((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_1;
					array2[2] = ((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_2;
					array2[3] = ((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_3;
					array2[4] = ((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_4;
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0407;
				}
				case 4:
					num = ((num2 >= array.Length) ? 11 : 8);
					continue;
				case 0:
					{
						((StrategyFeatureTips)(featureTips)).SetData((List<int>)(featureList), (totalLogic));
						return;
					}
					IL_02b8:
					num = 0;
					continue;
					IL_043e:
					num4 = num7;
					num3 = num5;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					continue;
					IL_02ce:
					num = 10;
					continue;
					IL_0407:
					num = 4;
					continue;
				}
				((Item_Tactic)(this)).CloseTips();
				tacticData = info;
				CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)info.type));
				((TMP_Text)(((Item_TacticBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
				((TMP_Text)(((Item_TacticBase)(this)).u_ComTxt_ObtainedTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((CTactic)(cTactic)).Desc), (((byte)(1))) != 0);
				((TMP_Text)(((Item_TacticBase)(this)).u_ComTipTitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201012), (((byte)(0))) != 0)), (string)(((CTactic)(cTactic)).Name))), (((byte)(1))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Item_TacticBase)(this)).u_ComTipsDescTextMeshProUGUI;
				int num8 = 2;
				if (featureList.Count != 0)
				{
					num6 = num8;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
				else
				{
					num6 = num8;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 5;
				}
			}
		}

		public void BindTipsDrag(DragItem item)
		{
			((UnityEvent<DragItem>)(((DragItem)(item)).OnStartDrag)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnTipsDragMoved)));
			((DragItem)(item)).OnDragPositionChanged += (Action<DragItem>)(new Action<DragItem>(OnTipsDragMoved));
		}

		private void OnTipsDragMoved(DragItem item)
		{
			((Item_Tactic)(this)).MoveTipsWithItem();
		}

		public void ShowTips(bool raiseAboveList = false, bool expandRight = false)
		{
			((StrategyFeatureTips)(featureTips)).ShowTips(((raiseAboveList ? ((byte)1) : ((byte)0))) != 0, (RectTransform)(OwnerRectTransform), ((expandRight ? ((byte)1) : ((byte)0))) != 0);
		}

		public void MoveTipsWithItem()
		{
			((StrategyFeatureTips)(featureTips)).MoveWithItem((((Transform)(OwnerRectTransform)).position));
		}

		public void OnTipsPointUp()
		{
			((Item_Tactic)(this)).MoveTipsWithItem();
			((StrategyFeatureTips)(featureTips)).OnTipsPointUp();
		}

		public void CloseTips()
		{
			StrategyFeatureTips strategyFeatureTips = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((StrategyFeatureTips)(strategyFeatureTips)).CloseTips();
					return;
				}
				StrategyFeatureTips strategyFeatureTips2 = featureTips;
				if (strategyFeatureTips2 == null)
				{
					strategyFeatureTips = strategyFeatureTips2;
					num = 1;
				}
				else
				{
					strategyFeatureTips = strategyFeatureTips2;
					num = 0;
				}
			}
		}

		public void EnableMask(bool enable)
		{
			int num = (enable ? 2 : 0);
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_922_2;
			__obf_state_922_default:
				((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(0));
				return;
			__obf_state_922_2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Xor((1951322673), (1617685391))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_922_1;
					}
					goto IL_00b9;
				}
			__obf_state_922_4:
				((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(2));
				return;
			__obf_state_922_1:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
				{
					goto __obf_state_922_4;
				}
				goto IL_00b9;
			__obf_state_922_3:
				{
					((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(1));
					return;
				}
			IL_00b9:
				goto __obf_state_922_3;


		}

		public void SetItemState(int state)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 1:
					((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(0));
					return;
				case 3:
					((Item_TacticBase)(this)).ApplyStateIIntelligence((Item_TacticBase.EIIntelligence)(2));
					return;
				}
				switch ((EIIntelligence)state)
				{
				case EIIntelligence.Unavailable:
					num = 3;
					break;
				case EIIntelligence.Empty:
					num = 2;
					break;
				case EIIntelligence.Nomal:
					num = 1;
					break;
				default:
					return;
				}
			}
		}

		public void EnableRightDragTag(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_TacticBase)(this)).u_ComRightRectTransform)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
