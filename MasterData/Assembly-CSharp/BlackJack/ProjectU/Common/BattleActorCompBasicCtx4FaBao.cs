using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBasicCtx4FaBao : BattleActorCompBase, IBattleActorCompBasicCtx, IBattleActorComp, ICommonActorComp, IBattleActorBasicCtx, ICommonActorBasicCtx
{
	protected BattleActorSourceType m_sourceType;

	protected BattleActorType m_actorType;

	protected int m_actorId;

	protected BattleTeamBase m_battleTeam;

	protected Grid2D m_loaction;

	protected BattleDir m_battleDir;

	public BattleActorCompBasicCtx4FaBao(IBattleActorCompOwner _1, BattleActorSourceType _1, BattleActorType _1, int _1)
		: base(_1)
	{
		m_sourceType = _1;
		m_actorType = _1;
		m_actorId = _1;
	}

	public void _0024dbC(int _1 = 1)
	{
	}

	public BattleActorSourceType _0024DbC()
	{
		return m_sourceType;
	}

	public BattleActorType _0024ebC()
	{
		return m_actorType;
	}

	public int _0024EbC()
	{
		return m_actorId;
	}

	public void _0024jbC(BattleTeamBase _1)
	{
		m_battleTeam = _1;
	}

	public int _0024JbC()
	{
		return m_battleTeam._0024JHA();
	}

	public BattleTeamType _0024kbC()
	{
		return m_battleTeam._0024kHA();
	}

	public BattleTeamBase _0024KbC()
	{
		return m_battleTeam;
	}

	public bool _0024LbC()
	{
		if (m_battleTeam == null)
		{
			return false;
		}
		foreach (BattleActorBase item in m_battleTeam._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024OeC() && battleActorChar._0024LbC())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024mbC()
	{
		return false;
	}

	public bool _0024MbC()
	{
		return false;
	}

	public List<int> _0024nbC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024NbC(Grid2D _1, BattleDir _1)
	{
		_0024obC(_1);
		_0024ObC(_1);
	}

	public void _0024obC(Grid2D _1)
	{
		m_loaction = _1;
	}

	public void _0024ObC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public Grid2D _0024pbC()
	{
		return m_loaction;
	}

	public BattleDir _0024PbC()
	{
		return m_battleDir;
	}

	public BattleDir _0024qbC(Grid2D _1)
	{
		return m_battleDir;
	}

	public bool _0024QbC()
	{
		return false;
	}

	public bool _0024rbC()
	{
		return false;
	}

	public int _0024RbC()
	{
		return 0;
	}

	public void _0024sbC(int _1)
	{
	}

	public bool _0024SbC()
	{
		return false;
	}

	public void _0024tbC()
	{
	}

	public bool _0024RkC()
	{
		return false;
	}

	public bool _0024skC()
	{
		return true;
	}

	public void _0024SkC()
	{
	}

	public void _0024tkC()
	{
	}

	public void _0024TkC(IEnumerable<int> _1)
	{
	}

	public void _0024ukC()
	{
	}

	public void _0024UkC(DamageInfo _1)
	{
	}

	public BattleActorBase _0024vkC()
	{
		return null;
	}

	public DamageSourceInfo _0024VkC()
	{
		return DamageSourceInfo.None;
	}

	public BattleActorBase _0024wkC()
	{
		return null;
	}

	public void _0024WkC()
	{
	}

	public void _0024xkC()
	{
	}

	public void _0024XkC()
	{
	}

	public void _0024ykC()
	{
	}

	public bool _0024YkC()
	{
		return false;
	}

	public void _0024zkC()
	{
	}
}
