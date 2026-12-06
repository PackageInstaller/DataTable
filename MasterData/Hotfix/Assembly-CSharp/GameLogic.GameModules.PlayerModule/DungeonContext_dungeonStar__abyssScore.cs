using Framework.Helper;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__abyssScore : DungeonContext_dungeonStar
{
	private int _target = -1;

	public override void Dispose()
	{
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		_target = in_param1;
	}

	public override int GetResult()
	{
		int num = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				num = dungeonContext.GetAbyssScore();
			}
		}
		if (num >= _target)
		{
			return 1;
		}
		return 0;
	}
}
