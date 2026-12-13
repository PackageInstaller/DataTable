using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider : BattleCompBase, IBattleCompParticularBufProvider, IBattleCompBase
{
	private readonly List<ParticularBufInfo> _0024xV = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024XV = new List<ParticularBufProvider>();

	private readonly List<ParticularBufInfo> _0024yV = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024YV = new List<ParticularBufProvider>();

	private IBattleCompActorContainer _0024zV;

	private IBattleCompFightBase _0024ZV;

	public BattleCompParticularBufProvider(IBattleCompOwner _1, IList<ParticularBufInfo> _1, IList<ParticularBufInfo> _1)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024xV = new List<ParticularBufInfo>(_1);
		}
		if (_1 != null)
		{
			_0024yV = new List<ParticularBufInfo>(_1);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024rzA();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_owner._0024vCd()._0024XAd().m_attackCampParticularBufInfos.AddRange(_0024xV);
		m_owner._0024vCd()._0024XAd().m_defendCampParticularBufInfos.AddRange(_0024yV);
		_0024zV = m_owner._0024rCd();
		_0024ZV = m_owner._0024TCd();
		return true;
	}

	protected void _0024rzA()
	{
		foreach (ParticularBufInfo item3 in _0024xV)
		{
			ParticularBufProvider item = new ParticularBufProvider(item3);
			_0024XV.Add(item);
		}
		foreach (ParticularBufInfo item4 in _0024yV)
		{
			ParticularBufProvider item2 = new ParticularBufProvider(item4);
			_0024YV.Add(item2);
		}
	}

	public virtual List<IBufProvider> _0024qFd(BattleActorChar _1)
	{
		List<IBufProvider> list = null;
		List<ParticularBufProvider> list2 = null;
		if (_1._0024gFC()._0024iyA())
		{
			list2 = _0024XV;
		}
		else if (_1._0024gFC()._0024IyA())
		{
			list2 = _0024YV;
		}
		if (list2 == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		foreach (ParticularBufProvider item in list2)
		{
			int num = _1._0024MIC();
			if (item._0024KnC() == BufSrcType.CTriditionalStyle)
			{
				num = CharacterHelper.GetRelationalBasicCharacterId(num);
			}
			if (item._0024tzA() != num || _1.Master != null)
			{
				continue;
			}
			Grid2D grid2D = item._0024TzA();
			if (!Grid2D._0024Bfb(grid2D, Grid2D.Null) || !Grid2D._0024Bfb(grid2D, Grid2D.Zero) || !Grid2D._0024Bfb(grid2D, _1._0024lFC()))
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

	public void _0024QFd(BattleTeamType _1, ParticularBufInfo _1)
	{
		ParticularBufProvider particularBufProvider = new ParticularBufProvider(_1);
		switch (_1)
		{
		case BattleTeamType.TeamA:
			_0024XV.Add(particularBufProvider);
			break;
		case BattleTeamType.TeamB:
			_0024YV.Add(particularBufProvider);
			break;
		}
		if (_0024ZV._0024hzC())
		{
			_0024RzA(_1, _1.CharId, _1.BufSrcType == BufSrcType.CTriditionalStyle)?._0024nGC(particularBufProvider);
		}
	}

	public void _0024rFd(BattleTeamType _1, int _1, int _1, BufSrcType _1)
	{
		switch (_1)
		{
		case BattleTeamType.TeamA:
		{
			int num2 = _0024XV.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024tzA() == _1 && particularBufProvider._0024lnC().Contains(_1));
			if (num2 >= 0)
			{
				_0024XV.RemoveAt(num2);
			}
			break;
		}
		case BattleTeamType.TeamB:
		{
			int num = _0024YV.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024tzA() == _1 && particularBufProvider._0024lnC().Contains(_1));
			if (num >= 0)
			{
				_0024YV.RemoveAt(num);
			}
			break;
		}
		}
		if (_0024ZV._0024hzC())
		{
			BattleActorChar battleActorChar = _0024RzA(_1, _1, _1 == BufSrcType.CTriditionalStyle);
			if (battleActorChar != null)
			{
				int num3 = ParticularBufProvider._0024uzA(_1, _1);
				battleActorChar._0024NGC(_1, num3);
			}
		}
	}

	protected BattleActorChar _0024RzA(BattleTeamType _1, int _1, bool _1)
	{
		foreach (BattleActorChar item in _0024zV._0024pUC(_1))
		{
			int num = item._0024MIC();
			if (_1)
			{
				num = CharacterHelper.GetRelationalBasicCharacterId(num);
			}
			if (num == _1)
			{
				return item;
			}
		}
		return null;
	}
}
