using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.KiboDuelArena;

public class KiboDuelArenaFlowController
{
	private List<BaseComponent> m_Components = new List<BaseComponent>();

	public KiboDuelArenaRuntimeData data = new KiboDuelArenaRuntimeData();

	public KiboDuelSceneData SceneData => GetComponent<SceneComponent>()?.SceneData;

	public void Create()
	{
		AddComponent<FsmComponent>();
		AddComponent<SceneComponent>();
		AddComponent<AoiComponent>();
		AddComponent<BattleFieldComponent>();
		AddComponent<UIFlowComponent>();
		AddComponent<KiboArenaAudioComponent>();
		AddComponent<RelaxTimelineComponent>();
	}

	public void Dispose()
	{
		foreach (BaseComponent component in m_Components)
		{
			component.OnEnd();
		}
		foreach (BaseComponent component2 in m_Components)
		{
			component2.Dispose();
		}
		m_Components.Clear();
		data.Clear();
	}

	public void Update(float deltaTime)
	{
		foreach (BaseComponent component in m_Components)
		{
			component.Update(deltaTime);
		}
	}

	public void StartPreload()
	{
		foreach (BaseComponent component in m_Components)
		{
			component.OnPreload();
		}
	}

	public bool CheckPreloadEnd()
	{
		foreach (BaseComponent component in m_Components)
		{
			if (!component.IsPreLoadEnd)
			{
				return false;
			}
		}
		return true;
	}

	public void OnEnterArena()
	{
		foreach (BaseComponent component in m_Components)
		{
			component.OnStart();
		}
	}

	public T GetComponent<T>() where T : BaseComponent
	{
		foreach (BaseComponent component in m_Components)
		{
			if (component is T)
			{
				return component as T;
			}
		}
		return null;
	}

	public bool RemoveComponent<T>() where T : BaseComponent
	{
		foreach (BaseComponent component in m_Components)
		{
			if (component is T)
			{
				m_Components.Remove(component);
				component.Dispose();
				return true;
			}
		}
		return false;
	}

	public T AddComponent<T>() where T : BaseComponent
	{
		T component = GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		component = Activator.CreateInstance<T>();
		m_Components.Add(component);
		component.Create(this);
		return component;
	}
}
