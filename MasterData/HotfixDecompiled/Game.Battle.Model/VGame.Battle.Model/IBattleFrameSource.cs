namespace VGame.Battle.Model
{
	public interface IBattleFrameSource
	{
		bool TryTake(int frameIndex, out SyncFrame frame);
	}
}
