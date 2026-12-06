using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__redDie : DungeonContext_endCondition
{
	private bool _redDie;

	public DungeonContext_endCondition__redDie()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__RedDie>(callBack_RedDie);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__RedDie>(callBack_RedDie);
	}

	public override bool IsTrue()
	{
		return _redDie;
	}

	private void callBack_RedDie()
	{
		if (!IsTrue())
		{
			_redDie = true;
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
		}
	}
}
