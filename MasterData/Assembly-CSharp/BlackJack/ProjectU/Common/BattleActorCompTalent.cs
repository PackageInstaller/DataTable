using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent : BattleActorCompBase, IBattleActorCompTalent, IBattleActorComp, ICommonActorComp, IBattleActorTalent, IBufProvider
{
	private ICommonActorCompBufContainer _0024on;

	private ActorPassiveSkill _0024On;

	public BattleActorCompTalent(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024on = m_owner._0024tHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024on._0024bOC(this);
		_0024pRC();
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.TalentPassiveSkill;
	}

	public virtual IEnumerable<int> _0024JoC()
	{
		int num = _0024PRC();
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

	public ActorPassiveSkill _0024bJC()
	{
		return _0024On;
	}

	public virtual void _0024ORC(IEnumerable<int> p1)
	{
	}

	public void _0024pRC()
	{
		int num = _0024PRC();
		_0024On = ((num == 0) ? null : ActorSkillFactory._0024dFA(num, m_owner._0024StC()));
	}

	protected virtual int _0024PRC()
	{
		return m_owner._0024XFC()._0024iPC();
	}
}
