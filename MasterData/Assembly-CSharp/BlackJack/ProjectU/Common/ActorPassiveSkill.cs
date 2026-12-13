using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorPassiveSkill : ISkill, IBufProvider
{
	private readonly ConfigDataPassiveSkillInfo _0024Xo;

	private readonly ISkillEnv _0024Yo;

	private readonly BattleActorBase _0024zo;

	public ActorPassiveSkill(ConfigDataPassiveSkillInfo _1, ISkillEnv _1)
	{
		_0024Xo = _1;
		_0024Yo = _1;
		_0024zo = _1._0024AuC();
	}

	public SkillTypeEnum _0024wsC()
	{
		return SkillTypeEnum.PassiveSkill;
	}

	public bool _0024WsC()
	{
		return false;
	}

	public bool _0024xsC()
	{
		return true;
	}

	public int _0024XsC()
	{
		return _0024Xo.ID;
	}

	public BattleActorBase _0024ysC()
	{
		return _0024zo;
	}

	public int _0024YsC()
	{
		foreach (ActorBufBase item in _0024zo._0024PgC())
		{
			if ((item.SrcType == BufSrcType.PassiveSkill || item.SrcType == BufSrcType.TalentPassiveSkill) && item._0024zK() == null && item._0024cl() == this && item.Config.TrigerCD != 0)
			{
				return item._0024ml();
			}
		}
		return 0;
	}

	public void _0024zsC(int _1)
	{
		foreach (ActorBufBase item in _0024zo._0024PgC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024Ml(_1);
			}
		}
	}

	public void _0024ZsC(int _1, bool _1 = true, bool _1 = false)
	{
		foreach (ActorBufBase item in _0024zo._0024PgC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024ll(_1, _1);
			}
		}
	}

	public bool _0024aSC()
	{
		return _0024Xo.SkillSwap > 0;
	}

	public int _0024ASC()
	{
		return _0024Xo.SkillSwap;
	}

	public List<int> _0024bSC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024BSC()
	{
		return _0024Xo.AngerSlot > 0;
	}

	public int _0024cSC()
	{
		return _0024Xo.AngerSlot;
	}

	public int _0024vcA()
	{
		if (!_0024BSC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_0024Xo.AngerSlot).AngerSkillIds.IndexOf(_0024XsC());
	}

	public bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (_0024zo._0024bGC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			_1 = 3215;
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024dSC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in _0024zo._0024PgC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024cl() == this)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item._0024WK());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return list;
	}

	public IEnumerable<int> _0024DSC()
	{
		return _0024Xo.BufIds;
	}

	public void _0024eSC(ISkill _1)
	{
		if (_1._0024BSC())
		{
			_0024zsC(_1._0024YsC());
		}
	}

	public bool _0024ESC()
	{
		return false;
	}

	public void _0024fSC(ISkill _1)
	{
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024lnC()
	{
		return _0024Xo.BufIds;
	}
}
