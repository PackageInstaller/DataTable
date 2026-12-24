namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_Manual_DailyBonusBase : BaseComponent
	{
		public enum EReward
		{
			UnComplete,
			Complete,
			Claimed
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_Manual_DailyBonus";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Manual_DailyBonus.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_2TextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Manual_DailyBonusBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_Manual_DailyBonusBase)(this)).u_ComTxt_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_2TextMeshProUGUI")));
			((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateReward(EReward stateEnum)
		{
			((UIStateBinder)(((Item_Manual_DailyBonusBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
