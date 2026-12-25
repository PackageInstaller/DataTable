using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufReduceCooperateDefend : ActorBufBase
{
	public ActorBufReduceCooperateDefend(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024Br()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public static int _0024cr(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		long num = 0L;
		foreach (ActorBufReduceCooperateDefend item in p1._0024ohC<ActorBufReduceCooperateDefend>(BufFuncType.BufFuncType_ReduceCooperateDefend))
		{
			if (!item._0024WlC())
			{
				continue;
			}
			int num2 = item._0024Br();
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
