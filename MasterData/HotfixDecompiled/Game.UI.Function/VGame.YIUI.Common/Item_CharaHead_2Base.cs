namespace VGame.YIUI.Common
{
	public abstract class Item_CharaHead_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CharaHead_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CharaHead_2.prefab";

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNameRectTransform { get; private set; }

		public RawImage u_ComPic_CharaHeadRawImage { get; private set; }

		public UIButton u_ComClickableUIButton { get; private set; }

		public UIButton u_ComBtn_SwitchUIButton { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharaHead_2Base)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((Item_CharaHead_2Base)(this)).u_ComNameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNameRectTransform")));
			((Item_CharaHead_2Base)(this)).u_ComPic_CharaHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComPic_CharaHeadRawImage")));
			((Item_CharaHead_2Base)(this)).u_ComClickableUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton")));
			((Item_CharaHead_2Base)(this)).u_ComBtn_SwitchUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SwitchUIButton")));
			((Item_CharaHead_2Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CharaHead_2Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CharaHead_2Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CharaHead_2Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CharaHead_2Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
