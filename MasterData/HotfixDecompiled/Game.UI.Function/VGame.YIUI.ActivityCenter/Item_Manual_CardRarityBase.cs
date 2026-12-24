namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_Manual_CardRarityBase : BaseComponent
	{
		public enum EComplete
		{
			Slider,
			ToBeClaimed,
			Received
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_Manual_CardRarity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Manual_CardRarity.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_2TextMeshProUGUI { get; private set; }

		public UIButton u_ComNodeUIButton { get; private set; }

		public RectTransform u_ComVGameRedDotBindSingleRectTransform { get; private set; }

		public Item_Active_AssistCard u_UIItem_Active_AssistCard { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Manual_CardRarityBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_Manual_CardRarityBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((Item_Manual_CardRarityBase)(this)).u_ComTxt_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_2TextMeshProUGUI")));
			((Item_Manual_CardRarityBase)(this)).u_ComNodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNodeUIButton")));
			((Item_Manual_CardRarityBase)(this)).u_ComVGameRedDotBindSingleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComVGameRedDotBindSingleRectTransform")));
			((Item_Manual_CardRarityBase)(this)).u_UIItem_Active_AssistCard = (Item_Active_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Active_AssistCard>((string)("Item_Active_AssistCard")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateComplete(EComplete stateEnum)
		{
			((UIStateBinder)(((Item_Manual_CardRarityBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
