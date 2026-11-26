using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public static class TDWorldCameraExtend
{
	public static List<List<float>> GetPositionShakeRange(this TDWorldCamera td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.positionShakeRangeVStr);
	}

	public static List<List<float>> GetPositionFrequency(this TDWorldCamera td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.positionFrequencyVStr);
	}

	public static List<List<float>> GetRotationShakeRange(this TDWorldCamera td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.rotationShakeRangeVStr);
	}

	public static List<List<float>> GetRotationFrequency(this TDWorldCamera td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.rotationFrequencyVStr);
	}

	public static List<List<float>> GetOffset(this TDWorldCamera td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.offsetVStr);
	}
}
