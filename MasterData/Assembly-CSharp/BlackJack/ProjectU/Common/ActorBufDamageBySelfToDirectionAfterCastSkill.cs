using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfToDirectionAfterCastSkill : ActorBufDamageBySelf, IActorBufWithSrcAndTargets
{
	public ActorBufDamageBySelfToDirectionAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfWithDir(this, _0024YM(), _0024zM(), _0024ZM());
	}

	protected override void _0024LFC()
	{
		base._0024LFC();
		int num = _0024mn();
		if (num > 0)
		{
			m_owner._0024jcC(num, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	protected override int _0024hGC()
	{
		if (m_confInfo.FuncParams.Count > 17)
		{
			return m_confInfo.FuncParams.get_Item(17);
		}
		return -1;
	}

	protected int _0024mn()
	{
		if (m_confInfo.FuncParams.Count > 18)
		{
			return m_confInfo.FuncParams.get_Item(18);
		}
		return 0;
	}

	public BattleActorBase _0024WgC()
	{
		return m_owner;
	}

	public List<BattleActorBase> _0024xgC()
	{
		return _0024nFC();
	}
}
