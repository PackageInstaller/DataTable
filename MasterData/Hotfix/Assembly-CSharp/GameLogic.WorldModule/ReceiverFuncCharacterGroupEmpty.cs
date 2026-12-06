namespace GameLogic.WorldModule;

public class ReceiverFuncCharacterGroupEmpty : ReceiverFunc
{
	private string[] _monsterGroups;

	public override void Begin()
	{
		_monsterGroups = _eventParam.GetString(0).Split(';');
	}

	public override void Response(object param)
	{
		string text = (string)param;
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _monsterGroups.Length; i++)
		{
			if (_monsterGroups[i] == text)
			{
				_monsterGroups[i] = null;
				num++;
				flag = true;
			}
			else if (_monsterGroups[i] == null)
			{
				num++;
			}
		}
		if (flag && num == _monsterGroups.Length)
		{
			DoResponse();
		}
	}

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}
}
