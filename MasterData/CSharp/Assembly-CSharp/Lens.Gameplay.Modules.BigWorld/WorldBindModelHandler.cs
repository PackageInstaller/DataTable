using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldBindModelHandler : BaseBindModelHandler
{
	private IModel m_Model;

	private Animator m_ModelAnimator;

	private bool m_NeedFollowAnimation;

	private string m_SlotPath;

	private string m_ModelPath;

	protected bool m_HaveListenAnimationChange;

	protected WeaponDissolveControl m_WeaponDissolveControl;

	protected bool m_HaveStartWeaponDissolve;

	private int m_HiddenLayer;

	private int m_VisibleLayer;

	private int m_DefaultLayer;

	private List<Renderer> m_BindRenderers = new List<Renderer>();

	private List<Renderer> m_Renderers;

	private ShadowBevAgent m_ShadowBev;

	private List<CharacterShadowFeature.RenderUnit> m_ShadowRenderUnits;

	private bool m_SkipShadow;

	private CancellationTokenSource m_CancellationTokenSource;

	private Action<int, StateNotifyType, string> m_OnAnimationStateChange;

	public override bool IsDisappearEnd
	{
		get
		{
			if (m_HaveStartWeaponDissolve && (bool)m_WeaponDissolveControl && (bool)m_WeaponDissolveControl.animator)
			{
				return !m_WeaponDissolveControl.animator.isPlaying;
			}
			return true;
		}
	}

	public override void OnReset()
	{
		RemoveStateChangeListener();
		UnregisterDynamicRenderers();
		UnregisterShadow();
		if (m_Renderers != null)
		{
			AzurCollectionPool<List<Renderer>, Renderer>.Release(m_Renderers);
			m_Renderers = null;
		}
		if (m_Model != null)
		{
			m_Model.SetLayer(m_DefaultLayer);
			ModelManager.Free(m_Model);
		}
		CancelLoad();
		m_Model = null;
		m_ModelAnimator = null;
		m_WeaponDissolveControl = null;
		m_HaveStartWeaponDissolve = false;
		base.OnReset();
	}

	public override void StartDisappear(float disappearTime)
	{
		base.StartDisappear(disappearTime);
		if ((bool)m_WeaponDissolveControl)
		{
			m_HaveStartWeaponDissolve = true;
			m_WeaponDissolveControl.StartToDisappear();
		}
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		RefreshShow();
	}

	public override void Pause()
	{
		base.Pause();
		if ((bool)m_ModelAnimator)
		{
			m_ModelAnimator.speed = 0f;
		}
	}

	public override void Resume()
	{
		base.Resume();
		if ((bool)m_ModelAnimator)
		{
			m_ModelAnimator.speed = 1f;
		}
	}

	public void Bind(string modelPath, string slotPath, bool followAnimation)
	{
		if (m_OnAnimationStateChange == null)
		{
			m_OnAnimationStateChange = OnAnimationStateChange;
		}
		m_HiddenLayer = Macro.hiddenLayer;
		m_SkipShadow = AppConfigManager.IsMobilePlatform && m_EntityHandle.GetEntity<NpcEntity>() != null;
		m_ModelPath = modelPath;
		m_SlotPath = slotPath;
		m_NeedFollowAnimation = followAnimation;
		if (ModelManager.IsLoaded(m_ModelPath))
		{
			OnModelLoaded();
		}
		else
		{
			ModelManager.StoreOne(m_EntityHandle, m_ModelPath.GetHashCode(), 1, m_ModelPath, OnModelLoaded);
		}
	}

	protected void AddAnimationChangeListener()
	{
		if (!m_HaveListenAnimationChange)
		{
			m_HaveListenAnimationChange = true;
			m_EntityHandle.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(m_OnAnimationStateChange);
		}
	}

	protected void RemoveStateChangeListener()
	{
		if (m_HaveListenAnimationChange)
		{
			m_HaveListenAnimationChange = false;
			m_EntityHandle.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(m_OnAnimationStateChange);
		}
	}

	private Transform GetBindParent()
	{
		return m_EntityHandle.GetEntity<AliveEntity>().model.GetTransform(m_SlotPath);
	}

	private void RefreshShow()
	{
		if (m_Model != null)
		{
			m_Model.SetLayer(IsActive ? m_VisibleLayer : m_HiddenLayer);
		}
	}

	private void RegisterRenderers()
	{
		if (m_Model != null)
		{
			if (m_Renderers == null)
			{
				m_Renderers = AzurCollectionPool<List<Renderer>, Renderer>.Get();
			}
			else
			{
				m_Renderers.Clear();
			}
			m_Model.gameObject.GetComponentsInChildren(includeInactive: true, m_Renderers);
			RegisterDynamicRenderers(m_Renderers);
			RegisterShadow(m_Renderers);
		}
	}

	private void RegisterDynamicRenderers(List<Renderer> renderers)
	{
		RenderBevAgent hostRenderBev = GetHostRenderBev();
		if (hostRenderBev == null || m_Model == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			if (!(renderer == null))
			{
				renderer.AZCancelFade(ERenderLayer.RenderSystem);
				m_BindRenderers.Add(renderer);
				hostRenderBev.AddDynamicRenderer(renderer);
			}
		}
	}

	private void UnregisterDynamicRenderers()
	{
		if (m_BindRenderers.Count == 0)
		{
			return;
		}
		RenderBevAgent hostRenderBev = GetHostRenderBev();
		if (hostRenderBev != null)
		{
			for (int i = 0; i < m_BindRenderers.Count; i++)
			{
				if ((bool)m_BindRenderers.get_Item(i))
				{
					m_BindRenderers.get_Item(i).AZCancelFade(ERenderLayer.RenderSystem);
					hostRenderBev.RemoveDynamicRenderer(m_BindRenderers.get_Item(i));
				}
			}
		}
		m_BindRenderers.Clear();
	}

	private RenderBevAgent GetHostRenderBev()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.avatarBehaviour == null)
		{
			return null;
		}
		return entity.avatarBehaviour.renderBev;
	}

	private ShadowBevAgent GetHostShadowBev()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.avatarBehaviour == null)
		{
			return null;
		}
		return entity.avatarBehaviour.shadowBev;
	}

	private void RegisterShadow(List<Renderer> renderers)
	{
		if (m_SkipShadow || m_Model == null)
		{
			return;
		}
		m_ShadowBev = GetHostShadowBev();
		if (m_ShadowBev != null)
		{
			if (m_ShadowRenderUnits == null)
			{
				m_ShadowRenderUnits = AzurCollectionPool<List<CharacterShadowFeature.RenderUnit>, CharacterShadowFeature.RenderUnit>.Get();
			}
			else
			{
				m_ShadowRenderUnits.Clear();
			}
			for (int i = 0; i < renderers.Count; i++)
			{
				ShadowBevAgent.IngestRenderUnit(renderers.get_Item(i), m_ShadowRenderUnits);
			}
			if (m_ShadowRenderUnits.Count > 0)
			{
				m_ShadowBev.RefreshRenderUnits(m_ShadowRenderUnits);
			}
		}
	}

	private void UnregisterShadow()
	{
		if (m_ShadowBev != null && m_ShadowRenderUnits != null)
		{
			m_ShadowBev.RemoveRenderUnits(m_ShadowRenderUnits);
		}
		if (m_ShadowRenderUnits != null)
		{
			AzurCollectionPool<List<CharacterShadowFeature.RenderUnit>, CharacterShadowFeature.RenderUnit>.Release(m_ShadowRenderUnits);
			m_ShadowRenderUnits = null;
		}
		m_ShadowBev = null;
	}

	private void OnModelLoaded()
	{
		UniTask.Void(async () =>
		{
			if (m_EntityHandle != null && m_Model == null)
			{
				CancelLoad();
				m_CancellationTokenSource = new CancellationTokenSource();
				m_Model = await ModelManager.Get(m_ModelPath.GetHashCode(), GetBindParent(), Vector3.zero, Quaternion.identity, autoActive: true, m_CancellationTokenSource.Token);
				if (m_Model == null)
				{
					MJLog.LogError("{0} 未加载到模型 {1}", m_EntityHandle.entity, m_ModelPath);
				}
				else
				{
					m_Model.transform.localScale = Vector3.one;
					m_DefaultLayer = m_Model.gameObject.layer;
					m_VisibleLayer = LayerMask.NameToLayer("Character");
					RefreshShow();
					RegisterRenderers();
					m_WeaponDissolveControl = m_Model.Get<WeaponDissolveControl>();
					if ((bool)m_WeaponDissolveControl)
					{
						m_WeaponDissolveControl.StartToAppear();
					}
					if (m_NeedFollowAnimation)
					{
						m_ModelAnimator = m_Model.Get<Animator>();
						if (!m_ModelAnimator)
						{
							MJLog.LogError("{0} 的模型 {1} 不存在Animator", m_EntityHandle.entity, m_ModelPath);
						}
						else
						{
							string currentStateName = m_EntityHandle.GetEntity<AliveEntity>().data.animator.GetCurrentStateName(0);
							PlayAnimation(currentStateName);
							AddAnimationChangeListener();
						}
					}
				}
			}
		});
	}

	private void OnAnimationStateChange(int layer, StateNotifyType type, string stateName)
	{
		if (layer == 0 && (bool)m_ModelAnimator && type == StateNotifyType.Enter)
		{
			PlayAnimation(stateName);
		}
	}

	private bool HasState(string stateName)
	{
		int stateID = Animator.StringToHash(stateName);
		return m_ModelAnimator.HasState(0, stateID);
	}

	private void PlayAnimation(string stateName)
	{
		if (!(m_ModelAnimator == null) && HasState(stateName))
		{
			m_ModelAnimator.PlayInFixedTime(stateName, -1, 0f);
		}
	}

	private void CancelLoad()
	{
		m_CancellationTokenSource?.Cancel();
		m_CancellationTokenSource?.Dispose();
		m_CancellationTokenSource = null;
	}
}
