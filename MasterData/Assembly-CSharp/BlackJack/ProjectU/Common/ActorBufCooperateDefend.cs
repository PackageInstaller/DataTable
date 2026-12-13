using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCooperateDefend : ActorBufCooperateBase
{
	public ActorBufCooperateDefend(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024Ym(ActorSkillBase _1)
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return _1._0024qCA((SkillGroup)m_confInfo.FuncParams.get_Item(1));
		}
		return true;
	}

	public int _0024zm()
	{
		return _0024wKC();
	}

	protected override int _0024wKC()
	{
		int num = ActorBufReduceCooperateDefend._0024br(_0024VKC());
		return Math.Max(0, base._0024wKC() - num);
	}

	protected override bool _0024WKC(int _1)
	{
		return _1 > 0;
	}

	protected override void _0024ikC()
	{
	}
}
