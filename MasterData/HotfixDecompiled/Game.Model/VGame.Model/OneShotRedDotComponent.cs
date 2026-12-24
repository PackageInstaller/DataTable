namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class OneShotRedDotComponent : Entity, IAwake
	{
		public OneShotRedDotStore Store;

		public ulong LoadedUid;

		public bool PendingSave;
	}
}
