using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Framework.Avatar;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class OutlineRenderEffect : IClass
{
	private const int rendering_layer_mask_outline = 2;

	private IModel m_model;

	private HashSet<SkinnedMeshRenderer> m_outlinedRenderers = new HashSet<SkinnedMeshRenderer>();

	private bool m_isOutlineActive;

	private bool m_isDead;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(IModel model)
	{
		m_model = model;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
	}

	public void OnModelChange()
	{
		RefreshOutline();
	}

	private void OnExitBattle(EWorldEvent id, VarList args)
	{
		RemoveOutline();
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		AddOutline();
	}

	private void AddOutline()
	{
		if (m_isDead)
		{
			return;
		}
		OpenOccludeOutlineRenderFeature();
		foreach (SkinnedMeshRenderer avatarRenderer in m_model.agentProxy.Get<RenderBevAgent>().avatarRenderers)
		{
			if ((avatarRenderer.renderingLayerMask & 2) == 0)
			{
				avatarRenderer.renderingLayerMask |= 2u;
			}
			m_outlinedRenderers.Add(avatarRenderer);
		}
		m_isOutlineActive = true;
	}

	private void OpenOccludeOutlineRenderFeature()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) && !OccludeOutlineRenderFeature.enable)
		{
			OccludeOutlineRenderFeature.enable = true;
			OccludeOutlineRenderFeature instance = OccludeOutlineRenderFeature.instance;
			if (instance != null)
			{
				MyVector4 battleOccludeOutlineColor = BattleConfigManager.Data.battleOccludeOutlineColor;
				float battleOccludeOutlineWidth = BattleConfigManager.Data.battleOccludeOutlineWidth;
				instance.blurOutlinePass.ModifyColor(new Color(battleOccludeOutlineColor.x, battleOccludeOutlineColor.y, battleOccludeOutlineColor.z, battleOccludeOutlineColor.w));
				instance.blurOutlinePass.ModifyWidth(battleOccludeOutlineWidth);
			}
		}
	}

	private void CloseOccludeOutlineRenderFeature()
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer) && OccludeOutlineRenderFeature.enable)
		{
			OccludeOutlineRenderFeature.enable = false;
		}
	}

	public void Close()
	{
		if (OccludeOutlineRenderFeature.enable)
		{
			OccludeOutlineRenderFeature.enable = false;
		}
	}

	public void RefreshOutline()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			AddOutline();
		}
		else
		{
			RemoveOutline();
		}
	}

	public void RemoveOutline()
	{
		if (!m_isOutlineActive)
		{
			return;
		}
		CloseOccludeOutlineRenderFeature();
		foreach (SkinnedMeshRenderer outlinedRenderer in m_outlinedRenderers)
		{
			if (outlinedRenderer != null && (outlinedRenderer.renderingLayerMask & 2) != 0)
			{
				outlinedRenderer.renderingLayerMask = (uint)(outlinedRenderer.renderingLayerMask & -3);
			}
		}
		m_outlinedRenderers.Clear();
		m_isOutlineActive = false;
	}

	public void OnEntityDead()
	{
		RemoveOutline();
		m_isDead = true;
	}

	public void OnReset()
	{
		RemoveOutline();
		m_isOutlineActive = false;
		m_isDead = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
	}
}
