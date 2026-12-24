namespace VGame.YIUI.Common
{
	public abstract class Item_AbandoningCultivationBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_AbandoningCultivation";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Cultivation/Item_AbandoningCultivation.prefab";

		public RectTransform u_ComAbandoningRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComScheduleProgressRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtProgressTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI { get; private set; }

		public CultivationAvatarIcon u_UICultivationAvatarIcon { get; private set; }

		public CultivationAvatarIcon u_UICultivationAvatarIcon_1 { get; private set; }

		public CultivationAvatarIcon u_UICultivationAvatarIcon_2 { get; private set; }

		public CultivationAvatarIcon u_UICultivationAvatarIcon_3 { get; private set; }

		public List<CultivationAvatarIcon> CultivationAvatarIconList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AbandoningCultivationBase)(this)).u_ComAbandoningRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAbandoningRectTransform")));
			((Item_AbandoningCultivationBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_AbandoningCultivationBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_AbandoningCultivationBase)(this)).u_ComScheduleProgressRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScheduleProgressRectTransform")));
			((Item_AbandoningCultivationBase)(this)).u_ComTxtProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtProgressTextMeshProUGUI")));
			((Item_AbandoningCultivationBase)(this)).u_ComTxt_RatingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI")));
			((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon = (CultivationAvatarIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAvatarIcon>((string)("CultivationAvatarIcon")));
			((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_1 = (CultivationAvatarIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAvatarIcon>((string)("CultivationAvatarIcon_1")));
			((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_2 = (CultivationAvatarIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAvatarIcon>((string)("CultivationAvatarIcon_2")));
			((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_3 = (CultivationAvatarIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAvatarIcon>((string)("CultivationAvatarIcon_3")));
			((Item_AbandoningCultivationBase)(this)).CultivationAvatarIconList = (List<CultivationAvatarIcon>)(new List<CultivationAvatarIcon>(4)
			{
				((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon,
				((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_1,
				((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_2,
				((Item_AbandoningCultivationBase)(this)).u_UICultivationAvatarIcon_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
