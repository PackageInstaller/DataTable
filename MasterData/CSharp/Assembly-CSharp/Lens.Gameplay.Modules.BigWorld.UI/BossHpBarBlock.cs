using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BossHpBarBlock : MonoBehaviour, IBlock, ITransmit
{
	public List<BossHPBarComponent> bossNodes;

	private List<AliveData> m_data = new List<AliveData>();

	private Dictionary<int, AliveData> additionalData = new Dictionary<int, AliveData>();

	private List<AliveData> m_hidenBoss = new List<AliveData>();

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		RefreshBossEntity();
	}

	void IBlock.OnUpdate()
	{
		RefreshBossEntity();
	}

	void IBlock.MonoUpdate()
	{
		if (!WorldProxy.IsInitDone())
		{
			return;
		}
		for (int i = 0; i < m_hidenBoss.Count; i++)
		{
			if (m_hidenBoss.get_Item(i) == null || m_hidenBoss.get_Item(i).banishProperty.canShowHPBar)
			{
				RefreshBossEntity();
				return;
			}
		}
		for (int j = 0; j < bossNodes.Count; j++)
		{
			if (j < m_data.Count && !bossNodes.get_Item(j).Refresh())
			{
				RefreshBossEntity();
				break;
			}
		}
	}

	public void OnReset()
	{
	}

	public void Dispose()
	{
	}

	private void RefreshBossEntity()
	{
		m_hidenBoss.Clear();
		m_data.Clear();
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		if (allMonsters != null)
		{
			for (int i = 0; i < allMonsters.Count; i++)
			{
				if (allMonsters.get_Item(i).entity is MonsterEntity monsterEntity)
				{
					if (!monsterEntity.data.banishProperty.canShowHPBar)
					{
						m_hidenBoss.Add(monsterEntity.data);
					}
					else if (monsterEntity.data.configId > 0 && !(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(monsterEntity.data.configId) == null) && monsterEntity.data.aliveState == EEntityAliveState.Alive)
					{
						m_data.Add(monsterEntity.data);
					}
				}
			}
		}
		foreach (KeyValuePair<int, AliveData> additionalDatum in additionalData)
		{
			m_data.Add(additionalDatum.Value);
		}
		for (int j = 0; j < bossNodes.Count; j++)
		{
			if (j >= m_data.Count)
			{
				if (bossNodes.get_Item(j).gameObject.activeSelf)
				{
					bossNodes.get_Item(j).gameObject.SetActive(value: false);
				}
				continue;
			}
			if (!bossNodes.get_Item(j).gameObject.activeSelf)
			{
				bossNodes.get_Item(j).gameObject.SetActive(value: true);
			}
			bossNodes.get_Item(j).Set(m_data.get_Item(j));
		}
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.OnRegisterBossHPBar)
		{
			RegisterBossHPBarArgs registerBossHPBarArgs = args as RegisterBossHPBarArgs;
			if (registerBossHPBarArgs.addOrDel)
			{
				additionalData.set_Item(registerBossHPBarArgs.data.entityId, registerBossHPBarArgs.data);
			}
			else
			{
				additionalData.Remove(registerBossHPBarArgs.data.entityId);
			}
			RefreshBossEntity();
		}
	}
}
