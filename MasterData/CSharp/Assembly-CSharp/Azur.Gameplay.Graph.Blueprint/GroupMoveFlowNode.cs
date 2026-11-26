using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("组移动", 0)]
[Category("世界/随机事件")]
[Description("控制整组移动")]
public class GroupMoveFlowNode : WorldFlowNode
{
	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	[Name("移动目标", 0)]
	public ValueInput<Vector3> m_TargetPos;

	[Name("检测到达目标点的阈值", 0)]
	public BBParameter<float> m_Precision = 2f;

	[Name("空中移动", 0)]
	public BBParameter<bool> m_IsAirMove = false;

	[Name("阵形是否考虑高度", 0)]
	public BBParameter<bool> m_IsHeightConsideredInFormation = true;

	[Name("仅陆地", 0)]
	public BBParameter<bool> m_IsGroundOnly = false;

	[Name("仅水域", 0)]
	public BBParameter<bool> m_IsWaterSurfaceOnly = false;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> m_MoveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> m_MoveSpeed;

	[Name("移动速度加速度", 0)]
	public BBParameter<float> m_SpeedAcceleration = 0f;

	[Name("转向方式", 0)]
	public ESteeringTureMode m_TurnMode = ESteeringTureMode.ModVelSeparated;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> m_AngularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> m_DirChangeSlerpTime = 0f;

	[Name("等待动画", 0)]
	public BBParameter<string> m_WaitAnimName;

	[Name("是否开始前需要清除历史", 0)]
	public BBParameter<bool> m_NeedClearHistory = false;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	private Flow m_Flow;

	private int m_EcologyId;

	private Dictionary<int, List<Vector3>> m_LastMovePointDataDict = new Dictionary<int, List<Vector3>>();

	private List<int> m_OrderedMemberIndices;

	private int m_GroupId;

	private List<int> orderedMemberIndices
	{
		get
		{
			if (m_OrderedMemberIndices == null)
			{
				m_OrderedMemberIndices = DetermineMemberIndexOrder(m_GroupId);
			}
			return m_OrderedMemberIndices;
		}
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("开始", OnStartMove);
		AddFlowInput("打断", OnStopMove);
		m_SuccessOutput = AddFlowOutput("结束");
		m_FailOutput = AddFlowOutput("打断");
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
		m_TargetPos = AddValueInput<Vector3>("目标坐标");
	}

	private List<int> DetermineMemberIndexOrder(int groupId)
	{
		List<int> list = new List<int>();
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(groupId);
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
					distanceSqrList.Add((monsterEntity.entity.transform.position - m_TargetPos.value).sqrMagnitude);
					num++;
				}
			}
		}
		list.Sort((int a, int b) => distanceSqrList.get_Item(a).CompareTo(distanceSqrList.get_Item(b)));
		AzurCollectionPool<List<float>, float>.Release(distanceSqrList);
		return list;
	}

	protected void OnStartMove(Flow flow)
	{
		if (m_EcologyId != 0)
		{
			return;
		}
		if (m_EntityIdList.value.Count == 0)
		{
			m_FailOutput.Call(flow);
			return;
		}
		int num = m_EntityIdList.value.get_Item(0);
		EntityHandle entityHandle = EntityManager.GetEntity(num);
		if (entityHandle == null || entityHandle.entity == null)
		{
			MJLog.LogError(StringTool.Format("找不到对应Entity。{0}", num));
			m_FailOutput.Call(flow);
			return;
		}
		if (!(entityHandle.entity is MonsterEntity monsterEntity))
		{
			MJLog.LogError(StringTool.Format("找不到对应Entity。{0}", num));
			m_FailOutput.Call(flow);
			return;
		}
		if (m_NeedClearHistory.value)
		{
			m_LastMovePointDataDict.Clear();
			m_OrderedMemberIndices = null;
		}
		EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
		if (belongGroup == null)
		{
			MJLog.LogError(StringTool.Format("找不到对应Group。{0}", num));
			m_FailOutput.Call(flow);
			return;
		}
		for (int i = 0; i < belongGroup.MaxEnemyCount; i++)
		{
			int entityIDByEnemyIndex = belongGroup.GetEntityIDByEnemyIndex(i);
			if (entityIDByEnemyIndex > 0)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(entityIDByEnemyIndex);
				if (entityHandle2 != null && entityHandle2.entity != null && (entityHandle2.entity.data.gameplayTagContainer.HasTag("Monster.LosePatience") || entityHandle2.entity.data.gameplayTagContainer.HasTag("Monster.BackHome")))
				{
					m_FailOutput.Call(flow);
					return;
				}
			}
		}
		m_GroupId = monsterEntity.data.BelongUnit.ObjID;
		m_Flow = flow;
		string waitAnimName = string.Empty;
		if (m_WaitAnimName != null && m_WaitAnimName.value != null)
		{
			waitAnimName = m_WaitAnimName.value;
		}
		EcologyGroupMoveData ecologyGroupMoveData = ClassManager.Get<EcologyGroupMoveData>();
		ecologyGroupMoveData.SetGroupId(m_GroupId);
		ecologyGroupMoveData.SetTargetPos(m_TargetPos.value);
		ecologyGroupMoveData.SetPrecision(m_Precision.value);
		ecologyGroupMoveData.SetOrderedMemberIndices(orderedMemberIndices);
		ecologyGroupMoveData.SetAirMoveParams(m_IsAirMove.value, m_IsHeightConsideredInFormation.value);
		ecologyGroupMoveData.SetGroundWaterConstraints(!m_IsGroundOnly.value && m_IsWaterSurfaceOnly.value, m_IsGroundOnly.value && !m_IsWaterSurfaceOnly.value);
		ecologyGroupMoveData.SetTurnParams(m_TurnMode, m_AngularVelocity.value, m_DirChangeSlerpTime.value);
		ecologyGroupMoveData.SetFinishCallback(OnFinishCallBack);
		ecologyGroupMoveData.SetMoveSpeed(m_MoveSpeedType.value, m_MoveSpeed.value, m_SpeedAcceleration.value);
		ecologyGroupMoveData.SetWaitAnimName(waitAnimName);
		ecologyGroupMoveData.SetMoveType(EGroupMoveType.Snake);
		foreach (KeyValuePair<int, List<Vector3>> item in m_LastMovePointDataDict)
		{
			ecologyGroupMoveData.SetMovePointDataDict(item.Key, item.Value);
		}
		AzurWorld.EcologyMgr.StartEcology(ecologyGroupMoveData, out m_EcologyId);
		ClassManager.Free(ecologyGroupMoveData);
	}

	private void OnFinishCallBack(bool isSuccess, Dictionary<int, List<Vector3>> movePosition)
	{
		m_LastMovePointDataDict.Clear();
		if (movePosition != null)
		{
			foreach (KeyValuePair<int, List<Vector3>> item in movePosition)
			{
				List<Vector3> list = new List<Vector3>();
				list.AddRange(item.Value);
				m_LastMovePointDataDict.Add(item.Key, list);
			}
		}
		AzurWorld.EcologyMgr.StopEcology(EcologyActionType.GroupMove, m_EcologyId);
		m_EcologyId = 0;
		if (isSuccess)
		{
			m_SuccessOutput.Call(m_Flow);
		}
		else
		{
			m_FailOutput.Call(m_Flow);
		}
	}

	private void OnStopMove(Flow flow)
	{
		StopGroupMove();
		m_FailOutput.Call(flow);
	}

	protected override void OnStop()
	{
		StopGroupMove();
	}

	private void StopGroupMove()
	{
		if (m_EcologyId != 0)
		{
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.GroupMove, m_EcologyId);
			m_EcologyId = 0;
			m_LastMovePointDataDict.Clear();
			m_OrderedMemberIndices = null;
		}
	}
}
