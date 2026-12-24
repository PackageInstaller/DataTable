namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailsBuffGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailsBuffGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailsBuffGroup.prefab";

		public RectTransform u_ComSv_buffRectTransform { get; private set; }

		public Animator u_ComBattleDetailsBuffGroupAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailsBuffGroupBase)(this)).u_ComSv_buffRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSv_buffRectTransform")));
			((BattleDetailsBuffGroupBase)(this)).u_ComBattleDetailsBuffGroupAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleDetailsBuffGroupAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
