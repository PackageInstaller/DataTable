using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("石柱设置点亮状态", 0)]
[Category("世界/玩法")]
[Description("控制单个石柱点亮/熄灭")]
public class PlayablePillarSetStoneState : BasePlayableFlowNode
{
	private sealed class RendererPropertyBlockState
	{
		public int OwnerCount;

		public readonly bool HadPropertyBlock;

		public readonly MaterialPropertyBlock PropertyBlock;

		public RendererPropertyBlockState(bool hadPropertyBlock, MaterialPropertyBlock propertyBlock)
		{
			HadPropertyBlock = hadPropertyBlock;
			PropertyBlock = propertyBlock;
		}
	}

	[Name("石柱序号", 0)]
	[Description("从1开始，对应stone1/stone2/stone3/stone4顺序")]
	public BBParameter<int> stoneIndex = new BBParameter<int>(1);

	[Name("是否点亮", 0)]
	public BBParameter<bool> lit = new BBParameter<bool>(value: true);

	private static readonly Color LitColor = new Color(2.996f, 2.183f, 1.083f, 1f);

	private static readonly Color DarkColor = new Color(0.08f, 0.08f, 0.08f, 1f);

	private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");

	private const string PropertyBlockOwner = "PlayablePillarSetStoneState";

	private static readonly Dictionary<Renderer, RendererPropertyBlockState> OriginalRendererStates = new Dictionary<Renderer, RendererPropertyBlockState>();

	private FlowOutput m_Out;

	private readonly HashSet<Renderer> m_ModifiedRenderers = new HashSet<Renderer>();

	private MaterialPropertyBlock m_PropertyBlock;

	protected override bool listenPlayableStopEvent => true;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStop()
	{
		ClearRendererStates();
		base.OnStop();
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		ClearRendererStates();
	}

	private void OnInput(Flow flow)
	{
		SetStoneState(stoneIndex?.value ?? 0, lit?.value ?? false);
		m_Out?.Call(flow);
	}

	private void SetStoneState(int index, bool isLit)
	{
		if (index - 1 < 0)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("[石柱顺序解谜] 设置石柱状态失败，PlayableUnit为空", ELogModule.Playable);
			return;
		}
		string text = $"effect_{index}";
		if (!playableUnit.TryGetFirstPlayableObject(text, out var target) || target == null)
		{
			return;
		}
		target.SetVisible(visible: true, EEntityHideSource.PlayableRuntimeEdit);
		Renderer particleRenderer = GetParticleRenderer(target);
		if (!(particleRenderer == null))
		{
			SetRendererColor(particleRenderer, isLit ? LitColor : DarkColor);
			if (isLit)
			{
				PlayEffect(target);
			}
		}
	}

	private void SetRendererColor(Renderer renderer, Color color)
	{
		TrackRenderer(renderer);
		if (m_PropertyBlock == null)
		{
			m_PropertyBlock = new MaterialPropertyBlock();
		}
		m_PropertyBlock.Clear();
		renderer.AZGetPropertyBlock("PlayablePillarSetStoneState", m_PropertyBlock);
		m_PropertyBlock.SetColor(ColorPropertyId, color);
		renderer.AZSetPropertyBlock("PlayablePillarSetStoneState", m_PropertyBlock);
	}

	private void TrackRenderer(Renderer renderer)
	{
		if (!m_ModifiedRenderers.Add(renderer))
		{
			return;
		}
		if (!OriginalRendererStates.TryGetValue(renderer, out var value))
		{
			bool flag = renderer.HasPropertyBlock();
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			if (flag)
			{
				renderer.AZGetPropertyBlock("PlayablePillarSetStoneState", materialPropertyBlock);
			}
			value = new RendererPropertyBlockState(flag, materialPropertyBlock);
			OriginalRendererStates.Add(renderer, value);
		}
		value.OwnerCount++;
	}

	private static Renderer GetParticleRenderer(PlayableObjectBase obj)
	{
		if (!obj.TryGetWorldEntity(out var entityHandle) || !entityHandle.IsValid())
		{
			return null;
		}
		Transform transform = entityHandle.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			return null;
		}
		ParticleSystem componentInChildren = transform.GetComponentInChildren<ParticleSystem>(includeInactive: true);
		if (!(componentInChildren != null))
		{
			return null;
		}
		return componentInChildren.GetComponent<Renderer>();
	}

	private static void PlayEffect(PlayableObjectBase obj)
	{
		if (!obj.TryGetWorldEntity(out var entityHandle) || !entityHandle.IsValid())
		{
			return;
		}
		Transform transform = entityHandle.entity?.transform?.GetRawTransform();
		if (!(transform == null))
		{
			EffectControl componentInChildren = transform.GetComponentInChildren<EffectControl>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.playOnAwake = true;
				((IEffect)componentInChildren).Play();
			}
		}
	}

	private void ClearRendererStates()
	{
		foreach (Renderer modifiedRenderer in m_ModifiedRenderers)
		{
			if (!OriginalRendererStates.TryGetValue(modifiedRenderer, out var value))
			{
				continue;
			}
			value.OwnerCount--;
			if (value.OwnerCount <= 0)
			{
				if (modifiedRenderer != null)
				{
					modifiedRenderer.AZSetPropertyBlock("PlayablePillarSetStoneState", value.HadPropertyBlock ? value.PropertyBlock : null);
				}
				OriginalRendererStates.Remove(modifiedRenderer);
			}
		}
		m_ModifiedRenderers.Clear();
		m_PropertyBlock?.Clear();
	}
}
