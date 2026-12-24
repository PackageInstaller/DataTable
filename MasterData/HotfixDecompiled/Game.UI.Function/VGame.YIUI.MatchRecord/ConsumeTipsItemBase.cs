namespace VGame.YIUI.MatchRecord
{
	public abstract class ConsumeTipsItemBase : BaseComponent
	{
		public enum ERedTips
		{
			Show,
			Hide
		}

		public const string PkgName = "MatchRecord";

		public const string ResName = "ConsumeTipsItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/ConsumeTipsItem.prefab";

		public UIStateBinder u_ComRedTips { get; private set; }

		public UnityEngine.UI.Slider u_ComSlider_AllSlider { get; private set; }

		public UnityEngine.UI.Slider u_ComSlider_RepairSlider { get; private set; }

		public UnityEngine.UI.Slider u_ComSlider_All_1Slider { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DropYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurrentNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DataTextMeshProUGUI { get; private set; }

		public DropDetailItem u_UIDropDetailItem { get; private set; }

		protected sealed override void UIBind()
		{
			((ConsumeTipsItemBase)(this)).u_ComRedTips = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRedTips")));
			((ConsumeTipsItemBase)(this)).u_ComSlider_AllSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSlider_AllSlider")));
			((ConsumeTipsItemBase)(this)).u_ComSlider_RepairSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSlider_RepairSlider")));
			((ConsumeTipsItemBase)(this)).u_ComSlider_All_1Slider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSlider_All_1Slider")));
			((ConsumeTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropYIUIPrefabSlot")));
			((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurrentNumTextMeshProUGUI")));
			((ConsumeTipsItemBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((ConsumeTipsItemBase)(this)).u_ComTxt_DataTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DataTextMeshProUGUI")));
			((ConsumeTipsItemBase)(this)).u_UIDropDetailItem = (DropDetailItem)(YIUIFactory.InstantiateResetToFullScreen<DropDetailItem>((RectTransform)(((ConsumeTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIDropDetailItem"), (UIBase)(((ConsumeTipsItemBase)(this)).u_UIDropDetailItem));
			((ConsumeTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot.rumTimeChildUIBase = ((ConsumeTipsItemBase)(this)).u_UIDropDetailItem;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRedTips(ERedTips stateEnum)
		{
			((UIStateBinder)(((ConsumeTipsItemBase)(this)).u_ComRedTips)).ApplyState(((int)stateEnum));
		}
	}
}
