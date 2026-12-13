using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent : BattleActorCompBase, IBattleActorCompTalent, IBattleActorComp, ICommonActorComp, IBattleActorTalent, IBufProvider
{
	private ICommonActorCompBufContainer _0024Nn;

	private ActorPassiveSkill _0024on;

	public BattleActorCompTalent(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024Nn = m_owner._0024pcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024Nn._0024gjC(this);
		_0024umC();
		return true;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.TalentPassiveSkill;
	}

	public virtual IEnumerable<int> _0024OIC()
	{
		int num = _0024UmC();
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

	public ActorPassiveSkill _0024JeC()
	{
		return _0024on;
	}

	public virtual void _0024TmC(IEnumerable<int> _1)
	{
	}

	public void _0024umC()
	{
		int num = _0024UmC();
		_0024on = ((num == 0) ? null : ActorSkillFactory._0024ZfA(num, m_owner._0024xNC()));
	}

	protected virtual int _0024UmC()
	{
		return m_owner._0024gAC()._0024nkC();
	}
}
