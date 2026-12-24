namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_TeamFeaturesCellBase : BaseComponent
	{
		public enum EActive
		{
			Inactive,
			Active
		}

		public enum EShowName
		{
			Unname,
			Name
		}

		public enum EHyaline
		{
			Percent_100,
			Percent_90
		}

		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_TeamFeaturesCell";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/Item_TeamFeaturesCell.prefab";

		public UIStateBinder u_ComActive { get; private set; }

		public UIStateBinder u_ComShowName { get; private set; }

		public UIStateBinder u_ComHyaline { get; private set; }

		public Image u_ComIcon_TypeImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public Item_FeatureIcon_Small u_UIItem_FeatureIcon_Small { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamFeaturesCellBase)(this)).u_ComActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComActive")));
			((Item_TeamFeaturesCellBase)(this)).u_ComShowName = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShowName")));
			((Item_TeamFeaturesCellBase)(this)).u_ComHyaline = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHyaline")));
			((Item_TeamFeaturesCellBase)(this)).u_ComIcon_TypeImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_TypeImage")));
			((Item_TeamFeaturesCellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_TeamFeaturesCellBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_TeamFeaturesCellBase)(this)).u_UIItem_FeatureIcon_Small = (Item_FeatureIcon_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_FeatureIcon_Small>((string)("Item_FeatureIcon_Small")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateActive(EActive stateEnum)
		{
			((UIStateBinder)(((Item_TeamFeaturesCellBase)(this)).u_ComActive)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateShowName(EShowName stateEnum)
		{
			((UIStateBinder)(((Item_TeamFeaturesCellBase)(this)).u_ComShowName)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateHyaline(EHyaline stateEnum)
		{
			((UIStateBinder)(((Item_TeamFeaturesCellBase)(this)).u_ComHyaline)).ApplyState(((int)stateEnum));
		}
	}
}
