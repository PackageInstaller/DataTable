namespace VGame.YIUI.DungeonPrep
{
	public abstract class DungeonRecordDetailsViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "DungeonRecordDetailsView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DungeonRecordDetailsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public MatchRecordDetailContent u_UIMatchRecordDetailContent { get; private set; }

		protected sealed override void UIBind()
		{
			((DungeonRecordDetailsViewBase)(this)).u_UIMatchRecordDetailContent = (MatchRecordDetailContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MatchRecordDetailContent>((string)("MatchRecordDetailContent")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
