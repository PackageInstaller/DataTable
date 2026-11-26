using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("创建or销毁 连线特效", 0)]
[Category("世界/通用/表现")]
[Description("创建or销毁 连线特效")]
public class CreateLineEffect : WorldFlowNode
{
	public enum ELineEffect
	{
		KiboCatch
	}

	private Dictionary<ELineEffect, string> m_MediaPackNames = new Dictionary<ELineEffect, string> { 
	{
		ELineEffect.KiboCatch,
		"pre_kiboSelect_line"
	} };

	[Name("特效", 0)]
	public ELineEffect effectType;

	[Name("创建or销毁", 0)]
	public bool show = true;

	[Name("起点Entity", 0)]
	private ValueInput<EntityHandle> startEntity;

	[Name("起点是主控", 0)]
	public BBParameter<bool> isStartEntityControlling = false;

	[Name("起点骨骼", 0)]
	public BBParameter<string> startEntityBone;

	[Name("起点偏移", 0)]
	public BBParameter<Vector3> startOffset;

	[Name("终点Entity", 0)]
	private ValueInput<EntityHandle> endEntity;

	[Name("终点是主控", 0)]
	public BBParameter<bool> isEndEntityControlling = true;

	[Name("终点骨骼", 0)]
	public BBParameter<string> endEntityBone;

	[Name("终点偏移", 0)]
	public BBParameter<Vector3> endOffset;

	[Name("中间点位置权重", 0)]
	public BBParameter<float> staticPointPosLerp = 0.5f;

	[Name("中间点高度", 0)]
	public BBParameter<float> staticPointPosY = 3f;

	private FlowOutput m_Out;

	private int? EffectId;

	private IEffect m_Effect;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", OnInput);
		AddFlowInput("摧毁", (Flow f) =>
		{
			DestoyEffect();
		});
		startEntity = AddValueInput<EntityHandle>("起点(挂载者)");
		endEntity = AddValueInput<EntityHandle>("终点");
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = startEntity.value;
		if (value != null && m_MediaPackNames.TryGetValue(effectType, out var value2))
		{
			if (show)
			{
				MediaPackOption option = default;
				option.Reset();
				option.packName = value2;
				option.entity = value;
				option.createCallback = OnEffectCreated;
				EffectId = MediaPackUtility.MediaPackPlay(option);
			}
			else
			{
				DestoyEffect();
			}
		}
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, OnStoryEnd);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryEnd, OnStoryEnd);
		m_Out.Call(f);
	}

	private void OnEffectCreated(IEffect effect)
	{
		m_Effect = effect;
		LineEffectGroup component = effect.gameObject.GetComponent<LineEffectGroup>();
		EntityHandle value = startEntity.value;
		AttachInfo info = new AttachInfo
		{
			Target = value.entity.transform.GetRawTransform(),
			PosOffset = startOffset.value,
			boneName = startEntityBone.value
		};
		component.SetstartPos(info, isStartEntityControlling.value);
		EntityHandle value2 = endEntity.value;
		AttachInfo info2 = new AttachInfo
		{
			Target = value2.entity.transform.GetRawTransform(),
			PosOffset = endOffset.value,
			boneName = endEntityBone.value
		};
		component.SetEndPos(info2, isEndEntityControlling.value);
		component.SetStaticPos(staticPointPosLerp.value, staticPointPosY.value);
	}

	private void DestoyEffect()
	{
		EntityHandle value = startEntity.value;
		if (EffectId.HasValue && value != null)
		{
			MediaPackUtility.MediaPackRemove(value, EffectId.Value);
			EffectId = null;
			m_Effect = null;
		}
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		if (m_Effect != null)
		{
			m_Effect.Agent.SetShow(show: false, EffectConst.Sign.StoryPlay);
		}
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		if (m_Effect != null)
		{
			m_Effect.Agent.SetShow(show: true, EffectConst.Sign.StoryPlay);
		}
	}

	protected override void OnStop()
	{
		DestoyEffect();
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, OnStoryEnd);
	}
}
