namespace VGame.YIUI.Common
{
	public abstract class Item_Corebox_Inbattle_2Base : BaseComponent
	{
		public enum ECoreColor
		{
			Yellow,
			Purple,
			Blue,
			Green,
			Gray
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Corebox_Inbattle_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_Corebox_Inbattle_2.prefab";

		public UIStateBinder u_ComCoreColor { get; private set; }

		public Image u_ComBGImage { get; private set; }

		public Image u_ComImg_DecoImage_3 { get; private set; }

		public Image u_ComImg_Square_1Image { get; private set; }

		public Image u_ComImg_DecoImage_1 { get; private set; }

		public Image u_ComImg_Square_2Image { get; private set; }

		public Image u_ComImg_DecoImage_2 { get; private set; }

		public Image u_ComImg_Square_3Image { get; private set; }

		public Image u_ComImg_DecoImage { get; private set; }

		public Image u_ComImg_Square_4Image { get; private set; }

		public Image u_ComImg_DecoImage_5 { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_Member_1Image { get; private set; }

		public Image u_ComImg_Member_2Image { get; private set; }

		public Image u_ComImg_Member_3Image { get; private set; }

		public Image u_ComImg_CoreRankImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Corebox_Inbattle_2Base)(this)).u_ComCoreColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCoreColor")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBGImage")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_DecoImage_3 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage_3")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Square_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Square_1Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_DecoImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage_1")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Square_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Square_2Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_DecoImage_2 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage_2")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Square_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Square_3Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_DecoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Square_4Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Square_4Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_DecoImage_5 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage_5")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_1Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_2Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_3Image")));
			((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_CoreRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CoreRankImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCoreColor(ECoreColor stateEnum)
		{
			((UIStateBinder)(((Item_Corebox_Inbattle_2Base)(this)).u_ComCoreColor)).ApplyState(((int)stateEnum));
		}
	}
}
