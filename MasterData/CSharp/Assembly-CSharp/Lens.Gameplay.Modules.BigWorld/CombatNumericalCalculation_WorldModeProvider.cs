using Azur.Gameplay.Table;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_WorldModeProvider : IWorldModeProvider
{
	private static float m_word_event_conflict_per = -1f;

	public bool IsInKiBoDuel()
	{
		return KiboDuelAPI.IsInKiBoDuel();
	}

	public bool IsInNestCoop()
	{
		return KiboDuelAPI.IsInNestCoop();
	}

	public bool IsInKiBoDuelArena()
	{
		return KiboDuelAPI.IsInKiBoArena();
	}

	public float GetWorldEventConflictPer(ICombatNumericalUnit target)
	{
		if ((AliveEntity)target is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform)
		{
			if (m_word_event_conflict_per < 0f)
			{
				m_word_event_conflict_per = (float)TDGameExtend.intVal(TDGameTable.GetData("WORLD_EVENT_CONFLICT_PER")) / 10000f;
			}
			return m_word_event_conflict_per;
		}
		return 1f;
	}
}
