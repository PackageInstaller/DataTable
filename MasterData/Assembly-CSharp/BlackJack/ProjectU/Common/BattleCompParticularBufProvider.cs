using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider : BattleCompBase, IBattleCompParticularBufProvider, IBattleCompBase
{
	private readonly List<ParticularBufInfo> _0024uV = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024UV = new List<ParticularBufProvider>();

	private readonly List<ParticularBufInfo> _0024vV = new List<ParticularBufInfo>();

	private readonly List<ParticularBufProvider> _0024VV = new List<ParticularBufProvider>();

	private IBattleCompActorContainer _0024wV;

	private IBattleCompFightBase _0024WV;

	public BattleCompParticularBufProvider(IBattleCompOwner _1, IList<ParticularBufInfo> _1, IList<ParticularBufInfo> _1)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024uV = new List<ParticularBufInfo>(_1);
		}
		if (_1 != null)
		{
			_0024vV = new List<ParticularBufInfo>(_1);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024PzA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_owner._0024tyC()._0024VwC().m_attackCampParticularBufInfos.AddRange(_0024uV);
		m_owner._0024tyC()._0024VwC().m_defendCampParticularBufInfos.AddRange(_0024vV);
		_0024wV = m_owner._0024pyC();
		_0024WV = m_owner._0024RyC();
		return true;
	}

	protected void _0024PzA()
	{
		foreach (ParticularBufInfo item3 in _0024uV)
		{
			ParticularBufProvider item = new ParticularBufProvider(item3);
			_0024UV.Add(item);
		}
		foreach (ParticularBufInfo item4 in _0024vV)
		{
			ParticularBufProvider item2 = new ParticularBufProvider(item4);
			_0024VV.Add(item2);
		}
	}

	public virtual List<IBufProvider> _0024obd(BattleActorChar _1)
	{
		List<IBufProvider> list = null;
		List<ParticularBufProvider> list2 = null;
		if (_1._0024kbC()._0024GyA())
		{
			list2 = _0024UV;
		}
		else if (_1._0024kbC()._0024hyA())
		{
			list2 = _0024VV;
		}
		if (list2 == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		foreach (ParticularBufProvider item in list2)
		{
			int num = _1._0024QeC();
			if (item._0024oIC() == BufSrcType.CTriditionalStyle)
			{
				num = CharacterHelper.GetRelationalBasicCharacterId(num);
			}
			if (item._0024RzA() != num || _1.Master != null)
			{
				continue;
			}
			Grid2D grid2D = item._0024szA();
			if (!Grid2D._0024afb(grid2D, Grid2D.Null) || !Grid2D._0024afb(grid2D, Grid2D.Zero) || !Grid2D._0024afb(grid2D, _1._0024pbC()))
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

	public void _0024Obd(BattleTeamType _1, ParticularBufInfo _1)
	{
		ParticularBufProvider particularBufProvider = new ParticularBufProvider(_1);
		switch (_1)
		{
		case BattleTeamType.TeamA:
			_0024UV.Add(particularBufProvider);
			break;
		case BattleTeamType.TeamB:
			_0024VV.Add(particularBufProvider);
			break;
		}
		if (_0024WV._0024fUC())
		{
			_0024qzA(_1, _1.CharId, _1.BufSrcType == BufSrcType.CTriditionalStyle)?._0024RcC(particularBufProvider);
		}
	}

	public void _0024pbd(BattleTeamType _1, int _1, int _1, BufSrcType _1)
	{
		switch (_1)
		{
		case BattleTeamType.TeamA:
		{
			int num2 = _0024UV.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024RzA() == _1 && particularBufProvider._0024OIC().Contains(_1));
			if (num2 >= 0)
			{
				_0024UV.RemoveAt(num2);
			}
			break;
		}
		case BattleTeamType.TeamB:
		{
			int num = _0024VV.FindIndex((ParticularBufProvider particularBufProvider) => particularBufProvider._0024RzA() == _1 && particularBufProvider._0024OIC().Contains(_1));
			if (num >= 0)
			{
				_0024VV.RemoveAt(num);
			}
			break;
		}
		}
		if (_0024WV._0024fUC())
		{
			BattleActorChar battleActorChar = _0024qzA(_1, _1, _1 == BufSrcType.CTriditionalStyle);
			if (battleActorChar != null)
			{
				int num3 = ParticularBufProvider._0024SzA(_1, _1);
				battleActorChar._0024scC(_1, num3);
			}
		}
	}

	protected BattleActorChar _0024qzA(BattleTeamType _1, int _1, bool _1)
	{
		foreach (BattleActorChar item in _0024wV._0024MqC(_1))
		{
			int num = item._0024QeC();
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
