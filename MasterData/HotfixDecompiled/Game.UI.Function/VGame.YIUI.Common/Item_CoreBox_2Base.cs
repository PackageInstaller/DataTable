namespace VGame.YIUI.Common
{
	public abstract class Item_CoreBox_2Base : BaseComponent
	{
		public enum ESelected
		{
			Nomal,
			Selected
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CoreBox_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CoreBox_2.prefab";

		public UIStateBinder u_ComItem_CoreBox_2UIStateBinder { get; private set; }

		public UIAlphaController u_ComImg_SelectFrameUIAlphaController { get; private set; }

		public Image u_ComImg_CheckMarkImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public Image u_ComImg_CoreRankImage { get; private set; }

		public Image u_ComImg_CoreIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_BoardNameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_Member_1Image { get; private set; }

		public Image u_ComImg_Member_2Image { get; private set; }

		public Image u_ComImg_Member_3Image { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreBox_2Base)(this)).u_ComItem_CoreBox_2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CoreBox_2UIStateBinder")));
			((Item_CoreBox_2Base)(this)).u_ComImg_SelectFrameUIAlphaController = (UIAlphaController)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAlphaController>((string)("u_ComImg_SelectFrameUIAlphaController")));
			((Item_CoreBox_2Base)(this)).u_ComImg_CheckMarkImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CheckMarkImage")));
			((Item_CoreBox_2Base)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_CoreBox_2Base)(this)).u_ComImg_CoreRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CoreRankImage")));
			((Item_CoreBox_2Base)(this)).u_ComImg_CoreIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CoreIconImage")));
			((Item_CoreBox_2Base)(this)).u_ComTxt_BoardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BoardNameTextMeshProUGUI")));
			((Item_CoreBox_2Base)(this)).u_ComImg_Member_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_1Image")));
			((Item_CoreBox_2Base)(this)).u_ComImg_Member_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_2Image")));
			((Item_CoreBox_2Base)(this)).u_ComImg_Member_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_3Image")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSelected(ESelected stateEnum)
		{
			((UIStateBinder)(((Item_CoreBox_2Base)(this)).u_ComItem_CoreBox_2UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
