using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__BreakLioOugi : DungeonContext_battleStatisticListener
{
	private int _useOugiCount;

	public DungeonContext_battleStatisticListener__BreakLioOugi()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_useOugiCount = in_addedParam;
	}

	private void sig_Flush_Buff_Start(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc != null && !(dc.BindChar == null) && buff != null && buff.ID == 60090900)
		{
			_useOugiCount++;
		}
	}

	public override int GetValue()
	{
		return _useOugiCount;
	}
}
