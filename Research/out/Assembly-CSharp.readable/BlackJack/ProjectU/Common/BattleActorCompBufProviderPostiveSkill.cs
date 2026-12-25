using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufProviderPostiveSkill : BattleActorCompBase, IBattleActorCompBufProviderPostiveSkill, IBattleActorComp, ICommonActorComp, IBattleActorBufProviderPostiveSkill, IBufProvider
{
	private IBattleActorCompSkill _0024AL;

	public BattleActorCompBufProviderPostiveSkill(IBattleActorCompOwner p1, IBattleActorCompSkill p2)
		: base(p1)
	{
		_0024AL = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		foreach (ActorSkillBase item in _0024AL._0024biC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item._0024wtC());
			if (configDataSkillInfo != null && configDataSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorSkillBase> _0024prC()
	{
		return _0024AL._0024biC();
	}
}
