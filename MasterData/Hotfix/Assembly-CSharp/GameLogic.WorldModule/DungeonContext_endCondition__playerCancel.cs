using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__playerCancel : DungeonContext_endCondition
{
	private bool _cancel;

	public DungeonContext_endCondition__playerCancel()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__PlayerCancel>(callBack_Signal_Level__EndEvent);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__PlayerCancel>(callBack_Signal_Level__EndEvent);
	}

	public override bool IsTrue()
	{
		return _cancel;
	}

	private void callBack_Signal_Level__EndEvent()
	{
		if (!IsTrue())
		{
			_cancel = true;
			if (IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
