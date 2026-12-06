using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__groupDie : DungeonContext_endCondition
{
	private bool _groupDie;

	public DungeonContext_endCondition__groupDie()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__GroupPurge>(callBack_LevelGroupPurge);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__GroupPurge>(callBack_LevelGroupPurge);
	}

	public override bool IsTrue()
	{
		return _groupDie;
	}

	private void callBack_LevelGroupPurge(string in_groupName)
	{
		if (!IsTrue() && _paramZ == in_groupName)
		{
			_groupDie = true;
			if (IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
