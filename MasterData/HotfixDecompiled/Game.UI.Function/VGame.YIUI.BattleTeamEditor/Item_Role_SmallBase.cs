namespace VGame.YIUI.BattleTeamEditor
{
	public abstract class Item_Role_SmallBase : BaseComponent
	{
		public const string PkgName = "BattleTeamEditor";

		public const string ResName = "Item_Role_Small";

		public const string ResLoadPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_Role_Small.prefab";

		public UIStateBinder u_ComItem_Role_SmallUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_Role_SmallUIStateBinder_1 { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public DragItem u_ComFloatDragItem { get; private set; }

		public RawImage u_ComIconImage { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public UIStateBinder u_ComSliderUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_BuleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_RedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBottm_TxtRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_MaskRectTransform { get; private set; }

		public RectTransform u_ComNode_SealRectTransform { get; private set; }

		public RectTransform u_ComBtn_InfoDetailRectTransform { get; private set; }

		public Item_Slider u_UIItem_Slider { get; private set; }

		public Item_Slider u_UIItem_Slider_1 { get; private set; }

		public Item_Slider u_UIItem_Slider_2 { get; private set; }

		public Item_Slider u_UIItem_Slider_3 { get; private set; }

		public Tips_dialogue u_UITips_dialogue { get; private set; }

		public List<Item_Slider> Item_SliderList { get; private set; }

		public UIEventP0 u_EventBtn_InfoDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtn_InfoDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Role_SmallBase)(this)).u_ComItem_Role_SmallUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Role_SmallUIStateBinder")));
			((Item_Role_SmallBase)(this)).u_ComItem_Role_SmallUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Role_SmallUIStateBinder_1")));
			((Item_Role_SmallBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_Role_SmallBase)(this)).u_ComFloatDragItem = (DragItem)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItem>((string)("u_ComFloatDragItem")));
			((Item_Role_SmallBase)(this)).u_ComIconImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComIconImage")));
			((Item_Role_SmallBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((Item_Role_SmallBase)(this)).u_ComSliderUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSliderUIStateBinder")));
			((Item_Role_SmallBase)(this)).u_ComTxt_Num_BuleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_BuleTextMeshProUGUI")));
			((Item_Role_SmallBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_RedTextMeshProUGUI")));
			((Item_Role_SmallBase)(this)).u_ComBottm_TxtRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBottm_TxtRectTransform")));
			((Item_Role_SmallBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MaskRectTransform")));
			((Item_Role_SmallBase)(this)).u_ComNode_SealRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SealRectTransform")));
			((Item_Role_SmallBase)(this)).u_ComBtn_InfoDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_InfoDetailRectTransform")));
			((Item_Role_SmallBase)(this)).u_EventBtn_InfoDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_InfoDetail")));
			((Item_Role_SmallBase)(this)).u_EventBtn_InfoDetailHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Role_SmallBase)(this)).u_EventBtn_InfoDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_InfoDetailAction))));
			((Item_Role_SmallBase)(this)).u_UIItem_Slider = (Item_Slider)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Slider>((string)("Item_Slider")));
			((Item_Role_SmallBase)(this)).u_UIItem_Slider_1 = (Item_Slider)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Slider>((string)("Item_Slider_1")));
			((Item_Role_SmallBase)(this)).u_UIItem_Slider_2 = (Item_Slider)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Slider>((string)("Item_Slider_2")));
			((Item_Role_SmallBase)(this)).u_UIItem_Slider_3 = (Item_Slider)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Slider>((string)("Item_Slider_3")));
			((Item_Role_SmallBase)(this)).u_UITips_dialogue = (Tips_dialogue)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_dialogue>((string)("Tips_dialogue")));
			((Item_Role_SmallBase)(this)).Item_SliderList = (List<Item_Slider>)(new List<Item_Slider>(4)
			{
				((Item_Role_SmallBase)(this)).u_UIItem_Slider,
				((Item_Role_SmallBase)(this)).u_UIItem_Slider_1,
				((Item_Role_SmallBase)(this)).u_UIItem_Slider_2,
				((Item_Role_SmallBase)(this)).u_UIItem_Slider_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Role_SmallBase)(this)).u_EventBtn_InfoDetail)).Remove((UIEventHandleP0)(((Item_Role_SmallBase)(this)).u_EventBtn_InfoDetailHandle));
		}

		protected virtual void OnEventBtn_InfoDetailAction()
		{
		}
	}
}
