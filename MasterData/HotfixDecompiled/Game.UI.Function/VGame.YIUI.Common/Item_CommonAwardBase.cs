namespace VGame.YIUI.Common
{
	public abstract class Item_CommonAwardBase : BaseComponent
	{
		public enum Es
		{
			y,
			f
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CommonAward";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonAward.prefab";

		public RectTransform u_ComIconRectTransform { get; private set; }

		public RectTransform u_ComImgNewRectTransform { get; private set; }

		public RectTransform u_ComDecoRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public UIStateBinder u_ComS { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonAwardBase)(this)).u_ComIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIconRectTransform")));
			((Item_CommonAwardBase)(this)).u_ComImgNewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgNewRectTransform")));
			((Item_CommonAwardBase)(this)).u_ComDecoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDecoRectTransform")));
			((Item_CommonAwardBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_CommonAwardBase)(this)).u_ComS = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComS")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStates(Es stateEnum)
		{
			((UIStateBinder)(((Item_CommonAwardBase)(this)).u_ComS)).ApplyState(((int)stateEnum));
		}
	}
}
