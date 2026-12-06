namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__dungeonClearTime : DungeonContext_dungeonStar
{
	private int _lastPassTime;

	public override void Dispose()
	{
	}

	public override int GetResult()
	{
		if (LC != null)
		{
			return LC.DungeonPassTime;
		}
		return int.MaxValue;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
	}

	public override void UpdateMe()
	{
		base.UpdateMe();
		if (LC == null)
		{
			return;
		}
		int lastPassTime = _lastPassTime;
		int num = (_lastPassTime = LC.DungeonPassTime);
		if (lastPassTime <= _param1 && num > lastPassTime)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify5"), num + "/" + _param1);
			if (num > _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__fail") + text;
			}
			addNotify(text, lastPassTime, num, num > _param1);
		}
	}
}
