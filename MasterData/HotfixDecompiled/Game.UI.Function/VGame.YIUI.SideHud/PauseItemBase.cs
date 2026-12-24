namespace VGame.YIUI.SideHud
{
	public abstract class PauseItemBase : BaseComponent
	{
		public const string PkgName = "SideHud";

		public const string ResName = "PauseItem";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/PauseItem.prefab";

		public Animator u_ComPauseItemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((PauseItemBase)(this)).u_ComPauseItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPauseItemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
