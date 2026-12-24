namespace VGame.Function
{
	[FriendOf(typeof(PVPPhaseEntity))]
	public class PVPPhaseEntityDestroySystem : DestroySystem<PVPPhaseEntity>
	{
		protected override void Destroy(PVPPhaseEntity self)
		{
			Log.Info((string)("Destroy PVPPhaseEntity"));
		}
	}
}
