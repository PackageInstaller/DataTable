using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Rogue;

public class RoomEntity
{
	private List<BaseComponent> m_Components = new List<BaseComponent>();

	private RoomEntityData m_Data;

	public RoomEntityData data => m_Data;

	public void Create(RoomEntityData dt)
	{
		m_Data = dt;
		AddComponent<BluePrintComponent>();
		AddComponent<WorldMapComponent>();
		AddComponent<UIFlowComponent>();
		AddComponent<RogueTimerComponent>();
		AddComponent<PlayableComponent>();
		AddComponent<TransferComponent>();
		AddComponent<ChestComponent>();
		AddComponent<ChallengeTargetComponent>();
		AddComponent<BuffComponent>();
		AddComponent<EventRoomComponent>();
		foreach (BaseComponent component in m_Components)
		{
			component.OnStart();
		}
		CheckReadyForPlayLogic();
	}

	public virtual void Dispose()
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
		m_Data?.OnReset();
		m_Data = null;
	}

	public void Update(float deltaTime)
	{
		foreach (BaseComponent component in m_Components)
		{
			component.Update(deltaTime);
		}
	}

	public void ScenePrepared()
	{
		if (data.isScenePrepared)
		{
			return;
		}
		data.isScenePrepared = true;
		foreach (BaseComponent component in m_Components)
		{
			component.ScenePrepare();
		}
	}

	public void CheckReadyForPlayLogic()
	{
		if (m_Data.settleType != ERogueSettleType.None || m_Data.settleStatus != ERogueSettleStatus.None || m_Data.alreadyLoadPlay)
		{
			return;
		}
		foreach (BaseComponent component in m_Components)
		{
			if (!component.isSelfReadyForPlayLogic)
			{
				return;
			}
		}
		m_Data.alreadyLoadPlay = true;
		foreach (BaseComponent component2 in m_Components)
		{
			component2.ReadyForPlayLogic();
		}
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		RogueEnemyGroupBattleWaveComponent rogueEnemyGroupBattleWaveComponent;
		if (!waveMode)
		{
			rogueEnemyGroupBattleWaveComponent = GetComponent<RogueEnemyGroupBattleWaveComponent>();
			if (rogueEnemyGroupBattleWaveComponent == null)
			{
				return;
			}
		}
		else
		{
			rogueEnemyGroupBattleWaveComponent = AddComponent<RogueEnemyGroupBattleWaveComponent>();
		}
		rogueEnemyGroupBattleWaveComponent.SetWaveMode(waveMode);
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
