using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecRelationalCalcLevelParams : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamRelationalCalcLevelParams obj = _config as ExecParamRelationalCalcLevelParams;
		int num = obj.type;
		if (num != 1 && num != 2 && num != 3)
		{
			PrintParamInvalidError();
			num = 1;
		}
		ExecValueOperationType execValueOperationType = (ExecValueOperationType)num;
		int writeParamId = obj.writeParamId;
		int readParamId = obj.readParamId;
		int levelParam = region.level.GetLevelParam(writeParamId);
		int levelParam2 = region.level.GetLevelParam(readParamId);
		int value = 0;
		switch (execValueOperationType)
		{
		case ExecValueOperationType.Set:
			value = levelParam2;
			break;
		case ExecValueOperationType.Add:
			value = levelParam + levelParam2;
			break;
		case ExecValueOperationType.Reduce:
			value = levelParam - levelParam2;
			break;
		}
		region.level.SetLevelParam(writeParamId, value, ExecChangeValueType.Full);
	}
}
