using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__baseDestroy : DungeonContext_endCondition
{
	private bool _isDestroy;

	public DungeonContext_endCondition__baseDestroy()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__BaseAttacked>(callBack_Signal_Level__baseAttacked);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__BaseAttacked>(callBack_Signal_Level__baseAttacked);
	}

	public override bool IsTrue()
	{
		return _isDestroy;
	}

	private void callBack_Signal_Level__baseAttacked(int in_curHp)
	{
		if (!IsTrue())
		{
			_isDestroy = in_curHp <= 0;
			if (_isDestroy)
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
