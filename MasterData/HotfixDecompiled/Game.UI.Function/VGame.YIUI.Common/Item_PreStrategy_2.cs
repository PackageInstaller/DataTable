namespace VGame.YIUI.Common
{
	public sealed class Item_PreStrategy_2 : Item_PreStrategy_2Base
	{
		public TacticInfo tacticData;

		public List<Item_FeatureDesc> tipsDescList = new List<Item_FeatureDesc>();

		private StrategyFeatureTips featureTips;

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
			((Item_PreStrategy_2)(this)).CloseTips();
		}

		protected override void OnDestroy()
		{
		}

		public void Init(UnityAction onTap = null)
		{
						goto __obf_state_1270_default;
			__obf_state_1270_default:
				((PressBtn)(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn)).SeparateTapAndLongPress = (((byte)(1))) != 0;
				if (onTap != null)
				{
					goto __obf_state_1270_0;
				}
				goto IL_001a;
			__obf_state_1270_0:
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn)).onClick)).AddListener((UnityAction)(onTap));
				((DragCallback)(YIUIFramework.GameObjectExtensions.GetOrAddComponent<DragCallback>((GameObject)(((UnityEngine.Component)(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn)).gameObject)))).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn.TryClickOnBeginDrag)));
				goto IL_001a;
			__obf_state_1270_2:
				{
					((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn.LongPressDuration = -300083321;
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn)).onLongPress)).AddListener((UnityAction)(new UnityAction(ShowTips)));
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn)).OnPointUp)).AddListener((UnityAction)(new UnityAction(OnTipsPointUp)));
					featureTips = new StrategyFeatureTips(((Item_PreStrategy_2Base)(this)).u_ComTips_PreStrategy_InfoRectTransform, ((Item_PreStrategy_2Base)(this)).u_ComTipsColumnStrategyTipsColumn, ((Item_PreStrategy_2Base)(this)).u_ComTipsScrollScrollRect, ((Item_PreStrategy_2Base)(this)).u_ComTipsDismissButton, tipsDescList);
					return;
				}
			IL_001a:
				goto __obf_state_1270_2;


		}

		public void SetData(TacticInfo info, BattleBuildConf battleConf, int roundIdx)
		{
			((Item_PreStrategy_2)(this)).SetData((info), (List<int>)(battleConf.TacticFeatureDic[info.type]), (roundIdx), ((FP)(battleConf.TotalCost)));
		}

		public void SetData(TacticInfo info, List<int> featureList, int roundIdx, FP? totalLogic = null)
		{
			int num = 8;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num7 = default;
			int num6 = default;
			CTactic cTactic = default;
			Item_CoreLogic_Small[] array = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				int num3;
				int num5;
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_0046;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					num3 = num4;
					num5 = 201011;
					goto IL_03ad;
				case 5:
				{
					((TMP_Text)(textMeshProUGUI3)).SetTextWithStyle((ETextStyle)(num7), (string)(Lang.GetText((num6), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_PreStrategy_2Base)(this)).u_ComTipsDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_PreStrategy_2Base)(this)).u_ComTxt_ObtainedTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((CTactic)(cTactic)).Desc), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_PreStrategy_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_PreStrategy_2Base)(this)).u_ComTxt_DecoTextMeshProUGUI)).SetText((roundIdx));
					Item_CoreLogic_Small[] array2 = new Item_CoreLogic_Small[5];
					array2[0] = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_1;
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_2;
					array2[2] = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_3;
					array2[3] = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_4;
					array2[4] = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_5;
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0046;
				}
				case 6:
					num = ((num2 >= array.Length) ? 9 : 7);
					continue;
				case 3:
					((GameObject)(array[num2].OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_CoreLogic_Small)(array[num2])).SetData((featureList[num2]));
					goto IL_0036;
				case 7:
					num = ((num2 >= featureList.Count) ? 2 : 3);
					continue;
				case 0:
					textMeshProUGUI = textMeshProUGUI2;
					num3 = num4;
					num5 = ExprUtility.Add((-1434542989), (1434743997));
					goto IL_03ad;
				case 2:
					((GameObject)(array[num2].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0036;
				case 9:
					{
						((GameObject)(array[array.Length - ExprUtility.Xor((-2097817526), (-2097817525))].OwnerGameObject)).SetActive((((featureList.Count == array.Length) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_PreStrategy_2Base)(this)).u_ComItem_OmitRectTransform)).gameObject)).SetActive((((featureList.Count > array.Length) ? ((byte)1) : ((byte)0))) != 0);
						((StrategyFeatureTips)(featureTips)).SetData((List<int>)(featureList), (totalLogic));
						return;
					}
					IL_0046:
					num = 6;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_03ad:
					num6 = num5;
					num7 = num3;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 5;
					continue;
				}
				((Item_PreStrategy_2)(this)).CloseTips();
				tacticData = info;
				cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)info.type));
				((TMP_Text)(((Item_PreStrategy_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (string)(((CTactic)(cTactic)).Name))), (((byte)(1))) != 0);
				((TMP_Text)(((Item_PreStrategy_2Base)(this)).u_ComTipTitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201013), (((byte)(0))) != 0)), (string)(((CTactic)(cTactic)).Name))), (((byte)(1))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Item_PreStrategy_2Base)(this)).u_ComTipsDescTextMeshProUGUI;
				int num8 = 2;
				if (featureList.Count != 0)
				{
					num4 = num8;
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 0;
				}
				else
				{
					num4 = num8;
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 1;
				}
			}
		}

		public void ShowTips()
		{
			((StrategyFeatureTips)(featureTips)).ShowTips((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (RectTransform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnTipsPointUp()
		{
			((StrategyFeatureTips)(featureTips)).OnTipsPointUp();
		}

		public void CloseTips()
		{
			int num = 1;
			StrategyFeatureTips strategyFeatureTips = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((StrategyFeatureTips)(strategyFeatureTips)).CloseTips();
					return;
				}
				StrategyFeatureTips strategyFeatureTips2 = featureTips;
				if (strategyFeatureTips2 == null)
				{
					strategyFeatureTips = strategyFeatureTips2;
					num = 0;
				}
				else
				{
					strategyFeatureTips = strategyFeatureTips2;
					num = 2;
				}
			}
		}
	}
}
