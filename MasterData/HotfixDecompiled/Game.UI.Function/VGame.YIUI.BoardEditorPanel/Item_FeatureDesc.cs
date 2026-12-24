namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Item_FeatureDesc : Item_FeatureDescBase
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

		public void SetData(int id, bool againstWinOnly = false, FP? totalLogic = null)
		{
			int num = 6;
			CFeature cFeature2 = default;
			CFeature cFeature3 = default;
			string text2 = default;
			CFeature cFeature4 = default;
			object obj2 = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				CFeature cFeature;
				string text3;
				TextMeshProUGUI textMeshProUGUI2;
				int num3;
				string text;
				switch (num)
				{
				default:
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CoreLogic)(((Item_FeatureDescBase)(this)).u_UIItem_CoreLogic)).SetData((id));
					((GameObject)(((Item_FeatureDescBase)(this)).u_UIItem_CoreLogic.OwnerGameObject)).SetActive(((((againstWinOnly ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((Item_FeatureDescBase)(this)).u_UIItem_FeatureNameIcon.OwnerGameObject)).SetActive(((againstWinOnly ? ((byte)1) : ((byte)0))) != 0);
					if (againstWinOnly)
					{
						num = 7;
						break;
					}
					goto IL_00f1;
				case 4:
					cFeature = cFeature2;
					text3 = ((CFeature)(cFeature3)).Desc;
					goto IL_01b2;
				case 3:
				{
					cFeature3 = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((id));
					CFeature cFeature5 = cFeature3;
					if (!againstWinOnly)
					{
						cFeature2 = cFeature5;
						num = 4;
					}
					else
					{
						cFeature2 = cFeature5;
						num = 5;
					}
					break;
				}
				case 8:
				{
					text2 = FeatureDescription.GetText((CFeature)(cFeature4), (string)(obj2), (totalLogic));
					TextMeshProUGUI textMeshProUGUI4 = ((Item_FeatureDescBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					int num5 = 2;
					if (!againstWinOnly)
					{
						num4 = num5;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						num4 = num5;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 7:
					((Item_CoreLogic_Small)(((Item_FeatureDescBase)(this)).u_UIItem_FeatureNameIcon)).SetData((id));
					goto IL_00f1;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = num4;
					text = ZString.Format((string)("<line-indent=38><重点色1><nobr>{0}</nobr><End></line-indent>\n{1}"), (string)(((CFeature)(cFeature3)).Name), (string)(text2));
					goto IL_01df;
				case 5:
					cFeature = cFeature2;
					text3 = ((CFeature)(cFeature3)).AgainstWinDesc;
					goto IL_01b2;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = num4;
					text = ZString.Format((string)("        {0}"), (string)(text2));
					goto IL_01df;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(num2), (string)(obj), (((byte)(1))) != 0);
						return;
					}
					IL_01df:
					obj = text;
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
					IL_01b2:
					obj2 = text3;
					cFeature4 = cFeature;
					num = 8;
					break;
					IL_00f1:
					num = 3;
					break;
				}
			}
		}
	}
}
