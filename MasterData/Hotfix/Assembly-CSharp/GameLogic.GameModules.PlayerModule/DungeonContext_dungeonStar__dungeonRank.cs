namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__dungeonRank : DungeonContext_dungeonStar
{
	public override void Dispose()
	{
	}

	public override int GetResult()
	{
		if (LC != null)
		{
			return (int)LC.GetDungeonRank();
		}
		return 7;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
	}
}
