namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_TeamFeaturesCell : Item_TeamFeaturesCellBase
	{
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

		public void SetData(CFeature feature, bool isActive, bool showName, FP? totalLogic = null)
		{
			int num = ((feature != null) ? 11 : 7);
			Item_TeamFeaturesCell item_TeamFeaturesCell3 = default;
			object obj3 = default;
			object obj = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num7 = default;
			object obj2 = default;
			CTactic cTactic = default;
			Item_TeamFeaturesCell item_TeamFeaturesCell = default;
			int num2 = default;
			while (true)
			{
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				int num3;
				string text;
				Item_TeamFeaturesCell item_TeamFeaturesCell2;
				int num5;
				TextMeshProUGUI textMeshProUGUI3;
				int num6;
				string text3;
				switch (num)
				{
				case 3:
					text2 = ((CFeature)(feature)).AgainstWinDesc;
					goto IL_036b;
				case 4:
					((UIStateBinder)(((Item_TeamFeaturesCellBase)(this)).u_ComActive)).ApplyState(((isActive ? ((byte)1) : ((byte)0))) != 0);
					((UIStateBinder)(((Item_TeamFeaturesCellBase)(this)).u_ComShowName)).ApplyState(((showName ? ((byte)1) : ((byte)0))) != 0);
					if (!showName)
					{
						item_TeamFeaturesCell3 = this;
						num = 0;
					}
					else
					{
						item_TeamFeaturesCell3 = this;
						num = 12;
					}
					break;
				case 8:
				{
					string text4 = (string)obj3;
					textMeshProUGUI = ((Item_TeamFeaturesCellBase)(this)).u_ComTxt_DetailTextMeshProUGUI;
					num3 = 4;
					text = FeatureDescription.GetText((CFeature)(feature), (string)(text4), (totalLogic));
					if (text == null)
					{
						obj = text;
						num4 = num3;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 9;
						break;
					}
					goto IL_0389;
				}
				default:
					((TMP_Text)(((Item_TeamFeaturesCellBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((Item_TeamFeaturesCellBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).text = (string)(string.Empty);
					((Item_FeatureIcon_Small)(((Item_TeamFeaturesCellBase)(this)).u_UIItem_FeatureIcon_Small)).SetData((Item_FeatureIcon_SmallData)(null));
					return;
				case 2:
					((TMP_Text)(textMeshProUGUI4)).SetTextWithStyle((ETextStyle)(num7), (string)(obj2), (((byte)(1))) != 0);
					if (string.IsNullOrWhiteSpace(((CFeature)(feature)).AgainstWinDesc))
					{
						num = 10;
					}
					else
					{
						num = ((!isActive) ? 13 : 3);
					}
					break;
				case 5:
					if (!string.IsNullOrEmpty(((CTactic)(cTactic)).Icon))
					{
						num = 1;
						break;
					}
					goto IL_027d;
				case 0:
					item_TeamFeaturesCell2 = item_TeamFeaturesCell3;
					num5 = 1;
					goto IL_03b4;
				case 14:
					textMeshProUGUI3 = textMeshProUGUI4;
					num6 = num7;
					text3 = string.Empty;
					goto IL_035b;
				case 11:
					textMeshProUGUI3 = ((Item_TeamFeaturesCellBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					num6 = 4;
					text3 = ((CFeature)(feature)).Name;
					if (text3 == null)
					{
						obj2 = text3;
						num7 = num6;
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 14;
						break;
					}
					goto IL_035b;
				case 6:
					((TMP_Text)(textMeshProUGUI2)).SetTextWithStyle((ETextStyle)(num4), (string)(obj), (((byte)(1))) != 0);
					((Item_FeatureIcon_Small)(((Item_TeamFeaturesCellBase)(this)).u_UIItem_FeatureIcon_Small)).SetData((Item_FeatureIcon_SmallData)(new Item_FeatureIcon_SmallData
					{
						Icon = ((CFeature)(feature)).Icon,
						Rarity = (int)((CFeature)(feature)).Rarity
					}));
					if (((CFeature)(feature)).AgainstTag != EAgainstTag.Nan)
					{
						num = 15;
						break;
					}
					goto IL_027d;
				case 13:
					text2 = ((CFeature)(feature)).NormalDesc;
					goto IL_036b;
				case 10:
					text2 = ((CFeature)(feature)).ShortDesc;
					goto IL_036b;
				case 12:
					item_TeamFeaturesCell2 = item_TeamFeaturesCell3;
					num5 = 0;
					goto IL_03b4;
				case 1:
					((ETTask)(((Image)(((Item_TeamFeaturesCellBase)(this)).u_ComIcon_TypeImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_027d;
				case 15:
					cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)((CFeature)(feature)).AgainstTag));
					if (cTactic != null)
					{
						num = 5;
						break;
					}
					goto IL_027d;
				case 9:
					textMeshProUGUI = textMeshProUGUI2;
					num3 = num4;
					text = string.Empty;
					goto IL_0389;
				case 16:
					{
						((Item_TeamFeaturesCellBase)(item_TeamFeaturesCell)).ApplyStateHyaline((Item_TeamFeaturesCellBase.EHyaline)(num2));
						return;
					}
					IL_0389:
					obj = text;
					num4 = num3;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 6;
					break;
					IL_035b:
					obj2 = text3;
					num7 = num6;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 2;
					break;
					IL_03b4:
					num2 = num5;
					item_TeamFeaturesCell = item_TeamFeaturesCell2;
					num = 16;
					break;
					IL_027d:
					num = 4;
					break;
					IL_036b:
					obj3 = text2;
					num = 8;
					break;
				}
			}
		}
	}
}
