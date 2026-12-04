namespace IQIGame.Onigao.Logic;

public class ExecSave : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		region.level.Save(LevelSaveReason.ExecSave);
	}
}
