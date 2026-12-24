namespace VGame.UniScript.Impl
{
	public abstract class LightTimelineTrack : Game.Base.UniScript.TL.ActorActionTrack
	{
		[fsSerializeAs("bet")]
		[MemoryPackOrder(0)]
		public bool bChangeBybEnemy;
	}
}
