using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufProviderPostiveSkill : BattleActorCompBase, IBattleActorCompBufProviderPostiveSkill, IBattleActorComp, ICommonActorComp, IBattleActorBufProviderPostiveSkill, IBufProvider
{
	private IBattleActorCompSkill _0024aL;

	public BattleActorCompBufProviderPostiveSkill(IBattleActorCompOwner _1, IBattleActorCompSkill _1)
		: base(_1)
	{
		_0024aL = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		foreach (ActorSkillBase item in _0024aL._0024fhC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item._0024XsC());
			if (configDataSkillInfo != null && configDataSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorSkillBase> _0024QqC()
	{
		return _0024aL._0024fhC();
	}
}
