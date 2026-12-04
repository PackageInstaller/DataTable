using CSnap.Core;

namespace CustomGamePlay;

public struct RealExcuteInfor
{
	public RealExcute RealExcute;

	public LevelActionData LevelActionData;

	public World World;

	public RealExcuteInfor()
	{
		RealExcute = null;
		LevelActionData = new LevelActionData();
		World = null;
	}

	public RealExcuteInfor(RealExcute realExcute, LevelActionData levelActionData, World world)
	{
		RealExcute = realExcute;
		LevelActionData = levelActionData;
		World = world;
	}
}
