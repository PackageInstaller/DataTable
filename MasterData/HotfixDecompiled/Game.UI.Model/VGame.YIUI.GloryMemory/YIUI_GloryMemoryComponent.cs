namespace VGame.YIUI.GloryMemory
{
	public class YIUI_GloryMemoryComponent : Entity, IAwake, IDestroy
	{
		public int CurrentTeamId;

		public int CurrentSlotId;

		public EOpenGloryMode OpenMode;

		public Func<ETTask> OpenCallback;

		public int CachedSlotLayoutTeamId;

		public int[] CachedSlotLayout;
	}
}
