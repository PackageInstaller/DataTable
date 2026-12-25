using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorPassiveSkill : ISkill, IBufProvider
{
	private readonly ConfigDataPassiveSkillInfo _0024fO;

	private readonly ISkillEnv _0024gO;

	private readonly BattleActorBase _0024GO;

	public ActorPassiveSkill(ConfigDataPassiveSkillInfo p1, ISkillEnv p2)
	{
		_0024fO = p1;
		_0024gO = p2;
		_0024GO = p2._0024bvC();
	}

	public SkillTypeEnum _0024UtC()
	{
		return SkillTypeEnum.PassiveSkill;
	}

	public bool _0024vtC()
	{
		return false;
	}

	public bool _0024VtC()
	{
		return true;
	}

	public int _0024wtC()
	{
		return _0024fO.ID;
	}

	public BattleActorBase _0024WtC()
	{
		return _0024GO;
	}

	public int _0024xtC()
	{
		foreach (ActorBufBase item in _0024GO._0024LhC())
		{
			if ((item.SrcType == BufSrcType.PassiveSkill || item.SrcType == BufSrcType.TalentPassiveSkill) && item._0024zK() == null && item._0024cl() == this && item.Config.TrigerCD != 0)
			{
				return item._0024ml();
			}
		}
		return 0;
	}

	public void _0024XtC(int p1)
	{
		foreach (ActorBufBase item in _0024GO._0024LhC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024Ml(p1);
			}
		}
	}

	public void _0024ytC(int p1, bool p2 = true, bool p3 = false)
	{
		foreach (ActorBufBase item in _0024GO._0024LhC())
		{
			if (item.SrcType == BufSrcType.PassiveSkill && item._0024zK() == null && item._0024cl() == this)
			{
				item._0024ll(p1, p2);
			}
		}
	}

	public bool _0024YtC()
	{
		return _0024fO.SkillSwap > 0;
	}

	public int _0024ztC()
	{
		return _0024fO.SkillSwap;
	}

	public List<int> _0024ZtC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024aTC()
	{
		return _0024fO.AngerSlot > 0;
	}

	public int _0024ATC()
	{
		return _0024fO.AngerSlot;
	}

	public int _0024aCA()
	{
		if (!_0024aTC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_0024fO.AngerSlot).AngerSkillIds.IndexOf(_0024wtC());
	}

	public bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (_0024GO._0024xhC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			p1 = 3215;
			return false;
		}
		p1 = 0;
		return true;
	}

	public IEnumerable<int> _0024BTC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in _0024GO._0024LhC())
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

	public IEnumerable<int> _0024cTC()
	{
		return _0024fO.BufIds;
	}

	public void _0024CTC(ISkill p1)
	{
		if (p1._0024aTC())
		{
			_0024XtC(p1._0024xtC());
		}
	}

	public bool _0024dTC()
	{
		return false;
	}

	public void _0024DTC(ISkill p1)
	{
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024JoC()
	{
		return _0024fO.BufIds;
	}
}
