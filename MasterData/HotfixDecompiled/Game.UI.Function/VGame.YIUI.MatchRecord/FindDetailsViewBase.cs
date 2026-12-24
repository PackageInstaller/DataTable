namespace VGame.YIUI.MatchRecord
{
	public abstract class FindDetailsViewBase : BaseView
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "FindDetailsView";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/FindDetailsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		public MatchRecordDetailContent u_UIMatchRecordDetailContent { get; private set; }

		protected sealed override void UIBind()
		{
			((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent = (MatchRecordDetailContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MatchRecordDetailContent>((string)("MatchRecordDetailContent")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
