namespace VGame.YIUI.DungeonPrep
{
	public abstract class DungeonMemoryCardDetailViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "DungeonMemoryCardDetailView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DungeonMemoryCardDetailView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public MemoryCardDetailContent u_UIMemoryCardDetailContent { get; private set; }

		protected sealed override void UIBind()
		{
			((DungeonMemoryCardDetailViewBase)(this)).u_UIMemoryCardDetailContent = (MemoryCardDetailContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MemoryCardDetailContent>((string)("MemoryCardDetailContent")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
