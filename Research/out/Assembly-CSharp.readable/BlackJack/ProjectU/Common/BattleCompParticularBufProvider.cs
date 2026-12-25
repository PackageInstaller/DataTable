using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider : BattleCompBase, IBattleCompParticularBufProvider, IBattleCompBase
{
	private readonly List<ParticularBufInfo> _0024Nw = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024ow = new List<ParticularBufProvider>();

	private readonly List<ParticularBufInfo> _0024Ow = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024pw = new List<ParticularBufProvider>();

	private IBattleCompActorContainer _0024Pw;

	private IBattleCompFightBase _0024qw;

	public BattleCompParticularBufProvider(IBattleCompOwner p1, IList<ParticularBufInfo> p2, IList<ParticularBufInfo> p3)
		: base(p1)
	{
		if (p2 != null)
		{
			_0024Nw = new List<ParticularBufInfo>(p2);
		}
		if (p3 != null)
		{
			_0024Ow = new List<ParticularBufInfo>(p3);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024VZA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_owner._0024xDd()._0024YBd().m_attackCampParticularBufInfos.AddRange(_0024Nw);
		m_owner._0024xDd()._0024YBd().m_defendCampParticularBufInfos.AddRange(_0024Ow);
		_0024Pw = m_owner._0024tDd();
		_0024qw = m_owner._0024VDd();
		return true;
	}

	protected void _0024VZA()
	{
		foreach (ParticularBufInfo item3 in _0024Nw)
		{
			ParticularBufProvider item = new ParticularBufProvider(item3);
			_0024ow.Add(item);
		}
		foreach (ParticularBufInfo item4 in _0024Ow)
		{
			ParticularBufProvider item2 = new ParticularBufProvider(item4);
			_0024pw.Add(item2);
		}
	}

	public virtual List<IBufProvider> _0024sGd(BattleActorChar p1)
	{
		List<IBufProvider> list = null;
		List<ParticularBufProvider> list2 = null;
		if (p1._0024BGC()._0024cYA())
		{
			list2 = _0024ow;
		}
		else if (p1._0024BGC()._0024CYA())
		{
			list2 = _0024pw;
		}
		if (list2 == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		foreach (ParticularBufProvider item in list2)
		{
			int num = p1._0024IJC();
			if (item._0024joC() == BufSrcType.CTriditionalStyle)
			{
				num = CharacterHelper.GetRelationalBasicCharacterId(num);
			}
			if (item._0024XZA() != num || p1.Master != null)
			{
				continue;
			}
			Grid2D p2 = item._0024yZA();
			if (!Grid2D._0024HFb(p2, Grid2D.Null) || !Grid2D._0024HFb(p2, Grid2D.Zero) || !Grid2D._0024HFb(p2, p1._0024GGC()))
			{
				if (list == null)
				{
					list = new List<IBufProvider>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			list = EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		return list;
	}

	public void _0024SGd(BattleTeamType p1, ParticularBufInfo p2)
	{
		ParticularBufProvider particularBufProvider = new ParticularBufProvider(p2);
		switch (p1)
		{
		case BattleTeamType.TeamA:
			_0024ow.Add(particularBufProvider);
			break;
		case BattleTeamType.TeamB:
			_0024pw.Add(particularBufProvider);
			break;
		}
		if (_0024qw._0024iad())
		{
			_0024wZA(p1, p2.CharId, p2.BufSrcType == BufSrcType.CTriditionalStyle)?._0024jHC(particularBufProvider);
		}
	}

	public void _0024tGd(BattleTeamType p1, int p2, int p3, BufSrcType p4)
	{
		switch (p1)
		{
		case BattleTeamType.TeamA:
		{
			int num2 = _0024ow.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024XZA() == p2 && particularBufProvider._0024JoC().Contains(p3));
			if (num2 >= 0)
			{
				_0024ow.RemoveAt(num2);
			}
			break;
		}
		case BattleTeamType.TeamB:
		{
			int num = _0024pw.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024XZA() == p2 && particularBufProvider._0024JoC().Contains(p3));
			if (num >= 0)
			{
				_0024pw.RemoveAt(num);
			}
			break;
		}
		}
		if (_0024qw._0024iad())
		{
			BattleActorChar battleActorChar = _0024wZA(p1, p2, p4 == BufSrcType.CTriditionalStyle);
			if (battleActorChar != null)
			{
				int p5 = ParticularBufProvider._0024YZA(p2, p3);
				battleActorChar._0024JHC(p4, p5);
			}
		}
	}

	protected BattleActorChar _0024wZA(BattleTeamType p1, int p2, bool p3)
	{
		foreach (BattleActorChar item in _0024Pw._0024PVC(p1))
		{
			int num = item._0024IJC();
			if (p3)
			{
				num = CharacterHelper.GetRelationalBasicCharacterId(num);
			}
			if (num == p2)
			{
				return item;
			}
		}
		return null;
	}
}
