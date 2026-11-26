using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity附上特效", 0)]
[Category("世界/通用")]
[Description("Entity附上特效(默认灵体效果)")]
public class AttachSpiritEffectNode : WorldFlowNode
{
	private EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<string> m_EffectPath;

	private ValueInput<Vector3> m_Offset;

	private ValueInput<Vector3> m_Euler;

	private ValueInput<bool> m_IgnoreEntityVisible;

	private ValueInput<int> m_StartFrame;

	private const string C_DEFAULT_EFFECT_PATH = "Effect/Common/pre_common_ghostfade_01.prefab";

	public EEffectBindType m_EffectBindType = EEffectBindType.Local;

	private EffectPool.EffectHandleRef m_EffectHandleRef = EffectPool.EffectHandleRef.s_null;

	protected override void RegisterPorts()
	{
		AddFlowInput("Attach", AttachEffect);
		AddFlowInput("Detach", DetachEffect);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_EffectPath = AddValueInput<string>("特效路径");
		m_Offset = AddValueInput<Vector3>("Offset").SetDefaultAndSerializedValue(Vector3.zero);
		m_Euler = AddValueInput<Vector3>("Euler").SetDefaultAndSerializedValue(Vector3.zero);
		m_IgnoreEntityVisible = AddValueInput<bool>("无视Entity显隐").SetDefaultAndSerializedValue(v: false);
		m_StartFrame = AddValueInput<int>("开始帧数");
	}

	private void AttachEffect(Flow f)
	{
		if ((!m_EffectHandleRef.IsValid() || !m_EffectHandleRef.effectHandle.isUsing) && GetTargetEntity(out var targetEntity))
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
			effectTransmitArgs.bindType = m_EffectBindType;
			effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
			effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
			effectTransmitArgs.path = GetEffectPath();
			effectTransmitArgs.duration = -1;
			effectTransmitArgs.scale = Vector3.one;
			effectTransmitArgs.offset = m_Offset.value;
			effectTransmitArgs.euler = m_Euler.value;
			effectTransmitArgs.startFrame = m_StartFrame.value;
			effectTransmitArgs.ignoreEntityVisible = m_IgnoreEntityVisible.value;
			targetEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			m_EffectHandleRef = effectTransmitArgs.effectHandleRef;
			ClassManager.Free(effectTransmitArgs);
		}
	}

	private void DetachEffect(Flow f)
	{
		if (GetTargetEntity(out var targetEntity) && m_EffectHandleRef.IsValid())
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = m_EffectHandleRef.handleIndex;
			targetEntity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
			ClassManager.Free(effectTransmitArgs);
			m_EffectHandleRef = EffectPool.EffectHandleRef.s_null;
		}
	}

	private bool GetTargetEntity(out AliveEntity targetEntity)
	{
		targetEntity = null;
		if (m_EntityInput == null)
		{
			targetEntity = entity?.GetEntity<AliveEntity>();
		}
		else
		{
			targetEntity = m_EntityInput.value?.GetEntity<AliveEntity>();
		}
		return targetEntity != null;
	}

	private string GetEffectPath()
	{
		if (m_EffectPath != null && !string.IsNullOrEmpty(m_EffectPath.value))
		{
			return m_EffectPath.value;
		}
		return "Effect/Common/pre_common_ghostfade_01.prefab";
	}
}
