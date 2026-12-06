using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__timeOk : DungeonContext_endCondition
{
	private bool _timeOk;

	public DungeonContext_endCondition__timeOk()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override bool IsTrue()
	{
		return _timeOk;
	}

	private void callBack_Signal_Level__EndEvent(DungeonEndEvent in_reason)
	{
		if (!IsTrue() && in_reason == DungeonEndEvent.TimeOk)
		{
			_timeOk = true;
			if (IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
