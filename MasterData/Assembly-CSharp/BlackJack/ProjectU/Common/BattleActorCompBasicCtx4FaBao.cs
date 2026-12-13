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

	public void _0024zfC(int _1 = 1)
	{
	}

	public BattleActorSourceType _0024ZfC()
	{
		return m_sourceType;
	}

	public BattleActorType _0024aFC()
	{
		return m_actorType;
	}

	public int _0024AFC()
	{
		return m_actorId;
	}

	public void _0024fFC(BattleTeamBase _1)
	{
		m_battleTeam = _1;
	}

	public int _0024FFC()
	{
		return m_battleTeam._0024GHA();
	}

	public BattleTeamType _0024gFC()
	{
		return m_battleTeam._0024hHA();
	}

	public BattleTeamBase _0024GFC()
	{
		return m_battleTeam;
	}

	public bool _0024HFC()
	{
		if (m_battleTeam == null)
		{
			return false;
		}
		foreach (BattleActorBase item in m_battleTeam._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024kIC() && battleActorChar._0024HFC())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024iFC()
	{
		return false;
	}

	public bool _0024IFC()
	{
		return false;
	}

	public List<int> _0024jFC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024JFC(Grid2D _1, BattleDir _1)
	{
		_0024kFC(_1);
		_0024KFC(_1);
	}

	public void _0024kFC(Grid2D _1)
	{
		m_loaction = _1;
	}

	public void _0024KFC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public Grid2D _0024lFC()
	{
		return m_loaction;
	}

	public BattleDir _0024LFC()
	{
		return m_battleDir;
	}

	public BattleDir _0024mFC(Grid2D _1)
	{
		return m_battleDir;
	}

	public bool _0024MFC()
	{
		return false;
	}

	public bool _0024nFC()
	{
		return false;
	}

	public int _0024NFC()
	{
		return 0;
	}

	public void _0024oFC(int _1)
	{
	}

	public bool _0024OFC()
	{
		return false;
	}

	public void _0024pFC()
	{
	}

	public bool _0024oOC()
	{
		return false;
	}

	public bool _0024OOC()
	{
		return true;
	}

	public void _0024pOC()
	{
	}

	public void _0024POC()
	{
	}

	public void _0024qOC(IEnumerable<int> _1)
	{
	}

	public void _0024QOC()
	{
	}

	public void _0024rOC(DamageInfo _1)
	{
	}

	public BattleActorBase _0024ROC()
	{
		return null;
	}

	public DamageSourceInfo _0024sOC()
	{
		return DamageSourceInfo.None;
	}

	public BattleActorBase _0024SOC()
	{
		return null;
	}

	public void _0024tOC()
	{
	}

	public void _0024TOC()
	{
	}

	public void _0024uOC()
	{
	}

	public void _0024UOC()
	{
	}

	public bool _0024vOC()
	{
		return false;
	}

	public void _0024VOC()
	{
	}
}
