using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkill2Probability : ActorBufAttachBuf
{
	private int _0024a => m_confInfo.FuncParams.get_Item(3);

	private int _0024A => m_confInfo.FuncParams.get_Item(4);

	public ActorBufAttachBufAfterCastSkill2Probability(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024rkC()
	{
		int num = ((IBattleActorCompOwner)_0024al())._0024qsC()._0024Pfd(10000);
		if (base._0024rkC())
		{
			if (num < _0024A)
			{
				return true;
			}
		}
		else if (num < _0024a)
		{
			return true;
		}
		return false;
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}
}
