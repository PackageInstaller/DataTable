using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffAfterCastSkillByDamangeTarget : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffAfterCastSkillByDamangeTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024aiC(), _0024AiC());
	}

	public override int _0024xHC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024XHC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override int _0024yHC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024YHC()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024aiC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024AiC()
	{
		return -1;
	}
}
