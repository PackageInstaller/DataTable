using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.WorldPlayable;

public abstract class AzurUnitGraphComponent : AzurUnitComponentBase
{
	protected Dictionary<string, int> m_CacheBlueprintParamKv;

	protected Dictionary<string, int> m_CacheAIParamKv;

	internal override void OnInit()
	{
		m_CacheBlueprintParamKv = AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
		m_CacheAIParamKv = AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceCreated += OnInstanceCreated;
		}
	}

	protected override void OnDispose()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
		}
		m_CacheAIParamKv.Clear();
		AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Release(m_CacheAIParamKv);
		m_CacheAIParamKv = null;
		m_CacheBlueprintParamKv.Clear();
		AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Release(m_CacheBlueprintParamKv);
		m_CacheBlueprintParamKv = null;
		base.OnDispose();
	}

	public abstract bool TryGetAIIntParam(string param, out int value);

	public abstract bool TryGetBlueprintIntParam(string param, out int value);

	public void SetAIIntParam(string param, int value)
	{
		m_CacheAIParamKv.set_Item(param, value);
		ApplyAiParams();
	}

	public void SetBlueprintIntParam(string param, int value)
	{
		m_CacheBlueprintParamKv.set_Item(param, value);
		ApplyBlueprintParams();
	}

	protected abstract void OverrideGraphInitParams(AzurUnitInstanceComponentBase worldUnitComp);

	protected abstract bool TryApplyAiParams();

	protected abstract bool TryApplyBlueprintParams();

	private void ApplyAiParams()
	{
		TryApplyAiParams();
	}

	private void ApplyBlueprintParams()
	{
		TryApplyBlueprintParams();
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (belongObject?.belongUnit != null)
		{
			OverrideGraphInitParams(comp);
			ApplyAiParams();
			ApplyBlueprintParams();
		}
	}
}
