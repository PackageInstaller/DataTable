namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_SubEmotionOptionBase : BaseComponent
	{
		public enum EisLocal
		{
			isLocal,
			not
		}

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_SubEmotionOption";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_SubEmotionOption.prefab";

		public UIStateBinder u_ComIsLocal { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_SelectRectTransform { get; private set; }

		public RectTransform u_ComLocalEventRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LocalEvent { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_CharacterName { get; private set; }

		public RectTransform u_ComImg_Pressure { get; private set; }

		public TextMeshProUGUI u_ComTxt_Pressure { get; private set; }

		public RectTransform u_ComImg_DissableMaskRectTransform { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public Item_PressureValue u_UIItem_PressureValue { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SubEmotionOptionBase)(this)).u_ComIsLocal = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLocal")));
			((Item_SubEmotionOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_SubEmotionOptionBase)(this)).u_ComImg_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectRectTransform")));
			((Item_SubEmotionOptionBase)(this)).u_ComLocalEventRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLocalEventRectTransform")));
			((Item_SubEmotionOptionBase)(this)).u_ComTxt_LocalEvent = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LocalEvent")));
			((Item_SubEmotionOptionBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_SubEmotionOptionBase)(this)).u_ComTxt_CharacterName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CharacterName")));
			((Item_SubEmotionOptionBase)(this)).u_ComImg_Pressure = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Pressure")));
			((Item_SubEmotionOptionBase)(this)).u_ComTxt_Pressure = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Pressure")));
			((Item_SubEmotionOptionBase)(this)).u_ComImg_DissableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DissableMaskRectTransform")));
			((Item_SubEmotionOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Item_SubEmotionOptionBase)(this)).u_UIItem_PressureValue = (Item_PressureValue)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PressureValue>((string)("Item_PressureValue")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateisLocal(EisLocal stateEnum)
		{
			((UIStateBinder)(((Item_SubEmotionOptionBase)(this)).u_ComIsLocal)).ApplyState(((int)stateEnum));
		}
	}
}
