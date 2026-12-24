namespace VGame.YIUI.Common
{
	public abstract class Item_Buff_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Buff_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Buff_2.prefab";

		public TextMeshProUGUI u_ComTxt_num_1TextMeshProUGUI { get; private set; }

		public Image u_ComImg_BuffImage { get; private set; }

		public Image u_ComImg_SelectFrameImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public ProceduralImage u_ComImg_RarityProceduralImage { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_num_1TextMeshProUGUI")));
			((Item_Buff_2Base)(this)).u_ComImg_BuffImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_BuffImage")));
			((Item_Buff_2Base)(this)).u_ComImg_SelectFrameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SelectFrameImage")));
			((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_Buff_2Base)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_Buff_2Base)(this)).u_ComImg_RarityProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_RarityProceduralImage")));
			((Item_Buff_2Base)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
