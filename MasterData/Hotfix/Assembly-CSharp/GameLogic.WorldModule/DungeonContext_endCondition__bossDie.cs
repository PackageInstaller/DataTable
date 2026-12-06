using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__bossDie : DungeonContext_endCondition
{
	private bool _bossDie;

	public DungeonContext_endCondition__bossDie()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override bool IsTrue()
	{
		return _bossDie;
	}

	private void callBack_Signal_Level__EndEvent(DungeonEndEvent in_reason)
	{
		if (!IsTrue() && in_reason == DungeonEndEvent.BossDead)
		{
			_bossDie = true;
			if (IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
