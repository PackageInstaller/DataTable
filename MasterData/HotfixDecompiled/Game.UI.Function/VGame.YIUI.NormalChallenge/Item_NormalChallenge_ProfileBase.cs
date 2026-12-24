namespace VGame.YIUI.NormalChallenge
{
	public abstract class Item_NormalChallenge_ProfileBase : BaseComponent
	{
		public enum ESelect
		{
			Select,
			UnSelect
		}

		public enum ESuccess
		{
			Success,
			UnSuccess,
			UnQues
		}

		public const string PkgName = "NormalChallenge";

		public const string ResName = "Item_NormalChallenge_Profile";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Profile.prefab";

		public UIStateBinder u_ComItem_NormalChallenge_ProfileUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_NormalChallenge_ProfileUIStateBinder_1 { get; private set; }

		public Image u_ComImg_ProfileImage { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGroup_SelectRectTransform { get; private set; }

		public VGameRedDotBindSingle u_ComVGameRedDotBindSingleVGameRedDotBindSingle { get; private set; }

		public UIEventP0 u_EventClickItem { get; private set; }

		protected UIEventHandleP0 u_EventClickItemHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NormalChallenge_ProfileBase)(this)).u_ComItem_NormalChallenge_ProfileUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_NormalChallenge_ProfileUIStateBinder")));
			((Item_NormalChallenge_ProfileBase)(this)).u_ComItem_NormalChallenge_ProfileUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_NormalChallenge_ProfileUIStateBinder_1")));
			((Item_NormalChallenge_ProfileBase)(this)).u_ComImg_ProfileImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ProfileImage")));
			((Item_NormalChallenge_ProfileBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_NormalChallenge_ProfileBase)(this)).u_ComGroup_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGroup_SelectRectTransform")));
			((Item_NormalChallenge_ProfileBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComVGameRedDotBindSingleVGameRedDotBindSingle")));
			((Item_NormalChallenge_ProfileBase)(this)).u_EventClickItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItem")));
			((Item_NormalChallenge_ProfileBase)(this)).u_EventClickItemHandle = (UIEventHandleP0)(((UIEventP0)(((Item_NormalChallenge_ProfileBase)(this)).u_EventClickItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_NormalChallenge_ProfileBase)(this)).u_EventClickItem)).Remove((UIEventHandleP0)(((Item_NormalChallenge_ProfileBase)(this)).u_EventClickItemHandle));
		}

		protected virtual void OnEventClickItemAction()
		{
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((Item_NormalChallenge_ProfileBase)(this)).u_ComItem_NormalChallenge_ProfileUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSuccess(ESuccess stateEnum)
		{
			((UIStateBinder)(((Item_NormalChallenge_ProfileBase)(this)).u_ComItem_NormalChallenge_ProfileUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
