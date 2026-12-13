using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent : BattleActorCompBase, IBattleActorCompTalent, IBattleActorComp, ICommonActorComp, IBattleActorTalent, IBufProvider
{
	private ICommonActorCompBufContainer _0024jn;

	private ActorPassiveSkill _0024Jn;

	public BattleActorCompTalent(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024jn = m_owner._0024rGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024jn._0024CNC(this);
		_0024QQC();
		return true;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.TalentPassiveSkill;
	}

	public virtual IEnumerable<int> _0024lnC()
	{
		int num = _0024rQC();
		if (num == 0)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num);
		if (configDataPassiveSkillInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return configDataPassiveSkillInfo.BufIds;
	}

	public ActorPassiveSkill _0024fIC()
	{
		return _0024Jn;
	}

	public virtual void _0024qQC(IEnumerable<int> _1)
	{
	}

	public void _0024QQC()
	{
		int num = _0024rQC();
		_0024Jn = ((num == 0) ? null : ActorSkillFactory._0024XfA(num, m_owner._0024usC()));
	}

	protected virtual int _0024rQC()
	{
		return m_owner._0024cfC()._0024JOC();
	}
}
