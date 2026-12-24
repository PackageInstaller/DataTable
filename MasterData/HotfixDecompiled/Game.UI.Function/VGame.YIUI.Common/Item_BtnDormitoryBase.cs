namespace VGame.YIUI.Common
{
	public abstract class Item_BtnDormitoryBase : BaseComponent
	{
		public enum Enormalandaddplayer
		{
			normal,
			add
		}

		public enum Enormalandselect
		{
			normal,
			select
		}

		public enum Edifferentstates
		{
			normal,
			liveoutdoor,
			liveinroom,
			visit,
			exitroom
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_BtnDormitory";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_BtnDormitory.prefab";

		public UIStateBinder u_ComNormalandaddplayer { get; private set; }

		public UIStateBinder u_ComNormalandselect { get; private set; }

		public UIStateBinder u_ComDifferentstates { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComCharacterImg { get; private set; }

		public Image u_ComOutline { get; private set; }

		public TextMeshProUGUI u_ComCharacterName { get; private set; }

		public TextMeshProUGUI u_ComLikeNum { get; private set; }

		public RectTransform u_ComNodeVisitor { get; private set; }

		public Image u_ComIcon_VisterImage { get; private set; }

		public RectTransform u_ComNodeAward { get; private set; }

		public UIEventP0 u_EventOnEventSelectAction { get; private set; }

		protected UIEventHandleP0 u_EventOnEventSelectActionHandle { get; private set; }

		public UIEventP0 u_EventOnEventAddAction { get; private set; }

		protected UIEventHandleP0 u_EventOnEventAddActionHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BtnDormitoryBase)(this)).u_ComNormalandaddplayer = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNormalandaddplayer")));
			((Item_BtnDormitoryBase)(this)).u_ComNormalandselect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNormalandselect")));
			((Item_BtnDormitoryBase)(this)).u_ComDifferentstates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferentstates")));
			((Item_BtnDormitoryBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_BtnDormitoryBase)(this)).u_ComCharacterImg = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCharacterImg")));
			((Item_BtnDormitoryBase)(this)).u_ComOutline = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComOutline")));
			((Item_BtnDormitoryBase)(this)).u_ComCharacterName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCharacterName")));
			((Item_BtnDormitoryBase)(this)).u_ComLikeNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLikeNum")));
			((Item_BtnDormitoryBase)(this)).u_ComNodeVisitor = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNodeVisitor")));
			((Item_BtnDormitoryBase)(this)).u_ComIcon_VisterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_VisterImage")));
			((Item_BtnDormitoryBase)(this)).u_ComNodeAward = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNodeAward")));
			((Item_BtnDormitoryBase)(this)).u_EventOnEventSelectAction = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnEventSelectAction")));
			((Item_BtnDormitoryBase)(this)).u_EventOnEventSelectActionHandle = (UIEventHandleP0)(((UIEventP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventSelectAction)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnEventSelectActionAction))));
			((Item_BtnDormitoryBase)(this)).u_EventOnEventAddAction = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnEventAddAction")));
			((Item_BtnDormitoryBase)(this)).u_EventOnEventAddActionHandle = (UIEventHandleP0)(((UIEventP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventAddAction)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnEventAddActionAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventSelectAction)).Remove((UIEventHandleP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventSelectActionHandle));
			((UIEventP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventAddAction)).Remove((UIEventHandleP0)(((Item_BtnDormitoryBase)(this)).u_EventOnEventAddActionHandle));
		}

		protected virtual void OnEventOnEventSelectActionAction()
		{
		}

		protected virtual void OnEventOnEventAddActionAction()
		{
		}

		public virtual void ApplyStatenormalandaddplayer(Enormalandaddplayer stateEnum)
		{
			((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComNormalandaddplayer)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatenormalandselect(Enormalandselect stateEnum)
		{
			((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComNormalandselect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatedifferentstates(Edifferentstates stateEnum)
		{
			((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComDifferentstates)).ApplyState(((int)stateEnum));
		}
	}
}
