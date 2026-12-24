namespace VGame.YIUI.Common
{
	public abstract class Item_FeatureIcon_SmallBase : BaseComponent
	{
		public enum EColor
		{
			Yellow,
			Purple,
			Blue,
			Green,
			Grey
		}

		public enum EStates
		{
			Normal,
			Empty
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_FeatureIcon_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_FeatureIcon_Small.prefab";

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComStates { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_FeatureIcon_SmallBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_FeatureIcon_SmallBase)(this)).u_ComStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates")));
			((Item_FeatureIcon_SmallBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_FeatureIcon_SmallBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateStates(EStates stateEnum)
		{
			((UIStateBinder)(((Item_FeatureIcon_SmallBase)(this)).u_ComStates)).ApplyState(((int)stateEnum));
		}
	}
}
