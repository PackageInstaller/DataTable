using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeLevelParams : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeLevelParams obj = _config as ExecParamChangeLevelParams;
		int num = obj.type;
		if (num > 1 || num < 0)
		{
			PrintParamInvalidError();
			num = 0;
		}
		ExecChangeValueType type = (ExecChangeValueType)num;
		int key = obj.key;
		int value = obj.value;
		region.level.SetLevelParam(key, value, type);
	}
}
