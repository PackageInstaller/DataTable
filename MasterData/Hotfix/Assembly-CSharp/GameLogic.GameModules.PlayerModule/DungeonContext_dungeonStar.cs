using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public abstract class DungeonContext_dungeonStar : IDisposable
{
	public DungeonContext LC;

	protected int _id;

	protected int _levelStarType;

	protected int _param1;

	protected int _param2;

	public int Id => _id;

	public abstract void Dispose();

	public abstract int GetResult();

	public virtual void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		_id = in_id;
		_levelStarType = in_type;
		_param1 = in_param1;
		_param2 = in_param2;
	}

	public virtual void UpdateMe()
	{
	}

	protected void addNotify(string in_text, int in_oldProgress, int in_progress, bool in_endNotify)
	{
		if (in_progress != 0 && !in_endNotify)
		{
			GameData_DungeonStar data = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(Id);
			if (data != null && data.showNotifySpan > 0)
			{
				int num = Math.Max(1, data.showNotifySpan);
				_ = in_oldProgress / num;
				_ = in_progress / num;
			}
		}
	}
}
