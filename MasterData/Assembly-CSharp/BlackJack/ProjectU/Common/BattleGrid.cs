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

		public void _0024xH(GridType _1, BattleTeamType _1 = BattleTeamType.Env)
		{
			m_gridType = _1;
			m_gridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)m_gridType);
			m_teamType = _1;
		}
	}

	public class GridLink : DJLink
	{
		public BattleDir m_battleDir;

		public BattleGrid m_to;

		public GridLink(int _1, int _1, BattleDir _1, BattleGrid _1)
			: base(_1, _1, 1)
		{
			m_battleDir = _1;
			m_to = _1;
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

	public BattleGrid(BattleGridInfo _1, int _1)
		: base(_1)
	{
		_0024tF = _1;
		_0024uF = new GridOverwriteableInfo();
		_0024uF._0024xH(_1.GridType);
		_0024TF = new Grid2D(_1.X, _1.Y);
		_0024UF = _0024uF;
	}

	public bool Equals(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return Grid2D._0024ZEb(_0024TF, _1._0024TF);
	}

	public override int GetHashCode()
	{
		return _0024TF.GetHashCode();
	}

	public override string ToString()
	{
		return _0024TF.ToString();
	}

	private GridOverwriteableInfo _0024bH()
	{
		if (_0024UF == null)
		{
			return _0024uF;
		}
		return _0024UF;
	}

	public GridType _0024BH()
	{
		return _0024bH().m_gridType;
	}

	public GridType _0024cH()
	{
		return _0024uF.m_gridType;
	}

	public ConfigDataBattleGridTypeInfo _0024CH()
	{
		return _0024bH().m_gridTypeInfo;
	}

	public Grid2D _0024dH()
	{
		return _0024TF;
	}

	public void _0024DH(GridType _1, bool _1 = false, BattleTeamType _1 = BattleTeamType.Env, BattleActorFacilitie _1 = null)
	{
		if (_1)
		{
			_0024uF = new GridOverwriteableInfo();
			_0024uF._0024xH(_1, _1);
		}
		_0024UF = new GridOverwriteableInfo();
		_0024UF._0024xH(_1, _1);
		_0024vF = _1;
	}

	public void _0024eH()
	{
		_0024UF = null;
		_0024vF = null;
	}

	public BattleActorFacilitie _0024EH()
	{
		return _0024vF;
	}

	public bool _0024fH(BattleActorChar _1)
	{
		if (_1._0024OeC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024jH();
		if (battleActorChar != null && battleActorChar != _1 && !BattlePassiveMoveHelper._0024gCb(battleActorChar) && !battleActorChar._0024sEC())
		{
			return false;
		}
		if (!_1._0024oEC(this))
		{
			return false;
		}
		return true;
	}

	public bool _0024FH(MoveType _1, bool _1 = false)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = (_1 ? _0024uF.m_gridTypeInfo : _0024CH());
		switch (_1)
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

	public void _0024gH(BattleActorBase _1, BattleDir _1 = BattleDir.BattleDir_Up)
	{
		switch (_1._0024ebC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			_0024YF = (BattleActorChar)_1;
			_1._0024obC(_0024TF);
			_1._0024ObC(_1);
			_1._0024ZbC(this);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			_1._0024obC(_0024TF);
			_1._0024ObC(_1);
			_1._0024ZbC(this);
			break;
		}
	}

	public void _0024GH(BattleActorBase _1)
	{
		switch (_1._0024ebC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (_0024YF == _1)
			{
				_0024YF = null;
				_1._0024aBC(this);
			}
			break;
		case BattleActorType.Facilitie:
			if (_0024VF == _1)
			{
				_0024VF = null;
				_0024UF = null;
				_1._0024aBC(this);
			}
			else if (_0024xF == _1)
			{
				_0024xF = null;
				_1._0024aBC(this);
			}
			else if (_0024XF == _1)
			{
				_0024XF = null;
				_1._0024aBC(this);
			}
			else if (_0024yF == _1)
			{
				_0024yF = null;
				_1._0024aBC(this);
			}
			break;
		case BattleActorType.FaBao:
			break;
		}
	}

	public void _0024hH(BattleActorFacilitie _1)
	{
		_0024wF.Remove(_1);
	}

	public void _0024HH(BattleActorFacilitie _1)
	{
		if (!_0024wF.Contains(_1))
		{
			_0024wF.Add(_1);
		}
	}

	public void _0024iH(BattleActorBase _1, bool _1)
	{
		_1._0024ABC(this);
		if (_1._0024ebC() != BattleActorType.Facilitie && _1 is BattleActorChar battleActorChar)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024tNC();
			battleActorEnv._0024tad(_1, this);
			if (battleActorEnv._0024Tad())
			{
				_0024IH(battleActorChar, _1);
			}
			else
			{
				battleActorEnv._0024Uad(this, battleActorChar, _1);
			}
		}
	}

	public void _0024IH(BattleActorChar _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024VF != null)
		{
			_0024VF._0024UBA(_1, _1);
		}
		if (_0024xF != null)
		{
			_0024xF._0024GcA(_1, _1);
		}
		BattleActorFacilitie[] array = _0024wF.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != _0024VF)
			{
				array[i]._0024vBA(_1, _1);
			}
		}
	}

	public BattleActorChar _0024jH()
	{
		if (_0024ZF != null)
		{
			return _0024ZF._0024jH();
		}
		return _0024YF;
	}

	public bool _0024JH()
	{
		return _0024ZF != null;
	}

	public BattleGrid _0024kH()
	{
		return _0024ZF;
	}

	public void _0024KH()
	{
		_0024zF = true;
	}

	public IEnumerable<BattleGrid> _0024lH()
	{
		if (_0024nH())
		{
			return _0024ag;
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	public void _0024LH(BattleGrid _1)
	{
		if (_0024ag == null)
		{
			_0024ag = new List<BattleGrid>();
		}
		if (_1 != null && !_0024ag.Contains(_1))
		{
			_0024ag.Add(_1);
		}
	}

	public void _0024mH(BattleGrid _1)
	{
		_0024ZF = _1;
		_1._0024LH(this);
	}

	public void _0024MH()
	{
		_0024ZF = null;
		_0024zF = false;
		if (_0024ag != null)
		{
			_0024ag.Clear();
			_0024ag = null;
		}
	}

	public bool _0024nH()
	{
		return _0024zF;
	}

	public BattleActorFacilitie _0024NH()
	{
		return _0024VF;
	}

	public BattleActorGroundBuf _0024oH()
	{
		return _0024xF;
	}

	public BattleActorWeatherBuf _0024OH()
	{
		return _0024XF;
	}

	public BattleActorEnclosureBuf _0024pH()
	{
		return _0024yF;
	}

	public void _0024PH(BattleActorEnclosureBuf _1)
	{
		_0024yF = _1;
	}

	public void _0024qH(BattleActorFacilitie _1)
	{
		if (_0024VF != null && _0024VF != _1)
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024SEC();
			battleActorFacilitie._0024oab(battleActorFacilitie, false);
		}
		_0024VF = _1;
	}

	public void _0024QH(BattleActorGroundBuf _1)
	{
		if (_0024xF != null && _0024xF != _1)
		{
			BattleActorGroundBuf battleActorGroundBuf = _0024xF;
			_0024xF._0024SEC();
			battleActorGroundBuf._0024oab(battleActorGroundBuf, false);
		}
		_0024xF = _1;
		if (_0024xF != null)
		{
			_0024RH(_0024xF.Config);
		}
	}

	public void _0024rH(BattleActorWeatherBuf _1)
	{
		if (_0024XF != null && _0024XF != _1)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024XF;
			_0024XF._0024SEC();
			battleActorWeatherBuf._0024oab(battleActorWeatherBuf, false);
		}
		_0024XF = _1;
	}

	public void _0024RH(ConfigDataGroundBufInfo _1)
	{
		if (_0024VF != null && _0024sH(_1.Category, _0024VF.Config.Category))
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024SEC();
			battleActorFacilitie._0024oab(battleActorFacilitie, false);
		}
	}

	public static bool _0024sH(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataFacilitieSuppressRule(_1)?.SuppressCategorys.Contains(_1) ?? false;
	}

	public BattleActorBase _0024SH(int _1 = 0)
	{
		if (_0024JH())
		{
			return _0024ZF._0024SH(_1);
		}
		if (_1 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = _0024NH();
			if (battleActorFacilitie != null && battleActorFacilitie.CurrentState != null && (battleActorFacilitie.CurrentState.Config.CanBeSkillTarget & _1) != 0)
			{
				return battleActorFacilitie;
			}
		}
		return _0024jH();
	}

	public List<ZocInfo> _0024tH()
	{
		return _0024WF;
	}

	public IEnumerable<ZocInfo> _0024TH()
	{
		foreach (ZocInfo item in _0024WF)
		{
			if (item.m_zocSrcActor is BattleActorChar battleActorChar && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				yield return item;
			}
		}
	}

	public void _0024uH(ZocInfo _1)
	{
		_0024WF.Remove(_1);
	}

	public void _0024UH()
	{
		_0024WF.Clear();
	}

	public void _0024vH(ZocInfo _1)
	{
		_0024WF.Add(_1);
	}

	public bool _0024VH(int _1, BattleActorSourceType _1, BattleActorBase _1)
	{
		if (_1 != BattleActorSourceType.Summon)
		{
			return true;
		}
		foreach (ZocInfo item in _0024TH())
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo == null || configDataZocInfo.Type != ZocType.ZocType_BanCreateFacilityAndGround)
			{
				continue;
			}
			int num = configDataZocInfo.Params.get_Item(0);
			if (num == 0 || num == _1)
			{
				if (configDataZocInfo.ValidTargetFilterId == 0)
				{
					return false;
				}
				if (_1 != null && ActorBufTargetFilter._0024VT(item.m_zocSrcActor, _1, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024wH(BattleActorBase _1)
	{
		GridOverwriteableInfo gridOverwriteableInfo = _0024bH();
		if (BattleTeamTypeRelationship._0024gyA(_1._0024kbC(), gridOverwriteableInfo.m_teamType))
		{
			return true;
		}
		return (gridOverwriteableInfo.m_gridTypeInfo.GridStayFlags & 4) == 0;
	}

	public static BattleDir _0024WH(BattleDir _1)
	{
		return _1 switch
		{
			BattleDir.BattleDir_Up => BattleDir.BattleDir_Down, 
			BattleDir.BattleDir_Right => BattleDir.BattleDir_Left, 
			BattleDir.BattleDir_Down => BattleDir.BattleDir_Up, 
			BattleDir.BattleDir_Left => BattleDir.BattleDir_Right, 
			_ => BattleDir.BattleDir_Up, 
		};
	}

	public int _0024YZc()
	{
		return _0024TF.X;
	}

	public int _0024zZc()
	{
		return _0024TF.Y;
	}
}
