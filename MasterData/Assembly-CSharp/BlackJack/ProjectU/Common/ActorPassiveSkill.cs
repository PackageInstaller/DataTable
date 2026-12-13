using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorPassiveSkill : ISkill, IBufProvider
{
	private readonly ConfigDataPassiveSkillInfo _0024eO;

	private readonly ISkillEnv _0024EO;

	private readonly BattleActorBase _0024fO;

	public ActorPassiveSkill(ConfigDataPassiveSkillInfo _1, ISkillEnv _1)
	{
		_0024eO = _1;
		_0024EO = _1;
		_0024fO = _1._0024ePC();
	}

	public SkillTypeEnum _0024zNC()
	{
		return SkillTypeEnum.PassiveSkill;
	}

	public bool _0024ZNC()
	{
		return false;
	}

	public bool _0024aoC()
	{
		return true;
	}

	public int _0024AoC()
	{
		return _0024eO.ID;
	}

	public BattleActorBase _0024boC()
	{
		return _0024fO;
	}

	public int _0024BoC()
	{
		foreach (ActorBufBase item in _0024fO._0024uBC())
		{
			if ((item.SrcType == BufSrcType.PassiveSkill || item.SrcType == BufSrcType.TalentPassiveSkill) && item._0024zK() == null && item._0024cl() == this && item.Config.TrigerCD != 0)
			{
				return item._0024ml();
			}
		}
		return 0;
	}

	public void _0024coC(int _1)
	{
		foreach (ActorBufBase item in _0024fO._0024uBC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024Ml(_1);
			}
		}
	}

	public void _0024CoC(int _1, bool _1 = true, bool _1 = false)
	{
		foreach (ActorBufBase item in _0024fO._0024uBC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024ll(_1, _1);
			}
		}
	}

	public bool _0024doC()
	{
		return _0024eO.SkillSwap > 0;
	}

	public int _0024DoC()
	{
		return _0024eO.SkillSwap;
	}

	public List<int> _0024eoC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024EoC()
	{
		return _0024eO.AngerSlot > 0;
	}

	public int _0024foC()
	{
		return _0024eO.AngerSlot;
	}

	public int _0024XcA()
	{
		if (!_0024EoC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_0024eO.AngerSlot).AngerSkillIds.IndexOf(_0024AoC());
	}

	public bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (_0024fO._0024FcC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			_1 = 3215;
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024goC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in _0024fO._0024uBC())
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

	public IEnumerable<int> _0024GoC()
	{
		return _0024eO.BufIds;
	}

	public void _0024hoC(ISkill _1)
	{
		if (_1._0024EoC())
		{
			_0024coC(_1._0024BoC());
		}
	}

	public bool _0024HoC()
	{
		return false;
	}

	public void _0024ioC(ISkill _1)
	{
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024OIC()
	{
		return _0024eO.BufIds;
	}
}
