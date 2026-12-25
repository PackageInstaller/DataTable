using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfToDirectionAfterCastSkill : ActorBufDamageBySelf, IActorBufWithSrcAndTargets
{
	public ActorBufDamageBySelfToDirectionAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfWithDir(this, _0024YM(), _0024zM(), _0024ZM());
	}

	protected override void _0024FlC()
	{
		base._0024FlC();
		int num = _0024mn();
		if (num > 0)
		{
			m_owner._0024AHC(num, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	protected override int _0024bmC()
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

	public BattleActorBase _0024QLC()
	{
		return m_owner;
	}

	public List<BattleActorBase> _0024rLC()
	{
		return _0024hlC();
	}
}
