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
	private Dictionary<ControllerId, BattleActorSouShenMonsterRefiner> _0024cq;

	private List<BattleActorChar> _0024Cq = new List<BattleActorChar>(100);

	private List<BattleActorChar> _0024dq = new List<BattleActorChar>(100);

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

	private readonly ListPool<BattleActorChar> _0024Dq = new ListPool<BattleActorChar>();

	private List<BattleActorChar> _0024eq = new List<BattleActorChar>(100);

	private readonly List<BattleActorBase> _0024Eq = new List<BattleActorBase>();

	private readonly List<BattleActorChar> _0024fq = new List<BattleActorChar>();

	public BattleActorEnclosureBuf _0024YPC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1)
	{
		if (_1 == null || _1._0024KbC() == null)
		{
			return null;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		ConfigDataEnclosureBufInfo configDataEnclosureBufInfo = ConfigDataLoader.Instance.GetConfigDataEnclosureBufInfo(_1);
		if (battleGrid == null || configDataEnclosureBufInfo == null)
		{
			DebugUtility._0024Pdb("CreateEnclosureBuf Fail id:{0}, grid:{1} (No Config or Grid)", _1, _1);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataEnclosureBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024Pdb("CreateEnclosureBuf Fail id:{0} (No CharCfg)", _1);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_owner._0024RyC()._0024qUC();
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
		int num = ((_1 > 0) ? _1 : _0024rjA());
		if (_0024LqC(num, _1: true) != null)
		{
			DebugUtility._0024Pdb("CreateEnclosureBuf Fail actorId:{0} already exist", num);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf2 = new BattleActorEnclosureBuf(configDataEnclosureBufInfo, configDataCharacterInfo);
		BattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
		if (!battleActorEnclosureBuf2._0024keC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
		{
			throw new Exception("CreateEnclosureBuf init fail");
		}
		if (!battleActorEnclosureBuf2._0024LBA(_1, battleGrid, _1))
		{
			return null;
		}
		BattleTeamBase battleTeamBase = _0024DQC(_1, (BattleTeamType)_1);
		battleTeamBase._0024sPC(battleActorEnclosureBuf2);
		if (!_0024MjA(battleActorEnclosureBuf2, _1, BattleDir.BattleDir_Up))
		{
			battleTeamBase._0024KHA(battleActorEnclosureBuf2);
			battleActorEnclosureBuf2._0024qaC(battleGrid);
			if (m_owner._0024RyC()._0024qUC() == battleActorEnclosureBuf2)
			{
				m_owner._0024RyC()._0024QUC(null);
			}
			return null;
		}
		return battleActorEnclosureBuf2;
	}

	public BattleActorFacilitie _0024zPC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		BattleTeamType battleTeamType = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024JqC(_1);
		if (battleTeamBase != null)
		{
			battleTeamType = battleTeamBase._0024kHA();
		}
		return _0024zIA(_1, battleTeamType, _1, _1, _1, _1, _1, _1, 0, _1, _1, _1);
	}

	protected BattleActorFacilitie _0024yIA(BattleSceneFaciliteActorSetupInfo _1, int _1 = 0)
	{
		BattleTeamType battleTeamType = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024JqC(_1.TeamId);
		if (battleTeamBase != null)
		{
			battleTeamType = battleTeamBase._0024kHA();
		}
		return _0024zIA(_1.FaciliteId, battleTeamType, _1.TeamId, BattleDir.BattleDir_Up, new Grid2D(_1.X, _1.Y), BattleActorSourceType.Init, _1.ActorId, 0, _1);
	}

	private bool _0024YIA(BattleActorCharHiddenInfo _1)
	{
		if (!(_1.actor is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ((battleActorFacilitie.CurrentState == null) ? ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0)) : battleActorFacilitie.CurrentState.Config);
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024Pdb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} (UnValid First State)");
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024ZIA(_1.dir, _1.location, battleActorFacilitie.Config, configDataFacilitieStateInfo, m_owner._0024OyC(), list, BattleActorSourceType.Summon, battleActorFacilitie.Master))
		{
			DebugUtility._0024Pdb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} ( Blocked )");
			return false;
		}
		battleActorFacilitie._0024qBA(list);
		_0024DQC(_1.teamId, _1.teamType, _1: true)._0024sPC(_1.actor);
		if (!_0024MjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024Pdb($"AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024EbC()}");
			return false;
		}
		return true;
	}

	public BattleActorFacilitie _0024zIA(int _1, BattleTeamType _1, int _1, BattleDir _1, Grid2D _1, BattleActorSourceType _1, int _1 = 0, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (m_owner._0024OyC()._0024fZc(_1) == null)
		{
			DebugUtility._0024pdb($"AddFacilitie Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_1);
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			DebugUtility._0024Pdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} (No Config)");
			return null;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024Pdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} (UnValid First State)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024Pdb($"[ConfError] AddFacilitie Fail TriggerId:{_1} ( None CharCfg )");
			return null;
		}
		if (_1 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
			_1 = ((_1 != 0) ? _1 : _0024rjA());
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, _1);
			if (!battleActorFacilitie._0024keC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner, _1))
			{
				DebugUtility._0024Pdb("CreateFacilitie init fail 2");
				throw new Exception("CreateFacilitie init fail 2");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024jjA(battleActorFacilitie, _1);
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
		if (!_0024ZIA(_1, _1, configDataFacilitieInfo, configDataFacilitieStateInfo, m_owner._0024OyC(), list, _1, _1))
		{
			DebugUtility._0024pdb($"AddFacilitie Fail TriggerId:{_1} {_1} ( Blocked )");
			return null;
		}
		BattleActorFacilitie battleActorFacilitie2 = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
		_1 = ((_1 != 0) ? _1 : _0024rjA());
		if (_0024LqC(_1, _1: true) != null)
		{
			DebugUtility._0024pdb($"AddFacilitie Fail actorId:{_1} already exist");
			return null;
		}
		IBattleActorCharacterDataContainer battleActorCharacterDataContainer2 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, _1);
		if (!battleActorFacilitie2._0024keC(_1, battleActorCharacterDataContainer2, (BattleBase)m_owner, _1))
		{
			DebugUtility._0024Pdb("CreateFacilitie init fail");
			throw new Exception("CreateFacilitie init fail");
		}
		battleActorFacilitie2._0024qBA(list, _1);
		_0024DQC(_1, _1, _1: true)._0024sPC(battleActorFacilitie2);
		_0024MjA(battleActorFacilitie2, _1, _1);
		if (_1 != null)
		{
			battleActorFacilitie2._0024rBA(_1, _1: true, _1);
		}
		return battleActorFacilitie2;
	}

	public static bool _0024ZIA(BattleDir _1, Grid2D _1, ConfigDataFacilitieInfo _1, ConfigDataFacilitieStateInfo _1, IBattleCompMap _1, List<BattleGrid> _1, BattleActorSourceType _1, BattleActorBase _1)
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
				BattleGrid battleGrid = _1._0024EZc(num7, num8);
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024NH() != null && !battleGrid._0024NH()._0024YBA(_1))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024jH();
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
					if (_1.CanNotGrowAtTheFootOfChar == 2 && !battleActorChar._0024QbC())
					{
						return false;
					}
				}
				if (_1.ValidGridTypes.Count > 0 && !_1.ValidGridTypes.Contains((int)battleGrid._0024BH()))
				{
					return false;
				}
				if (!battleGrid._0024VH(1, _1, _1))
				{
					return false;
				}
				_1?.Add(battleGrid);
			}
		}
		return true;
	}

	public void _0024ajA()
	{
	}

	public void _0024AjA()
	{
	}

	public BattleActorGroundBuf _0024bjA(BattleSceneGridBuffSetupInfo _1, int _1 = 0)
	{
		return _0024cjA(BattleActorSourceType.Init, 7, 0, _1.GridBuffId, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up, -1, _1.ActorId, _1);
	}

	public BattleActorGroundBuf _0024ZPC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1, BattleActorBase _1 = null)
	{
		return _0024cjA(_1, _1, _1, _1, _1, BattleDir.BattleDir_Up, _1, _1, 0, _1);
	}

	private bool _0024BjA(BattleActorCharHiddenInfo _1)
	{
		if (!(_1.actor is BattleActorGroundBuf battleActorGroundBuf))
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024CjA(_1.dir, _1.location, battleActorGroundBuf.Config, m_owner._0024OyC(), list, BattleActorSourceType.Summon, battleActorGroundBuf.Master))
		{
			DebugUtility._0024Pdb($"AddGBuf Fail TriggerId:{battleActorGroundBuf.Config.ID} ( Blocked )");
			return false;
		}
		battleActorGroundBuf._0024gcA(list, battleActorGroundBuf.Config.ElapseTurn);
		_0024DQC(_1.teamId, _1.teamType, _1: true)._0024sPC(_1.actor);
		if (!_0024MjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024Pdb($"ActivateGroundBuf AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024EbC()}");
			return false;
		}
		return true;
	}

	public BattleActorGroundBuf _0024cjA(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = -1, int _1 = -1, int _1 = 0, BattleActorBase _1 = null)
	{
		if (m_owner._0024OyC()._0024fZc(_1) == null)
		{
			DebugUtility._0024Pdb($"AddDelayTrigger Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			DebugUtility._0024Pdb($"AddDelayTrigger Fail TriggerId:{_1} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024Pdb($"AddDelayTrigger Fail TriggerId:{_1} ( None CharCfg )");
			return null;
		}
		if (_1 > 0)
		{
			BattleActorGroundBuf battleActorGroundBuf = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int num = ((_1 > 0) ? _1 : _0024rjA());
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorGroundBuf._0024keC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
			{
				DebugUtility._0024Pdb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024jjA(battleActorGroundBuf, _1);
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
		if (!_0024CjA(_1, _1, configDataGroundBufInfo, m_owner._0024OyC(), list, _1, _1))
		{
			DebugUtility._0024pdb($"AddGBuf Fail TriggerId:{_1} ( Blocked ), cord:{_1}");
			return null;
		}
		if (_1 <= 0)
		{
			_1 = configDataGroundBufInfo.ElapseTurn;
		}
		if (_1 != 0)
		{
			BattleActorGroundBuf battleActorGroundBuf2 = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int num2 = ((_1 > 0) ? _1 : _0024rjA());
			if (_0024LqC(num2, _1: true) != null)
			{
				DebugUtility._0024pdb($"CreateGroundBuf Fail actorId:{_1} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer2 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num2);
			if (!battleActorGroundBuf2._0024keC(_1, battleActorCharacterDataContainer2, (BattleBase)m_owner))
			{
				DebugUtility._0024Pdb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			battleActorGroundBuf2._0024gcA(list, _1);
			_0024DQC(_1, (BattleTeamType)_1, _1: true)._0024sPC(battleActorGroundBuf2);
			_0024MjA(battleActorGroundBuf2, _1, _1);
			if (_1 != null)
			{
				battleActorGroundBuf2._0024FcA(_1._0024EbC());
			}
			return battleActorGroundBuf2;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i)._0024RH(configDataGroundBufInfo);
		}
		DebugUtility._0024Pdb($"CreateGroundBuf Fail elapseturn=0:{_1} ( None CharCfg )");
		return null;
	}

	public bool _0024aqC(BattleDir _1, Grid2D _1, int _1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024CjA(_1, _1, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, null);
	}

	public bool _0024AqC(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024CjA(_1, _1, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, _1, _1);
	}

	private bool _0024CjA(BattleDir _1, Grid2D _1, ConfigDataGroundBufInfo _1, IBattleCompMap _1, List<BattleGrid> _1, BattleActorSourceType _1, BattleActorBase _1, BattleActorGroundBuf _1 = null)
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
				BattleGrid battleGrid = _1._0024EZc(num5, num6);
				if (battleGrid == null)
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed, no gd for:{0}_{1}", num5, num6);
					return false;
				}
				if (_1.ValidGridTypes.Count > 0 && !_1.ValidGridTypes.Contains((int)battleGrid._0024BH()))
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed, gd type:{0}", battleGrid._0024BH());
					return false;
				}
				if (battleGrid._0024NH() != null && BattleGrid._0024sH(battleGrid._0024NH().Config.Category, _1.Category))
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed, Suppress by facility");
					return false;
				}
				if (!battleGrid._0024VH(2, _1, _1))
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed, ground can not occupy grid. grid:{0} sourceType:{1}", battleGrid, _1);
					return false;
				}
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024oH();
				if (battleActorGroundBuf == null || battleActorGroundBuf == _1)
				{
					_1?.Add(battleGrid);
					continue;
				}
				if (BattleGrid._0024sH(_1.Category, battleActorGroundBuf.Config.Category))
				{
					_1?.Add(battleGrid);
				}
				else if (BattleGrid._0024sH(battleActorGroundBuf.Config.Category, _1.Category))
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed, Suppress by ground buf");
					return false;
				}
				if (battleActorGroundBuf.Config.Priority > _1.Priority)
				{
					DebugUtility._0024Odb("TryOccupyGridByGBuf failed by priority");
					return false;
				}
				_1?.Add(battleGrid);
			}
		}
		return true;
	}

	public BattleActorBase _0024bqC(int _1, int _1, BattleTeamBase _1, Grid2D _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			DebugUtility._0024Pdb("CreateSouShenMonsterRefinerActor Fail no monsterRefinerId:{0}", _1);
			return null;
		}
		int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel : configDataSouShenMonsterRefinerInfo.NPCLevel);
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenMonsterRefinerInfo.OverridePropertiesTemplateGroupIds, num, 1);
		if (overridePropertiesPreset != null)
		{
			overridePropertiesPreset.set_Item(PropertiesId.PropertiesId_MovePointBaseMax, new Fix64(0));
		}
		int num2 = ((_1._0024QHA() == BattleCamp.Attack) ? ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId : ConfigDataSouShenCardGameRuleInfo.Instance.DefMonsterRefinerActorId);
		int nPCCharId = configDataSouShenMonsterRefinerInfo.NPCCharId;
		int num3 = 10000;
		CharInstanceInfo charInstanceInfo = _0024QjA(nPCCharId, num, num3);
		charInstanceInfo.m_selectedSkillIds.Clear();
		charInstanceInfo.m_selectedPassiveSkillIds.Clear();
		charInstanceInfo.m_currentSkin = _1;
		BattleActorChar battleActorChar = _0024mjA(BattleActorSourceType.Init, BattleActorType.SouShenMonsterRefiner, charInstanceInfo, num2, null, overridePropertiesPreset);
		if (!_0024MjA(battleActorChar, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024pdb($"CreateSouShenMonsterRefinerActor AddActor2Map Fail pos:{_1}, ActorId:{battleActorChar._0024EbC()}");
			return null;
		}
		_1._0024sPC(battleActorChar);
		if (battleActorChar is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner)
		{
			_0024ejA(_1._0024rHA(), battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024xhA(configDataSouShenMonsterRefinerInfo);
		}
		return battleActorChar;
	}

	public BattleActorSouShenMonsterRefiner _0024BqC(ControllerId _1)
	{
		if (_0024cq == null)
		{
			return null;
		}
		_0024cq.TryGetValue(_1, out var value);
		return value;
	}

	public BattleActorBase _0024cqC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1)
	{
		BattleActorBase battleActorBase = _0024djA(_1);
		if (!_0024MjA(battleActorBase, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024pdb($"CreateSouShenPlayerCharacter AddActor2Map Fail pos:{_1}, ActorId:{battleActorBase._0024EbC()}");
			return null;
		}
		_1._0024sPC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024vhA(_1);
		_1._0024sLA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024CqC(BattleSouShenCard _1)
	{
		BattleActorBase battleActorBase = _0024djA(_1, -1);
		if (battleActorBase is BattleActorSouShenPlayerCharacter battleActorSouShenPlayerCharacter)
		{
			battleActorSouShenPlayerCharacter._0024IHA(_1._0024QLA());
		}
		return battleActorBase;
	}

	private BattleActorBase _0024djA(BattleSouShenCard _1, int _1 = 0)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1._0024MLA());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024Pdb("InnerCreateSouShenPlayerCharacter, no CharacterCard:{0}", _1._0024MLA());
			return null;
		}
		int characterCardLevel = ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel;
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenCharacterCardInfo.OverridePropertiesTemplateGroupIds, characterCardLevel, 1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		List<int> list = null;
		List<int> list2 = null;
		SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo = _1._0024qLA() as SouShenCharacterSimpleCardInfo;
		int num = 0;
		if (souShenCharacterSimpleCardInfo != null)
		{
			list = souShenCharacterSimpleCardInfo.ActiveSkillIds;
			list2 = souShenCharacterSimpleCardInfo.PassiveSkillIds;
			num = souShenCharacterSimpleCardInfo.SkinId;
		}
		CharInstanceInfo charInstanceInfo = TopLevelCharacterHelper._0024sIA(characterId, num, list, list2);
		BattleActorChar battleActorChar = _0024mjA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenPlayerCharacter, charInstanceInfo, _1, null, overridePropertiesPreset);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("InnerCreateSouShenPlayerCharacter failed id:{0}", _1._0024MLA());
		}
		return battleActorChar;
	}

	public BattleActorBase _0024dqC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1)
	{
		BattleActorBase battleActorBase = _0024DjA(_1);
		if (!_0024MjA(battleActorBase, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024pdb($"CreateSouShenMonster AddActor2Map Fail pos:{_1}, ActorId:{battleActorBase._0024EbC()}");
			return null;
		}
		_1._0024sPC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024vhA(_1);
		_1._0024sLA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024DqC(BattleSouShenCard _1)
	{
		return _0024DjA(_1, -1);
	}

	public IEnumerable<BattleActorSouShenCharacterBase> _0024eqC(ControllerId _1, SouShenCardType _1)
	{
		foreach (BattleActorChar item in _0024NqC())
		{
			if (item is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase && battleActorSouShenCharacterBase._0024VhA() != null && item._0024yfC() == _1 && battleActorSouShenCharacterBase._0024VhA()._0024oLA() == _1)
			{
				yield return battleActorSouShenCharacterBase;
			}
		}
	}

	public BattleActorBase _0024EqC(ControllerId _1)
	{
		if (_0024cq != null)
		{
			foreach (KeyValuePair<ControllerId, BattleActorSouShenMonsterRefiner> item in _0024cq)
			{
				if (item.Key != _1)
				{
					return item.Value;
				}
			}
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024rHA() == _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in team._0024MHA())
			{
				if (item2._0024Hi())
				{
					return item2;
				}
			}
		}
		return null;
	}

	private BattleActorBase _0024DjA(BattleSouShenCard _1, int _1 = 0)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1._0024MLA());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024Pdb("InnerCreateSouShenMonster, no MonsterCard:{0}", _1._0024MLA());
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
		CharInstanceInfo charInstanceInfo = _0024QjA(characterId, nPCLevel, num);
		BattleActorChar battleActorChar = _0024mjA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenMonster, charInstanceInfo, _1, null, dictionary);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("InnerCreateSouShenMonster failed id:{0}", _1._0024MLA());
		}
		return battleActorChar;
	}

	private void _0024ejA(ControllerId _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (_0024cq == null)
		{
			_0024cq = new Dictionary<ControllerId, BattleActorSouShenMonsterRefiner>();
		}
		if (_0024cq.ContainsKey(_1))
		{
			DebugUtility._0024Pdb("AddSouShenMonsterRefiner, already has MonsterRefiner:{0}", _1);
		}
		else
		{
			_0024cq.Add(_1, _1);
		}
	}

	public BattleActorWeatherBuf _0024fqC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = -1, int _1 = -1)
	{
		return _0024EjA(_1, _1, _1, _1, _1, _1, BattleDir.BattleDir_Up, _1, _1);
	}

	public BattleActorWeatherBuf _0024EjA(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = -1, int _1 = -1)
	{
		if (m_owner._0024OyC()._0024fZc(_1) == null)
		{
			DebugUtility._0024Pdb($"CreateWeatherBuf Fail Setup X:{_1.m_x}, Y:{_1.m_y}, TriggerId:{_1}");
			return null;
		}
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(_1);
		if (configDataWeatherBufInfo == null)
		{
			DebugUtility._0024Pdb($"CreateWeatherBuf Fail id:{_1} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataWeatherBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024Pdb($"CreateWeatherBuf Fail id:{_1} ( None CharCfg )");
			return null;
		}
		BattleActorWeatherBuf battleActorWeatherBuf = m_owner._0024RyC()._0024pUC();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf.Config.Priority > configDataWeatherBufInfo.Priority)
		{
			DebugUtility._0024Pdb($"CreateWeatherBuf Fail id:{_1} Priority {battleActorWeatherBuf.Config.ID}");
			return null;
		}
		if (!_0024fjA(_1, _1, configDataWeatherBufInfo, m_owner._0024OyC(), out var _2))
		{
			DebugUtility._0024Pdb($"CreateWeatherBuf Fail id:{_1} ( Blocked )");
			return null;
		}
		if (_1 <= 0)
		{
			_1 = configDataWeatherBufInfo.ElapseTurn;
		}
		if (_1 != 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf2 = new BattleActorWeatherBuf(configDataWeatherBufInfo, configDataCharacterInfo);
			int num = ((_1 > 0) ? _1 : _0024rjA());
			if (_0024LqC(num, _1: true) != null)
			{
				DebugUtility._0024Pdb($"CreateWeatherBuf Fail actorId:{_1} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorWeatherBuf2._0024keC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner))
			{
				DebugUtility._0024Pdb("CreateWeatherBuf init fail");
				throw new Exception("CreateWeatherBuf init fail");
			}
			battleActorWeatherBuf2._0024kcA(_1, _2, _1);
			battleActorWeatherBuf2._0024JcA(_1._0024EbC());
			_0024DQC(_1, (BattleTeamType)_1)._0024sPC(battleActorWeatherBuf2);
			_0024MjA(battleActorWeatherBuf2, _1, _1);
			for (int i = 0; i < battleActorWeatherBuf2.Config.BuffList.Count; i++)
			{
				battleActorWeatherBuf2._0024jcC(battleActorWeatherBuf2.Config.BuffList.get_Item(i), 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)_1, null, null, null);
			}
			battleActorWeatherBuf2._0024lcA(_1);
			return battleActorWeatherBuf2;
		}
		return null;
	}

	private bool _0024fjA(BattleDir _1, Grid2D _1, ConfigDataWeatherBufInfo _1, IBattleCompMap _1, out BattleGrid _1)
	{
		_1 = null;
		BattleGrid battleGrid = _1._0024fZc(_1);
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

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_usedActorIds.Add(1000);
		m_compProcessQueue = m_owner._0024oyC();
		m_compMap = m_owner._0024OyC();
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupBase;
		m_compBasicCtx = m_owner._0024nyC();
		_0024FjA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		if (!_0024gqC())
		{
			return false;
		}
		return true;
	}

	protected virtual bool _0024gqC()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024hzc();
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleSceneInfo.FaciliteActorSetups)
		{
			if (_0024yIA(faciliteActorSetup) == null)
			{
				return false;
			}
		}
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in configDataBattleSceneInfo.GridBuffSetups)
		{
			if (_0024bjA(gridBuffSetup) == null)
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
				if (_0024yIA(faciliteActorSetup2, item) == null)
				{
					return false;
				}
			}
			foreach (BattleSceneGridBuffSetupInfo gridBuffSetup2 in configDataBattleSceneRefreshInfo.GridBuffSetups)
			{
				if (_0024bjA(gridBuffSetup2, item) == null)
				{
					return false;
				}
			}
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in configDataBattleSceneInfo.CharActorSetups)
		{
			if (_0024PjA(charActorSetup) && !_0024hjA(charActorSetup) && _0024KjA(BattleActorSourceType.Init, charActorSetup) == null)
			{
				DebugUtility._0024Pdb($"CreateCharActor Fail Setup X:{charActorSetup.X}, Y:{charActorSetup.Y}, ActorId:{charActorSetup.ActorId}");
				return false;
			}
		}
		return true;
	}

	public override void _0024GqC()
	{
		base._0024GqC();
		_0024gjA();
	}

	private void _0024FjA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
			List<BattleActorChar> list = _0024nqC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024nyC()._0024hzc().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024JqC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024DQC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024pbC().m_x == changeTeamIdByPosition.X && item._0024pbC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Cq.Clear();
			_0024dq.Clear();
			_0024eq.Clear();
		};
	}

	private void _0024gjA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
			List<BattleActorChar> list = _0024nqC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024nyC()._0024hzc().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024JqC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024DQC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024pbC().m_x == changeTeamIdByPosition.X && item._0024pbC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Cq.Clear();
			_0024dq.Clear();
			_0024eq.Clear();
		};
	}

	private void _0024GjA()
	{
		List<BattleActorChar> list = _0024nqC();
		foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024nyC()._0024hzc().ChangeTeamIdByPositions)
		{
			BattleTeamBase battleTeamBase = _0024JqC(changeTeamIdByPosition.TeamId);
			if (battleTeamBase == null)
			{
				battleTeamBase = _0024DQC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
			}
			foreach (BattleActorChar item in list)
			{
				if (item._0024pbC().m_x == changeTeamIdByPosition.X && item._0024pbC().m_y == changeTeamIdByPosition.Y)
				{
					item._0024ii(battleTeamBase);
					break;
				}
			}
		}
		_0024Cq.Clear();
		_0024dq.Clear();
		_0024eq.Clear();
	}

	public bool _0024hjA(BattleSceneActorSetupInfo _1)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024SZC())
		{
			if (item.Key == _1.CharacterId && item.Value == 0)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024sZC())
		{
			if (item2.Key == _1.ActorId && item2.Value == 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleTeamBase> _0024hqC()
	{
		return m_teamList;
	}

	public IEnumerable<BattleTeamBase> _0024HqC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024kHA() == _1)
			{
				yield return team;
			}
		}
	}

	public virtual void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart && _1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
		{
			m_compMap._0024tZc(battleEventOnBattleTurnStart.Turn);
		}
		foreach (BattleTeamBase item in m_teamList.ToList())
		{
			item._0024giA(_1);
		}
	}

	public BattleTeamBase _0024IqC(ControllerId _1)
	{
		return _0024kqC(_1);
	}

	public BattleTeamBase _0024jqC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024kHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024JqC(int _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024JHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024kqC(ControllerId _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024rHA() == _1)
			{
				return team;
			}
		}
		return null;
	}

	public IEnumerable<BattleTeamBase> _0024KqC(ControllerId _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024rHA() == _1)
			{
				yield return team;
			}
		}
	}

	public int _0024lqC(ControllerId _1)
	{
		int num = 0;
		BattleTeamBase battleTeamBase = _0024kqC(_1);
		if (battleTeamBase != null)
		{
			foreach (BattleActorBase item in battleTeamBase._0024MHA())
			{
				if (item._0024DbC() == BattleActorSourceType.Formation && !item._0024QbC())
				{
					num++;
				}
			}
		}
		return num;
	}

	public BattleActorBase _0024LqC(int _1, bool _1 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			BattleActorBase battleActorBase = team._0024mHA(_1);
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
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024EbC() == _1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public BattleActorChar _0024mqC(int _1, bool _1 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024mHA(_1) is BattleActorChar result)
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
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024EbC() == _1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public IEnumerable<BattleActorChar> _0024MqC(BattleTeamType _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024MHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024kbC() == _1 && battleActorChar._0024PeC())
				{
					yield return battleActorChar;
				}
			}
		}
	}

	public List<BattleActorChar> _0024nqC()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024MHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024PeC())
				{
					list.Add(battleActorChar);
				}
			}
		}
		return list;
	}

	public List<BattleActorChar> _0024NqC()
	{
		if (_0024eq.Count != 0)
		{
			return _0024eq;
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024MHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024PeC())
				{
					_0024eq.Add(battleActorChar);
				}
			}
		}
		return _0024eq;
	}

	public List<BattleActorChar> _0024oqC(bool _1 = false)
	{
		if ((_1 && _0024dq.Count == 0) || (!_1 && _0024Cq.Count == 0))
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				foreach (BattleActorBase item in team._0024MHA(_1: true))
				{
					if (item is BattleActorChar battleActorChar)
					{
						_0024dq.Add(battleActorChar);
						if (!battleActorChar._0024OeC())
						{
							_0024Cq.Add(battleActorChar);
						}
					}
				}
			}
		}
		if (_1)
		{
			return _0024dq;
		}
		return _0024Cq;
	}

	public void _0024OqC(bool _1 = false, Action<BattleActorChar> _1 = null)
	{
		List<BattleActorChar> list = _0024oqC(_1);
		_0024sjA(list, _1);
	}

	public void _0024pqC(BattleActorBase _1)
	{
		if (!_0024Eq.Contains(_1))
		{
			_0024Eq.Add(_1);
		}
	}

	public void _0024PqC(BattleActorBase _1)
	{
		_0024Eq.Remove(_1);
	}

	public List<BattleActorBase> _0024qqC()
	{
		return _0024Eq;
	}

	public void _0024QqC(int _1)
	{
		_0024fq.Clear();
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024MHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024HFC())
				{
					m_compMap._0024JZc(item);
					if (battleActorChar._0024oeC())
					{
						list.Add(battleActorChar);
					}
					else
					{
						_0024fq.Add(battleActorChar);
					}
				}
			}
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024SEC();
			item2._0024oab(item2, false);
		}
	}

	public void _0024rqC(int _1)
	{
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(_1);
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleMapResInfo.FaciliteActorSetups)
		{
			BattleActorFacilitie battleActorFacilitie = _0024yIA(faciliteActorSetup);
			if (battleActorFacilitie == null)
			{
				DebugUtility._0024Pdb("PostChangeMap failed to create facilitie actor:{0}, pos:{1},{2}", faciliteActorSetup.ActorId, faciliteActorSetup.X, faciliteActorSetup.Y);
			}
			else
			{
				battleActorFacilitie._0024Kab(null, battleActorFacilitie);
				battleActorFacilitie._0024IaC();
				battleActorFacilitie._0024nDC(battleActorFacilitie);
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024fq)
		{
			switch (item._0024KbC()._0024QHA())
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
		_0024HjA(list, configDataBattleMapResInfo.AttackTeamFormationGrids);
		_0024HjA(list2, configDataBattleMapResInfo.DefendTeamFormationGrids);
		_0024HjA(list3, configDataBattleMapResInfo.NeutralTeamFormationGrids);
		_0024Cq.Clear();
		_0024dq.Clear();
		_0024eq.Clear();
		_0024fq.Clear();
	}

	private void _0024HjA(List<BattleActorChar> _1, List<MapActorPose> _1)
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
			MapActorPose mapActorPose = _1.FirstOrDefault((MapActorPose mapActorPose2) => mapActorPose2.ActorId == actorChar._0024EbC());
			if (mapActorPose == null)
			{
				if (list.Count == 0)
				{
					DebugUtility._0024Pdb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024EbC());
					continue;
				}
				mapActorPose = ((num < list.Count) ? list.get_Item(num++) : list.get_Item(0));
			}
			Grid2D grid2D = new Grid2D(mapActorPose.X, mapActorPose.Y);
			Grid2D destPos = Grid2D.Null;
			GridUtility._0024Df(m_compMap._0024GZc(), grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (actorChar._0024NI(battleGrid))
				{
					destPos = battleGrid._0024dH();
					return true;
				}
				return false;
			});
			if (Grid2D._0024ZEb(destPos, Grid2D.Null))
			{
				DebugUtility._0024Pdb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024EbC());
				continue;
			}
			Grid2D grid2D2 = new Grid2D(mapActorPose.DirX, mapActorPose.DirY);
			BattleDir battleDir = grid2D._0024Gfb(grid2D2);
			bool flag = actorChar._0024LbC();
			m_compMap._0024jZc(actorChar, destPos, battleDir);
			actorChar._0024ybC();
			actorChar._0024zbC();
			actorChar._0024YbC();
			actorChar._0024zZA(actorChar, destPos, _1: false, 0, 0);
			actorChar._0024nDC(actorChar);
			actorChar._0024MaC(_1: false);
			((IBattleActorCompOwner)actorChar)._0024yNC()._0024qMC();
			if (!flag)
			{
				actorChar._0024dbC(0);
				actorChar._0024pEC(_1: true);
				actorChar._0024YZA(actorChar);
			}
		}
	}

	public BattleActorChar _0024RqC(Grid2D _1)
	{
		return m_owner._0024OyC()._0024fZc(_1)?._0024jH();
	}

	public BattleActorFacilitie _0024sqC(Grid2D _1)
	{
		return m_owner._0024OyC()._0024fZc(_1)?._0024NH();
	}

	public BattleActorGroundBuf _0024SqC(Grid2D _1)
	{
		return m_owner._0024OyC()._0024fZc(_1)?._0024oH();
	}

	public BattleActorWeatherBuf _0024tqC(Grid2D _1)
	{
		return m_owner._0024OyC()._0024fZc(_1)?._0024OH();
	}

	public int _0024TqC(BattleTeamType _1, bool _1 = false, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024kHA() == _1)
			{
				num += _0024ijA(team, _1, _1);
			}
		}
		return num;
	}

	public int _0024uqC(BattleTeamType _1, List<int> _1, bool _1 = false, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024kHA() == _1)
			{
				num += _0024IjA(team, _1, _1, _1);
			}
		}
		return num;
	}

	public int _0024UqC(BattleCamp _1, bool _1 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024QHA() == _1)
			{
				num += _0024ijA(team, _1, _1: false);
			}
		}
		return num;
	}

	private int _0024ijA(BattleTeamBase _1, bool _1, bool _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in _1._0024MHA())
		{
			if (item != null && item._0024OaC() && (_1 || item._0024DbC() != BattleActorSourceType.Summon) && (_1 || !item._0024QbC()))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024IjA(BattleTeamBase _1, List<int> _1, bool _1, bool _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in _1._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && _1.Contains(battleActorChar._0024QeC()) && item._0024OaC() && (_1 || item._0024DbC() != BattleActorSourceType.Summon) && (_1 || !item._0024QbC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024vqC(int _1)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024JHA() == _1)
			{
				num += team._0024LHA();
			}
		}
		return num;
	}

	public void _0024VqC(BattleTeamPlayer _1, string _1)
	{
		_1._0024jIA(_1);
		m_playerCtxKey2PlayerTeam.Add(_1, _1);
		if (!m_teamList.Contains(_1))
		{
			m_teamList.Add(_1);
		}
	}

	public bool _0024wqC(ControllerId _1)
	{
		BattleTeamBase battleTeamBase = _0024kqC(_1);
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024ebC() == BattleActorType.HuanShou && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				return true;
			}
		}
		return false;
	}

	public BattleTeamPlayer _0024WqC(string _1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(_1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(_1);
		}
		return null;
	}

	public BattleCamp _0024xqC(string _1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(_1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(_1)._0024QHA();
		}
		return BattleCamp.Invalid;
	}

	public BattleTeamPlayer _0024XqC(BattleTeamType _1, ControllerId _1)
	{
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
		{
			int num = _0024RjA(_1, _1);
			return _0024ojA(_1, num, _1);
		}
		default:
			throw new ArgumentOutOfRangeException("teamType", _1, null);
		}
	}

	public BattleActorPlayer _0024yqC(BattleActorSourceType _1, BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1, int _1 = 0, int? _1 = null, int? _1 = 0)
	{
		BattleActorChar battleActorChar = _0024ljA(_1, _1._0024kHA(), _1, _1, _1);
		if (!_0024MjA(battleActorChar, _1.m_location, _1.m_battleDir))
		{
			return null;
		}
		_1._0024sPC(battleActorChar);
		if (_1.HasValue)
		{
			battleActorChar._0024KDC(_1.Value);
		}
		return battleActorChar as BattleActorPlayer;
	}

	public BattleActorBase _0024YqC(BattleActorSourceType _1, BattleTeamType _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, Grid2D _1, int _1 = 0)
	{
		if (_1 != 0 && _0024LqC(_1, _1: true) != null)
		{
			DebugUtility._0024pdb($"CreateActor Fail actorId:{_1} already exist");
			return null;
		}
		BattleActorChar battleActorChar = _0024ljA(_1, _1, _0024QjA(_1, _1, _1), _1, null, _1);
		if (!_0024MjA(battleActorChar, _1, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024pdb($"CreateActor 1 AddActor2Map Fail X:{battleActorChar._0024pbC().m_x}, Y:{battleActorChar._0024pbC().m_y}, ActorId:{battleActorChar._0024EbC()}");
			return null;
		}
		_0024DQC(_1, _1)._0024sPC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorBase _0024zqC(BattleActorSourceType _1, BattleTeamType _1, int _1, CharInstanceInfo _1, int _1, Grid2D _1, int _1 = 0, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (_1 != 0 && _0024LqC(_1, _1: true) != null)
		{
			DebugUtility._0024Pdb($"CreateActor Fail. actorId:{_1} already exist");
			return null;
		}
		_1.m_hpPercent = _1;
		BattleActorChar battleActorChar = _0024ljA(_1, _1, _1, _1, null, _1);
		if (!_0024MjA(battleActorChar, _1, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024Pdb($"CreateActor 2 AddActor2Map Fail X:{battleActorChar._0024pbC().m_x}, Y:{battleActorChar._0024pbC().m_y}, ActorId:{battleActorChar._0024EbC()}");
			return null;
		}
		_0024DQC(_1, _1)._0024sPC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorFaBao _0024ZqC(BattleActorSourceType _1, BattleTeamPlayer _1, FaBaoInstanceInfo _1, int _1, int _1 = 0)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			DebugUtility._0024Pdb("CreateFaBaoActor Fail no fabao config:{0}", _1.FaBaoId);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024Pdb("CreateFaBaoActor Fail no char config:{0}", _1.FaBaoId);
			return null;
		}
		BattleActorFaBao battleActorFaBao = new BattleActorFaBao(configDataFaBaoInfo, configDataCharacterInfo);
		_1 = ((_1 != 0) ? _1 : _0024rjA());
		if (_0024LqC(_1, _1: true) != null)
		{
			DebugUtility._0024pdb($"CreateFaBaoActor Fail actorId:{_1} already exist");
			throw new Exception($"actorId:{_1} is already exist");
		}
		BattleActorFaBaoDataContainer battleActorFaBaoDataContainer = new BattleActorFaBaoDataContainer(_1, _1);
		if (!battleActorFaBao._0024Gj(_1, battleActorFaBaoDataContainer, (BattleBase)m_owner))
		{
			DebugUtility._0024Pdb("CreateFaBaoActor actor init fail");
			throw new Exception("CreateFaBaoActor actor init fail");
		}
		m_compMap._0024kZc(battleActorFaBao);
		_1._0024sPC(battleActorFaBao);
		_1._0024SiA(_1.FaBaoId, _1);
		DebugUtility._0024Odb("CreateFaBaoActor actorId:{0} fabaoId:{1}", battleActorFaBao._0024EbC(), battleActorFaBao._0024Hj());
		return battleActorFaBao;
	}

	public BattleActorBase _0024aQC(BattleActorSourceType _1, int _1, BattleTeamBase _1, Grid2D _1)
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_compFormationSetup._0024aTC(_1._0024rHA());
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
		CharInstanceInfo charInstanceInfo = _0024QjA(configDataSBSectHuanShouBaseInfo.CharId, sBSectHuanShouBattleInstanceInfo.Level, num);
		BattleActorChar battleActorChar = _0024mjA(_1, BattleActorType.HuanShou, charInstanceInfo);
		if (!_0024MjA(battleActorChar, _1, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024pdb($"CreateHuanShouActor AddActor2Map Fail pos:{_1}, ActorId:{battleActorChar._0024EbC()}");
			return null;
		}
		if (battleActorChar is BattleActorHuanShou battleActorHuanShou)
		{
			battleActorHuanShou._0024Mj(_1);
		}
		_1._0024sPC(battleActorChar);
		return battleActorChar;
	}

	public void _0024AQC(BattleActorBase _1)
	{
		if (!_0024MjA(_1, _1._0024pbC(), BattleDir.BattleDir_Right))
		{
			DebugUtility._0024Pdb($"AddActor AddActor2Map Fail X:{_1._0024pbC().m_x}, Y:{_1._0024pbC().m_y}, ActorId:{_1._0024EbC()}");
			return;
		}
		int num = _1._0024JbC();
		BattleTeamType battleTeamType = _1._0024kbC();
		_0024DQC(num, battleTeamType)._0024sPC(_1);
	}

	public void _0024bQC(BattleActorBase _1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			team._0024KHA(_1);
		}
		_0024njA(_1);
	}

	public void _0024BQC()
	{
		List<BattleActorBase> list = null;
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024MHA())
			{
				if (item._0024QbC())
				{
					if (list == null)
					{
						list = new List<BattleActorBase>();
					}
					list.Add(item);
				}
			}
		}
		foreach (BattleGrid item2 in m_compMap._0024hZc())
		{
			if (item2 == null || item2._0024BH() == GridType.GridType_Invalid)
			{
				continue;
			}
			BattleActorChar battleActorChar = item2._0024jH();
			if (battleActorChar != null && battleActorChar._0024QbC())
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
				((BattleActorChar)item3)._0024SEC();
			}
		}
	}

	public void _0024cQC(BattleActorChar _1, BattleActorPose _1)
	{
		m_compMap._0024lZc(_1, _1.m_location);
	}

	public void _0024CQC(BattleActorBase _1, BattleActorBase _1)
	{
		Grid2D grid2D = _1._0024pbC();
		BattleDir battleDir = _1._0024PbC();
		Grid2D grid2D2 = _1._0024pbC();
		BattleDir battleDir2 = _1._0024PbC();
		m_compMap._0024JZc(_1);
		m_compMap._0024JZc(_1);
		m_compMap._0024jZc(_1, grid2D2, battleDir2);
		m_compMap._0024jZc(_1, grid2D, battleDir);
		_1._0024ybC();
		_1._0024ybC();
		_1._0024zbC();
		_1._0024zbC();
		_1._0024YbC();
		_1._0024YbC();
	}

	public BattleActorCharHiddenInfo _0024jjA(BattleActorChar _1, int _1)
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

	public void _0024JjA(int _1)
	{
		m_compProcessQueue._0024bab();
		if (m_mapRefreshGroupActor.TryGetValue(m_iCurActivatedGroup, out var value))
		{
			foreach (BattleActorCharHiddenInfo item in value)
			{
				if (!item.actor._0024sEC())
				{
					item.actor._0024SEC();
					item.actor._0024oab(item.actor, false);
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
					flag2 = _0024YIA(item2);
				}
				else
				{
					flag2 = ((!(item2.actor is BattleActorGroundBuf)) ? _0024kjA(item2) : _0024BjA(item2));
				}
				if (flag2)
				{
					item2.actor._0024IaC();
					m_compProcessQueue._0024Kab(null, item2.actor, 0, 0, null, 0);
				}
			}
		}
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024AZc();
		m_iCurActivatedGroup = _1;
		m_owner._0024RyC()._0024VUC();
		m_owner._0024RyC()._0024xUC();
	}

	private bool _0024kjA(BattleActorCharHiddenInfo _1)
	{
		_0024DQC(_1.teamId, _1.teamType)._0024sPC(_1.actor);
		if (!_0024MjA(_1.actor, _1.location, _1.dir))
		{
			DebugUtility._0024Pdb($"ActivateBattleActor AddActor2Map Fail Setup X:{_1.location.m_x}, Y:{_1.location.m_y}, ActorId:{_1.actor._0024EbC()}");
			return false;
		}
		return true;
	}

	public override void _0024dQC()
	{
	}

	protected BattleActorChar _0024KjA(BattleActorSourceType _1, BattleSceneActorSetupInfo _1)
	{
		BattleActorChar battleActorChar = _0024ljA(_1, (BattleTeamType)_1.TeamType, _0024qjA(_1), _1.ActorId);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb($"Can't Find ActorId:{_1.ActorId}");
			return null;
		}
		if (!_0024MjA(battleActorChar, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up))
		{
			DebugUtility._0024Pdb($"AddActor2Map Fail Setup X:{_1.X}, Y:{_1.Y}, ActorId:{_1.ActorId}");
			return null;
		}
		_0024DQC(_1.TeamId, (BattleTeamType)_1.TeamType)._0024sPC(battleActorChar);
		return battleActorChar;
	}

	protected BattleActorChar _0024ljA(BattleActorSourceType _1, BattleTeamType _1, CharInstanceInfo _1, int _1 = 0, int? _1 = null, Dictionary<PropertiesId, Fix64> _1 = null)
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
		return _0024mjA(_1, battleActorType, _1, _1, _1, _1);
	}

	private void _0024LjA(CharInstanceInfo _1, int _1)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024sZC())
		{
			if (_1 == item.Key)
			{
				_1.m_hpPercent = item.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024SZC())
		{
			if (_1.m_charId == item2.Key)
			{
				_1.m_hpPercent = item2.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item3 in battleBase._0024tZC())
		{
			if (_1 == item3.Key)
			{
				_1.m_hpValue = item3.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item4 in battleBase._0024AyA())
		{
			if (_1.m_charId == item4.Key)
			{
				_1.m_hpValue = item4.Value;
				break;
			}
		}
	}

	private BattleActorChar _0024mjA(BattleActorSourceType _1, BattleActorType _1, CharInstanceInfo _1, int _1 = 0, int? _1 = null, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = _0024pjA(_1.m_charId);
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
		_1 = ((_1 != 0) ? _1 : _0024rjA());
		if (_0024LqC(_1) != null)
		{
			DebugUtility._0024Pdb("actorId:{0} is already exist", _1);
			throw new Exception($"actorId:{_1} is already exist");
		}
		_0024LjA(_1, _1);
		IBattleActorCharacterDataContainer battleActorCharacterDataContainer = new BattleActorCharacterDataContainer(_1, _1);
		if (!battleActorChar._0024keC(_1, battleActorCharacterDataContainer, (BattleBase)m_owner, _1))
		{
			DebugUtility._0024Pdb("CreateCharActorInternal actor init fail");
			throw new Exception("CreateCharActorInternal actor init fail");
		}
		if (_1.HasValue && _1 != 0)
		{
			battleActorChar._0024PI(_1.Value);
		}
		return battleActorChar;
	}

	protected bool _0024MjA(BattleActorBase _1, Grid2D _1, BattleDir _1)
	{
		if (!m_compMap._0024jZc(_1, _1, _1))
		{
			return false;
		}
		_1._0024obC(_1);
		_1._0024ObC(_1);
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		battleActorChar?._0024VI(null, null);
		_0024Cq.Clear();
		_0024dq.Clear();
		_0024eq.Clear();
		int num = battleActorChar?._0024QeC() ?? 0;
		DebugUtility._0024Odb("AddActor2Map actorId:{0}({1}), grid:{2} actorType:{3}", _1._0024EbC(), num, _1, _1._0024ebC());
		return true;
	}

	protected void _0024njA(BattleActorBase _1)
	{
		m_compMap._0024JZc(_1);
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		if (battleActorChar != null)
		{
			_0024Cq.Remove(battleActorChar);
			_0024dq.Remove(battleActorChar);
			_0024eq.Remove(battleActorChar);
		}
		int num = battleActorChar?._0024QeC() ?? 0;
		DebugUtility._0024Odb("RemoveActorFromMap actorId:{0}({1})", _1._0024EbC(), num);
	}

	public BattleTeamBase _0024DQC(int _1, BattleTeamType _1, bool _1 = false)
	{
		BattleTeamBase battleTeamBase = null;
		if (_1)
		{
			_1 = _0024NjA(_1, _1);
		}
		if (_1 > 0)
		{
			battleTeamBase = _0024JqC(_1);
		}
		else
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				if (team._0024kHA() == _1)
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
			if (battleTeamBase._0024kHA() != _1)
			{
				DebugUtility._0024pdb("TeamType not Match");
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
				battleTeamBase = (_1 ? ((BattleTeamBase)new BattleTeamEnv(_1, _1, m_owner as IBattleTeamEnv)) : ((BattleTeamBase)_0024ojA(_1, _1, ControllerId.ControllerId_AttackPlayer0)));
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
				TeamAIInfo teamAIInfo = m_compBasicCtx._0024hzc().TeamAIInfo.Find((TeamAIInfo teamAIInfo2) => teamAIInfo2.TeamId == _1);
				TeamAIType teamAIType = teamAIInfo?.TeamAIType ?? TeamAIType.TeamAIType_Default;
				battleTeamBase = _0024eQC(_1, teamAIType, _1);
				_0024OjA(battleTeamBase, teamAIInfo);
			}
			else
			{
				battleTeamBase = _0024eQC(_1, TeamAIType.TeamAIType_Default, (int)_1 * 10000);
			}
			break;
		case BattleTeamType.Env:
			if (_1 <= 0)
			{
				_1 = _0024NjA(_1, 0);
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
			DebugUtility._0024Pdb("team is null");
		}
		if (m_owner._0024RyC()._0024fUC())
		{
			battleTeamBase._0024ZHA();
		}
		return battleTeamBase;
	}

	public static int _0024NjA(BattleTeamType _1, int _1)
	{
		return (int)_1 * 100000 + Math.Max(_1, 0);
	}

	protected BattleTeamPlayer _0024ojA(BattleTeamType _1, int _1, ControllerId _1)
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

	public BattleTeamNpcDefault _0024eQC(BattleTeamType _1, TeamAIType _1, int _1)
	{
		string text = $"scene:{m_compBasicCtx._0024hzc().ID},npcTeamId:{_1} must>={NpcTeamIdStart}";
		if (_1 < NpcTeamIdStart)
		{
			DebugUtility._0024Pdb(text);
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
				battleTeamNpcDefault._0024qHA(m_compBasicCtx._0024pzc());
			}
			return battleTeamNpcDefault;
		}
		default:
			return null;
		}
	}

	private void _0024OjA(BattleTeamBase _1, TeamAIInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1._0024THA(_1.TeamAIType);
		switch (_1.TeamAIType)
		{
		case TeamAIType.TeamAIType_Sleep:
		{
			int param7 = _1.Param1;
			if (param7 != -1)
			{
				_1._0024uHA(param7 + m_owner._0024RyC()._0024gUC());
			}
			else
			{
				_1._0024uHA(-1);
			}
			break;
		}
		case TeamAIType.TeamAIType_Alert:
		case TeamAIType.TeamAIType_Turret:
		{
			int param6 = _1.Param1;
			if (param6 != -1)
			{
				_1._0024uHA(param6 + m_owner._0024RyC()._0024gUC());
			}
			else
			{
				_1._0024uHA(-1);
			}
			_1._0024UHA(_1.Param2);
			break;
		}
		case TeamAIType.TeamAIType_Follow:
			_1._0024wHA(_1.Param1);
			break;
		case TeamAIType.TeamAIType_Transfer:
		{
			int param5 = _1.Param1;
			_1._0024DiA(m_compMap._0024HZc(param5));
			break;
		}
		case TeamAIType.TeamAIType_Dependent:
		{
			int param3 = _1.Param1;
			int param4 = _1.Param2;
			_1._0024eiA(param3, param4);
			break;
		}
		case TeamAIType.TeamAIType_DependentBuf:
		{
			int param = _1.Param1;
			int param2 = _1.Param2;
			_1._0024EiA(param, param2);
			break;
		}
		case TeamAIType.TeamAIType_Default:
		case TeamAIType.TeamAIType_RandomMove:
			break;
		}
	}

	protected ConfigDataCharacterInfo _0024pjA(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
	}

	protected bool _0024PjA(BattleSceneActorSetupInfo _1)
	{
		return _1.UseCharConfInstanceData;
	}

	protected CharInstanceInfo _0024qjA(BattleSceneActorSetupInfo _1)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo(_1.CharacterId);
		charInstanceInfo.m_charId = _1.CharacterId;
		charInstanceInfo.m_level = m_compBasicCtx._0024hzc().DefaultNpcLevel + _1.Level;
		charInstanceInfo.m_hpPercent = _1.HpPercent;
		if (charInstanceInfo.m_level < 1)
		{
			charInstanceInfo.m_level = 1;
		}
		if (_1.BTName != BtName.BtName_Null)
		{
			charInstanceInfo.m_btName = _1.BTName._0024aYA();
		}
		return charInstanceInfo;
	}

	protected CharInstanceInfo _0024QjA(int _1, int _1, int _1, int _1 = 0)
	{
		return new CharInstanceInfo(_1)
		{
			m_level = _1,
			m_hpPercent = _1,
			m_hpValue = _1
		};
	}

	protected int _0024rjA()
	{
		int num = m_usedActorIds.Max();
		m_usedActorIds.Add(++num);
		return num;
	}

	public void _0024EQC(int _1)
	{
		m_usedActorIds.Add(_1);
	}

	public void _0024fQC(int _1)
	{
		m_usedActorIds.Remove(_1);
	}

	protected int _0024RjA(BattleTeamType _1, ControllerId _1)
	{
		return _1 switch
		{
			BattleTeamType.TeamA => (int)(_1 + 1), 
			BattleTeamType.TeamB => (int)(_1 + 3 + 1), 
			_ => throw new ArgumentException("battleTeamType invalid"), 
		};
	}

	protected void _0024sjA(List<BattleActorChar> _1, Action<BattleActorChar> _1)
	{
		if (_1 == null || _1.Count == 0 || _1 == null)
		{
			return;
		}
		ListUsePool<BattleActorChar> listUsePool = _0024Dq._0024jf(_1.Count);
		listUsePool.AddRange(_1);
		foreach (BattleActorChar item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024Hf();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		foreach (BattleTeamBase team in m_teamList)
		{
			stringBuilder.Append("teamId:").Append(team._0024JHA()).Append(",");
			stringBuilder.Append("{");
			foreach (BattleActorBase item in team._0024MHA())
			{
				stringBuilder.Append("{").Append($"actorId:{item._0024EbC()}，x:{item._0024pbC().m_x}, y{item._0024pbC().m_y}, hp:{item.GetCurrHp()}").Append("}");
			}
			stringBuilder.Append("}");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
