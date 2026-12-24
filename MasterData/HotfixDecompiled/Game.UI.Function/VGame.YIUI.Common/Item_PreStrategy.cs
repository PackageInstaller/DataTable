namespace VGame.YIUI.Common
{
	public sealed class Item_PreStrategy : Item_PreStrategyBase
	{
		public TacticInfo tacticData;

		public List<Item_FeatureDesc> tipsDescList = new List<Item_FeatureDesc>();

		public int MaxCnt = 8;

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

		public void Init()
		{
			((Item_PreStrategyBase)(this)).u_ComBg_TacticPressBtn.LongPressDuration = -300083321;
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_PreStrategyBase)(this)).u_ComBg_TacticPressBtn)).onLongPress)).AddListener((UnityAction)(new UnityAction(ShowTips)));
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_PreStrategyBase)(this)).u_ComBg_TacticPressBtn)).OnPointUp)).AddListener((UnityAction)(new UnityAction(CloseTips)));
		}

		public void SetData(TacticInfo info, List<int> featureList, int roundIdx, FP? totalLogic = null)
		{
			int num = 11;
			int num3 = default;
			int num2 = default;
			Item_CoreLogic[] array = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num5 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num7 = default;
			int num8 = default;
			CTactic cTactic = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				int num4;
				int num6;
				switch (num)
				{
				case 3:
					num = ((num3 < featureList.Count) ? 10 : 13);
					continue;
				case 6:
					num = ((num2 < featureList.Count) ? 8 : 12);
					continue;
				case 19:
					num = ((num3 < array.Length) ? 18 : 7);
					continue;
				case 12:
					((GameObject)(tipsDescList[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0317;
				case 14:
					textMeshProUGUI = textMeshProUGUI2;
					num4 = num5;
					num6 = 201011;
					goto IL_069e;
				case 17:
					tipsDescList.Add(YIUIFactory.Instantiate<Item_FeatureDesc>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComNode_TipsRectTransform)));
					goto IL_0672;
				case 4:
					if (tipsDescList.Count <= num2)
					{
						num = 0;
						continue;
					}
					goto IL_027c;
				case 18:
					if (tipsDescList.Count <= num3)
					{
						num = 17;
						continue;
					}
					goto IL_0672;
				case 10:
					((GameObject)(tipsDescList[num3].OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_FeatureDesc)(tipsDescList[num3])).SetData((featureList[num3]), (((byte)(1))) != 0, (totalLogic));
					((GameObject)(array[num3].OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_CoreLogic)(array[num3])).SetData((featureList[num3]));
					goto IL_057a;
				case 13:
					((GameObject)(tipsDescList[num3].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(array[num3].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_057a;
				case 15:
				{
					((TMP_Text)(textMeshProUGUI3)).SetTextWithStyle((ETextStyle)(num7), (string)(Lang.GetText((num8), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_PreStrategyBase)(this)).u_ComTipsDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_PreStrategyBase)(this)).u_ComTxt_ObtainedTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(3), (string)(((CTactic)(cTactic)).Desc), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_PreStrategyBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_PreStrategyBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201015), (((byte)(0))) != 0)), (roundIdx))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					Item_CoreLogic[] array2 = new Item_CoreLogic[4];
					array2[0] = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_1;
					array2[1] = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_2;
					array2[2] = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_3;
					array2[3] = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_4;
					array = array2;
					num3 = 0;
					goto IL_0647;
				}
				case 8:
					((GameObject)(tipsDescList[num2].OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_FeatureDesc)(tipsDescList[num2])).SetData((featureList[num2]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (totalLogic));
					goto IL_0317;
				case 1:
					num = ((num2 >= MaxCnt) ? 2 : 4);
					continue;
				case 0:
					tipsDescList.Add(YIUIFactory.Instantiate<Item_FeatureDesc>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComNode_TipsRectTransform)));
					goto IL_027c;
				case 16:
					textMeshProUGUI = textMeshProUGUI2;
					num4 = num5;
					num6 = ExprUtility.Add((-1434542989), (1434743997));
					goto IL_069e;
				case 7:
					((GameObject)(array[array.Length - (1)].OwnerGameObject)).SetActive((((featureList.Count == array.Length) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_PreStrategyBase)(this)).u_ComItem_OmitRectTransform)).gameObject)).SetActive((((featureList.Count > array.Length) ? ((byte)1) : ((byte)0))) != 0);
					num2 = 0;
					goto IL_01f5;
				case 9:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0647;
				case 5:
					num2 += 1;
					goto IL_01f5;
				case 2:
					{
						((Transform)(((Item_PreStrategyBase)(this)).u_ComEtcRectTransform)).SetAsLastSibling();
						((GameObject)(((UnityEngine.Component)(((Item_PreStrategyBase)(this)).u_ComEtcRectTransform)).gameObject)).SetActive((((featureList.Count > MaxCnt) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01f5:
					num = 1;
					continue;
					IL_0647:
					num = 19;
					continue;
					IL_057a:
					num = 9;
					continue;
					IL_027c:
					num = 6;
					continue;
					IL_0672:
					num = 3;
					continue;
					IL_069e:
					num8 = num6;
					num7 = num4;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 15;
					continue;
					IL_0317:
					num = 5;
					continue;
				}
				tacticData = info;
				cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)info.type));
				((TMP_Text)(((Item_PreStrategyBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (string)(((CTactic)(cTactic)).Name))), (((byte)(1))) != 0);
				((TMP_Text)(((Item_PreStrategyBase)(this)).u_ComTipTitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201013), (((byte)(0))) != 0)), (string)(((CTactic)(cTactic)).Name))), (((byte)(1))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Item_PreStrategyBase)(this)).u_ComTipsDescTextMeshProUGUI;
				int num9 = 2;
				if (featureList.Count != 0)
				{
					num5 = num9;
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 16;
				}
				else
				{
					num5 = num9;
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 14;
				}
			}
		}

		public void ShowTips()
		{
			((GameObject)(((UnityEngine.Component)(((Item_PreStrategyBase)(this)).u_ComTips_PreStrategy_InfoRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void CloseTips()
		{
			((GameObject)(((UnityEngine.Component)(((Item_PreStrategyBase)(this)).u_ComTips_PreStrategy_InfoRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}
	}
}
