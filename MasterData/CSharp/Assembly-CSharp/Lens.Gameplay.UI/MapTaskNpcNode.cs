using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

public class MapTaskNpcNode : MapNode
{
	public Vector3 tmpPos;

	public int taskId;

	public long npcId;

	public bool isCreateNpc;

	private ulong worldUnitId;

	private new int worldMapId;

	private const float RadarFollowMoveSqr = 0.0001f;

	public MapTaskNpcNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNodeCsd.prefab";
	}

	public MapTaskNpcNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNodeCsd.prefab";
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		base.Generate(parent, bIsMiniMap);
		tmpPos = configPos;
	}

	private Vector3 GetNpcRealPosition()
	{
		return GetNPCTaskPos();
	}

	private bool CheckPosIsValid(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return false;
		}
		if (pos == Vector3.negativeInfinity)
		{
			return false;
		}
		return true;
	}

	public override bool TryGetFilterMarkAssociateGroupKey(out int worldId, out int associateObjectId)
	{
		if (filterMarkId > 0)
		{
			return base.TryGetFilterMarkAssociateGroupKey(out worldId, out associateObjectId);
		}
		worldId = sceneId;
		if (worldMapId != 0)
		{
			associateObjectId = worldMapId;
			return true;
		}
		associateObjectId = id;
		return associateObjectId != 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		worldMapId = 0;
		worldUnitId = 0uL;
	}

	public override void ApplyQueryData(MapNodeBase source)
	{
		base.ApplyQueryData(source);
		if (source is MapTaskNpcNode mapTaskNpcNode)
		{
			taskId = mapTaskNpcNode.taskId;
			npcId = mapTaskNpcNode.npcId;
			isCreateNpc = mapTaskNpcNode.isCreateNpc;
		}
	}

	public Vector3 GetNPCTaskPos()
	{
		if (worldMapId != 0)
		{
			return GetStaticNPCPos();
		}
		if (worldUnitId != 0L)
		{
			if (AzurWorld.worldNpcMgr.TryGetDynamicNpcCurrentPos(worldUnitId, out var pos))
			{
				return pos;
			}
			return AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.GetCurrentPos() ?? Vector3.negativeInfinity;
		}
		TaskTargetInfo? taskNpcInfo = AzurWorld.TaskMgr.GetTaskNpcInfo(taskId, npcId, sceneId, isCreateNpc);
		if (!taskNpcInfo.HasValue)
		{
			if (!isCreateNpc && !isBigMap)
			{
				return GetStaticNPCPos();
			}
			return Vector3.negativeInfinity;
		}
		TaskTargetInfo value = taskNpcInfo.Value;
		if (value.targetPos.HasValue)
		{
			if (isCreateNpc || isBigMap)
			{
				return value.targetPos.Value;
			}
			return GetStaticNPCPos();
		}
		if (value.unit != null)
		{
			WorldUnit unit = value.unit;
			worldMapId = unit.WorldMapId;
			if (worldMapId != 0)
			{
				return GetStaticNPCPos();
			}
			worldUnitId = unit.id;
			if (AzurWorld.worldNpcMgr.TryGetDynamicNpcCurrentPos(worldUnitId, out var pos2))
			{
				return pos2;
			}
			return unit.GetCurrentPos();
		}
		if (value.group != null)
		{
			return value.group.GroupCenter + UniversalRenderPipeline.rootNode.position;
		}
		return Vector3.negativeInfinity;
	}

	private Vector3 GetStaticNPCPos()
	{
		int num = TaskDerivedIdUtility.ToLegacyIntId(npcId);
		AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(sceneId, num, out var pos);
		if (pos == Vector3.negativeInfinity)
		{
			pos = WorldHelper.GetWorldNpcBornPos(num, sceneId);
		}
		return new Vector3(pos.x, pos.y, pos.z);
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		base.RefreshState(mapData);
	}

	public override void RefreshNodeTraceState()
	{
		base.RefreshNodeTraceState();
	}

	public void RefreshMapIconByAcceptState()
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data.type != 7)
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.type);
			bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(taskId);
			string mapIcon = data2.GetMapIcon(optional: false, isPending);
			string mapIconBg = data2.GetMapIconBg(optional: false, isPending);
			if (iconPath != mapIcon || iconBg != mapIconBg)
			{
				iconPath = mapIcon;
				iconBg = mapIconBg;
				ReloadIconsIfLoaded();
			}
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!base.CheckShow(mapData) || !CheckPosIsValid(npcRealPosition))
		{
			return false;
		}
		if (isCreateNpc)
		{
			return true;
		}
		if (worldUnitId == 0L)
		{
			return AzurWorld.worldNpcMgr.ShouldShowNpcOnMapIcon(sceneId, id);
		}
		if (isBigMap)
		{
			return true;
		}
		if (AzurWorld.worldNpcMgr.TryGetDynamicNpcCurrentPos(worldUnitId, out var _))
		{
			return true;
		}
		return AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId) != null;
	}

	public override Vector3 GetNodePos()
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			return configPos;
		}
		return npcRealPosition;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans == null || !trans.gameObject.activeSelf)
		{
			return;
		}
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			SetShow(false);
			configPos = tmpPos;
			return;
		}
		configPos = npcRealPosition;
		if (!isShow)
		{
			SetShow(true);
		}
		if (trans != null && !trans.Equals(null))
		{
			Vector3 vector = mapData.WorldToLocal(npcRealPosition);
			trans.SetAnchoredPosition(vector.x, vector.y);
			float num = 1f / mapData.imgScale;
			trans.SetScale(num, num, num);
		}
	}

	public void RefreshRadarFollowPos(MapBuilderData mapData)
	{
		if (trans == null || !trans.gameObject.activeSelf)
		{
			return;
		}
		Vector3 nPCTaskPos = GetNPCTaskPos();
		if (!CheckPosIsValid(nPCTaskPos))
		{
			SetShow(false);
			configPos = tmpPos;
			return;
		}
		float num = nPCTaskPos.x - configPos.x;
		float num2 = nPCTaskPos.z - configPos.z;
		if (!(num * num + num2 * num2 < 0.0001f))
		{
			configPos = nPCTaskPos;
			Vector3 vector = mapData.WorldToLocal(nPCTaskPos);
			trans.SetAnchoredPosition(vector.x, vector.y);
		}
	}
}
