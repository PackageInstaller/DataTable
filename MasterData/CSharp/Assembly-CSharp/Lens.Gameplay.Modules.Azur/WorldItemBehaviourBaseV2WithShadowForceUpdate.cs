using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemBehaviourBaseV2WithShadowForceUpdate<TPerformance> : WorldItemBehaviourBaseV2<TPerformance> where TPerformance : WorldItemPerformanceBase
{
	private bool m_IsEngineShadowForceUpdateEnabled;

	private List<MeshRenderer> m_ShadowForceUpdateRenderers;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		TryDisableEngineShadowForceUpdate();
		base.Init(dataAggregate);
		if (CheckEnableCondition())
		{
			CacheShadowForceUpdateRenderers();
		}
	}

	public override void Dispose()
	{
		TryDisableEngineShadowForceUpdate();
		base.Dispose();
	}

	protected virtual void OnDestroy()
	{
		TryDisableEngineShadowForceUpdate();
		m_ShadowForceUpdateRenderers?.Clear();
		m_ShadowForceUpdateRenderers = null;
	}

	private void CacheShadowForceUpdateRenderers()
	{
		if (m_ShadowForceUpdateRenderers == null)
		{
			m_ShadowForceUpdateRenderers = new List<MeshRenderer>();
			GetComponentsInChildren(includeInactive: true, m_ShadowForceUpdateRenderers);
		}
	}

	protected virtual bool CheckEnableCondition()
	{
		return true;
	}

	protected void TryEnableEngineShadowForceUpdate()
	{
		if (!Application.isMobilePlatform && CheckEnableCondition() && !m_IsEngineShadowForceUpdateEnabled)
		{
			CacheShadowForceUpdateRenderers();
			bool flag = false;
			for (int i = 0; i < m_ShadowForceUpdateRenderers.Count; i++)
			{
				flag |= WorldItemShadowForceUpdateRenderers.Acquire(m_ShadowForceUpdateRenderers.get_Item(i));
			}
			if (flag)
			{
				UniversalRenderPipeline.RequestCsmFullRefresh();
			}
			m_IsEngineShadowForceUpdateEnabled = true;
			AzurWorld.EngineFunctionWrapMgr.EnableEngineFunction(EEngineFunctionBoolean.ShadowForceUpdate);
		}
	}

	protected void TryDisableEngineShadowForceUpdate()
	{
		if (!Application.isMobilePlatform && m_IsEngineShadowForceUpdateEnabled)
		{
			m_IsEngineShadowForceUpdateEnabled = false;
			bool flag = false;
			for (int i = 0; i < m_ShadowForceUpdateRenderers.Count; i++)
			{
				flag |= WorldItemShadowForceUpdateRenderers.Release(m_ShadowForceUpdateRenderers.get_Item(i));
			}
			if (flag)
			{
				UniversalRenderPipeline.RequestCsmFullRefresh();
			}
			AzurWorld.EngineFunctionWrapMgr?.DisableEngineFunction(EEngineFunctionBoolean.ShadowForceUpdate);
		}
	}
}
