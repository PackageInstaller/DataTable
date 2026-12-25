using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffAfterCastSkillByDamangeTarget : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffAfterCastSkillByDamangeTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024unC(), _0024UnC());
	}

	public override int _0024rnC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024RnC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override int _0024snC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024SnC()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024unC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024UnC()
	{
		return -1;
	}
}
