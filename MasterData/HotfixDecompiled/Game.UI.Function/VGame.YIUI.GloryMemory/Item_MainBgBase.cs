namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_MainBgBase : BaseComponent
	{
		public enum EBgColor
		{
			FourLeafClover,
			Pygmalion,
			XuShi,
			Anthem,
			Choir,
			NaturalForces,
			NorthWind,
			ThePast,
			Rhythm,
			Riddle,
			Purity,
			LaiCai
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_MainBg";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_MainBg.prefab";

		public UIStateBinder u_ComBgColor { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_MainBgBase)(this)).u_ComBgColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBgColor")));
			((Item_MainBgBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateBgColor(EBgColor stateEnum)
		{
			((UIStateBinder)(((Item_MainBgBase)(this)).u_ComBgColor)).ApplyState(((int)stateEnum));
		}
	}
}
