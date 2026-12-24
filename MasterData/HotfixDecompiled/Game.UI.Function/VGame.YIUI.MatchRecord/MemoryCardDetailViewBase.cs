namespace VGame.YIUI.MatchRecord
{
	public abstract class MemoryCardDetailViewBase : BaseView
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "MemoryCardDetailView";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/MemoryCardDetailView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public MemoryCardDetailContent u_UIMemoryCardDetailContent { get; private set; }

		protected sealed override void UIBind()
		{
			((MemoryCardDetailViewBase)(this)).u_UIMemoryCardDetailContent = (MemoryCardDetailContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MemoryCardDetailContent>((string)("MemoryCardDetailContent")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
