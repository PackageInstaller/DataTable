using CSnap.Core;

namespace CustomGamePlay;

public class GameRecordCoreUtil : IGameRecordCoreUtil
{
	public void RecordReceivedNetPackage(World world, uint commandFrame, ref ReceivedNetPackage package)
	{
		GameRecordUtil.RecordReceivedNetPackage(world, commandFrame, ref package);
	}
}
