using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class EnterBattleCreateEnemyProcess : BaseProcess
{
	private EnemyGroupUnit m_EnemyGroupUnit;

	private int m_SlotIndex;

	private int m_BornBattleCount;

	private int m_Cursor;

	private const int MONSTERS_PER_FRAME = 1;

	public EnemyGroupBattleContext BattleContext => m_EnemyGroupUnit.BattleContext;

	public static EnterBattleCreateEnemyProcess GetProcess(EnemyGroupUnit enemyGroup)
	{
		EnterBattleCreateEnemyProcess enterBattleCreateEnemyProcess = ClassManager.Get<EnterBattleCreateEnemyProcess>();
		enterBattleCreateEnemyProcess.Init(enemyGroup);
		return enterBattleCreateEnemyProcess;
	}

	public void Init(EnemyGroupUnit enemyGroup)
	{
		m_EnemyGroupUnit = enemyGroup;
		Init();
	}

	public override void OnReset()
	{
		base.OnReset();
		RemoveListener();
		m_BornBattleCount = 0;
		m_EnemyGroupUnit = null;
		m_SlotIndex = 0;
		m_Cursor = 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		AddListener();
		m_Cursor = 0;
		ProcessBatch();
	}

	protected override void OnUpdate(float deltaTime)
	{
		ProcessBatch();
	}

	private void ProcessBatch()
	{
		int num = 1;
		while (m_Cursor < BattleContext.BattleEnemyNum && num > 0)
		{
			EnemyUnit enemyUnitByEnemyIndex = m_EnemyGroupUnit.GetEnemyUnitByEnemyIndex(m_Cursor);
			m_Cursor++;
			if (enemyUnitByEnemyIndex.StateType != EEnemyUnitStateType.None && enemyUnitByEnemyIndex.StateType != EEnemyUnitStateType.FindPoint)
			{
				EntityHandle entity = EntityManager.GetEntity(enemyUnitByEnemyIndex.EntityID);
				if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity && monsterEntity != null && monsterEntity.IsValid())
				{
					monsterEntity.CutToBattle();
					num--;
				}
			}
			else
			{
				WorldEnemySlotData slotData = GetSlotData();
				enemyUnitByEnemyIndex.CreateEntity(slotData.position, slotData.rotation, EEntityScene.None, withEffect: false, 0, 0, 0, isBattleCreate: true, 0f, EAOIItemCreateSource.Unknown, 0, new EnemyUnit.CreateLoadPriorityData
				{
					getDynamicPriorityFunc = null,
					loadPriority = AssetLoadPriority.GetPriority("Battle_Monster_Model"),
					overrideDefaultPriority = true
				});
				num--;
			}
		}
		CheckEnd();
	}

	private void AddListener()
	{
		m_EnemyGroupUnit.EventOnEnemyCreated.Add(OnEnemyEntityCreated);
	}

	private void RemoveListener()
	{
		m_EnemyGroupUnit.EventOnEnemyCreated.Remove(OnEnemyEntityCreated);
	}

	private void OnEnemyEntityCreated(EnemyGroupUnit enemyGroup, int index)
	{
		EnemyUnit enemyUnitByEnemyIndex = enemyGroup.GetEnemyUnitByEnemyIndex(index);
		EntityHandle entity = EntityManager.GetEntity(enemyUnitByEnemyIndex.EntityID);
		if (entity != null && entity.entity != null)
		{
			if (entity.entity is MonsterEntity monsterEntity)
			{
				m_BornBattleCount++;
				monsterEntity.BornToBattle(hasDelay: true, OnBornToBattleEnd);
			}
			else
			{
				string arg = enemyUnitByEnemyIndex.ToString();
				MJLog.LogError(StringTool.Format("{0} 没有对应Entity", arg));
			}
			CheckEnd();
		}
	}

	private void OnBornToBattleEnd()
	{
		m_BornBattleCount--;
		CheckEnd();
	}

	private void CheckEnd()
	{
		if (m_EnemyGroupUnit != null && m_Cursor >= BattleContext.BattleEnemyNum && m_EnemyGroupUnit.IsAllEnemyEntityCreated() && m_BornBattleCount == 0)
		{
			RemoveListener();
			End();
		}
	}

	private WorldEnemySlotData GetSlotData()
	{
		WorldEnemySlotData slotData = BattleContext.GetSlotData(m_SlotIndex);
		m_SlotIndex++;
		return slotData;
	}
}
