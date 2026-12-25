using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkill2Probability : ActorBufAttachBuf
{
	private int _0024a => m_confInfo.FuncParams.get_Item(3);

	private int _0024A => m_confInfo.FuncParams.get_Item(4);

	public ActorBufAttachBufAfterCastSkill2Probability(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		int num = ((IBattleActorCompOwner)_0024al())._0024OtC()._0024Rgd(10000);
		if (base._0024OlC())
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

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}
}
