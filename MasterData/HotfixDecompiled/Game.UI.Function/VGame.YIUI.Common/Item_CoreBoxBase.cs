namespace VGame.YIUI.Common
{
	public abstract class Item_CoreBoxBase : BaseComponent
	{
		public enum EState
		{
			Empty,
			Has,
			Lock
		}

		public enum EColor
		{
			Purple,
			Green,
			Blue,
			Orange,
			Grey
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CoreBox";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CoreBox.prefab";

		public UIStateBinder u_ComState { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIAnimationAdapter u_ComItem_CoreBoxUIAnimationAdapter { get; private set; }

		public Image u_ComPic_coreImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_nameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_CoreRankImage { get; private set; }

		public UIButton u_ComClickableUIButton { get; private set; }

		public UIEventP0 u_EventTipsShow { get; private set; }

		protected UIEventHandleP0 u_EventTipsShowHandle { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreBoxBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_CoreBoxBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_CoreBoxBase)(this)).u_ComItem_CoreBoxUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CoreBoxUIAnimationAdapter")));
			((Item_CoreBoxBase)(this)).u_ComPic_coreImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_coreImage")));
			((Item_CoreBoxBase)(this)).u_ComTxt_nameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_nameTextMeshProUGUI")));
			((Item_CoreBoxBase)(this)).u_ComImg_CoreRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CoreRankImage")));
			((Item_CoreBoxBase)(this)).u_ComClickableUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton")));
			((Item_CoreBoxBase)(this)).u_EventTipsShow = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventTipsShow")));
			((Item_CoreBoxBase)(this)).u_EventTipsShowHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CoreBoxBase)(this)).u_EventTipsShow)).Add((UIEventDelegate)(new UIEventDelegate(OnEventTipsShowAction))));
			((Item_CoreBoxBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CoreBoxBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CoreBoxBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CoreBoxBase)(this)).u_EventTipsShow)).Remove((UIEventHandleP0)(((Item_CoreBoxBase)(this)).u_EventTipsShowHandle));
			((UIEventP0)(((Item_CoreBoxBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CoreBoxBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventTipsShowAction()
		{
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_CoreBoxBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_CoreBoxBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
