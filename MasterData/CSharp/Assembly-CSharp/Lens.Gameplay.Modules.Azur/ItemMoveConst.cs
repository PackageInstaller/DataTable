using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.Azur;

public class ItemMoveConst
{
	public enum EMoveNavigatorType
	{
		[Name("动态路点导航", 0)]
		PolyLine,
		[Name("动态路点导航(带Navmesh)", 0)]
		PolyLineWithNavMesh
	}

	public enum EItemMoveEngineType
	{
		[Name("插值位移", 0)]
		MoveByTime,
		[Name("模拟摇杆", 0)]
		Simulate
	}

	public enum ETransformModifyType
	{
		[Name("无视物理", 0)]
		SetPosition,
		[Name("有物理", 0)]
		Translate
	}

	public enum EMoveStateMark
	{
		None,
		[Name("起飞", 0)]
		TakeOff,
		[Name("降落", 0)]
		TakeDown,
		[Name("跳跃", 0)]
		Jump
	}

	public enum ConstraintType
	{
		OrbitFixed
	}

	public enum ConstraintStage
	{
		Main,
		Extra,
		Sum
	}

	public static string IS_MAIN = "IsMain";

	public static string NAVIGATOR_TYPE = "NavigatorType";

	public static string NAVIGATOR_DATA = "NavigatorData";

	public static string ENGINE_TYPE = "EngineType";

	public static string ENGINE_DATA = "EngineData";

	public static string MOVE_DONE_CB = "MoveDoneCB";

	public static string MOVE_ID = "MoveId";

	public static string CONSTRAINTER_TYPE = "NConstrainterType";

	public static string CONSTRAINTER_DATA = "ConstrainterData";

	public static string CONSTRAINTER_ID = "ConstrainterId";
}
