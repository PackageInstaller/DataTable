using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("载具移动", 0)]
[Category("世界/通用")]
[Description("设置载具的移动位置和初始位置。移动速度")]
public class VehicleMoveNode : WorldUpdatableFlowNode
{
	private ValueInput<ulong> m_CreateId;

	private EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<Vector3> m_StartPos;

	private ValueInput<Vector3> m_EndPos;

	private ValueInput<float> m_Speed;

	private FlowOutput m_Output;

	private ValueInput<string> m_Audio1;

	private ValueInput<string> m_Audio2;

	private ValueInput<string> m_Audio3;

	private ValueInput<float> m_AudioTime;

	private float m_AudioRunningTime;

	private Flow m_Flow;

	private float m_CurrentTime;

	private bool m_IsPlaying;

	protected override void RegisterPorts()
	{
		m_CreateId = AddValueInput<ulong>("创建Id").SetDefaultAndSerializedValue(0uL);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_StartPos = AddValueInput<Vector3>("起始位置").SetDefaultAndSerializedValue(Vector3.zero);
		m_EndPos = AddValueInput<Vector3>("结束位置").SetDefaultAndSerializedValue(Vector3.zero);
		m_Speed = AddValueInput<float>("移动速度").SetDefaultAndSerializedValue(0f);
		m_Audio1 = AddValueInput<string>("启动声音");
		m_Audio2 = AddValueInput<string>("移动声音");
		m_Audio3 = AddValueInput<string>("结束声音");
		m_AudioTime = AddValueInput<float>("声音时间");
		m_Output = AddFlowOutput("Out");
		AddFlowInput("开始播放", OnPlayInput);
		AddFlowInput("设置位置", OnSetInput);
	}

	private void OnPlayInput(Flow f)
	{
		m_Flow = f;
		AliveEntity aliveEntity = GetEntity();
		if (aliveEntity != null)
		{
			m_CurrentTime = 0f;
			float num = MoveTime(m_StartPos.value, m_EndPos.value, m_Speed.value);
			m_AudioRunningTime = num - m_AudioTime.value * 2f;
			VehicleEventData vehicleEventData = ClassManager.Get<VehicleEventData>();
			vehicleEventData.vehicleEventType = VehicleEventData.EVehicleEventType.EPlay;
			vehicleEventData.startPos = m_StartPos.value;
			vehicleEventData.endPos = m_EndPos.value;
			vehicleEventData.speed = m_Speed.value;
			vehicleEventData.startAudioName = m_Audio1.value;
			vehicleEventData.runningAudioName = m_Audio2.value;
			vehicleEventData.endAudioName = m_Audio3.value;
			vehicleEventData.startAudioTime = m_AudioTime.value;
			vehicleEventData.runningAudioTime = m_AudioRunningTime;
			vehicleEventData.endCb = PlayEnd;
			m_IsPlaying = true;
			aliveEntity.Transmit(ETransmitType.SetVehicleData, vehicleEventData);
			ClassManager.Free(vehicleEventData);
			StartUpdateRunning();
			PlayAnimation();
		}
	}

	private float MoveTime(Vector3 star, Vector3 end, float speed)
	{
		return Vector3.Distance(star, end) / speed;
	}

	private void OnSetInput(Flow f)
	{
		AliveEntity aliveEntity = GetEntity();
		if (aliveEntity != null)
		{
			VehicleEventData vehicleEventData = ClassManager.Get<VehicleEventData>();
			vehicleEventData.vehicleEventType = VehicleEventData.EVehicleEventType.EInit;
			vehicleEventData.startPos = m_StartPos.value;
			vehicleEventData.endPos = m_EndPos.value;
			vehicleEventData.speed = m_Speed.value;
			aliveEntity.Transmit(ETransmitType.SetVehicleData, vehicleEventData);
			ClassManager.Free(vehicleEventData);
			m_Output.Call(m_Flow);
		}
	}

	private AliveEntity GetEntity()
	{
		if (m_CreateId == null || m_CreateId.value == 0L)
		{
			if (m_EntityInput == null || m_EntityInput.value == null)
			{
				return null;
			}
			if (m_EntityInput.value.entity is AliveEntity result)
			{
				return result;
			}
		}
		return AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value)?.GetInstance<WorldEntity>();
	}

	private void PlayEnd()
	{
		StopAnimation();
		StopUpdateRunning();
		m_IsPlaying = false;
		m_Output.Call(m_Flow);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsPlaying)
		{
			StopUpdateRunning();
			m_Output.Call(m_Flow);
		}
	}

	private void PlayAnimation()
	{
		AliveEntity aliveEntity = GetEntity();
		if (aliveEntity != null)
		{
			Animation animation = aliveEntity.model.Get<Animation>();
			if (!(animation == null))
			{
				animation.Play("anim_elevator_01_Move");
			}
		}
	}

	private void StopAnimation()
	{
		AliveEntity aliveEntity = GetEntity();
		if (aliveEntity != null)
		{
			Animation animation = aliveEntity.model.Get<Animation>();
			if (!(animation == null))
			{
				animation.Stop();
			}
		}
	}
}
