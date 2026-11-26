using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Rogue;

public class BuffComponent : BaseComponent
{
	private List<int> m_TempBuffList = new List<int>();

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		BattleFieldEntity entity = BattleManager.battleFieldEntity.GetEntity<BattleFieldEntity>();
		if (entity == null)
		{
			return;
		}
		entity.Transmit(ETransmitType.FreeAllElement, null);
		m_RogueMgr.rogueRuntimeData.carpHolder.carpList.ForEach((int x) =>
		{
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(x);
			if (data != null)
			{
				m_TempBuffList.Clear();
				m_TempBuffList = data.monsterbuffid;
				if (m_TempBuffList.Count > 0)
				{
					m_TempBuffList.ForEach((int buffId) =>
					{
						if (buffId > 0)
						{
							InjectBattleFieldElement(buffId);
						}
					});
				}
			}
		});
		m_RogueMgr.rogueRuntimeData.dragonHolder.dragonList.ForEach((int x) =>
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(x);
			if (data != null)
			{
				List<int> monsterbuffid = data.monsterbuffid;
				if (monsterbuffid.Count > 0)
				{
					monsterbuffid.ForEach((int buffId) =>
					{
						if (buffId > 0)
						{
							InjectBattleFieldElement(buffId);
						}
					});
				}
			}
		});
	}

	private static void InjectBattleFieldElement(int buffId)
	{
		BattleFieldEntity battleFieldEntity = BattleManager.battleFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity != null)
		{
			ConfigObject element = SkillConfigManager.GetElement(buffId);
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.SetExecutor(BattleManager.battleFieldEntity, BattleManager.battleFieldEntity, BattleManager.battleFieldEntity, BattleManager.battleFieldEntity);
			element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
			battleFieldEntity.Execute(element2);
		}
	}
}
