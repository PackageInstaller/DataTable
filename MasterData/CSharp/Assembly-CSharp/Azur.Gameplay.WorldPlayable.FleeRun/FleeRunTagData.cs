using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable.FleeRun;

public struct FleeRunTagData
{
	[Name("入口 Tag", 0)]
	public string tagEntrance;

	[Name("储能室门 Tag", 0)]
	public string tagDoor;

	[Name("闸门 Tag", 0)]
	public string tagGate;

	[Name("大石环 Tag", 0)]
	public string tagRockRing;

	[Name("环境 Tag", 0)]
	public string tagEnvironment;

	[Name("落石1 Tag", 0)]
	public string tagRockFall1;

	[Name("落石2 Tag", 0)]
	public string tagRockFall2;

	[Name("水面 Tag", 0)]
	public string tagWater;

	[Name("失败传送点 Tag", 0)]
	public string tagFallTransPoint;

	[Name("垮塌的墙体 Tag", 0)]
	public string tagWallFall;

	[Name("冲起来的水柱 Tag", 0)]
	public string tagUpWater;

	[Name("出口 Tag", 0)]
	public string tagExit;
}
