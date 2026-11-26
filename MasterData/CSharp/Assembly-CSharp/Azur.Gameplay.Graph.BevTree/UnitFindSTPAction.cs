using Azur.Gameplay.Log;
using Azur.Gameplay.STP;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit 找到stp点位", 0)]
[Description("找到拥有所选Tag的合适的stp点位")]
public class UnitFindSTPAction : CommonOneBaseAction
{
	[BlackboardOnly]
	[Name("保存stp的坐标", 0)]
	public BBParameter<Vector3> stpPos;

	[BlackboardOnly]
	[Name("上一次STPUnit的Id", 0)]
	public BBParameter<int> lastSTPId;

	[BlackboardOnly]
	[Name("STP点的Tag", 0)]
	public GameplayTag stpTag;

	[BlackboardOnly]
	[Name("精确到点开关设置变量", 0)]
	public BBParameter<bool> enablePreciseMoveSetting;

	[BlackboardOnly]
	[Name("上次寻路是否失败", 0)]
	public BBParameter<bool> lastNavigateFailed;

	[BlackboardOnly]
	[Name("STP点位是否有效", 0)]
	public BBParameter<bool> isSTPStillValid;

	private STPPreBookHandle m_PreBookHandle;

	public override void OnGraphStoped()
	{
		m_PreBookHandle.Owner?.Release(m_PreBookHandle, STPPreBookReleaseReason.GraphStopped);
		m_PreBookHandle = default;
		base.OnGraphStoped();
	}

	protected override bool OnPlay()
	{
		WorldUnit worldUnit = null;
		if (unitId != 0L)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		}
		else if (entity != null && entity.IsValid())
		{
			WorldEntity worldEntity = entity.GetEntity<WorldEntity>();
			if (worldEntity != null)
			{
				worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
			}
		}
		if (worldUnit == null)
		{
			ulong arg = unitId;
			string arg2;
			if (entity == null)
			{
				arg2 = "null";
			}
			else
			{
				arg2 = (entity.IsValid() ? entity.entity.ToString() : "invalidEntityHandle");
			}
			MJLog.LogError("寻找目标STP点错误, 找不到WorldNpcUnit! 节点数据: worldUnitId: {0}, entity: {1}", arg, arg2, ELogModule.WorldNpc);
			return false;
		}
		if (!(worldUnit is WorldNpc worldNpc))
		{
			return false;
		}
		STPPreBookComponent component = worldNpc.GetComponent<STPPreBookComponent>();
		if (component == null)
		{
			return false;
		}
		component.ReleaseCurrent(STPPreBookReleaseReason.Replaced);
		m_PreBookHandle = default;
		isSTPStillValid?.SetValue(value: false);
		if (!worldNpc.FindSTP(stpTag, lastSTPId.value, lastNavigateFailed.value, out var targetSTPId, out var targetSTPPos, out var value))
		{
			return false;
		}
		STPUnit sTPUnit = AzurWorld.STPMgr.GetSTPUnit(targetSTPId);
		if (sTPUnit == null)
		{
			MJLog.LogError("寻找目标STP点错误, 找不到STPUnit! 节点数据: targetSTPId: {0}, worldMapId: {1}", targetSTPId, worldNpc.WorldMapId, ELogModule.STP);
			return false;
		}
		if (!component.TryPreBook(sTPUnit, out m_PreBookHandle))
		{
			return false;
		}
		stpPos.SetValue(targetSTPPos);
		lastSTPId.SetValue(targetSTPId);
		enablePreciseMoveSetting.SetValue(value);
		isSTPStillValid?.SetValue(value: true);
		return true;
	}
}
