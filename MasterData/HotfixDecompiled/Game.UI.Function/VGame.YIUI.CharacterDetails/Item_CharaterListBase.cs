namespace VGame.YIUI.CharacterDetails
{
	public abstract class Item_CharaterListBase : BaseComponent
	{
		public const string PkgName = "CharacterDetails";

		public const string ResName = "Item_CharaterList";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/DependentRes/Item_CharaterList.prefab";

		public Image u_ComImg_CharacterImage { get; private set; }

		public RectTransform u_ComBg_NameNomalRectTransform { get; private set; }

		public RectTransform u_ComBg_NameSelectedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		public RectTransform u_ComImg_LockRectTransform { get; private set; }

		public UIButton u_ComButtonUIButton { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharaterListBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
			((Item_CharaterListBase)(this)).u_ComBg_NameNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_NameNomalRectTransform")));
			((Item_CharaterListBase)(this)).u_ComBg_NameSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_NameSelectedRectTransform")));
			((Item_CharaterListBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_CharaterListBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
			((Item_CharaterListBase)(this)).u_ComImg_LockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LockRectTransform")));
			((Item_CharaterListBase)(this)).u_ComButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonUIButton")));
			((Item_CharaterListBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_CharaterListBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CharaterListBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CharaterListBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_CharaterListBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}
	}
}
