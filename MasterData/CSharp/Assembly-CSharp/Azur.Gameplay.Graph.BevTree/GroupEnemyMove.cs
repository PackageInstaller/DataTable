using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("组移动", 0)]
[Description("怪物组移动到目标点，假设怪物组不全不跑此节点")]
public class GroupEnemyMove : EntityUpdateBaseAction
{
	public BBParameter<Vector3> targetPos;

	public BBParameter<int> groupId;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 2f;

	[Name("空中移动", 0)]
	public BBParameter<bool> isAirMove = false;

	[Name("阵形是否考虑高度", 0)]
	[ShowIf("maybeAirMove", 1, false)]
	public BBParameter<bool> isHeightConsideredInFormation = true;

	[Name("仅陆地", 0)]
	[ShowIf("maybeNonAirMove", 1, false)]
	public BBParameter<bool> isGroundOnly = false;

	[Name("仅水域", 0)]
	[ShowIf("maybeNonAirMove", 1, false)]
	public BBParameter<bool> isWaterSurfaceOnly = false;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> speed = 0f;

	[Name("移动速度加速度", 0)]
	public BBParameter<float> speedAcceleration = 0f;

	[Name("转向方式", 0)]
	public ESteeringTureMode turnMode = ESteeringTureMode.ModVelSeparated;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	public BBParameter<string> waitAnimName;

	[Name("是否开始前需要清除历史", 0)]
	public BBParameter<bool> needClearHistory = false;

	private int _ecologyId;

	private Dictionary<int, List<Vector3>> m_lastMovePointDataDict = new Dictionary<int, List<Vector3>>();

	private List<int> m_OrderedMemberIndices;

	protected override string info => $"组移动 [{groupId}]";

	private List<int> orderedMemberIndices
	{
		get
		{
			if (m_OrderedMemberIndices == null)
			{
				m_OrderedMemberIndices = DetermineMemberIndexOrder();
			}
			return m_OrderedMemberIndices;
		}
	}

	private List<int> DetermineMemberIndexOrder()
	{
		List<int> list = new List<int>();
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(groupId.value);
		if (worldMapUnit == null || worldMapUnit.Group == null)
		{
			return list;
		}
		List<float> distanceSqrList = AzurCollectionPool<List<float>, float>.Get();
		int num = 0;
		for (int i = 0; i < worldMapUnit.Group.MaxEnemyCount; i++)
		{
			int entityIDByEnemyIndex = worldMapUnit.Group.GetEntityIDByEnemyIndex(i);
			if (entityIDByEnemyIndex > 0)
			{
				EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityIDByEnemyIndex);
				if (monsterEntity != null && monsterEntity.IsValid())
				{
					list.Add(num);
					distanceSqrList.Add((monsterEntity.entity.transform.position - targetPos.value).sqrMagnitude);
					num++;
				}
			}
		}
		list.Sort((int a, int b) => distanceSqrList.get_Item(a).CompareTo(distanceSqrList.get_Item(b)));
		AzurCollectionPool<List<float>, float>.Release(distanceSqrList);
		return list;
	}

	protected override EStartStatus OnStart()
	{
		if (_ecologyId != 0)
		{
			return EStartStatus.Running;
		}
		if (needClearHistory.value)
		{
			m_lastMovePointDataDict.Clear();
			m_OrderedMemberIndices = null;
		}
		string text = string.Empty;
		if (waitAnimName != null && waitAnimName.value != null)
		{
			text = waitAnimName.value;
		}
		EcologyGroupMoveData ecologyGroupMoveData = ClassManager.Get<EcologyGroupMoveData>();
		ecologyGroupMoveData.SetGroupId(groupId.value);
		ecologyGroupMoveData.SetTargetPos(targetPos.value);
		ecologyGroupMoveData.SetPrecision(precision);
		ecologyGroupMoveData.SetOrderedMemberIndices(orderedMemberIndices);
		ecologyGroupMoveData.SetAirMoveParams(isAirMove.value, isHeightConsideredInFormation.value);
		ecologyGroupMoveData.SetGroundWaterConstraints(!isGroundOnly.value && isWaterSurfaceOnly.value, isGroundOnly.value && !isWaterSurfaceOnly.value);
		ecologyGroupMoveData.SetTurnParams(turnMode, angularVelocity.value, dirChangeSlerpTime.value);
		ecologyGroupMoveData.SetFinishCallback(OnFinishCallBack);
		ecologyGroupMoveData.SetMoveSpeed(moveSpeedType.value, speed.value, speedAcceleration.value);
		ecologyGroupMoveData.SetWaitAnimName(text);
		ecologyGroupMoveData.SetMoveType(EGroupMoveType.Snake);
		foreach (KeyValuePair<int, List<Vector3>> item in m_lastMovePointDataDict)
		{
			ecologyGroupMoveData.SetMovePointDataDict(item.Key, item.Value);
		}
		AzurWorld.EcologyMgr.StartEcology(ecologyGroupMoveData, out _ecologyId);
		ClassManager.Free(ecologyGroupMoveData);
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (_ecologyId != 0)
		{
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.GroupMove, _ecologyId);
			_ecologyId = 0;
		}
	}

	private void OnFinishCallBack(bool isSuccess, Dictionary<int, List<Vector3>> movePosition)
	{
		m_lastMovePointDataDict.Clear();
		if (movePosition != null)
		{
			foreach (KeyValuePair<int, List<Vector3>> item in movePosition)
			{
				List<Vector3> list = new List<Vector3>();
				list.AddRange(item.Value);
				m_lastMovePointDataDict.Add(item.Key, list);
			}
		}
		OnEndPlay(isSuccess);
	}
}
