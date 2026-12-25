using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public class BattleGrid : DJNode, IEquatable<BattleGrid>, IGrid
{
	private class GridOverwriteableInfo
	{
		public GridType m_gridType;

		public ConfigDataBattleGridTypeInfo m_gridTypeInfo;

		public BattleTeamType m_teamType = BattleTeamType.Env;

		public void _0024XH(GridType p1, BattleTeamType p2 = BattleTeamType.Env)
		{
			m_gridType = p1;
			m_gridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)m_gridType);
			m_teamType = p2;
		}
	}

	public class GridLink : DJLink
	{
		public BattleDir m_battleDir;

		public BattleGrid m_to;

		public GridLink(int p1, int p2, BattleDir p3, BattleGrid p4)
			: base(p1, p2, 1)
		{
			m_battleDir = p3;
			m_to = p4;
		}
	}

	private BattleGridInfo _0024tF;

	private readonly Grid2D _0024TF;

	private GridOverwriteableInfo _0024uF;

	private GridOverwriteableInfo _0024UF;

	private BattleActorFacilitie _0024vF;

	private BattleActorFacilitie _0024VF;

	private List<BattleActorFacilitie> _0024wF = new List<BattleActorFacilitie>();

	private List<ZocInfo> _0024WF = new List<ZocInfo>();

	private BattleActorGroundBuf _0024xF;

	private BattleActorWeatherBuf _0024XF;

	private BattleActorEnclosureBuf _0024yF;

	private BattleActorChar _0024YF;

	private bool _0024zF;

	private BattleGrid _0024ZF;

	private List<BattleGrid> _0024ag;

	public BattleGrid(BattleGridInfo p1, int p2)
		: base(p2)
	{
		_0024tF = p1;
		_0024uF = new GridOverwriteableInfo();
		_0024uF._0024XH(p1.GridType);
		_0024TF = new Grid2D(p1.X, p1.Y);
		_0024UF = _0024uF;
	}

	public bool Equals(BattleGrid p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return Grid2D._0024hFb(_0024TF, p1._0024TF);
	}

	public override int GetHashCode()
	{
		return _0024TF.GetHashCode();
	}

	public override string ToString()
	{
		return _0024TF.ToString();
	}

	private GridOverwriteableInfo _0024BH()
	{
		if (_0024UF == null)
		{
			return _0024uF;
		}
		return _0024UF;
	}

	public GridType _0024cH()
	{
		return _0024BH().m_gridType;
	}

	public GridType _0024CH()
	{
		return _0024uF.m_gridType;
	}

	public ConfigDataBattleGridTypeInfo _0024dH()
	{
		return _0024BH().m_gridTypeInfo;
	}

	public Grid2D _0024DH()
	{
		return _0024TF;
	}

	public void _0024eH(GridType p1, bool p2 = false, BattleTeamType p3 = BattleTeamType.Env, BattleActorFacilitie p4 = null)
	{
		if (p2)
		{
			_0024uF = new GridOverwriteableInfo();
			_0024uF._0024XH(p1, p3);
		}
		_0024UF = new GridOverwriteableInfo();
		_0024UF._0024XH(p1, p3);
		_0024vF = p4;
	}

	public void _0024EH()
	{
		_0024UF = null;
		_0024vF = null;
	}

	public BattleActorFacilitie _0024fH()
	{
		return _0024vF;
	}

	public bool _0024FH(BattleActorChar p1)
	{
		if (p1._0024gJC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024JH();
		if (battleActorChar != null && battleActorChar != p1 && !BattlePassiveMoveHelper._0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
		{
			return false;
		}
		if (!p1._0024gkC(this))
		{
			return false;
		}
		return true;
	}

	public bool _0024gH(MoveType p1, bool p2 = false)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = (p2 ? _0024uF.m_gridTypeInfo : _0024dH());
		switch (p1)
		{
		case MoveType.MoveType_Fly:
		case MoveType.MoveType_FlyJump:
			if ((configDataBattleGridTypeInfo.GridStayFlags & 2) != 0)
			{
				return true;
			}
			break;
		case MoveType.MoveType_Walk:
		case MoveType.MoveType_QingKuang:
		case MoveType.MoveType_Jump:
			if ((configDataBattleGridTypeInfo.GridStayFlags & 1) != 0)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024GH(BattleActorBase p1, BattleDir p2 = BattleDir.BattleDir_Up)
	{
		switch (p1._0024VgC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			_0024YF = (BattleActorChar)p1;
			p1._0024FGC(_0024TF);
			p1._0024gGC(p2);
			p1._0024rGC(this);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			p1._0024FGC(_0024TF);
			p1._0024gGC(p2);
			p1._0024rGC(this);
			break;
		}
	}

	public void _0024hH(BattleActorBase p1)
	{
		switch (p1._0024VgC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (_0024YF == p1)
			{
				_0024YF = null;
				p1._0024RGC(this);
			}
			break;
		case BattleActorType.Facilitie:
			if (_0024VF == p1)
			{
				_0024VF = null;
				_0024UF = null;
				p1._0024RGC(this);
			}
			else if (_0024xF == p1)
			{
				_0024xF = null;
				p1._0024RGC(this);
			}
			else if (_0024XF == p1)
			{
				_0024XF = null;
				p1._0024RGC(this);
			}
			else if (_0024yF == p1)
			{
				_0024yF = null;
				p1._0024RGC(this);
			}
			break;
		case BattleActorType.FaBao:
			break;
		}
	}

	public void _0024HH(BattleActorFacilitie p1)
	{
		_0024wF.Remove(p1);
	}

	public void _0024iH(BattleActorFacilitie p1)
	{
		if (!_0024wF.Contains(p1))
		{
			_0024wF.Add(p1);
		}
	}

	public void _0024IH(BattleActorBase p1, bool p2)
	{
		p1._0024sGC(this);
		if (p1._0024VgC() != BattleActorType.Facilitie && p1 is BattleActorChar battleActorChar)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
			battleActorEnv._0024xFd(p1, this);
			if (battleActorEnv._0024XFd())
			{
				_0024jH(battleActorChar, p2);
			}
			else
			{
				battleActorEnv._0024YFd(this, battleActorChar, p2);
			}
		}
	}

	public void _0024jH(BattleActorChar p1, bool p2)
	{
		if (p1 == null)
		{
			return;
		}
		if (_0024VF != null)
		{
			_0024VF._0024xBA(p1, p2);
		}
		if (_0024xF != null)
		{
			_0024xF._0024jcA(p1, p2);
		}
		BattleActorFacilitie[] array = _0024wF.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != _0024VF)
			{
				array[i]._0024XBA(p1, p2);
			}
		}
	}

	public BattleActorChar _0024JH()
	{
		if (_0024ZF != null)
		{
			return _0024ZF._0024JH();
		}
		return _0024YF;
	}

	public bool _0024kH()
	{
		return _0024ZF != null;
	}

	public BattleGrid _0024KH()
	{
		return _0024ZF;
	}

	public void _0024lH()
	{
		_0024zF = true;
	}

	public IEnumerable<BattleGrid> _0024LH()
	{
		if (_0024NH())
		{
			return _0024ag;
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	public void _0024mH(BattleGrid p1)
	{
		if (_0024ag == null)
		{
			_0024ag = new List<BattleGrid>();
		}
		if (p1 != null && !_0024ag.Contains(p1))
		{
			_0024ag.Add(p1);
		}
	}

	public void _0024MH(BattleGrid p1)
	{
		_0024ZF = p1;
		p1._0024mH(this);
	}

	public void _0024nH()
	{
		_0024ZF = null;
		_0024zF = false;
		if (_0024ag != null)
		{
			_0024ag.Clear();
			_0024ag = null;
		}
	}

	public bool _0024NH()
	{
		return _0024zF;
	}

	public BattleActorFacilitie _0024oH()
	{
		return _0024VF;
	}

	public BattleActorGroundBuf _0024OH()
	{
		return _0024xF;
	}

	public BattleActorWeatherBuf _0024pH()
	{
		return _0024XF;
	}

	public BattleActorEnclosureBuf _0024PH()
	{
		return _0024yF;
	}

	public void _0024qH(BattleActorEnclosureBuf p1)
	{
		_0024yF = p1;
	}

	public void _0024QH(BattleActorFacilitie p1)
	{
		if (_0024VF != null && _0024VF != p1)
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024KkC();
			battleActorFacilitie._0024uAb(battleActorFacilitie, p3: false);
		}
		_0024VF = p1;
	}

	public void _0024rH(BattleActorGroundBuf p1)
	{
		if (_0024xF != null && _0024xF != p1)
		{
			BattleActorGroundBuf battleActorGroundBuf = _0024xF;
			_0024xF._0024KkC();
			battleActorGroundBuf._0024uAb(battleActorGroundBuf, p3: false);
		}
		_0024xF = p1;
		if (_0024xF != null)
		{
			_0024sH(_0024xF.Config);
		}
	}

	public void _0024RH(BattleActorWeatherBuf p1)
	{
		if (_0024XF != null && _0024XF != p1)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024XF;
			_0024XF._0024KkC();
			battleActorWeatherBuf._0024uAb(battleActorWeatherBuf, p3: false);
		}
		_0024XF = p1;
	}

	public void _0024sH(ConfigDataGroundBufInfo p1)
	{
		if (_0024VF != null && _0024SH(p1.Category, _0024VF.Config.Category))
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024KkC();
			battleActorFacilitie._0024uAb(battleActorFacilitie, p3: false);
		}
	}

	public static bool _0024SH(int p1, int p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataFacilitieSuppressRule(p1)?.SuppressCategorys.Contains(p2) ?? false;
	}

	public BattleActorBase _0024tH(int p1 = 0)
	{
		if (_0024kH())
		{
			return _0024ZF._0024tH(p1);
		}
		if (p1 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = _0024oH();
			if (battleActorFacilitie != null && battleActorFacilitie.CurrentState != null && (battleActorFacilitie.CurrentState.Config.CanBeSkillTarget & p1) != 0)
			{
				return battleActorFacilitie;
			}
		}
		return _0024JH();
	}

	public List<ZocInfo> _0024TH()
	{
		return _0024WF;
	}

	public IEnumerable<ZocInfo> _0024uH()
	{
		foreach (ZocInfo item in _0024WF)
		{
			if (item.m_zocSrcActor is BattleActorChar battleActorChar && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				yield return item;
			}
		}
	}

	public void _0024UH(ZocInfo p1)
	{
		_0024WF.Remove(p1);
	}

	public void _0024vH()
	{
		_0024WF.Clear();
	}

	public void _0024VH(ZocInfo p1)
	{
		_0024WF.Add(p1);
	}

	public bool _0024wH(int p1, BattleActorSourceType p2, BattleActorBase p3)
	{
		if (p2 != BattleActorSourceType.Summon)
		{
			return true;
		}
		foreach (ZocInfo item in _0024uH())
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo == null || configDataZocInfo.Type != ZocType.ZocType_BanCreateFacilityAndGround)
			{
				continue;
			}
			int num = configDataZocInfo.Params.get_Item(0);
			if (num == 0 || num == p1)
			{
				if (configDataZocInfo.ValidTargetFilterId == 0)
				{
					return false;
				}
				if (p3 != null && ActorBufTargetFilter._0024vx(item.m_zocSrcActor, p3, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024WH(BattleActorBase p1)
	{
		GridOverwriteableInfo gridOverwriteableInfo = _0024BH();
		if (BattleTeamTypeRelationship._0024BYA(p1._0024BGC(), gridOverwriteableInfo.m_teamType))
		{
			return true;
		}
		return (gridOverwriteableInfo.m_gridTypeInfo.GridStayFlags & 4) == 0;
	}

	public static BattleDir _0024xH(BattleDir p1)
	{
		return p1 switch
		{
			BattleDir.BattleDir_Up => BattleDir.BattleDir_Down, 
			BattleDir.BattleDir_Right => BattleDir.BattleDir_Left, 
			BattleDir.BattleDir_Down => BattleDir.BattleDir_Up, 
			BattleDir.BattleDir_Left => BattleDir.BattleDir_Right, 
			_ => BattleDir.BattleDir_Up, 
		};
	}

	public int _0024PfC()
	{
		return _0024TF.X;
	}

	public int _0024qfC()
	{
		return _0024TF.Y;
	}
}
