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

		public void _0024XH(GridType _1, BattleTeamType _1 = BattleTeamType.Env)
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
		_0024uF._0024XH(_1.GridType);
		_0024TF = new Grid2D(_1.X, _1.Y);
		_0024UF = _0024uF;
	}

	public bool Equals(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return Grid2D._0024bfb(_0024TF, _1._0024TF);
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

	public void _0024eH(GridType _1, bool _1 = false, BattleTeamType _1 = BattleTeamType.Env, BattleActorFacilitie _1 = null)
	{
		if (_1)
		{
			_0024uF = new GridOverwriteableInfo();
			_0024uF._0024XH(_1, _1);
		}
		_0024UF = new GridOverwriteableInfo();
		_0024UF._0024XH(_1, _1);
		_0024vF = _1;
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

	public bool _0024FH(BattleActorChar _1)
	{
		if (_1._0024kIC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024JH();
		if (battleActorChar != null && battleActorChar != _1 && !BattlePassiveMoveHelper._0024HCb(battleActorChar) && !battleActorChar._0024ojC())
		{
			return false;
		}
		if (!_1._0024kjC(this))
		{
			return false;
		}
		return true;
	}

	public bool _0024gH(MoveType _1, bool _1 = false)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = (_1 ? _0024uF.m_gridTypeInfo : _0024dH());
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

	public void _0024GH(BattleActorBase _1, BattleDir _1 = BattleDir.BattleDir_Up)
	{
		switch (_1._0024aFC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			_0024YF = (BattleActorChar)_1;
			_1._0024kFC(_0024TF);
			_1._0024KFC(_1);
			_1._0024VFC(this);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			_1._0024kFC(_0024TF);
			_1._0024KFC(_1);
			_1._0024VFC(this);
			break;
		}
	}

	public void _0024hH(BattleActorBase _1)
	{
		switch (_1._0024aFC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (_0024YF == _1)
			{
				_0024YF = null;
				_1._0024wFC(this);
			}
			break;
		case BattleActorType.Facilitie:
			if (_0024VF == _1)
			{
				_0024VF = null;
				_0024UF = null;
				_1._0024wFC(this);
			}
			else if (_0024xF == _1)
			{
				_0024xF = null;
				_1._0024wFC(this);
			}
			else if (_0024XF == _1)
			{
				_0024XF = null;
				_1._0024wFC(this);
			}
			else if (_0024yF == _1)
			{
				_0024yF = null;
				_1._0024wFC(this);
			}
			break;
		case BattleActorType.FaBao:
			break;
		}
	}

	public void _0024HH(BattleActorFacilitie _1)
	{
		_0024wF.Remove(_1);
	}

	public void _0024iH(BattleActorFacilitie _1)
	{
		if (!_0024wF.Contains(_1))
		{
			_0024wF.Add(_1);
		}
	}

	public void _0024IH(BattleActorBase _1, bool _1)
	{
		_1._0024WFC(this);
		if (_1._0024aFC() != BattleActorType.Facilitie && _1 is BattleActorChar battleActorChar)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024qsC();
			battleActorEnv._0024vEd(_1, this);
			if (battleActorEnv._0024VEd())
			{
				_0024jH(battleActorChar, _1);
			}
			else
			{
				battleActorEnv._0024WEd(this, battleActorChar, _1);
			}
		}
	}

	public void _0024jH(BattleActorChar _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024VF != null)
		{
			_0024VF._0024sBA(_1, _1);
		}
		if (_0024xF != null)
		{
			_0024xF._0024ecA(_1, _1);
		}
		BattleActorFacilitie[] array = _0024wF.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != _0024VF)
			{
				array[i]._0024SBA(_1, _1);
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

	public void _0024mH(BattleGrid _1)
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

	public void _0024MH(BattleGrid _1)
	{
		_0024ZF = _1;
		_1._0024mH(this);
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

	public void _0024qH(BattleActorEnclosureBuf _1)
	{
		_0024yF = _1;
	}

	public void _0024QH(BattleActorFacilitie _1)
	{
		if (_0024VF != null && _0024VF != _1)
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024OjC();
			battleActorFacilitie._0024Pab(battleActorFacilitie, false);
		}
		_0024VF = _1;
	}

	public void _0024rH(BattleActorGroundBuf _1)
	{
		if (_0024xF != null && _0024xF != _1)
		{
			BattleActorGroundBuf battleActorGroundBuf = _0024xF;
			_0024xF._0024OjC();
			battleActorGroundBuf._0024Pab(battleActorGroundBuf, false);
		}
		_0024xF = _1;
		if (_0024xF != null)
		{
			_0024sH(_0024xF.Config);
		}
	}

	public void _0024RH(BattleActorWeatherBuf _1)
	{
		if (_0024XF != null && _0024XF != _1)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024XF;
			_0024XF._0024OjC();
			battleActorWeatherBuf._0024Pab(battleActorWeatherBuf, false);
		}
		_0024XF = _1;
	}

	public void _0024sH(ConfigDataGroundBufInfo _1)
	{
		if (_0024VF != null && _0024SH(_1.Category, _0024VF.Config.Category))
		{
			BattleActorFacilitie battleActorFacilitie = _0024VF;
			_0024VF._0024OjC();
			battleActorFacilitie._0024Pab(battleActorFacilitie, false);
		}
	}

	public static bool _0024SH(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataFacilitieSuppressRule(_1)?.SuppressCategorys.Contains(_1) ?? false;
	}

	public BattleActorBase _0024tH(int _1 = 0)
	{
		if (_0024kH())
		{
			return _0024ZF._0024tH(_1);
		}
		if (_1 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = _0024oH();
			if (battleActorFacilitie != null && battleActorFacilitie.CurrentState != null && (battleActorFacilitie.CurrentState.Config.CanBeSkillTarget & _1) != 0)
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
			if (item.m_zocSrcActor is BattleActorChar battleActorChar && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
			{
				yield return item;
			}
		}
	}

	public void _0024UH(ZocInfo _1)
	{
		_0024WF.Remove(_1);
	}

	public void _0024vH()
	{
		_0024WF.Clear();
	}

	public void _0024VH(ZocInfo _1)
	{
		_0024WF.Add(_1);
	}

	public bool _0024wH(int _1, BattleActorSourceType _1, BattleActorBase _1)
	{
		if (_1 != BattleActorSourceType.Summon)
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
			if (num == 0 || num == _1)
			{
				if (configDataZocInfo.ValidTargetFilterId == 0)
				{
					return false;
				}
				if (_1 != null && ActorBufTargetFilter._0024vT(item.m_zocSrcActor, _1, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024WH(BattleActorBase _1)
	{
		GridOverwriteableInfo gridOverwriteableInfo = _0024BH();
		if (BattleTeamTypeRelationship._0024HyA(_1._0024gFC(), gridOverwriteableInfo.m_teamType))
		{
			return true;
		}
		return (gridOverwriteableInfo.m_gridTypeInfo.GridStayFlags & 4) == 0;
	}

	public static BattleDir _0024xH(BattleDir _1)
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

	public int _0024ueC()
	{
		return _0024TF.X;
	}

	public int _0024UeC()
	{
		return _0024TF.Y;
	}
}
