using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放修复效果", 0)]
[Category("世界/通用/表现")]
[Description("播放修复效果")]
public class PlayRepairEffectNode : WorldUpdatableFlowNode
{
	private enum EEffectStatus
	{
		None,
		Status1,
		Status2,
		End
	}

	public enum EPlayStatus
	{
		None,
		Status1
	}

	private ValueInput<List<int>> m_RepairEffect;

	private ValueInput<float> m_Status1Time;

	private ValueInput<float> m_Status2Time;

	private FlowOutput m_FlowOut1;

	private FlowOutput m_FlowOut2;

	private FlowOutput m_FaliOut;

	private List<int> m_RepairEffectObjList = new List<int>();

	private bool m_HasPlayedEffect;

	private EEffectStatus m_EffectStatus;

	private float m_CurrentTime;

	private Flow m_Flow;

	private ValueInput<int> m_PlayStatus;

	private FlowOutput m_CreateCallbackOut;

	protected override void RegisterPorts()
	{
		m_RepairEffect = AddValueInput<List<int>>("需要创建的特效");
		m_Status1Time = AddValueInput<float>("第一阶段表现时间");
		m_Status2Time = AddValueInput<float>("第二阶段表现时间");
		m_PlayStatus = AddValueInput<int>("播放类型");
		m_CreateCallbackOut = AddFlowOutput("加载成功回调");
		m_FlowOut1 = AddFlowOutput("第一阶段结束");
		m_FlowOut2 = AddFlowOutput("第二阶段结束");
		m_FaliOut = AddFlowOutput("失败");
		AddFlowInput("开始", OnInput);
	}

	private void OnInput(Flow f)
	{
		StopUpdateRunning();
		Clear();
		m_Flow = f;
		m_EffectStatus = EEffectStatus.Status1;
		if (!CreateRepairEffect())
		{
			Clear();
			m_FaliOut.Call(f);
		}
		else if (m_EffectStatus != EEffectStatus.None && m_EffectStatus != EEffectStatus.End)
		{
			StartUpdateRunning();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_EffectStatus != EEffectStatus.None && m_EffectStatus != EEffectStatus.End)
		{
			m_CurrentTime += deltaTime;
			if (m_EffectStatus == EEffectStatus.Status1 && m_CurrentTime >= m_Status1Time.value)
			{
				m_CurrentTime = 0f;
				m_EffectStatus = EEffectStatus.Status2;
				m_FlowOut1.Call(m_Flow);
			}
			else if (m_EffectStatus == EEffectStatus.Status2 && m_CurrentTime >= m_Status2Time.value)
			{
				StopUpdateRunning();
				Clear();
				m_EffectStatus = EEffectStatus.End;
				m_FlowOut2.Call(m_Flow);
			}
		}
	}

	private bool CreateRepairEffect()
	{
		List<int> list = m_RepairEffect?.value;
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != 0 && !m_RepairEffectObjList.Contains(list.get_Item(i)))
			{
				m_RepairEffectObjList.Add(list.get_Item(i));
			}
		}
		if (m_RepairEffectObjList.Count == 0)
		{
			return false;
		}
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		for (int j = 0; j < m_RepairEffectObjList.Count; j++)
		{
			int objId = m_RepairEffectObjList.get_Item(j);
			WorldEntity worldEntity = AzurWorld.WorldMapMgr.GetWorldMapUnit(objId)?.GetInstance<WorldEntity>();
			AzurWorld.service.map.MarkObjectActiveState(objId, isActive: true);
			if (worldEntity != null)
			{
				PlayRepairEffect(worldEntity);
			}
		}
		return true;
	}

	private void PlayRepairEffect(WorldEntity worldEntity)
	{
		if (worldEntity == null || m_EffectStatus == EEffectStatus.None || m_EffectStatus == EEffectStatus.End)
		{
			return;
		}
		bool flag = m_PlayStatus.value == 0;
		Transform transform = worldEntity.model?.GetTransform(flag ? "pre_building_bridge_smoke" : "building");
		if (!(transform == null))
		{
			transform.gameObject.SetActive(value: true);
			if (!flag)
			{
				transform.GetComponent<Animation>()?.Play("anim_elevator_building");
			}
			OnRefreshPlayerPos(transform);
			if (!m_HasPlayedEffect)
			{
				m_HasPlayedEffect = true;
				m_CreateCallbackOut.Call(m_Flow);
			}
		}
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		ulong unitId = args.GetUlong(0);
		int item = args.GetInt(1);
		if (args.GetBool(2) && m_RepairEffectObjList.Contains(item))
		{
			PlayRepairEffect(AzurWorld.worldUnitMgr.GetWorldUnit(unitId)?.GetInstance<WorldEntity>());
		}
	}

	protected override void OnStop()
	{
		Clear();
	}

	private void Clear()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		for (int i = 0; i < m_RepairEffectObjList.Count; i++)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_RepairEffectObjList.get_Item(i), isActive: false);
		}
		m_RepairEffectObjList.Clear();
		m_HasPlayedEffect = false;
		m_EffectStatus = EEffectStatus.None;
		m_CurrentTime = 0f;
	}

	private void OnRefreshPlayerPos(Transform root)
	{
		if (root == null)
		{
			return;
		}
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		AliveEntity aliveEntity = ((heroEntity == null || heroEntity.data.mountPetEntity == null || !heroEntity.data.mountPetEntity.IsValid() || !(heroEntity.data.mountPetEntity.entity is MountEntity mountEntity)) ? EntityManager.ControllingEntity?.GetEntity<AliveEntity>() : mountEntity);
		if (aliveEntity == null)
		{
			return;
		}
		float num = 9f;
		float num2 = 0.5f;
		Vector3 curPlayerPos = aliveEntity.transform.position;
		Vector3 vector = root.InverseTransformPoint(curPlayerPos);
		float num3 = (0f - 10.5f) / 2f - num2;
		float num4 = 10.5f / 2f + num2;
		float num5 = (0f - num) / 2f - num2;
		float num6 = num / 2f + num2;
		if (!(vector.x >= num3) || !(vector.x <= num4) || !(vector.z >= num5) || !(vector.z <= num6))
		{
			return;
		}
		Vector3 vector2 = new Vector3(Mathf.Clamp(vector.x, num3, num4), 0f, num6);
		Vector3 vector3 = new Vector3(num4, 0f, Mathf.Clamp(vector.z, num5, num6));
		Vector3 vector4 = new Vector3(Mathf.Clamp(vector.x, num3, num4), 0f, num5);
		Vector3 vector5 = new Vector3(num3, 0f, Mathf.Clamp(vector.z, num5, num6));
		float sqrMagnitude = (vector2 - vector).sqrMagnitude;
		float sqrMagnitude2 = (vector3 - vector).sqrMagnitude;
		float sqrMagnitude3 = (vector4 - vector).sqrMagnitude;
		float sqrMagnitude4 = (vector5 - vector).sqrMagnitude;
		List<(Vector3, float)> list = new List<(Vector3, float)>
		{
			(vector2, sqrMagnitude),
			(vector3, sqrMagnitude2),
			(vector4, sqrMagnitude3),
			(vector5, sqrMagnitude4)
		};
		list.Sort(((Vector3 point, float distSqr) a, (Vector3 point, float distSqr) b) => a.distSqr.CompareTo(b.distSqr));
		bool flag = false;
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			Vector3 item = list.get_Item(num7).Item1;
			Vector3 targetPos = root.TransformPoint(item);
			if (PhysicalUtility.CheckHitColliderIsValid(curPlayerPos, targetPos, out var hitPos, 5f))
			{
				aliveEntity.SetPosition(hitPos);
				flag = true;
				break;
			}
		}
	}
}
