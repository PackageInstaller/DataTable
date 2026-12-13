using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompActorContainer : BattleCompBase, IBattleCompActorContainer, IBattleCompBase, IBattleActorContainer, IBattleEventProcessor
{
	private Dictionary<ControllerId, BattleActorSouShenMonsterRefiner> _0024gq;

	private List<BattleActorChar> _0024Gq = new List<BattleActorChar>(100);

	private List<BattleActorChar> _0024hq = new List<BattleActorChar>(100);

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompMap m_compMap;

	protected new IBattleCompBasicCtx m_compBasicCtx;

	protected List<BattleTeamBase> m_teamList = new List<BattleTeamBase>();

	protected const int ActorSeqId = 1000;

	protected HashSet<int> m_usedActorIds = new HashSet<int>();

	protected int m_playerTeamIdSeqId;

	protected static readonly int PlayerTeamIdMax = 9;

	protected static readonly int NpcTeamIdStart = PlayerTeamIdMax + 1;

	protected Dictionary<string, BattleTeamPlayer> m_playerCtxKey2PlayerTeam = new Dictionary<string, BattleTeamPlayer>();

	protected Dictionary<int, List<BattleActorCharHiddenInfo>> m_mapRefreshGroupActor = new Dictionary<int, List<BattleActorCharHiddenInfo>>();

	protected int m_iCurActivatedGroup;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	private readonly ListPool<BattleActorChar> _0024Hq = new ListPool<BattleActorChar>();

	private List<BattleActorChar> _0024iq = new List<BattleActorChar>(100);

	private readonly List<BattleActorBase> _0024Iq = new List<BattleActorBase>();

	private readonly List<BattleActorChar> _0024jq = new List<BattleActorChar>();

	public BattleActorEnclosureBuf _0024bUC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1)
	{
		if (_1 == null || _1._0024GFC() == null)
		{
			return null;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		ConfigDataEnclosureBufInfo configDataEnclosureBufInfo = ConfigDataLoader.Instance.GetConfigDataEnclosureBufInfo(_1);
		if (battleGrid == null || configDataEnclosureBufInfo == null)
		{
			DebugUtility._0024rdb("CreateEnclosureBuf Fail id:{0}, grid:{1} (No Config or Grid)", _1, _1);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataEnclosureBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb("CreateEnclosureBuf Fail id:{0} (No CharCfg)", _1);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_owner._0024TCd()._0024szC();
		if (battleActorEnclosureBuf != null && battleActorEnclosureBuf.Config.Priority > configDataEnclosureBufInfo.Priority)
		{
			return null;
		}
		if (_1 <= 0)
		{
			_1 = configDataEnclosureBufInfo.ElapseTurn;
		}
		if (_1 == 0)
		{
			return null;
		}
		int num = ((_1 > 0) ? _1 : _0024VjA());
		if (_0024oUC(num, _1: true) != null)
		{
			DebugUtility._0024rdb("CreateEnclosureBuf Fail actorId:{0} already exist", num);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf2 = new BattleActorEnclosureBuf(configDataEnclosureBufInfo, configDataCharacterInfo);
		BattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
		if (!battleActorEnclosureBuf2._0024FIC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
		{
			throw new Exception("CreateEnclosureBuf init fail");
		}
		if (!battleActorEnclosureBuf2._0024kBA(_1, battleGrid, _1))
		{
			return null;
		}
		BattleTeamBase battleTeamBase = _0024gvC(_1, (BattleTeamType)_1);
		battleTeamBase._0024PuC(battleActorEnclosureBuf2);
		if (!_0024rjA(battleActorEnclosureBuf2, _1, BattleDir.BattleDir_Up))
		{
			battleTeamBase._0024HHA(battleActorEnclosureBuf2);
			battleActorEnclosureBuf2._0024LEC(battleGrid);
			if (m_owner._0024TCd()._0024szC() == battleActorEnclosureBuf2)
			{
				m_owner._0024TCd()._0024SzC(null);
			}
			return null;
		}
		return battleActorEnclosureBuf2;
	}

	public BattleActorFacilitie _0024BUC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		BattleTeamType battleTeamType = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024mUC(_1);
		if (battleTeamBase != null)
		{
			battleTeamType = battleTeamBase._0024hHA();
		}
		return _0024DjA(_1, battleTeamType, _1, _1, _1, _1, _1, _1, 0, _1, _1, _1);
	}

	protected BattleActorFacilitie _0024CjA(BattleSceneFaciliteActorSetupInfo _1, int _1 = 0)
	{
		BattleTeamType battleTeamType = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024mUC(_1.TeamId);
		if (battleTeamBase != null)
		{
			battleTeamType = battleTeamBase._0024hHA();
		}
		return _0024DjA(_1.FaciliteId, battleTeamType, _1.TeamId, BattleDir.BattleDir_Up, new Grid2D(_1.X, _1.Y), BattleActorSourceType.Init, _1.ActorId, 0, _1);
	}

	private bool _0024djA(BattleActorCharHiddenInfo _1)
	{
		if (!(_1.actor is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ((battleActorFacilitie.CurrentState == null) ? ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0)) : battleActorFacilitie.CurrentState.Config);
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024rdb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} (UnValid First State)");
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024ejA(_1.dir, _1.location, battleActorFacilitie.Config, configDataFacilitieStateInfo, m_owner._0024QCd(), list, BattleActorSourceType.Summon, battleActorFacilitie.Master))
		{
			DebugUtility._0024rdb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} ( Blocked )");
			return false;
		}
		battleActorFacilitie._0024NBA(list);
		_0024gvC(_1.teamId, _1.teamType, _1: true)._0024PuC(_1.actor);
		if (!_0024rjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024rdb($"AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024AFC()}");
			return false;
		}
		return true;
	}

	public BattleActorFacilitie _0024DjA(int _1, BattleTeamType _1, int _1, BattleDir _1, Grid2D _1, BattleActorSourceType _1, int _1 = 0, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (m_owner._0024QCd()._0024AeC(_1) == null)
		{
			DebugUtility._0024Qdb($"AddFacilitie Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_1);
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			DebugUtility._0024rdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} (No Config)");
			return null;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024rdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} (UnValid First State)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} ( None CharCfg )");
			return null;
		}
		if (_1 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
			_1 = ((_1 != 0) ? _1 : _0024VjA());
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, _1);
			if (!battleActorFacilitie._0024FIC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner, _1))
			{
				DebugUtility._0024rdb("CreateFacilitie init fail 2");
				throw new Exception("CreateFacilitie init fail 2");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024NjA(battleActorFacilitie, _1);
			if (battleActorCharHiddenInfo != null)
			{
				battleActorCharHiddenInfo.dir = _1;
				battleActorCharHiddenInfo.location = _1;
				battleActorCharHiddenInfo.teamId = _1;
				battleActorCharHiddenInfo.teamType = _1;
			}
			return battleActorFacilitie;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024ejA(_1, _1, configDataFacilitieInfo, configDataFacilitieStateInfo, m_owner._0024QCd(), list, _1, _1))
		{
			DebugUtility._0024Qdb($"AddFacilitie Fail TriggerId:{_1} {_1} ( Blocked )");
			return null;
		}
		BattleActorFacilitie battleActorFacilitie2 = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
		_1 = ((_1 != 0) ? _1 : _0024VjA());
		if (_0024oUC(_1, _1: true) != null)
		{
			DebugUtility._0024Qdb($"AddFacilitie Fail actorId:{_1} already exist");
			return null;
		}
		IBattleActorCharacterDataContainer battleActorCharacterDataContainer2 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, _1);
		if (!battleActorFacilitie2._0024FIC(_1, battleActorCharacterDataContainer2, (BattleBase)m_owner, _1))
		{
			DebugUtility._0024rdb("CreateFacilitie init fail");
			throw new Exception("CreateFacilitie init fail");
		}
		battleActorFacilitie2._0024NBA(list, _1);
		_0024gvC(_1, _1, _1: true)._0024PuC(battleActorFacilitie2);
		_0024rjA(battleActorFacilitie2, _1, _1);
		if (_1 != null)
		{
			battleActorFacilitie2._0024OBA(_1, _1: true, _1);
		}
		return battleActorFacilitie2;
	}

	public static bool _0024ejA(BattleDir _1, Grid2D _1, ConfigDataFacilitieInfo _1, ConfigDataFacilitieStateInfo _1, IBattleCompMap _1, List<BattleGrid> _1, BattleActorSourceType _1, BattleActorBase _1)
	{
		bool flag = _1.GenerateAnchorType == 1 && _1.SizeX > 0 && _1.SizeY > 0 && _1.SizeX % 2 != 0 && _1.SizeY % 2 != 0;
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		switch (_1)
		{
		case BattleDir.BattleDir_Right:
			num = 1;
			num2 = -1;
			num3 = _1.SizeY;
			num4 = _1.SizeX;
			break;
		case BattleDir.BattleDir_Down:
			num = -1;
			num2 = -1;
			num3 = _1.SizeX;
			num4 = _1.SizeY;
			break;
		case BattleDir.BattleDir_Left:
			num = -1;
			num2 = 1;
			num3 = _1.SizeY;
			num4 = _1.SizeX;
			break;
		case BattleDir.BattleDir_Up:
			num = 1;
			num2 = 1;
			num3 = _1.SizeX;
			num4 = _1.SizeY;
			break;
		}
		int num5 = (flag ? (num3 / 2) : 0);
		int num6 = (flag ? (num4 / 2) : 0);
		for (int i = 0; i < num3; i++)
		{
			int num7 = _1.m_x + num * (i - num5);
			for (int j = 0; j < num4; j++)
			{
				int num8 = _1.m_y + num2 * (j - num6);
				BattleGrid battleGrid = _1._0024aeC(num7, num8);
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024oH() != null && !battleGrid._0024oH()._0024wBA(_1))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null)
				{
					if (_1 != null && _1.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Operator)
					{
						return false;
					}
					if (_1.CanNotGrowAtTheFootOfChar == 1)
					{
						return false;
					}
					if (_1.CanNotGrowAtTheFootOfChar == 2 && !battleActorChar._0024MFC())
					{
						return false;
					}
				}
				if (_1.ValidGridTypes.Count > 0 && !_1.ValidGridTypes.Contains((int)battleGrid._0024cH()))
				{
					return false;
				}
				if (!battleGrid._0024wH(1, _1, _1))
				{
					return false;
				}
				_1?.Add(battleGrid);
			}
		}
		return true;
	}

	public void _0024EjA()
	{
	}

	public void _0024fjA()
	{
	}

	public BattleActorGroundBuf _0024FjA(BattleSceneGridBuffSetupInfo _1, int _1 = 0)
	{
		return _0024GjA(BattleActorSourceType.Init, 7, 0, _1.GridBuffId, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up, -1, _1.ActorId, _1);
	}

	public BattleActorGroundBuf _0024cUC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1, BattleActorBase _1 = null)
	{
		return _0024GjA(_1, _1, _1, _1, _1, BattleDir.BattleDir_Up, _1, _1, 0, _1);
	}

	private bool _0024gjA(BattleActorCharHiddenInfo _1)
	{
		if (!(_1.actor is BattleActorGroundBuf battleActorGroundBuf))
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024hjA(_1.dir, _1.location, battleActorGroundBuf.Config, m_owner._0024QCd(), list, BattleActorSourceType.Summon, battleActorGroundBuf.Master))
		{
			DebugUtility._0024rdb($"AddGBuf Fail TriggerId:{battleActorGroundBuf.Config.ID} ( Blocked )");
			return false;
		}
		battleActorGroundBuf._0024DcA(list, battleActorGroundBuf.Config.ElapseTurn);
		_0024gvC(_1.teamId, _1.teamType, _1: true)._0024PuC(_1.actor);
		if (!_0024rjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024rdb($"ActivateGroundBuf AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024AFC()}");
			return false;
		}
		return true;
	}

	public BattleActorGroundBuf _0024GjA(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = -1, int _1 = -1, int _1 = 0, BattleActorBase _1 = null)
	{
		if (m_owner._0024QCd()._0024AeC(_1) == null)
		{
			DebugUtility._0024rdb($"AddDelayTrigger Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			DebugUtility._0024rdb($"AddDelayTrigger Fail TriggerId:{_1} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb($"AddDelayTrigger Fail TriggerId:{_1} ( None CharCfg )");
			return null;
		}
		if (_1 > 0)
		{
			BattleActorGroundBuf battleActorGroundBuf = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int num = ((_1 > 0) ? _1 : _0024VjA());
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorGroundBuf._0024FIC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
			{
				DebugUtility._0024rdb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024NjA(battleActorGroundBuf, _1);
			if (battleActorCharHiddenInfo != null)
			{
				battleActorCharHiddenInfo.dir = _1;
				battleActorCharHiddenInfo.location = _1;
				battleActorCharHiddenInfo.teamId = _1;
				battleActorCharHiddenInfo.teamType = (BattleTeamType)_1;
			}
			return battleActorGroundBuf;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024hjA(_1, _1, configDataGroundBufInfo, m_owner._0024QCd(), list, _1, _1))
		{
			DebugUtility._0024Qdb($"AddGBuf Fail TriggerId:{_1} ( Blocked ), cord:{_1}");
			return null;
		}
		if (_1 <= 0)
		{
			_1 = configDataGroundBufInfo.ElapseTurn;
		}
		if (_1 != 0)
		{
			BattleActorGroundBuf battleActorGroundBuf2 = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int num2 = ((_1 > 0) ? _1 : _0024VjA());
			if (_0024oUC(num2, _1: true) != null)
			{
				DebugUtility._0024Qdb($"CreateGroundBuf Fail actorId:{_1} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer2 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num2);
			if (!battleActorGroundBuf2._0024FIC(_1, battleActorCharacterDataContainer2, (BattleBase)m_owner))
			{
				DebugUtility._0024rdb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			battleActorGroundBuf2._0024DcA(list, _1);
			_0024gvC(_1, (BattleTeamType)_1, _1: true)._0024PuC(battleActorGroundBuf2);
			_0024rjA(battleActorGroundBuf2, _1, _1);
			if (_1 != null)
			{
				battleActorGroundBuf2._0024dcA(_1._0024AFC());
			}
			return battleActorGroundBuf2;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i)._0024sH(configDataGroundBufInfo);
		}
		DebugUtility._0024rdb($"CreateGroundBuf Fail elapseturn=0:{_1} ( None CharCfg )");
		return null;
	}

	public bool _0024CUC(BattleDir _1, Grid2D _1, int _1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024hjA(_1, _1, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, null);
	}

	public bool _0024dUC(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024hjA(_1, _1, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, _1, _1);
	}

	private bool _0024hjA(BattleDir _1, Grid2D _1, ConfigDataGroundBufInfo _1, IBattleCompMap _1, List<BattleGrid> _1, BattleActorSourceType _1, BattleActorBase _1, BattleActorGroundBuf _1 = null)
	{
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		switch (_1)
		{
		case BattleDir.BattleDir_Right:
			num = 1;
			num2 = -1;
			num3 = _1.SizeY;
			num4 = _1.SizeX;
			break;
		case BattleDir.BattleDir_Down:
			num = -1;
			num2 = -1;
			num3 = _1.SizeX;
			num4 = _1.SizeY;
			break;
		case BattleDir.BattleDir_Left:
			num = -1;
			num2 = 1;
			num3 = _1.SizeY;
			num4 = _1.SizeX;
			break;
		case BattleDir.BattleDir_Up:
			num = 1;
			num2 = 1;
			num3 = _1.SizeX;
			num4 = _1.SizeY;
			break;
		}
		for (int i = 0; i < num3; i++)
		{
			int num5 = _1.m_x + num * i;
			for (int j = 0; j < num4; j++)
			{
				int num6 = _1.m_y + num2 * j;
				BattleGrid battleGrid = _1._0024aeC(num5, num6);
				if (battleGrid == null)
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed, no gd for:{0}_{1}", num5, num6);
					return false;
				}
				if (_1.ValidGridTypes.Count > 0 && !_1.ValidGridTypes.Contains((int)battleGrid._0024cH()))
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed, gd type:{0}", battleGrid._0024cH());
					return false;
				}
				if (battleGrid._0024oH() != null && BattleGrid._0024SH(battleGrid._0024oH().Config.Category, _1.Category))
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed, Suppress by facility");
					return false;
				}
				if (!battleGrid._0024wH(2, _1, _1))
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed, ground can not occupy grid. grid:{0} sourceType:{1}", battleGrid, _1);
					return false;
				}
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
				if (battleActorGroundBuf == null || battleActorGroundBuf == _1)
				{
					_1?.Add(battleGrid);
					continue;
				}
				if (BattleGrid._0024SH(_1.Category, battleActorGroundBuf.Config.Category))
				{
					_1?.Add(battleGrid);
				}
				else if (BattleGrid._0024SH(battleActorGroundBuf.Config.Category, _1.Category))
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed, Suppress by ground buf");
					return false;
				}
				if (battleActorGroundBuf.Config.Priority > _1.Priority)
				{
					DebugUtility._0024qdb("TryOccupyGridByGBuf failed by priority");
					return false;
				}
				_1?.Add(battleGrid);
			}
		}
		return true;
	}

	public BattleActorBase _0024DUC(int _1, int _1, BattleTeamBase _1, Grid2D _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			DebugUtility._0024rdb("CreateSouShenMonsterRefinerActor Fail no monsterRefinerId:{0}", _1);
			return null;
		}
		int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel : configDataSouShenMonsterRefinerInfo.NPCLevel);
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenMonsterRefinerInfo.OverridePropertiesTemplateGroupIds, num, 1);
		if (overridePropertiesPreset != null)
		{
			overridePropertiesPreset.set_Item(PropertiesId.PropertiesId_MovePointBaseMax, new Fix64(0));
		}
		int num2 = ((_1._0024NHA() == BattleCamp.Attack) ? ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId : ConfigDataSouShenCardGameRuleInfo.Instance.DefMonsterRefinerActorId);
		int nPCCharId = configDataSouShenMonsterRefinerInfo.NPCCharId;
		int num3 = 10000;
		CharInstanceInfo charInstanceInfo = _0024vjA(nPCCharId, num, num3);
		charInstanceInfo.m_selectedSkillIds.Clear();
		charInstanceInfo.m_selectedPassiveSkillIds.Clear();
		charInstanceInfo.m_currentSkin = _1;
		BattleActorChar battleActorChar = _0024QjA(BattleActorSourceType.Init, BattleActorType.SouShenMonsterRefiner, charInstanceInfo, num2, null, overridePropertiesPreset);
		if (!_0024rjA(battleActorChar, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024Qdb($"CreateSouShenMonsterRefinerActor AddActor2Map Fail pos:{_1}, ActorId:{battleActorChar._0024AFC()}");
			return null;
		}
		_1._0024PuC(battleActorChar);
		if (battleActorChar is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner)
		{
			_0024IjA(_1._0024oHA(), battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024uhA(configDataSouShenMonsterRefinerInfo);
		}
		return battleActorChar;
	}

	public BattleActorSouShenMonsterRefiner _0024eUC(ControllerId _1)
	{
		if (_0024gq == null)
		{
			return null;
		}
		_0024gq.TryGetValue(_1, out var value);
		return value;
	}

	public BattleActorBase _0024EUC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1)
	{
		BattleActorBase battleActorBase = _0024HjA(_1);
		if (!_0024rjA(battleActorBase, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024Qdb($"CreateSouShenPlayerCharacter AddActor2Map Fail pos:{_1}, ActorId:{battleActorBase._0024AFC()}");
			return null;
		}
		_1._0024PuC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024shA(_1);
		_1._0024WLA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024fUC(BattleSouShenCard _1)
	{
		BattleActorBase battleActorBase = _0024HjA(_1, -1);
		if (battleActorBase is BattleActorSouShenPlayerCharacter battleActorSouShenPlayerCharacter)
		{
			battleActorSouShenPlayerCharacter._0024FHA(_1._0024vLA());
		}
		return battleActorBase;
	}

	private BattleActorBase _0024HjA(BattleSouShenCard _1, int _1 = 0)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1._0024rLA());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024rdb("InnerCreateSouShenPlayerCharacter, no CharacterCard:{0}", _1._0024rLA());
			return null;
		}
		int characterCardLevel = ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel;
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenCharacterCardInfo.OverridePropertiesTemplateGroupIds, characterCardLevel, 1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		List<int> list = null;
		List<int> list2 = null;
		SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo = _1._0024ULA() as SouShenCharacterSimpleCardInfo;
		int num = 0;
		if (souShenCharacterSimpleCardInfo != null)
		{
			list = souShenCharacterSimpleCardInfo.ActiveSkillIds;
			list2 = souShenCharacterSimpleCardInfo.PassiveSkillIds;
			num = souShenCharacterSimpleCardInfo.SkinId;
		}
		CharInstanceInfo charInstanceInfo = TopLevelCharacterHelper._0024WIA(characterId, num, list, list2);
		BattleActorChar battleActorChar = _0024QjA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenPlayerCharacter, charInstanceInfo, _1, null, overridePropertiesPreset);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("InnerCreateSouShenPlayerCharacter failed id:{0}", _1._0024rLA());
		}
		return battleActorChar;
	}

	public BattleActorBase _0024FUC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1)
	{
		BattleActorBase battleActorBase = _0024ijA(_1);
		if (!_0024rjA(battleActorBase, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024Qdb($"CreateSouShenMonster AddActor2Map Fail pos:{_1}, ActorId:{battleActorBase._0024AFC()}");
			return null;
		}
		_1._0024PuC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024shA(_1);
		_1._0024WLA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024gUC(BattleSouShenCard _1)
	{
		return _0024ijA(_1, -1);
	}

	public IEnumerable<BattleActorSouShenCharacterBase> _0024GUC(ControllerId _1, SouShenCardType _1)
	{
		foreach (BattleActorChar item in _0024qUC())
		{
			if (item is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase && battleActorSouShenCharacterBase._0024ShA() != null && item._0024UJC() == _1 && battleActorSouShenCharacterBase._0024ShA()._0024SLA() == _1)
			{
				yield return battleActorSouShenCharacterBase;
			}
		}
	}

	public BattleActorBase _0024hUC(ControllerId _1)
	{
		if (_0024gq != null)
		{
			foreach (KeyValuePair<ControllerId, BattleActorSouShenMonsterRefiner> item in _0024gq)
			{
				if (item.Key != _1)
				{
					return item.Value;
				}
			}
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024oHA() == _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in team._0024JHA())
			{
				if (item2._0024Hi())
				{
					return item2;
				}
			}
		}
		return null;
	}

	private BattleActorBase _0024ijA(BattleSouShenCard _1, int _1 = 0)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1._0024rLA());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024rdb("InnerCreateSouShenMonster, no MonsterCard:{0}", _1._0024rLA());
			return null;
		}
		int nPCLevel = configDataSouShenMonsterCardInfo.NPCLevel;
		Dictionary<PropertiesId, Fix64> dictionary = null;
		if (configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds != null && configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds.Count > 0)
		{
			dictionary = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds, nPCLevel, 1);
		}
		int characterId = configDataSouShenMonsterCardInfo.CharacterId;
		int num = 10000;
		CharInstanceInfo charInstanceInfo = _0024vjA(characterId, nPCLevel, num);
		BattleActorChar battleActorChar = _0024QjA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenMonster, charInstanceInfo, _1, null, dictionary);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("InnerCreateSouShenMonster failed id:{0}", _1._0024rLA());
		}
		return battleActorChar;
	}

	private void _0024IjA(ControllerId _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (_0024gq == null)
		{
			_0024gq = new Dictionary<ControllerId, BattleActorSouShenMonsterRefiner>();
		}
		if (_0024gq.ContainsKey(_1))
		{
			DebugUtility._0024rdb("AddSouShenMonsterRefiner, already has MonsterRefiner:{0}", _1);
		}
		else
		{
			_0024gq.Add(_1, _1);
		}
	}

	public BattleActorWeatherBuf _0024HUC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = -1, int _1 = -1)
	{
		return _0024jjA(_1, _1, _1, _1, _1, _1, BattleDir.BattleDir_Up, _1, _1);
	}

	public BattleActorWeatherBuf _0024jjA(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = -1, int _1 = -1)
	{
		if (m_owner._0024QCd()._0024AeC(_1) == null)
		{
			DebugUtility._0024rdb($"CreateWeatherBuf Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(_1);
		if (configDataWeatherBufInfo == null)
		{
			DebugUtility._0024rdb($"CreateWeatherBuf Fail id:{_1} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataWeatherBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb($"CreateWeatherBuf Fail id:{_1} ( None CharCfg )");
			return null;
		}
		BattleActorWeatherBuf battleActorWeatherBuf = m_owner._0024TCd()._0024rzC();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf.Config.Priority > configDataWeatherBufInfo.Priority)
		{
			DebugUtility._0024rdb($"CreateWeatherBuf Fail id:{_1} Priority {battleActorWeatherBuf.Config.ID}");
			return null;
		}
		if (!_0024JjA(_1, _1, configDataWeatherBufInfo, m_owner._0024QCd(), out var _2))
		{
			DebugUtility._0024rdb($"CreateWeatherBuf Fail id:{_1} ( Blocked )");
			return null;
		}
		if (_1 <= 0)
		{
			_1 = configDataWeatherBufInfo.ElapseTurn;
		}
		if (_1 != 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf2 = new BattleActorWeatherBuf(configDataWeatherBufInfo, configDataCharacterInfo);
			int num = ((_1 > 0) ? _1 : _0024VjA());
			if (_0024oUC(num, _1: true) != null)
			{
				DebugUtility._0024rdb($"CreateWeatherBuf Fail actorId:{_1} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorWeatherBuf2._0024FIC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
			{
				DebugUtility._0024rdb("CreateWeatherBuf init fail");
				throw new Exception("CreateWeatherBuf init fail");
			}
			battleActorWeatherBuf2._0024HcA(_1, _2, _1);
			battleActorWeatherBuf2._0024hcA(_1._0024AFC());
			_0024gvC(_1, (BattleTeamType)_1)._0024PuC(battleActorWeatherBuf2);
			_0024rjA(battleActorWeatherBuf2, _1, _1);
			for (int i = 0; i < battleActorWeatherBuf2.Config.BuffList.Count; i++)
			{
				battleActorWeatherBuf2._0024EGC(battleActorWeatherBuf2.Config.BuffList.get_Item(i), 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)_1, null, null, null);
			}
			battleActorWeatherBuf2._0024IcA(_1);
			return battleActorWeatherBuf2;
		}
		return null;
	}

	private bool _0024JjA(BattleDir _1, Grid2D _1, ConfigDataWeatherBufInfo _1, IBattleCompMap _1, out BattleGrid _1)
	{
		_1 = null;
		BattleGrid battleGrid = _1._0024AeC(_1);
		if (battleGrid == null)
		{
			return false;
		}
		_1 = battleGrid;
		return true;
	}

	public BattleCompActorContainer(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_usedActorIds.Add(1000);
		m_compProcessQueue = m_owner._0024qCd();
		m_compMap = m_owner._0024QCd();
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupBase;
		m_compBasicCtx = m_owner._0024pCd();
		_0024kjA();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		if (!_0024IUC())
		{
			return false;
		}
		return true;
	}

	protected virtual bool _0024IUC()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024dDC();
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleSceneInfo.FaciliteActorSetups)
		{
			if (_0024CjA(faciliteActorSetup) == null)
			{
				return false;
			}
		}
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in configDataBattleSceneInfo.GridBuffSetups)
		{
			if (_0024FjA(gridBuffSetup) == null)
			{
				return false;
			}
		}
		foreach (int item in configDataBattleSceneInfo.RefreshGroup)
		{
			ConfigDataBattleSceneRefreshInfo configDataBattleSceneRefreshInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneRefreshInfo(item);
			if (configDataBattleSceneRefreshInfo == null)
			{
				continue;
			}
			foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup2 in configDataBattleSceneRefreshInfo.FaciliteActorSetups)
			{
				if (_0024CjA(faciliteActorSetup2, item) == null)
				{
					return false;
				}
			}
			foreach (BattleSceneGridBuffSetupInfo gridBuffSetup2 in configDataBattleSceneRefreshInfo.GridBuffSetups)
			{
				if (_0024FjA(gridBuffSetup2, item) == null)
				{
					return false;
				}
			}
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in configDataBattleSceneInfo.CharActorSetups)
		{
			if (_0024ujA(charActorSetup) && !_0024LjA(charActorSetup) && _0024pjA(BattleActorSourceType.Init, charActorSetup) == null)
			{
				DebugUtility._0024rdb($"CreateCharActor Fail Setup X:{charActorSetup.X}, Y:{charActorSetup.Y}, ActorId:{charActorSetup.ActorId}");
				return false;
			}
		}
		return true;
	}

	public override void _0024jUC()
	{
		base._0024jUC();
		_0024KjA();
	}

	private void _0024kjA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
			List<BattleActorChar> list = _0024PUC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024pCd()._0024dDC().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024mUC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024gvC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024lFC().m_x == changeTeamIdByPosition.X && item._0024lFC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Gq.Clear();
			_0024hq.Clear();
			_0024iq.Clear();
		};
	}

	private void _0024KjA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
			List<BattleActorChar> list = _0024PUC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024pCd()._0024dDC().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024mUC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024gvC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024lFC().m_x == changeTeamIdByPosition.X && item._0024lFC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Gq.Clear();
			_0024hq.Clear();
			_0024iq.Clear();
		};
	}

	private void _0024ljA()
	{
		List<BattleActorChar> list = _0024PUC();
		foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024pCd()._0024dDC().ChangeTeamIdByPositions)
		{
			BattleTeamBase battleTeamBase = _0024mUC(changeTeamIdByPosition.TeamId);
			if (battleTeamBase == null)
			{
				battleTeamBase = _0024gvC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
			}
			foreach (BattleActorChar item in list)
			{
				if (item._0024lFC().m_x == changeTeamIdByPosition.X && item._0024lFC().m_y == changeTeamIdByPosition.Y)
				{
					item._0024ii(battleTeamBase);
					break;
				}
			}
		}
		_0024Gq.Clear();
		_0024hq.Clear();
		_0024iq.Clear();
	}

	public bool _0024LjA(BattleSceneActorSetupInfo _1)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024Ued())
		{
			if (item.Key == _1.CharacterId && item.Value == 0)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024ued())
		{
			if (item2.Key == _1.ActorId && item2.Value == 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleTeamBase> _0024JUC()
	{
		return m_teamList;
	}

	public IEnumerable<BattleTeamBase> _0024kUC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024hHA() == _1)
			{
				yield return team;
			}
		}
	}

	public virtual void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart && _1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
		{
			m_compMap._0024OeC(battleEventOnBattleTurnStart.Turn);
		}
		foreach (BattleTeamBase item in m_teamList.ToList())
		{
			item._0024diA(_1);
		}
	}

	public BattleTeamBase _0024lUC(ControllerId _1)
	{
		return _0024MUC(_1);
	}

	public BattleTeamBase _0024LUC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024hHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024mUC(int _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024GHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024MUC(ControllerId _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024oHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public IEnumerable<BattleTeamBase> _0024nUC(ControllerId _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024oHA() == _1)
			{
				yield return team;
			}
		}
	}

	public int _0024NUC(ControllerId _1)
	{
		int num = 0;
		BattleTeamBase battleTeamBase = _0024MUC(_1);
		if (battleTeamBase != null)
		{
			foreach (BattleActorBase item in battleTeamBase._0024JHA())
			{
				if (item._0024ZfC() == BattleActorSourceType.Formation && !item._0024MFC())
				{
					num++;
				}
			}
		}
		return num;
	}

	public BattleActorBase _0024oUC(int _1, bool _1 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			BattleActorBase battleActorBase = team._0024jHA(_1);
			if (battleActorBase != null)
			{
				return battleActorBase;
			}
		}
		if (_1)
		{
			foreach (KeyValuePair<int, List<BattleActorCharHiddenInfo>> item in m_mapRefreshGroupActor)
			{
				if (item.Key != m_iCurActivatedGroup)
				{
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024AFC() == _1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public BattleActorChar _0024OUC(int _1, bool _1 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024jHA(_1) is BattleActorChar result)
			{
				return result;
			}
		}
		if (_1)
		{
			foreach (KeyValuePair<int, List<BattleActorCharHiddenInfo>> item in m_mapRefreshGroupActor)
			{
				if (item.Key != m_iCurActivatedGroup)
				{
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024AFC() == _1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public IEnumerable<BattleActorChar> _0024pUC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024JHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024gFC() == _1 && battleActorChar._0024lIC())
				{
					yield return battleActorChar;
				}
			}
		}
	}

	public List<BattleActorChar> _0024PUC()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024JHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024lIC())
				{
					list.Add(battleActorChar);
				}
			}
		}
		return list;
	}

	public List<BattleActorChar> _0024qUC()
	{
		if (_0024iq.Count != 0)
		{
			return _0024iq;
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024JHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024lIC())
				{
					_0024iq.Add(battleActorChar);
				}
			}
		}
		return _0024iq;
	}

	public List<BattleActorChar> _0024QUC(bool _1 = false)
	{
		if ((_1 && _0024hq.Count == 0) || (!_1 && _0024Gq.Count == 0))
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				foreach (BattleActorBase item in team._0024JHA(_1: true))
				{
					if (item is BattleActorChar battleActorChar)
					{
						_0024hq.Add(battleActorChar);
						if (!battleActorChar._0024kIC())
						{
							_0024Gq.Add(battleActorChar);
						}
					}
				}
			}
		}
		if (_1)
		{
			return _0024hq;
		}
		return _0024Gq;
	}

	public void _0024rUC(bool _1 = false, Action<BattleActorChar> _1 = null)
	{
		List<BattleActorChar> list = _0024QUC(_1);
		_0024WjA(list, _1);
	}

	public void _0024RUC(BattleActorBase _1)
	{
		if (!_0024Iq.Contains(_1))
		{
			_0024Iq.Add(_1);
		}
	}

	public void _0024sUC(BattleActorBase _1)
	{
		_0024Iq.Remove(_1);
	}

	public List<BattleActorBase> _0024SUC()
	{
		return _0024Iq;
	}

	public void _0024tUC(int _1)
	{
		_0024jq.Clear();
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024JHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024ekC())
				{
					m_compMap._0024feC(item);
					if (battleActorChar._0024JIC())
					{
						list.Add(battleActorChar);
					}
					else
					{
						_0024jq.Add(battleActorChar);
					}
				}
			}
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024OjC();
			item2._0024Pab(item2, false);
		}
	}

	public void _0024TUC(int _1)
	{
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(_1);
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleMapResInfo.FaciliteActorSetups)
		{
			BattleActorFacilitie battleActorFacilitie = _0024CjA(faciliteActorSetup);
			if (battleActorFacilitie == null)
			{
				DebugUtility._0024rdb("PostChangeMap failed to create facilitie actor:{0}, pos:{1},{2}", faciliteActorSetup.ActorId, faciliteActorSetup.X, faciliteActorSetup.Y);
			}
			else
			{
				battleActorFacilitie._0024mab(null, battleActorFacilitie);
				battleActorFacilitie._0024eEC();
				battleActorFacilitie._0024IiC(battleActorFacilitie);
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024jq)
		{
			switch (item._0024GFC()._0024NHA())
			{
			case BattleCamp.Attack:
				if (item._0024LI())
				{
					list.Insert(0, item);
				}
				else
				{
					list.Add(item);
				}
				break;
			case BattleCamp.Defend:
				if (item._0024LI())
				{
					list2.Insert(0, item);
				}
				else
				{
					list2.Add(item);
				}
				break;
			case BattleCamp.Neutral:
				if (item._0024LI())
				{
					list3.Insert(0, item);
				}
				else
				{
					list3.Add(item);
				}
				break;
			}
		}
		_0024mjA(list, configDataBattleMapResInfo.AttackTeamFormationGrids);
		_0024mjA(list2, configDataBattleMapResInfo.DefendTeamFormationGrids);
		_0024mjA(list3, configDataBattleMapResInfo.NeutralTeamFormationGrids);
		_0024Gq.Clear();
		_0024hq.Clear();
		_0024iq.Clear();
		_0024jq.Clear();
	}

	private void _0024mjA(List<BattleActorChar> _1, List<MapActorPose> _1)
	{
		List<MapActorPose> list = new List<MapActorPose>();
		foreach (MapActorPose item in _1)
		{
			if (item.ActorId == 0)
			{
				list.Add(item);
			}
		}
		int num = 0;
		foreach (BattleActorChar actorChar in _1)
		{
			MapActorPose mapActorPose = _1.FirstOrDefault((MapActorPose mapActorPose2) => mapActorPose2.ActorId == actorChar._0024AFC());
			if (mapActorPose == null)
			{
				if (list.Count == 0)
				{
					DebugUtility._0024rdb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024AFC());
					continue;
				}
				mapActorPose = ((num < list.Count) ? list.get_Item(num++) : list.get_Item(0));
			}
			Grid2D grid2D = new Grid2D(mapActorPose.X, mapActorPose.Y);
			Grid2D destPos = Grid2D.Null;
			GridUtility._0024ef(m_compMap._0024ceC(), grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (actorChar._0024NI(battleGrid))
				{
					destPos = battleGrid._0024DH();
					return true;
				}
				return false;
			});
			if (Grid2D._0024bfb(destPos, Grid2D.Null))
			{
				DebugUtility._0024rdb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024AFC());
				continue;
			}
			Grid2D grid2D2 = new Grid2D(mapActorPose.DirX, mapActorPose.DirY);
			BattleDir battleDir = grid2D._0024ifb(grid2D2);
			bool flag = actorChar._0024HFC();
			m_compMap._0024EeC(actorChar, destPos, battleDir);
			actorChar._0024uFC();
			actorChar._0024vFC();
			actorChar._0024UFC();
			actorChar._0024Aab(actorChar, destPos, _1: false, 0, 0);
			actorChar._0024IiC(actorChar);
			actorChar._0024iEC(_1: false);
			((IBattleActorCompOwner)actorChar)._0024vsC()._0024MrC();
			if (!flag)
			{
				actorChar._0024zfC(0);
				actorChar._0024ljC(_1: true);
				actorChar._0024aab(actorChar);
			}
		}
	}

	public BattleActorChar _0024uUC(Grid2D _1)
	{
		return m_owner._0024QCd()._0024AeC(_1)?._0024JH();
	}

	public BattleActorFacilitie _0024UUC(Grid2D _1)
	{
		return m_owner._0024QCd()._0024AeC(_1)?._0024oH();
	}

	public BattleActorGroundBuf _0024vUC(Grid2D _1)
	{
		return m_owner._0024QCd()._0024AeC(_1)?._0024OH();
	}

	public BattleActorWeatherBuf _0024VUC(Grid2D _1)
	{
		return m_owner._0024QCd()._0024AeC(_1)?._0024pH();
	}

	public int _0024wUC(BattleTeamType _1, bool _1 = false, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024hHA() == _1)
			{
				num += _0024MjA(team, _1, _1);
			}
		}
		return num;
	}

	public int _0024WUC(BattleTeamType _1, List<int> _1, bool _1 = false, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024hHA() == _1)
			{
				num += _0024njA(team, _1, _1, _1);
			}
		}
		return num;
	}

	public int _0024xUC(BattleCamp _1, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024NHA() == _1)
			{
				num += _0024MjA(team, _1, _1: false);
			}
		}
		return num;
	}

	private int _0024MjA(BattleTeamBase _1, bool _1, bool _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in _1._0024JHA())
		{
			if (item != null && item._0024kEC() && (_1 || item._0024ZfC() != BattleActorSourceType.Summon) && (_1 || !item._0024MFC()))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024njA(BattleTeamBase _1, List<int> _1, bool _1, bool _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in _1._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && _1.Contains(battleActorChar._0024MIC()) && item._0024kEC() && (_1 || item._0024ZfC() != BattleActorSourceType.Summon) && (_1 || !item._0024MFC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024XUC(int _1)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024GHA() == _1)
			{
				num += team._0024IHA();
			}
		}
		return num;
	}

	public void _0024yUC(BattleTeamPlayer _1, string _1)
	{
		_1._0024fIA(_1);
		m_playerCtxKey2PlayerTeam.Add(_1, _1);
		if (!m_teamList.Contains(_1))
		{
			m_teamList.Add(_1);
		}
	}

	public bool _0024YUC(ControllerId _1)
	{
		BattleTeamBase battleTeamBase = _0024MUC(_1);
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024aFC() == BattleActorType.HuanShou && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
			{
				return true;
			}
		}
		return false;
	}

	public BattleTeamPlayer _0024zUC(string _1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(_1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(_1);
		}
		return null;
	}

	public BattleCamp _0024ZUC(string _1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(_1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(_1)._0024NHA();
		}
		return BattleCamp.Invalid;
	}

	public BattleTeamPlayer _0024avC(BattleTeamType _1, ControllerId _1)
	{
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
		{
			int num = _0024wjA(_1, _1);
			return _0024SjA(_1, num, _1);
		}
		default:
			throw new ArgumentOutOfRangeException("teamType", _1, null);
		}
	}

	public BattleActorPlayer _0024AvC(BattleActorSourceType _1, BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1, int _1 = 0, int? _1 = null, int? _1 = 0)
	{
		BattleActorChar battleActorChar = _0024PjA(_1, _1._0024hHA(), _1, _1, _1);
		if (!_0024rjA(battleActorChar, _1.m_location, _1.m_battleDir))
		{
			return null;
		}
		_1._0024PuC(battleActorChar);
		if (_1.HasValue)
		{
			battleActorChar._0024giC(_1.Value);
		}
		return battleActorChar as BattleActorPlayer;
	}

	public BattleActorBase _0024bvC(BattleActorSourceType _1, BattleTeamType _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, Grid2D _1, int _1 = 0)
	{
		if (_1 != 0 && _0024oUC(_1, _1: true) != null)
		{
			DebugUtility._0024Qdb($"CreateActor Fail actorId:{_1} already exist");
			return null;
		}
		BattleActorChar battleActorChar = _0024PjA(_1, _1, _0024vjA(_1, _1, _1), _1, null, _1);
		if (!_0024rjA(battleActorChar, _1, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024Qdb($"CreateActor 1 AddActor2Map Fail X:{battleActorChar._0024lFC().m_x}, Y:{battleActorChar._0024lFC().m_y}, ActorId:{battleActorChar._0024AFC()}");
			return null;
		}
		_0024gvC(_1, _1)._0024PuC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorBase _0024BvC(BattleActorSourceType _1, BattleTeamType _1, int _1, CharInstanceInfo _1, int _1, Grid2D _1, int _1 = 0, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (_1 != 0 && _0024oUC(_1, _1: true) != null)
		{
			DebugUtility._0024rdb($"CreateActor Fail. actorId:{_1} already exist");
			return null;
		}
		_1.m_hpPercent = _1;
		BattleActorChar battleActorChar = _0024PjA(_1, _1, _1, _1, null, _1);
		if (!_0024rjA(battleActorChar, _1, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024rdb($"CreateActor 2 AddActor2Map Fail X:{battleActorChar._0024lFC().m_x}, Y:{battleActorChar._0024lFC().m_y}, ActorId:{battleActorChar._0024AFC()}");
			return null;
		}
		_0024gvC(_1, _1)._0024PuC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorFaBao _0024cvC(BattleActorSourceType _1, BattleTeamPlayer _1, FaBaoInstanceInfo _1, int _1, int _1 = 0)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			DebugUtility._0024rdb("CreateFaBaoActor Fail no fabao config:{0}", _1.FaBaoId);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb("CreateFaBaoActor Fail no char config:{0}", _1.FaBaoId);
			return null;
		}
		BattleActorFaBao battleActorFaBao = new BattleActorFaBao(configDataFaBaoInfo, configDataCharacterInfo);
		_1 = ((_1 != 0) ? _1 : _0024VjA());
		if (_0024oUC(_1, _1: true) != null)
		{
			DebugUtility._0024Qdb($"CreateFaBaoActor Fail actorId:{_1} already exist");
			throw new Exception($"actorId:{_1} is already exist");
		}
		BattleActorFaBaoDataContainer battleActorFaBaoDataContainer = new BattleActorFaBaoDataContainer(_1, _1);
		if (!battleActorFaBao._0024Gj(_1, battleActorFaBaoDataContainer, (BattleBase)m_owner))
		{
			DebugUtility._0024rdb("CreateFaBaoActor actor init fail");
			throw new Exception("CreateFaBaoActor actor init fail");
		}
		m_compMap._0024FeC(battleActorFaBao);
		_1._0024PuC(battleActorFaBao);
		_1._0024piA(_1.FaBaoId, _1);
		DebugUtility._0024qdb("CreateFaBaoActor actorId:{0} fabaoId:{1}", battleActorFaBao._0024AFC(), battleActorFaBao._0024Hj());
		return battleActorFaBao;
	}

	public BattleActorBase _0024CvC(BattleActorSourceType _1, int _1, BattleTeamBase _1, Grid2D _1)
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_compFormationSetup._0024CyC(_1._0024oHA());
		if (sBSectHuanShouBattleInstanceInfo == null)
		{
			return null;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return null;
		}
		int num = 10000;
		CharInstanceInfo charInstanceInfo = _0024vjA(configDataSBSectHuanShouBaseInfo.CharId, sBSectHuanShouBattleInstanceInfo.Level, num);
		BattleActorChar battleActorChar = _0024QjA(_1, BattleActorType.HuanShou, charInstanceInfo);
		if (!_0024rjA(battleActorChar, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024Qdb($"CreateHuanShouActor AddActor2Map Fail pos:{_1}, ActorId:{battleActorChar._0024AFC()}");
			return null;
		}
		if (battleActorChar is BattleActorHuanShou battleActorHuanShou)
		{
			battleActorHuanShou._0024Mj(_1);
		}
		_1._0024PuC(battleActorChar);
		return battleActorChar;
	}

	public void _0024dvC(BattleActorBase _1)
	{
		if (!_0024rjA(_1, _1._0024lFC(), BattleDir.BattleDir_Right))
		{
			DebugUtility._0024rdb($"AddActor AddActor2Map Fail X:{_1._0024lFC().m_x}, Y:{_1._0024lFC().m_y}, ActorId:{_1._0024AFC()}");
			return;
		}
		int num = _1._0024FFC();
		BattleTeamType battleTeamType = _1._0024gFC();
		_0024gvC(num, battleTeamType)._0024PuC(_1);
	}

	public void _0024DvC(BattleActorBase _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			team._0024HHA(_1);
		}
		_0024RjA(_1);
	}

	public void _0024evC()
	{
		List<BattleActorBase> list = null;
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024JHA())
			{
				if (item._0024MFC())
				{
					if (list == null)
					{
						list = new List<BattleActorBase>();
					}
					list.Add(item);
				}
			}
		}
		foreach (BattleGrid item2 in m_compMap._0024CeC())
		{
			if (item2 == null || item2._0024cH() == GridType.GridType_Invalid)
			{
				continue;
			}
			BattleActorChar battleActorChar = item2._0024JH();
			if (battleActorChar != null && battleActorChar._0024MFC())
			{
				if (list == null)
				{
					list = new List<BattleActorBase>();
				}
				if (!list.Contains(battleActorChar))
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (BattleActorBase item3 in list)
		{
			if (item3._0024Li())
			{
				((BattleActorChar)item3)._0024OjC();
			}
		}
	}

	public void _0024EvC(BattleActorChar _1, BattleActorPose _1)
	{
		m_compMap._0024GeC(_1, _1.m_location);
	}

	public void _0024fvC(BattleActorBase _1, BattleActorBase _1)
	{
		Grid2D grid2D = _1._0024lFC();
		BattleDir battleDir = _1._0024LFC();
		Grid2D grid2D2 = _1._0024lFC();
		BattleDir battleDir2 = _1._0024LFC();
		m_compMap._0024feC(_1);
		m_compMap._0024feC(_1);
		m_compMap._0024EeC(_1, grid2D2, battleDir2);
		m_compMap._0024EeC(_1, grid2D, battleDir);
		_1._0024uFC();
		_1._0024uFC();
		_1._0024vFC();
		_1._0024vFC();
		_1._0024UFC();
		_1._0024UFC();
	}

	public BattleActorCharHiddenInfo _0024NjA(BattleActorChar _1, int _1)
	{
		if (!m_mapRefreshGroupActor.TryGetValue(_1, out var value))
		{
			value = new List<BattleActorCharHiddenInfo>();
			m_mapRefreshGroupActor.Add(_1, value);
		}
		BattleActorCharHiddenInfo battleActorCharHiddenInfo = new BattleActorCharHiddenInfo
		{
			actor = _1
		};
		value.Add(battleActorCharHiddenInfo);
		return battleActorCharHiddenInfo;
	}

	public void _0024ojA(int _1)
	{
		m_compProcessQueue._0024Cab();
		if (m_mapRefreshGroupActor.TryGetValue(m_iCurActivatedGroup, out var value))
		{
			foreach (BattleActorCharHiddenInfo item in value)
			{
				if (!item.actor._0024ojC())
				{
					item.actor._0024OjC();
					item.actor._0024Pab(item.actor, false);
				}
			}
		}
		m_iCurActivatedGroup = 0;
		if (m_mapRefreshGroupActor.TryGetValue(_1, out value))
		{
			foreach (BattleActorCharHiddenInfo item2 in value)
			{
				bool flag = false;
				bool flag2;
				if (item2.actor is BattleActorFacilitie)
				{
					flag2 = _0024djA(item2);
				}
				else
				{
					flag2 = ((!(item2.actor is BattleActorGroundBuf)) ? _0024OjA(item2) : _0024gjA(item2));
				}
				if (flag2)
				{
					item2.actor._0024eEC();
					m_compProcessQueue._0024mab(null, item2.actor, 0, 0, null, 0);
				}
			}
		}
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024WDC();
		m_iCurActivatedGroup = _1;
		m_owner._0024TCd()._0024XzC();
		m_owner._0024TCd()._0024zzC();
	}

	private bool _0024OjA(BattleActorCharHiddenInfo _1)
	{
		_0024gvC(_1.teamId, _1.teamType)._0024PuC(_1.actor);
		if (!_0024rjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024rdb($"ActivateBattleActor AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024AFC()}");
			return false;
		}
		return true;
	}

	public override void _0024FvC()
	{
	}

	protected BattleActorChar _0024pjA(BattleActorSourceType _1, BattleSceneActorSetupInfo _1)
	{
		BattleActorChar battleActorChar = _0024PjA(_1, (BattleTeamType)_1.TeamType, _0024UjA(_1), _1.ActorId);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb($"Can't Find ActorId:{_1.ActorId}");
			return null;
		}
		if (!_0024rjA(battleActorChar, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up))
		{
			DebugUtility._0024rdb($"AddActor2Map Fail Setup X:{_1.X}, Y:{_1.Y}, ActorId:{_1.ActorId}");
			return null;
		}
		_0024gvC(_1.TeamId, (BattleTeamType)_1.TeamType)._0024PuC(battleActorChar);
		return battleActorChar;
	}

	protected BattleActorChar _0024PjA(BattleActorSourceType _1, BattleTeamType _1, CharInstanceInfo _1, int _1 = 0, int? _1 = null, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		BattleActorType battleActorType;
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			battleActorType = BattleActorType.Player;
			break;
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
			battleActorType = BattleActorType.Npc;
			break;
		default:
			return null;
		}
		return _0024QjA(_1, battleActorType, _1, _1, _1, _1);
	}

	private void _0024qjA(CharInstanceInfo _1, int _1)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024ued())
		{
			if (_1 == item.Key)
			{
				_1.m_hpPercent = item.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024Ued())
		{
			if (_1.m_charId == item2.Key)
			{
				_1.m_hpPercent = item2.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item3 in battleBase._0024ved())
		{
			if (_1 == item3.Key)
			{
				_1.m_hpValue = item3.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item4 in battleBase._0024cyA())
		{
			if (_1.m_charId == item4.Key)
			{
				_1.m_hpValue = item4.Value;
				break;
			}
		}
	}

	private BattleActorChar _0024QjA(BattleActorSourceType _1, BattleActorType _1, CharInstanceInfo _1, int _1 = 0, int? _1 = null, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = _0024TjA(_1.m_charId);
		BattleActorChar battleActorChar;
		switch (_1)
		{
		case BattleActorType.Player:
			battleActorChar = new BattleActorPlayer(configDataCharacterInfo);
			break;
		case BattleActorType.Npc:
			battleActorChar = new BattleActorNpc(configDataCharacterInfo);
			break;
		case BattleActorType.HuanShou:
			battleActorChar = new BattleActorHuanShou(configDataCharacterInfo);
			break;
		case BattleActorType.SouShenMonsterRefiner:
			battleActorChar = new BattleActorSouShenMonsterRefiner(configDataCharacterInfo);
			break;
		case BattleActorType.SouShenPlayerCharacter:
			battleActorChar = new BattleActorSouShenPlayerCharacter(configDataCharacterInfo);
			break;
		case BattleActorType.SouShenMonster:
			battleActorChar = new BattleActorSouShenMonster(configDataCharacterInfo);
			break;
		default:
			return null;
		}
		_1 = ((_1 != 0) ? _1 : _0024VjA());
		if (_0024oUC(_1) != null)
		{
			DebugUtility._0024rdb("actorId:{0} is already exist", _1);
			throw new Exception($"actorId:{_1} is already exist");
		}
		_0024qjA(_1, _1);
		IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(_1, _1);
		if (!battleActorChar._0024FIC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner, _1))
		{
			DebugUtility._0024rdb("CreateCharActorInternal actor init fail");
			throw new Exception("CreateCharActorInternal actor init fail");
		}
		if (_1.HasValue && _1 != 0)
		{
			battleActorChar._0024PI(_1.Value);
		}
		return battleActorChar;
	}

	protected bool _0024rjA(BattleActorBase _1, Grid2D _1, BattleDir _1)
	{
		if (!m_compMap._0024EeC(_1, _1, _1))
		{
			return false;
		}
		_1._0024kFC(_1);
		_1._0024KFC(_1);
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		battleActorChar?._0024VI(null, null);
		_0024Gq.Clear();
		_0024hq.Clear();
		_0024iq.Clear();
		int num = battleActorChar?._0024MIC() ?? 0;
		DebugUtility._0024qdb("AddActor2Map actorId:{0}({1}), grid:{2} actorType:{3}", _1._0024AFC(), num, _1, _1._0024aFC());
		return true;
	}

	protected void _0024RjA(BattleActorBase _1)
	{
		m_compMap._0024feC(_1);
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		if (battleActorChar != null)
		{
			_0024Gq.Remove(battleActorChar);
			_0024hq.Remove(battleActorChar);
			_0024iq.Remove(battleActorChar);
		}
		int num = battleActorChar?._0024MIC() ?? 0;
		DebugUtility._0024qdb("RemoveActorFromMap actorId:{0}({1})", _1._0024AFC(), num);
	}

	public BattleTeamBase _0024gvC(int _1, BattleTeamType _1, bool _1 = false)
	{
		BattleTeamBase battleTeamBase = null;
		if (_1)
		{
			_1 = _0024sjA(_1, _1);
		}
		if (_1 > 0)
		{
			battleTeamBase = _0024mUC(_1);
		}
		else
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				if (team._0024hHA() == _1)
				{
					bool flag = team is BattleTeamEnv;
					if (_1 == flag)
					{
						battleTeamBase = team;
						break;
					}
				}
			}
		}
		if (battleTeamBase != null)
		{
			if (battleTeamBase._0024hHA() != _1)
			{
				DebugUtility._0024Qdb("TeamType not Match");
			}
			return battleTeamBase;
		}
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			if (_1 > 0)
			{
				battleTeamBase = (_1 ? ((BattleTeamBase)new BattleTeamEnv(_1, _1, m_owner as IBattleTeamEnv)) : ((BattleTeamBase)_0024SjA(_1, _1, ControllerId.ControllerId_AttackPlayer0)));
			}
			break;
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
			if (_1)
			{
				battleTeamBase = new BattleTeamEnv(_1, _1, m_owner as IBattleTeamEnv);
			}
			else if (_1 > 0)
			{
				TeamAIInfo teamAIInfo = m_compBasicCtx._0024dDC().TeamAIInfo.Find((TeamAIInfo teamAIInfo2) => teamAIInfo2.TeamId == _1);
				TeamAIType teamAIType = teamAIInfo?.TeamAIType ?? TeamAIType.TeamAIType_Default;
				battleTeamBase = _0024GvC(_1, teamAIType, _1);
				_0024tjA(battleTeamBase, teamAIInfo);
			}
			else
			{
				battleTeamBase = _0024GvC(_1, TeamAIType.TeamAIType_Default, (int)_1 * 10000);
			}
			break;
		case BattleTeamType.Env:
			if (_1 <= 0)
			{
				_1 = _0024sjA(_1, 0);
			}
			battleTeamBase = new BattleTeamEnv(_1, BattleTeamType.Env, m_owner as IBattleTeamEnv);
			break;
		default:
			throw new ArgumentOutOfRangeException("teamType", _1, null);
		}
		if (battleTeamBase != null)
		{
			m_teamList.Add(battleTeamBase);
		}
		else
		{
			DebugUtility._0024rdb("team is null");
		}
		if (m_owner._0024TCd()._0024hzC())
		{
			battleTeamBase._0024WHA();
		}
		return battleTeamBase;
	}

	public static int _0024sjA(BattleTeamType _1, int _1)
	{
		return (int)_1 * 100000 + Math.Max(_1, 0);
	}

	protected BattleTeamPlayer _0024SjA(BattleTeamType _1, int _1, ControllerId _1)
	{
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			return new BattleTeamPlayer(_1, _1, _1, m_owner as IBattleTeamEnv);
		default:
			return null;
		}
	}

	public BattleTeamNpcDefault _0024GvC(BattleTeamType _1, TeamAIType _1, int _1)
	{
		string text = $"scene:{m_compBasicCtx._0024dDC().ID},npcTeamId:{_1} must>={NpcTeamIdStart}";
		if (_1 < NpcTeamIdStart)
		{
			DebugUtility._0024rdb(text);
		}
		switch (_1)
		{
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
		{
			BattleTeamNpcDefault battleTeamNpcDefault = new BattleTeamNpcDefault(_1, _1, _1, m_owner as IBattleTeamEnv);
			if (_1 == BattleTeamType.TeamBNpc)
			{
				battleTeamNpcDefault._0024nHA(m_compBasicCtx._0024lDC());
			}
			return battleTeamNpcDefault;
		}
		default:
			return null;
		}
	}

	private void _0024tjA(BattleTeamBase _1, TeamAIInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1._0024QHA(_1.TeamAIType);
		switch (_1.TeamAIType)
		{
		case TeamAIType.TeamAIType_Sleep:
		{
			int param7 = _1.Param1;
			if (param7 != -1)
			{
				_1._0024rHA(param7 + m_owner._0024TCd()._0024izC());
			}
			else
			{
				_1._0024rHA(-1);
			}
			break;
		}
		case TeamAIType.TeamAIType_Alert:
		case TeamAIType.TeamAIType_Turret:
		{
			int param6 = _1.Param1;
			if (param6 != -1)
			{
				_1._0024rHA(param6 + m_owner._0024TCd()._0024izC());
			}
			else
			{
				_1._0024rHA(-1);
			}
			_1._0024RHA(_1.Param2);
			break;
		}
		case TeamAIType.TeamAIType_Follow:
			_1._0024tHA(_1.Param1);
			break;
		case TeamAIType.TeamAIType_Transfer:
		{
			int param5 = _1.Param1;
			_1._0024AiA(m_compMap._0024deC(param5));
			break;
		}
		case TeamAIType.TeamAIType_Dependent:
		{
			int param3 = _1.Param1;
			int param4 = _1.Param2;
			_1._0024biA(param3, param4);
			break;
		}
		case TeamAIType.TeamAIType_DependentBuf:
		{
			int param = _1.Param1;
			int param2 = _1.Param2;
			_1._0024BiA(param, param2);
			break;
		}
		case TeamAIType.TeamAIType_Default:
		case TeamAIType.TeamAIType_RandomMove:
			break;
		}
	}

	protected ConfigDataCharacterInfo _0024TjA(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
	}

	protected bool _0024ujA(BattleSceneActorSetupInfo _1)
	{
		return _1.UseCharConfInstanceData;
	}

	protected CharInstanceInfo _0024UjA(BattleSceneActorSetupInfo _1)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo(_1.CharacterId);
		charInstanceInfo.m_charId = _1.CharacterId;
		charInstanceInfo.m_level = m_compBasicCtx._0024dDC().DefaultNpcLevel + _1.Level;
		charInstanceInfo.m_hpPercent = _1.HpPercent;
		if (charInstanceInfo.m_level < 1)
		{
			charInstanceInfo.m_level = 1;
		}
		if (_1.BTName != BtName.BtName_Null)
		{
			charInstanceInfo.m_btName = _1.BTName._0024BYA();
		}
		return charInstanceInfo;
	}

	protected CharInstanceInfo _0024vjA(int _1, int _1, int _1, int _1 = 0)
	{
		return new CharInstanceInfo(_1)
		{
			m_level = _1,
			m_hpPercent = _1,
			m_hpValue = _1
		};
	}

	protected int _0024VjA()
	{
		int num = m_usedActorIds.Max();
		m_usedActorIds.Add(++num);
		return num;
	}

	public void _0024hvC(int _1)
	{
		m_usedActorIds.Add(_1);
	}

	public void _0024HvC(int _1)
	{
		m_usedActorIds.Remove(_1);
	}

	protected int _0024wjA(BattleTeamType _1, ControllerId _1)
	{
		return _1 switch
		{
			BattleTeamType.TeamA => (int)(_1 + 1), 
			BattleTeamType.TeamB => (int)(_1 + 3 + 1), 
			_ => throw new ArgumentException("battleTeamType invalid"), 
		};
	}

	protected void _0024WjA(List<BattleActorChar> _1, Action<BattleActorChar> _1)
	{
		if (_1 == null || _1.Count == 0 || _1 == null)
		{
			return;
		}
		ListUsePool<BattleActorChar> listUsePool = _0024Hq._0024Jf(_1.Count);
		listUsePool.AddRange(_1);
		foreach (BattleActorChar item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024if();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		foreach (BattleTeamBase team in m_teamList)
		{
			stringBuilder.Append("teamId:").Append(team._0024GHA()).Append(",");
			stringBuilder.Append("{");
			foreach (BattleActorBase item in team._0024JHA())
			{
				stringBuilder.Append("{").Append($"actorId:{item._0024AFC()}，x:{item._0024lFC().m_x}, y{item._0024lFC().m_y}, hp:{item.GetCurrHp()}").Append("}");
			}
			stringBuilder.Append("}");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
