using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufImm : ActorBufAttachBufBySelf
{
	protected override bool IsParallelAttach
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 6)
			{
				return m_confInfo.FuncParams.get_Item(6) == 1;
			}
			return false;
		}
	}

	public ActorBufAttachBufImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override bool _0024PlC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}
}
