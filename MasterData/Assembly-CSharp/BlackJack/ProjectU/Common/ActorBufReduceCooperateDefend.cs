using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufReduceCooperateDefend : ActorBufBase
{
	public ActorBufReduceCooperateDefend(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024br()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public static int _0024Br(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		long num = 0L;
		foreach (ActorBufReduceCooperateDefend item in _1._0024WBC<ActorBufReduceCooperateDefend>(BufFuncType.BufFuncType_ReduceCooperateDefend))
		{
			if (!item._0024CgC())
			{
				continue;
			}
			int num2 = item._0024br();
			if (num2 > 0)
			{
				num += num2;
				if (num >= int.MaxValue)
				{
					return int.MaxValue;
				}
			}
		}
		return (int)num;
	}
}
