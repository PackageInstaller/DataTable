namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCardItem_2 : Item_ExpCardItem_2Base
	{
		public void SetData(int id, int lv = -1)
		{
			VGameUICommon.ExpCardSetupById((id), (Image)(((Item_ExpCardItem_2Base)(this)).u_ComImg_ItemImage), (List<Image>)(new List<Image>
			{
				((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_1Image,
				((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_2Image,
				((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_3Image
			}), (TextMeshProUGUI)(((Item_ExpCardItem_2Base)(this)).u_ComTxt_NameTextMeshProUGUI));
			((UIDataValueBase<int>)(((Item_ExpCardItem_2Base)(this)).u_DataLevel)).SetValue((lv), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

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

		protected override void OnEventSelectAction()
		{
		}

		protected override void OnEventShowTipsAction()
		{
		}
	}
}
