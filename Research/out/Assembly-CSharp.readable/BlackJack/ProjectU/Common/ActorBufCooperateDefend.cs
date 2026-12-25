using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCooperateDefend : ActorBufCooperateBase
{
	public ActorBufCooperateDefend(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024Ym(ActorSkillBase p1)
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return p1._0024vCA((SkillGroup)m_confInfo.FuncParams.get_Item(1));
		}
		return true;
	}

	public int _0024zm()
	{
		return _0024TLC();
	}

	protected override int _0024TLC()
	{
		int num = ActorBufReduceCooperateDefend._0024cr(_0024tLC());
		return Math.Max(0, base._0024TLC() - num);
	}

	protected override bool _0024uLC(int p1)
	{
		return p1 > 0;
	}

	protected override void _0024FlC()
	{
	}
}
