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
			return _1._0024SCA((SkillGroup)m_confInfo.FuncParams.get_Item(1));
		}
		return true;
	}

	public int _0024zm()
	{
		return _0024ZgC();
	}

	protected override int _0024ZgC()
	{
		int num = ActorBufReduceCooperateDefend._0024Br(_0024zgC());
		return Math.Max(0, base._0024ZgC() - num);
	}

	protected override bool _0024aGC(int _1)
	{
		return _1 > 0;
	}

	protected override void _0024LFC()
	{
	}
}
