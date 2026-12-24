namespace VGame.YIUI.Common
{
	public sealed class Item_CoreBox_Features_1 : Item_CoreBox_Features_1Base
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

		public void ClearData()
		{
			((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
		}

		public void SetData(FeatureBuildConf data, FP? totalLogic = null, bool isBoardFeature = false)
		{
			int num = ((data == null) ? 3 : 4);
			CFeature cFeature = default;
			int id = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					text2 = ((CFeature)(cFeature)).Desc;
					goto IL_0151;
				case 2:
					text2 = FeatureDescription.GetCoreBoxTipTemplate((CFeature)(cFeature));
					goto IL_0151;
				default:
					id = data.id;
					((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((id));
					((TMP_Text)(((Item_CoreBox_Features_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(((CFeature)(cFeature)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!isBoardFeature) ? 1 : 2);
					break;
				case 0:
				{
					string text = (string)obj;
					((TMP_Text)(((Item_CoreBox_Features_1Base)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(FeatureDescription.GetText((CFeature)(cFeature), (string)(text), (totalLogic))), (((byte)(1))) != 0);
					((Item_CoreLogic)(((Item_CoreBox_Features_1Base)(this)).u_UISlot_Item_CoreLogic)).SetData((id));
					return;
				}
				case 3:
					{
						((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0151:
					obj = text2;
					num = 0;
					break;
				}
			}
		}
	}
}
