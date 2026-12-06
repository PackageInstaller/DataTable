using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class CombatRankModel : IDataModel
{
	private DungeonContext_battleStatisticListener__combatRank _context;

	public DungeonContext_battleStatisticListener__combatRank Context => _context;

	public int CurrentRank { get; set; }

	public int CurrentPoint { get; set; }

	public void RefreshDungeonContext()
	{
		CurrentRank = 0;
		CurrentPoint = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			_context = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext()?.GetCombatRankStatistic();
		}
	}

	public void Reset()
	{
		CurrentRank = 0;
		CurrentPoint = 0;
		_context = null;
	}

	public void Dispose()
	{
		_context = null;
	}
}
