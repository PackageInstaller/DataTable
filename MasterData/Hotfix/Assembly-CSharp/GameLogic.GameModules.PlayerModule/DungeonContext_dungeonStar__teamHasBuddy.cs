using Framework.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__teamHasBuddy : DungeonContext_dungeonStar
{
	private int _buddyId = -1;

	public override void Dispose()
	{
	}

	public override int GetResult()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.TeamSubSystem == null)
		{
			return 0;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current();
		if (team == null)
		{
			return 0;
		}
		for (int i = 0; i < team.Count; i++)
		{
			if (team[i] != null && team[i].ID == _buddyId)
			{
				return _buddyId;
			}
		}
		return 0;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		_buddyId = in_param1;
	}
}
