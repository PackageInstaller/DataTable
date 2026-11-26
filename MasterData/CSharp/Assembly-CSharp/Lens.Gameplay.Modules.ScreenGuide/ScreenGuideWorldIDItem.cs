using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.ScreenGuide;

public class ScreenGuideWorldIDItem : ScreenGuideBaseItem
{
	public enum EDisableReason
	{
		None,
		WorldMapDisable,
		WorldMapIsComplete,
		EnemyGroupNull,
		EnemyGroupMapIdNotVisible,
		EnemyGroupNoAliveEnemy,
		EnemyGroupNoVisibleEntity,
		WorldMapDataNull,
		GetPosFailed,
		NotCreated
	}

	private bool _lastVisible;

	private bool _firstCheck = true;

	public EDisableReason DisableReason { get; private set; }

	public override EScreenGuideLogicType logicType => EScreenGuideLogicType.WorldIDTarget;

	public int worldID { get; private set; }

	protected override void InitArgs(VarList args)
	{
		worldID = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
	}

	public override bool TryGetGuidePos(out Vector3 guidePos)
	{
		guidePos = Vector3.zero;
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldID);
		if (worldMapUnit != null)
		{
			if (worldMapUnit is WorldEnemyGroup enemyGroup && !EnemyGroupAnyShow(enemyGroup))
			{
				return SetVisibleState(visible: false, DisableReason);
			}
			if (GetUnitPos(worldMapUnit, out guidePos))
			{
				return SetVisibleState(visible: true, DisableReason);
			}
		}
		if (!AzurWorld.visbleMgr.IsWorldMapIdVisible(worldID))
		{
			DisableReason = EDisableReason.EnemyGroupMapIdNotVisible;
			return false;
		}
		if (AzurWorld.service.map.IsObjectComplete(worldID))
		{
			DisableReason = EDisableReason.WorldMapIsComplete;
			return false;
		}
		if (!AzurWorld.service.map.IsLocalObjectActive(worldID))
		{
			DisableReason = EDisableReason.WorldMapDisable;
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldID, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return SetVisibleState(visible: false, EDisableReason.WorldMapDataNull);
		}
		if (GetWorldMapPos(data, out guidePos))
		{
			return SetVisibleState(visible: true, DisableReason);
		}
		return SetVisibleState(visible: false, EDisableReason.GetPosFailed);
	}

	private bool SetVisibleState(bool visible, EDisableReason reason)
	{
		DisableReason = reason;
		if (_firstCheck || _lastVisible != visible)
		{
			_lastVisible = visible;
			_firstCheck = false;
		}
		return visible;
	}

	private bool EnemyGroupAnyShow(WorldEnemyGroup enemyGroup)
	{
		if (enemyGroup.Group == null)
		{
			DisableReason = EDisableReason.EnemyGroupNull;
			return false;
		}
		if (enemyGroup.Group.GetAliveEnemyCount() < 1)
		{
			DisableReason = EDisableReason.EnemyGroupNoAliveEnemy;
			return false;
		}
		return true;
	}

	private bool GetWorldMapPos(TDWorldmap worldMap, out Vector3 pos)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId);
		float y = ((data != null && data.objHeight > 0f) ? data.objHeight : 1.65f);
		pos = CalculatePosition(worldMap.Position, new Vector4(0f, y, 0f, 0f));
		return true;
	}

	private Vector3 CalculatePosition(Vector3 position, Vector4 offset)
	{
		Quaternion identity = Quaternion.identity;
		Vector3 zero = Vector3.zero;
		zero.y = offset.y;
		Vector4 vector = offset;
		vector.y = 0f;
		position = position + zero + identity * vector;
		return position;
	}

	private bool GetUnitPos(WorldUnit worldMapUnit, out Vector3 pos)
	{
		WorldEntity instance = worldMapUnit.GetInstance<WorldEntity>();
		if (instance == null)
		{
			pos = Vector3.zero;
			return false;
		}
		int unitId = IdUtility.GetUnitId(instance.data);
		TDUnit value = ((unitId > 0) ? TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) : default(TDUnit));
		if (value == null)
		{
			pos = Vector3.zero;
			return false;
		}
		Transform transform = instance.model.GetTransform(value.bloodBarNode);
		if (transform == null)
		{
			transform = instance.model.GetTransform("TopHud");
			pos = ((transform != null) ? CalculatePosition(transform.position, Vector4.zero) : default(Vector3));
			return transform != null;
		}
		Vector4 offset = new Vector4(value.GetBloodBarPos().get_Item(0), (value.GetBloodBarPos().get_Item(1) > 0f) ? value.GetBloodBarPos().get_Item(1) : 1.65f, value.GetBloodBarPos().get_Item(2), (value.GetBloodBarPos().Count > 3) ? value.GetBloodBarPos().get_Item(3) : 0f);
		pos = CalculatePosition(transform.position, offset);
		return true;
	}
}
