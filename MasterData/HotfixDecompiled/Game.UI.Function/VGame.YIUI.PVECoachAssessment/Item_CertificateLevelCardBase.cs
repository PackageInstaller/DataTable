namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_CertificateLevelCardBase : BaseComponent
	{
		public enum ERewardResult
		{
			NoReward,
			Reward
		}

		public enum ELevel
		{
			Low_level,
			Intermediate,
			Advanced
		}

		public enum ELevel_High
		{
			Low_level,
			Intermediate,
			Advanced
		}

		public enum EColor
		{
			Low_Level,
			Intermediate,
			Advanced
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_CertificateLevelCard";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_CertificateLevelCard.prefab";

		public UIStateBinder u_ComRewardResult { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComLevel { get; private set; }

		public UIStateBinder u_ComLevel_High { get; private set; }

		public TextMeshProUGUI u_ComTxt_LowLevel { get; private set; }

		public TextMeshProUGUI u_ComTxt_MiddleLevel { get; private set; }

		public TextMeshProUGUI u_ComTxt_HighLevel { get; private set; }

		public TextMeshProUGUI u_ComTxt_NoReward { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public RectTransform u_ComListRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TxtRewardYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComReceivedRectTransform { get; private set; }

		public RectTransform u_ComUI_Card_TLJ_DRectTransform { get; private set; }

		public RectTransform u_ComUI_Card_TLJ_ZRectTransform { get; private set; }

		public RectTransform u_ComUI_Card_TLJ_GRectTransform { get; private set; }

		public Item_TxtReward u_UIItem_TxtReward { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CertificateLevelCardBase)(this)).u_ComRewardResult = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRewardResult")));
			((Item_CertificateLevelCardBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_CertificateLevelCardBase)(this)).u_ComLevel = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLevel")));
			((Item_CertificateLevelCardBase)(this)).u_ComLevel_High = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLevel_High")));
			((Item_CertificateLevelCardBase)(this)).u_ComTxt_LowLevel = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LowLevel")));
			((Item_CertificateLevelCardBase)(this)).u_ComTxt_MiddleLevel = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MiddleLevel")));
			((Item_CertificateLevelCardBase)(this)).u_ComTxt_HighLevel = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_HighLevel")));
			((Item_CertificateLevelCardBase)(this)).u_ComTxt_NoReward = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NoReward")));
			((Item_CertificateLevelCardBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_CertificateLevelCardBase)(this)).u_ComListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComListRectTransform")));
			((Item_CertificateLevelCardBase)(this)).u_ComSlot_TxtRewardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TxtRewardYIUIPrefabSlot")));
			((Item_CertificateLevelCardBase)(this)).u_ComReceivedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComReceivedRectTransform")));
			((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_DRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Card_TLJ_DRectTransform")));
			((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_ZRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Card_TLJ_ZRectTransform")));
			((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_GRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Card_TLJ_GRectTransform")));
			((Item_CertificateLevelCardBase)(this)).u_UIItem_TxtReward = (Item_TxtReward)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TxtReward>((string)("Item_TxtReward")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRewardResult(ERewardResult stateEnum)
		{
			((UIStateBinder)(((Item_CertificateLevelCardBase)(this)).u_ComRewardResult)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateLevel(ELevel stateEnum)
		{
			((UIStateBinder)(((Item_CertificateLevelCardBase)(this)).u_ComLevel)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateLevel_High(ELevel_High stateEnum)
		{
			((UIStateBinder)(((Item_CertificateLevelCardBase)(this)).u_ComLevel_High)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_CertificateLevelCardBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
