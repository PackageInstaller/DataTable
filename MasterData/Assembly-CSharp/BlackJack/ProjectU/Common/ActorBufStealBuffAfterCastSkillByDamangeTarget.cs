using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffAfterCastSkillByDamangeTarget : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffAfterCastSkillByDamangeTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024WmC(), _0024xmC());
	}

	public override int _0024TmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024umC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override int _0024UmC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024vmC()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024WmC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024xmC()
	{
		return -1;
	}
}
