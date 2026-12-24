namespace VGame.YIUI.Common
{
	public abstract class Item_BuffBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Buff";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Buff.prefab";

		public TextMeshProUGUI u_ComTxt_numTextMeshProUGUI { get; private set; }

		public Image u_ComPic_buffImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public Image u_ComBuffFPValueImage { get; private set; }

		public Image u_ComCoverImage { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComTxt_numTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_numTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPic_buffImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_buffImage")));
			((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComBuffFPValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBuffFPValueImage")));
			((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComCoverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCoverImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
