using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("移动到指定位置(带状态转换)", 0)]
[Description("移动时会根据目标状态自动做状态转换")]
public class WorldPathMoveAction : EntityUpdateBaseAction
{
	[Name("目标位置", 0)]
	public BBParameter<Vector3> targetPosition;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 0.7f;

	[Name("移动上限时间(大于0生效)", 0)]
	public float limitTime;

	[Name("如果卡住(移动距离不超过1)超过此时间，自动结束", 0)]
	public float stuckMaxTime = 5f;

	[Name("卡住超时处理方式", 0)]
	public EStuckProcess stuckProcess;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	[Name("目标移动类型", 0)]
	public ControlProperty.EMoveType targetMoveType = ControlProperty.EMoveType.Ground;

	[Name("使用默认移动类型", 0)]
	public bool useDefaultMoveType;

	private SerialProcess m_Process;

	protected override EStartStatus OnStart()
	{
		int entityId = entity.entity.data.entityId;
		RecycleProcess();
		SerialProcess process = SerialProcess.GetProcess(null);
		ControlProperty.EMoveType defaultMoveType = targetMoveType;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (useDefaultMoveType)
		{
			defaultMoveType = aliveEntity.data.controlProperty.defaultMoveType;
		}
		bool num = defaultMoveType == ControlProperty.EMoveType.Air && aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air;
		bool flag = defaultMoveType != ControlProperty.EMoveType.Air && aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air;
		if (num)
		{
			process.AddProcess(EntityTakeOffProcess.GetProcess(entityId));
		}
		process.AddProcess(WorldPathMoveProcess.GetProcess(entityId, targetPosition.value, flag, precision, moveSpeedType.value, moveSpeed.value, limitTime, stuckMaxTime, stuckProcess, dirChangeSlerpTime.value));
		if (flag)
		{
			process.AddProcess(EntityLandOnProcess.GetProcess(entityId, targetPosition.value));
		}
		m_Process = process;
		m_Process.Start();
		return base.OnStart();
	}

	protected override bool OnPlay()
	{
		if (m_Process != null)
		{
			if (m_Process.State == EProcessState.Running)
			{
				m_Process.Update(deltaTime);
			}
			if (m_Process.State == EProcessState.End)
			{
				EndAction();
			}
			return true;
		}
		return false;
	}

	protected override void OnEnd(bool interrupted)
	{
		RecycleProcess();
		base.OnEnd(interrupted);
	}

	private void RecycleProcess()
	{
		if (m_Process != null)
		{
			ClassManager.Free(m_Process);
			m_Process = null;
		}
	}
}
