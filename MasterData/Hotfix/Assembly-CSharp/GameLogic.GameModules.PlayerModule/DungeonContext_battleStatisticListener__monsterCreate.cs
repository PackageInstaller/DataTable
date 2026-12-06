using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__monsterCreate : DungeonContext_battleStatisticListener
{
	private List<Character> _monsterList = new List<Character>();

	public List<Character> MonsterList => _monsterList;

	public DungeonContext_battleStatisticListener__monsterCreate()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__Create>(callback_monsterCreate);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__Create>(callback_monsterCreate);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
	}

	public override int GetValue()
	{
		return 0;
	}

	private void callback_monsterCreate(Character character)
	{
		_monsterList.Add(character);
	}
}
