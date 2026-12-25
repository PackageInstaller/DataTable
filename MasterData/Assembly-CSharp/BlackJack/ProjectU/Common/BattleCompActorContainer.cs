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
	private Dictionary<ControllerId, BattleActorSouShenMonsterRefiner> _0024qq;

	private List<BattleActorChar> _0024Qq = new List<BattleActorChar>(100);

	private List<BattleActorChar> _0024rq = new List<BattleActorChar>(100);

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

	private readonly ListPool<BattleActorChar> _0024Rq = new ListPool<BattleActorChar>();

	private List<BattleActorChar> _0024sq = new List<BattleActorChar>(100);

	private readonly List<BattleActorBase> _0024Sq = new List<BattleActorBase>();

	private readonly List<BattleActorChar> _0024tq = new List<BattleActorChar>();

	public BattleActorEnclosureBuf _0024BVC(BattleActorBase p1, BattleActorSourceType p2, int p3, int p4, int p5, Grid2D p6, int p7 = 0, int p8 = -1)
	{
		if (p1 == null || p1._0024cGC() == null)
		{
			return null;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p6);
		ConfigDataEnclosureBufInfo configDataEnclosureBufInfo = ConfigDataLoader.Instance.GetConfigDataEnclosureBufInfo(p5);
		if (battleGrid == null || configDataEnclosureBufInfo == null)
		{
			DebugUtility._0024WDb("CreateEnclosureBuf Fail id:{0}, grid:{1} (No Config or Grid)", p5, p6);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataEnclosureBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb("CreateEnclosureBuf Fail id:{0} (No CharCfg)", p5);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_owner._0024VDd()._0024tad();
		if (battleActorEnclosureBuf != null && battleActorEnclosureBuf.Config.Priority > configDataEnclosureBufInfo.Priority)
		{
			return null;
		}
		if (p7 <= 0)
		{
			p7 = configDataEnclosureBufInfo.ElapseTurn;
		}
		if (p7 == 0)
		{
			return null;
		}
		int num = ((p8 > 0) ? p8 : _0024LJA());
		if (_0024OVC(num, p2: true) != null)
		{
			DebugUtility._0024WDb("CreateEnclosureBuf Fail actorId:{0} already exist", num);
			return null;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf2 = new BattleActorEnclosureBuf(configDataEnclosureBufInfo, configDataCharacterInfo);
		BattleActorCharacterDataContainer p9 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
		if (!battleActorEnclosureBuf2._0024BJC(p2, p9, (BattleBase)m_owner))
		{
			throw new Exception("CreateEnclosureBuf init fail");
		}
		if (!battleActorEnclosureBuf2._0024oBA(p1, battleGrid, p7))
		{
			return null;
		}
		BattleTeamBase battleTeamBase = _0024GwC(p4, (BattleTeamType)p3);
		battleTeamBase._0024qvC(battleActorEnclosureBuf2);
		if (!_0024hJA(battleActorEnclosureBuf2, p6, BattleDir.BattleDir_Up))
		{
			battleTeamBase._0024wHA(battleActorEnclosureBuf2);
			battleActorEnclosureBuf2._0024hFC(battleGrid);
			if (m_owner._0024VDd()._0024tad() == battleActorEnclosureBuf2)
			{
				m_owner._0024VDd()._0024Tad(null);
			}
			return null;
		}
		return battleActorEnclosureBuf2;
	}

	public BattleActorFacilitie _0024cVC(BattleActorSourceType p1, int p2, int p3, int p4, Grid2D p5, BattleDir p6, int p7 = 0, int p8 = 0, BattleActorChar p9 = null, bool p10 = false, Dictionary<PropertiesId, Fix64> p11 = null)
	{
		BattleTeamType p12 = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024MVC(p2);
		if (battleTeamBase != null)
		{
			p12 = battleTeamBase._0024VHA();
		}
		return _0024TjA(p3, p12, p2, p6, p5, p1, p7, p8, 0, p9, p10, p11);
	}

	protected BattleActorFacilitie _0024SjA(BattleSceneFaciliteActorSetupInfo p1, int p2 = 0)
	{
		BattleTeamType p3 = BattleTeamType.Env;
		BattleTeamBase battleTeamBase = _0024MVC(p1.TeamId);
		if (battleTeamBase != null)
		{
			p3 = battleTeamBase._0024VHA();
		}
		return _0024TjA(p1.FaciliteId, p3, p1.TeamId, BattleDir.BattleDir_Up, new Grid2D(p1.X, p1.Y), BattleActorSourceType.Init, p1.ActorId, 0, p2);
	}

	private bool _0024tjA(BattleActorCharHiddenInfo p1)
	{
		if (!(p1.actor is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ((battleActorFacilitie.CurrentState == null) ? ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0)) : battleActorFacilitie.CurrentState.Config);
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024WDb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} (UnValid First State)");
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024ujA(p1.dir, p1.location, battleActorFacilitie.Config, configDataFacilitieStateInfo, m_owner._0024SDd(), list, BattleActorSourceType.Summon, battleActorFacilitie.Master))
		{
			DebugUtility._0024WDb($"AddFacilitie Fail 3 TriggerId:{battleActorFacilitie.Config.ID} ( Blocked )");
			return false;
		}
		battleActorFacilitie._0024SBA(list);
		_0024GwC(p1.teamId, p1.teamType, p3: true)._0024qvC(p1.actor);
		if (!_0024hJA(p1.actor, p1.location, p1.dir))
		{
			DebugUtility._0024WDb($"AddActor2Map Fail Setup X:{p1.location.m_x}, Y:{p1.location.m_y}, ActorId:{p1.actor._0024wgC()}");
			return false;
		}
		return true;
	}

	public BattleActorFacilitie _0024TjA(int p1, BattleTeamType p2, int p3, BattleDir p4, Grid2D p5, BattleActorSourceType p6, int p7 = 0, int p8 = 0, int p9 = 0, BattleActorChar p10 = null, bool p11 = false, Dictionary<PropertiesId, Fix64> p12 = null)
	{
		if (m_owner._0024SDd()._0024wEC(p5) == null)
		{
			DebugUtility._0024wDb($"AddFacilitie Fail Setup X:{p5.m_x}, Y:{p5.m_y}, TriggerId:{p1}");
			return null;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(p1);
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			DebugUtility._0024WDb($"[ConfError] AddFacilitie Fail TriggerId:{p1} (No Config)");
			return null;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			DebugUtility._0024WDb($"[ConfError] AddFacilitie Fail TriggerId:{p1} (UnValid First State)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb($"[ConfError] AddFacilitie Fail TriggerId:{p1} ( None CharCfg )");
			return null;
		}
		if (p9 > 0)
		{
			BattleActorFacilitie battleActorFacilitie = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
			p7 = ((p7 != 0) ? p7 : _0024LJA());
			IBattleActorCharacterDataContainer p13 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, p7);
			if (!battleActorFacilitie._0024BJC(p6, p13, (BattleBase)m_owner, p12))
			{
				DebugUtility._0024WDb("CreateFacilitie init fail 2");
				throw new Exception("CreateFacilitie init fail 2");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024DJA(battleActorFacilitie, p9);
			if (battleActorCharHiddenInfo != null)
			{
				battleActorCharHiddenInfo.dir = p4;
				battleActorCharHiddenInfo.location = p5;
				battleActorCharHiddenInfo.teamId = p3;
				battleActorCharHiddenInfo.teamType = p2;
			}
			return battleActorFacilitie;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024ujA(p4, p5, configDataFacilitieInfo, configDataFacilitieStateInfo, m_owner._0024SDd(), list, p6, p10))
		{
			DebugUtility._0024wDb($"AddFacilitie Fail TriggerId:{p1} {p7} ( Blocked )");
			return null;
		}
		BattleActorFacilitie battleActorFacilitie2 = new BattleActorFacilitie(configDataFacilitieInfo, configDataCharacterInfo);
		p7 = ((p7 != 0) ? p7 : _0024LJA());
		if (_0024OVC(p7, p2: true) != null)
		{
			DebugUtility._0024wDb($"AddFacilitie Fail actorId:{p7} already exist");
			return null;
		}
		IBattleActorCharacterDataContainer p14 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, p7);
		if (!battleActorFacilitie2._0024BJC(p6, p14, (BattleBase)m_owner, p12))
		{
			DebugUtility._0024WDb("CreateFacilitie init fail");
			throw new Exception("CreateFacilitie init fail");
		}
		battleActorFacilitie2._0024SBA(list, p8);
		_0024GwC(p3, p2, p3: true)._0024qvC(battleActorFacilitie2);
		_0024hJA(battleActorFacilitie2, p5, p4);
		if (p10 != null)
		{
			battleActorFacilitie2._0024TBA(p10, p2: true, p11);
		}
		return battleActorFacilitie2;
	}

	public static bool _0024ujA(BattleDir p1, Grid2D p2, ConfigDataFacilitieInfo p3, ConfigDataFacilitieStateInfo p4, IBattleCompMap p5, List<BattleGrid> p6, BattleActorSourceType p7, BattleActorBase p8)
	{
		bool flag = p3.GenerateAnchorType == 1 && p3.SizeX > 0 && p3.SizeY > 0 && p3.SizeX % 2 != 0 && p3.SizeY % 2 != 0;
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		switch (p1)
		{
		case BattleDir.BattleDir_Right:
			num = 1;
			num2 = -1;
			num3 = p3.SizeY;
			num4 = p3.SizeX;
			break;
		case BattleDir.BattleDir_Down:
			num = -1;
			num2 = -1;
			num3 = p3.SizeX;
			num4 = p3.SizeY;
			break;
		case BattleDir.BattleDir_Left:
			num = -1;
			num2 = 1;
			num3 = p3.SizeY;
			num4 = p3.SizeX;
			break;
		case BattleDir.BattleDir_Up:
			num = 1;
			num2 = 1;
			num3 = p3.SizeX;
			num4 = p3.SizeY;
			break;
		}
		int num5 = (flag ? (num3 / 2) : 0);
		int num6 = (flag ? (num4 / 2) : 0);
		for (int i = 0; i < num3; i++)
		{
			int p9 = p2.m_x + num * (i - num5);
			for (int j = 0; j < num4; j++)
			{
				int p10 = p2.m_y + num2 * (j - num6);
				BattleGrid battleGrid = p5._0024VEC(p9, p10);
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024oH() != null && !battleGrid._0024oH()._0024bcA(p3))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null)
				{
					if (p4 != null && p4.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Operator)
					{
						return false;
					}
					if (p3.CanNotGrowAtTheFootOfChar == 1)
					{
						return false;
					}
					if (p3.CanNotGrowAtTheFootOfChar == 2 && !battleActorChar._0024iGC())
					{
						return false;
					}
				}
				if (p3.ValidGridTypes.Count > 0 && !p3.ValidGridTypes.Contains((int)battleGrid._0024cH()))
				{
					return false;
				}
				if (!battleGrid._0024wH(1, p7, p8))
				{
					return false;
				}
				p6?.Add(battleGrid);
			}
		}
		return true;
	}

	public void _0024UjA()
	{
	}

	public void _0024vjA()
	{
	}

	public BattleActorGroundBuf _0024VjA(BattleSceneGridBuffSetupInfo p1, int p2 = 0)
	{
		return _0024WjA(BattleActorSourceType.Init, 7, 0, p1.GridBuffId, new Grid2D(p1.X, p1.Y), BattleDir.BattleDir_Up, -1, p1.ActorId, p2);
	}

	public BattleActorGroundBuf _0024CVC(BattleActorSourceType p1, int p2, int p3, int p4, Grid2D p5, int p6 = 0, int p7 = -1, BattleActorBase p8 = null)
	{
		return _0024WjA(p1, p2, p3, p4, p5, BattleDir.BattleDir_Up, p6, p7, 0, p8);
	}

	private bool _0024wjA(BattleActorCharHiddenInfo p1)
	{
		if (!(p1.actor is BattleActorGroundBuf battleActorGroundBuf))
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024xjA(p1.dir, p1.location, battleActorGroundBuf.Config, m_owner._0024SDd(), list, BattleActorSourceType.Summon, battleActorGroundBuf.Master))
		{
			DebugUtility._0024WDb($"AddGBuf Fail TriggerId:{battleActorGroundBuf.Config.ID} ( Blocked )");
			return false;
		}
		battleActorGroundBuf._0024IcA(list, battleActorGroundBuf.Config.ElapseTurn);
		_0024GwC(p1.teamId, p1.teamType, p3: true)._0024qvC(p1.actor);
		if (!_0024hJA(p1.actor, p1.location, p1.dir))
		{
			DebugUtility._0024WDb($"ActivateGroundBuf AddActor2Map Fail Setup X:{p1.location.m_x}, Y:{p1.location.m_y}, ActorId:{p1.actor._0024wgC()}");
			return false;
		}
		return true;
	}

	public BattleActorGroundBuf _0024WjA(BattleActorSourceType p1, int p2, int p3, int p4, Grid2D p5, BattleDir p6, int p7 = -1, int p8 = -1, int p9 = 0, BattleActorBase p10 = null)
	{
		if (m_owner._0024SDd()._0024wEC(p5) == null)
		{
			DebugUtility._0024WDb($"AddDelayTrigger Fail Setup X:{p5.m_x}, Y:{p5.m_y}, TriggerId:{p4}");
			return null;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p4);
		if (configDataGroundBufInfo == null)
		{
			DebugUtility._0024WDb($"AddDelayTrigger Fail TriggerId:{p4} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb($"AddDelayTrigger Fail TriggerId:{p4} ( None CharCfg )");
			return null;
		}
		if (p9 > 0)
		{
			BattleActorGroundBuf battleActorGroundBuf = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int p11 = ((p8 > 0) ? p8 : _0024LJA());
			IBattleActorCharacterDataContainer p12 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, p11);
			if (!battleActorGroundBuf._0024BJC(p1, p12, (BattleBase)m_owner))
			{
				DebugUtility._0024WDb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			BattleActorCharHiddenInfo battleActorCharHiddenInfo = _0024DJA(battleActorGroundBuf, p9);
			if (battleActorCharHiddenInfo != null)
			{
				battleActorCharHiddenInfo.dir = p6;
				battleActorCharHiddenInfo.location = p5;
				battleActorCharHiddenInfo.teamId = p3;
				battleActorCharHiddenInfo.teamType = (BattleTeamType)p2;
			}
			return battleActorGroundBuf;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (!_0024xjA(p6, p5, configDataGroundBufInfo, m_owner._0024SDd(), list, p1, p10))
		{
			DebugUtility._0024wDb($"AddGBuf Fail TriggerId:{p4} ( Blocked ), cord:{p5}");
			return null;
		}
		if (p7 <= 0)
		{
			p7 = configDataGroundBufInfo.ElapseTurn;
		}
		if (p7 != 0)
		{
			BattleActorGroundBuf battleActorGroundBuf2 = new BattleActorGroundBuf(configDataGroundBufInfo, configDataCharacterInfo);
			int num = ((p8 > 0) ? p8 : _0024LJA());
			if (_0024OVC(num, p2: true) != null)
			{
				DebugUtility._0024wDb($"CreateGroundBuf Fail actorId:{p8} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer p13 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorGroundBuf2._0024BJC(p1, p13, (BattleBase)m_owner))
			{
				DebugUtility._0024WDb("CreateGroundBuf init fail");
				throw new Exception("CreateGroundBuf init fail");
			}
			battleActorGroundBuf2._0024IcA(list, p7);
			_0024GwC(p3, (BattleTeamType)p2, p3: true)._0024qvC(battleActorGroundBuf2);
			_0024hJA(battleActorGroundBuf2, p5, p6);
			if (p10 != null)
			{
				battleActorGroundBuf2._0024icA(p10._0024wgC());
			}
			return battleActorGroundBuf2;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i)._0024sH(configDataGroundBufInfo);
		}
		DebugUtility._0024WDb($"CreateGroundBuf Fail elapseturn=0:{p4} ( None CharCfg )");
		return null;
	}

	public bool _0024dVC(BattleDir p1, Grid2D p2, int p3)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p3);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024xjA(p1, p2, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, null);
	}

	public bool _0024DVC(BattleDir p1, Grid2D p2, int p3, BattleActorBase p4, BattleActorGroundBuf p5)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p3);
		if (configDataGroundBufInfo == null)
		{
			return false;
		}
		return _0024xjA(p1, p2, configDataGroundBufInfo, m_compMap, null, BattleActorSourceType.Summon, p4, p5);
	}

	private bool _0024xjA(BattleDir p1, Grid2D p2, ConfigDataGroundBufInfo p3, IBattleCompMap p4, List<BattleGrid> p5, BattleActorSourceType p6, BattleActorBase p7, BattleActorGroundBuf p8 = null)
	{
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		switch (p1)
		{
		case BattleDir.BattleDir_Right:
			num = 1;
			num2 = -1;
			num3 = p3.SizeY;
			num4 = p3.SizeX;
			break;
		case BattleDir.BattleDir_Down:
			num = -1;
			num2 = -1;
			num3 = p3.SizeX;
			num4 = p3.SizeY;
			break;
		case BattleDir.BattleDir_Left:
			num = -1;
			num2 = 1;
			num3 = p3.SizeY;
			num4 = p3.SizeX;
			break;
		case BattleDir.BattleDir_Up:
			num = 1;
			num2 = 1;
			num3 = p3.SizeX;
			num4 = p3.SizeY;
			break;
		}
		for (int i = 0; i < num3; i++)
		{
			int num5 = p2.m_x + num * i;
			for (int j = 0; j < num4; j++)
			{
				int num6 = p2.m_y + num2 * j;
				BattleGrid battleGrid = p4._0024VEC(num5, num6);
				if (battleGrid == null)
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed, no gd for:{0}_{1}", num5, num6);
					return false;
				}
				if (p3.ValidGridTypes.Count > 0 && !p3.ValidGridTypes.Contains((int)battleGrid._0024cH()))
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed, gd type:{0}", battleGrid._0024cH());
					return false;
				}
				if (battleGrid._0024oH() != null && BattleGrid._0024SH(battleGrid._0024oH().Config.Category, p3.Category))
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed, Suppress by facility");
					return false;
				}
				if (!battleGrid._0024wH(2, p6, p7))
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed, ground can not occupy grid. grid:{0} sourceType:{1}", battleGrid, p6);
					return false;
				}
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
				if (battleActorGroundBuf == null || battleActorGroundBuf == p8)
				{
					p5?.Add(battleGrid);
					continue;
				}
				if (BattleGrid._0024SH(p3.Category, battleActorGroundBuf.Config.Category))
				{
					p5?.Add(battleGrid);
				}
				else if (BattleGrid._0024SH(battleActorGroundBuf.Config.Category, p3.Category))
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed, Suppress by ground buf");
					return false;
				}
				if (battleActorGroundBuf.Config.Priority > p3.Priority)
				{
					DebugUtility._0024VDb("TryOccupyGridByGBuf failed by priority");
					return false;
				}
				p5?.Add(battleGrid);
			}
		}
		return true;
	}

	public BattleActorBase _0024eVC(int p1, int p2, BattleTeamBase p3, Grid2D p4)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			DebugUtility._0024WDb("CreateSouShenMonsterRefinerActor Fail no monsterRefinerId:{0}", p1);
			return null;
		}
		int p5 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel : configDataSouShenMonsterRefinerInfo.NPCLevel);
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenMonsterRefinerInfo.OverridePropertiesTemplateGroupIds, p5, 1);
		if (overridePropertiesPreset != null)
		{
			overridePropertiesPreset.set_Item(PropertiesId.PropertiesId_MovePointBaseMax, new Fix64(0));
		}
		int p6 = ((p3._0024ciA() == BattleCamp.Attack) ? ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId : ConfigDataSouShenCardGameRuleInfo.Instance.DefMonsterRefinerActorId);
		int nPCCharId = configDataSouShenMonsterRefinerInfo.NPCCharId;
		int p7 = 10000;
		CharInstanceInfo charInstanceInfo = _0024lJA(nPCCharId, p5, p7);
		charInstanceInfo.m_selectedSkillIds.Clear();
		charInstanceInfo.m_selectedPassiveSkillIds.Clear();
		charInstanceInfo.m_currentSkin = p2;
		BattleActorChar battleActorChar = _0024GJA(BattleActorSourceType.Init, BattleActorType.SouShenMonsterRefiner, charInstanceInfo, p6, null, overridePropertiesPreset);
		if (!_0024hJA(battleActorChar, p4, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024wDb($"CreateSouShenMonsterRefinerActor AddActor2Map Fail pos:{p4}, ActorId:{battleActorChar._0024wgC()}");
			return null;
		}
		p3._0024qvC(battleActorChar);
		if (battleActorChar is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner)
		{
			_0024YjA(p3._0024CiA(), battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024IHA(configDataSouShenMonsterRefinerInfo);
		}
		return battleActorChar;
	}

	public BattleActorSouShenMonsterRefiner _0024EVC(ControllerId p1)
	{
		if (_0024qq == null)
		{
			return null;
		}
		_0024qq.TryGetValue(p1, out var value);
		return value;
	}

	public BattleActorBase _0024fVC(BattleSouShenCard p1, BattleTeamBase p2, Grid2D p3)
	{
		BattleActorBase battleActorBase = _0024XjA(p1);
		if (!_0024hJA(battleActorBase, p3, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024wDb($"CreateSouShenPlayerCharacter AddActor2Map Fail pos:{p3}, ActorId:{battleActorBase._0024wgC()}");
			return null;
		}
		p2._0024qvC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024GHA(p1);
		p1._0024MmA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024FVC(BattleSouShenCard p1)
	{
		BattleActorBase battleActorBase = _0024XjA(p1, -1);
		if (battleActorBase is BattleActorSouShenPlayerCharacter battleActorSouShenPlayerCharacter)
		{
			battleActorSouShenPlayerCharacter._0024uHA(p1._0024lmA());
		}
		return battleActorBase;
	}

	private BattleActorBase _0024XjA(BattleSouShenCard p1, int p2 = 0)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1._0024hmA());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024WDb("InnerCreateSouShenPlayerCharacter, no CharacterCard:{0}", p1._0024hmA());
			return null;
		}
		int characterCardLevel = ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCardLevel;
		Dictionary<PropertiesId, Fix64> overridePropertiesPreset = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenCharacterCardInfo.OverridePropertiesTemplateGroupIds, characterCardLevel, 1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		List<int> p3 = null;
		List<int> p4 = null;
		SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo = p1._0024KmA() as SouShenCharacterSimpleCardInfo;
		int p5 = 0;
		if (souShenCharacterSimpleCardInfo != null)
		{
			p3 = souShenCharacterSimpleCardInfo.ActiveSkillIds;
			p4 = souShenCharacterSimpleCardInfo.PassiveSkillIds;
			p5 = souShenCharacterSimpleCardInfo.SkinId;
		}
		CharInstanceInfo p6 = TopLevelCharacterHelper._0024MjA(characterId, p5, p3, p4);
		BattleActorChar battleActorChar = _0024GJA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenPlayerCharacter, p6, p2, null, overridePropertiesPreset);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("InnerCreateSouShenPlayerCharacter failed id:{0}", p1._0024hmA());
		}
		return battleActorChar;
	}

	public BattleActorBase _0024gVC(BattleSouShenCard p1, BattleTeamBase p2, Grid2D p3)
	{
		BattleActorBase battleActorBase = _0024yjA(p1);
		if (!_0024hJA(battleActorBase, p3, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024wDb($"CreateSouShenMonster AddActor2Map Fail pos:{p3}, ActorId:{battleActorBase._0024wgC()}");
			return null;
		}
		p2._0024qvC(battleActorBase);
		(battleActorBase as BattleActorSouShenCharacterBase)._0024GHA(p1);
		p1._0024MmA(battleActorBase);
		return battleActorBase;
	}

	public BattleActorBase _0024GVC(BattleSouShenCard p1)
	{
		return _0024yjA(p1, -1);
	}

	public IEnumerable<BattleActorSouShenCharacterBase> _0024hVC(ControllerId p1, SouShenCardType p2)
	{
		foreach (BattleActorChar item in _0024QVC())
		{
			if (item is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase && battleActorSouShenCharacterBase._0024hHA() != null && item._0024sKC() == p1 && battleActorSouShenCharacterBase._0024hHA()._0024ImA() == p2)
			{
				yield return battleActorSouShenCharacterBase;
			}
		}
	}

	public BattleActorBase _0024HVC(ControllerId p1)
	{
		if (_0024qq != null)
		{
			foreach (KeyValuePair<ControllerId, BattleActorSouShenMonsterRefiner> item in _0024qq)
			{
				if (item.Key != p1)
				{
					return item.Value;
				}
			}
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024CiA() == p1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in team._0024yHA())
			{
				if (item2._0024Hi())
				{
					return item2;
				}
			}
		}
		return null;
	}

	private BattleActorBase _0024yjA(BattleSouShenCard p1, int p2 = 0)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p1._0024hmA());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024WDb("InnerCreateSouShenMonster, no MonsterCard:{0}", p1._0024hmA());
			return null;
		}
		int nPCLevel = configDataSouShenMonsterCardInfo.NPCLevel;
		Dictionary<PropertiesId, Fix64> p3 = null;
		if (configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds != null && configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds.Count > 0)
		{
			p3 = CharPropertiesTemplateHelper.GetOverridePropertiesPreset(configDataSouShenMonsterCardInfo.OverridePropertiesTemplateGroupIds, nPCLevel, 1);
		}
		int characterId = configDataSouShenMonsterCardInfo.CharacterId;
		int p4 = 10000;
		CharInstanceInfo p5 = _0024lJA(characterId, nPCLevel, p4);
		BattleActorChar battleActorChar = _0024GJA(BattleActorSourceType.SouShenPlayerCard, BattleActorType.SouShenMonster, p5, p2, null, p3);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("InnerCreateSouShenMonster failed id:{0}", p1._0024hmA());
		}
		return battleActorChar;
	}

	private void _0024YjA(ControllerId p1, BattleActorSouShenMonsterRefiner p2)
	{
		if (_0024qq == null)
		{
			_0024qq = new Dictionary<ControllerId, BattleActorSouShenMonsterRefiner>();
		}
		if (_0024qq.ContainsKey(p1))
		{
			DebugUtility._0024WDb("AddSouShenMonsterRefiner, already has MonsterRefiner:{0}", p1);
		}
		else
		{
			_0024qq.Add(p1, p2);
		}
	}

	public BattleActorWeatherBuf _0024iVC(BattleActorBase p1, BattleActorSourceType p2, int p3, int p4, int p5, Grid2D p6, int p7 = -1, int p8 = -1)
	{
		return _0024zjA(p1, p2, p3, p4, p5, p6, BattleDir.BattleDir_Up, p7, p8);
	}

	public BattleActorWeatherBuf _0024zjA(BattleActorBase p1, BattleActorSourceType p2, int p3, int p4, int p5, Grid2D p6, BattleDir p7, int p8 = -1, int p9 = -1)
	{
		if (m_owner._0024SDd()._0024wEC(p6) == null)
		{
			DebugUtility._0024WDb($"CreateWeatherBuf Fail Setup X:{p6.m_x}, Y:{p6.m_y}, TriggerId:{p5}");
			return null;
		}
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(p5);
		if (configDataWeatherBufInfo == null)
		{
			DebugUtility._0024WDb($"CreateWeatherBuf Fail id:{p5} (No Config)");
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataWeatherBufInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb($"CreateWeatherBuf Fail id:{p5} ( None CharCfg )");
			return null;
		}
		BattleActorWeatherBuf battleActorWeatherBuf = m_owner._0024VDd()._0024sad();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf.Config.Priority > configDataWeatherBufInfo.Priority)
		{
			DebugUtility._0024WDb($"CreateWeatherBuf Fail id:{p5} Priority {battleActorWeatherBuf.Config.ID}");
			return null;
		}
		if (!_0024ZjA(p7, p6, configDataWeatherBufInfo, m_owner._0024SDd(), out var p10))
		{
			DebugUtility._0024WDb($"CreateWeatherBuf Fail id:{p5} ( Blocked )");
			return null;
		}
		if (p8 <= 0)
		{
			p8 = configDataWeatherBufInfo.ElapseTurn;
		}
		if (p8 != 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf2 = new BattleActorWeatherBuf(configDataWeatherBufInfo, configDataCharacterInfo);
			int num = ((p9 > 0) ? p9 : _0024LJA());
			if (_0024OVC(num, p2: true) != null)
			{
				DebugUtility._0024WDb($"CreateWeatherBuf Fail actorId:{p9} already exist");
				return null;
			}
			IBattleActorCharacterDataContainer p11 = new BattleActorCharacterDataContainer(configDataCharacterInfo.ID, num);
			if (!battleActorWeatherBuf2._0024BJC(p2, p11, (BattleBase)m_owner))
			{
				DebugUtility._0024WDb("CreateWeatherBuf init fail");
				throw new Exception("CreateWeatherBuf init fail");
			}
			battleActorWeatherBuf2._0024McA(p1, p10, p8);
			battleActorWeatherBuf2._0024mcA(p1._0024wgC());
			_0024GwC(p4, (BattleTeamType)p3)._0024qvC(battleActorWeatherBuf2);
			_0024hJA(battleActorWeatherBuf2, p6, p7);
			for (int i = 0; i < battleActorWeatherBuf2.Config.BuffList.Count; i++)
			{
				battleActorWeatherBuf2._0024AHC(battleActorWeatherBuf2.Config.BuffList.get_Item(i), 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)p1, null, null, null);
			}
			battleActorWeatherBuf2._0024NcA(p1);
			return battleActorWeatherBuf2;
		}
		return null;
	}

	private bool _0024ZjA(BattleDir p1, Grid2D p2, ConfigDataWeatherBufInfo p3, IBattleCompMap p4, out BattleGrid p5)
	{
		p5 = null;
		BattleGrid battleGrid = p4._0024wEC(p2);
		if (battleGrid == null)
		{
			return false;
		}
		p5 = battleGrid;
		return true;
	}

	public BattleCompActorContainer(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_usedActorIds.Add(1000);
		m_compProcessQueue = m_owner._0024sDd();
		m_compMap = m_owner._0024SDd();
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		m_compBasicCtx = m_owner._0024rDd();
		_0024aJA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		if (!_0024jVC())
		{
			return false;
		}
		return true;
	}

	protected virtual bool _0024jVC()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024yeC();
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleSceneInfo.FaciliteActorSetups)
		{
			if (_0024SjA(faciliteActorSetup) == null)
			{
				return false;
			}
		}
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in configDataBattleSceneInfo.GridBuffSetups)
		{
			if (_0024VjA(gridBuffSetup) == null)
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
				if (_0024SjA(faciliteActorSetup2, item) == null)
				{
					return false;
				}
			}
			foreach (BattleSceneGridBuffSetupInfo gridBuffSetup2 in configDataBattleSceneRefreshInfo.GridBuffSetups)
			{
				if (_0024VjA(gridBuffSetup2, item) == null)
				{
					return false;
				}
			}
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in configDataBattleSceneInfo.CharActorSetups)
		{
			if (_0024kJA(charActorSetup) && !_0024BJA(charActorSetup) && _0024fJA(BattleActorSourceType.Init, charActorSetup) == null)
			{
				DebugUtility._0024WDb($"CreateCharActor Fail Setup X:{charActorSetup.X}, Y:{charActorSetup.Y}, ActorId:{charActorSetup.ActorId}");
				return false;
			}
		}
		return true;
	}

	public override void _0024JVC()
	{
		base._0024JVC();
		_0024AJA();
	}

	private void _0024aJA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
			List<BattleActorChar> list = _0024qVC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024rDd()._0024yeC().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024MVC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024GwC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024GGC().m_x == changeTeamIdByPosition.X && item._0024GGC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Qq.Clear();
			_0024rq.Clear();
			_0024sq.Clear();
		};
	}

	private void _0024AJA()
	{
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
			List<BattleActorChar> list = _0024qVC();
			foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024rDd()._0024yeC().ChangeTeamIdByPositions)
			{
				BattleTeamBase battleTeamBase = _0024MVC(changeTeamIdByPosition.TeamId);
				if (battleTeamBase == null)
				{
					battleTeamBase = _0024GwC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
				}
				foreach (BattleActorChar item in list)
				{
					if (item._0024GGC().m_x == changeTeamIdByPosition.X && item._0024GGC().m_y == changeTeamIdByPosition.Y)
					{
						item._0024ii(battleTeamBase);
						break;
					}
				}
			}
			_0024Qq.Clear();
			_0024rq.Clear();
			_0024sq.Clear();
		};
	}

	private void _0024bJA()
	{
		List<BattleActorChar> list = _0024qVC();
		foreach (ChangeTeamIdByPositionInfo changeTeamIdByPosition in m_owner._0024rDd()._0024yeC().ChangeTeamIdByPositions)
		{
			BattleTeamBase battleTeamBase = _0024MVC(changeTeamIdByPosition.TeamId);
			if (battleTeamBase == null)
			{
				battleTeamBase = _0024GwC(changeTeamIdByPosition.TeamId, BattleTeamType.TeamBNpc);
			}
			foreach (BattleActorChar item in list)
			{
				if (item._0024GGC().m_x == changeTeamIdByPosition.X && item._0024GGC().m_y == changeTeamIdByPosition.Y)
				{
					item._0024ii(battleTeamBase);
					break;
				}
			}
		}
		_0024Qq.Clear();
		_0024rq.Clear();
		_0024sq.Clear();
	}

	public bool _0024BJA(BattleSceneActorSetupInfo p1)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024Wfd())
		{
			if (item.Key == p1.CharacterId && item.Value == 0)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024wfd())
		{
			if (item2.Key == p1.ActorId && item2.Value == 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleTeamBase> _0024kVC()
	{
		return m_teamList;
	}

	public IEnumerable<BattleTeamBase> _0024KVC(BattleTeamType p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024VHA() == p1)
			{
				yield return team;
			}
		}
	}

	public virtual void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart && p1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
		{
			m_compMap._0024kfC(battleEventOnBattleTurnStart.Turn);
		}
		foreach (BattleTeamBase item in m_teamList.ToList())
		{
			item._0024RiA(p1);
		}
	}

	public BattleTeamBase _0024LVC(ControllerId p1)
	{
		return _0024nVC(p1);
	}

	public BattleTeamBase _0024mVC(BattleTeamType p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024VHA() == p1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024MVC(int p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024vHA() == p1)
			{
				return team;
			}
		}
		return null;
	}

	public BattleTeamBase _0024nVC(ControllerId p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024CiA() == p1)
			{
				return team;
			}
		}
		return null;
	}

	public IEnumerable<BattleTeamBase> _0024NVC(ControllerId p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024CiA() == p1)
			{
				yield return team;
			}
		}
	}

	public int _0024oVC(ControllerId p1)
	{
		int num = 0;
		BattleTeamBase battleTeamBase = _0024nVC(p1);
		if (battleTeamBase != null)
		{
			foreach (BattleActorBase item in battleTeamBase._0024yHA())
			{
				if (item._0024vgC() == BattleActorSourceType.Formation && !item._0024iGC())
				{
					num++;
				}
			}
		}
		return num;
	}

	public BattleActorBase _0024OVC(int p1, bool p2 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			BattleActorBase battleActorBase = team._0024XHA(p1);
			if (battleActorBase != null)
			{
				return battleActorBase;
			}
		}
		if (p2)
		{
			foreach (KeyValuePair<int, List<BattleActorCharHiddenInfo>> item in m_mapRefreshGroupActor)
			{
				if (item.Key != m_iCurActivatedGroup)
				{
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024wgC() == p1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public BattleActorChar _0024pVC(int p1, bool p2 = false)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024XHA(p1) is BattleActorChar result)
			{
				return result;
			}
		}
		if (p2)
		{
			foreach (KeyValuePair<int, List<BattleActorCharHiddenInfo>> item in m_mapRefreshGroupActor)
			{
				if (item.Key != m_iCurActivatedGroup)
				{
					BattleActorCharHiddenInfo battleActorCharHiddenInfo = item.Value.Find((BattleActorCharHiddenInfo battleActorCharHiddenInfo2) => battleActorCharHiddenInfo2.actor._0024wgC() == p1);
					if (battleActorCharHiddenInfo != null)
					{
						return battleActorCharHiddenInfo.actor;
					}
				}
			}
		}
		return null;
	}

	public IEnumerable<BattleActorChar> _0024PVC(BattleTeamType p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024yHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024BGC() == p1 && battleActorChar._0024hJC())
				{
					yield return battleActorChar;
				}
			}
		}
	}

	public List<BattleActorChar> _0024qVC()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024yHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024hJC())
				{
					list.Add(battleActorChar);
				}
			}
		}
		return list;
	}

	public List<BattleActorChar> _0024QVC()
	{
		if (_0024sq.Count != 0)
		{
			return _0024sq;
		}
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024yHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024hJC())
				{
					_0024sq.Add(battleActorChar);
				}
			}
		}
		return _0024sq;
	}

	public List<BattleActorChar> _0024rVC(bool p1 = false)
	{
		if ((p1 && _0024rq.Count == 0) || (!p1 && _0024Qq.Count == 0))
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				foreach (BattleActorBase item in team._0024yHA(p1: true))
				{
					if (item is BattleActorChar battleActorChar)
					{
						_0024rq.Add(battleActorChar);
						if (!battleActorChar._0024gJC())
						{
							_0024Qq.Add(battleActorChar);
						}
					}
				}
			}
		}
		if (p1)
		{
			return _0024rq;
		}
		return _0024Qq;
	}

	public void _0024RVC(bool p1 = false, Action<BattleActorChar> p2 = null)
	{
		List<BattleActorChar> p3 = _0024rVC(p1);
		_0024MJA(p3, p2);
	}

	public void _0024sVC(BattleActorBase p1)
	{
		if (!_0024Sq.Contains(p1))
		{
			_0024Sq.Add(p1);
		}
	}

	public void _0024SVC(BattleActorBase p1)
	{
		_0024Sq.Remove(p1);
	}

	public List<BattleActorBase> _0024tVC()
	{
		return _0024Sq;
	}

	public void _0024TVC(int p1)
	{
		_0024tq.Clear();
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024yHA())
			{
				if (item is BattleActorChar battleActorChar && battleActorChar._0024BlC())
				{
					m_compMap._0024AfC(item);
					if (battleActorChar._0024FJC())
					{
						list.Add(battleActorChar);
					}
					else
					{
						_0024tq.Add(battleActorChar);
					}
				}
			}
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024KkC();
			item2._0024uAb(item2, p3: false);
		}
	}

	public void _0024uVC(int p1)
	{
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(p1);
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in configDataBattleMapResInfo.FaciliteActorSetups)
		{
			BattleActorFacilitie battleActorFacilitie = _0024SjA(faciliteActorSetup);
			if (battleActorFacilitie == null)
			{
				DebugUtility._0024WDb("PostChangeMap failed to create facilitie actor:{0}, pos:{1},{2}", faciliteActorSetup.ActorId, faciliteActorSetup.X, faciliteActorSetup.Y);
			}
			else
			{
				battleActorFacilitie._0024QAb(null, battleActorFacilitie);
				battleActorFacilitie._0024ZfC();
				battleActorFacilitie._0024EjC(battleActorFacilitie);
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024tq)
		{
			switch (item._0024cGC()._0024ciA())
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
		_0024cJA(list, configDataBattleMapResInfo.AttackTeamFormationGrids);
		_0024cJA(list2, configDataBattleMapResInfo.DefendTeamFormationGrids);
		_0024cJA(list3, configDataBattleMapResInfo.NeutralTeamFormationGrids);
		_0024Qq.Clear();
		_0024rq.Clear();
		_0024sq.Clear();
		_0024tq.Clear();
	}

	private void _0024cJA(List<BattleActorChar> p1, List<MapActorPose> p2)
	{
		List<MapActorPose> list = new List<MapActorPose>();
		foreach (MapActorPose item in p2)
		{
			if (item.ActorId == 0)
			{
				list.Add(item);
			}
		}
		int num = 0;
		foreach (BattleActorChar actorChar in p1)
		{
			MapActorPose mapActorPose = p2.FirstOrDefault((MapActorPose mapActorPose2) => mapActorPose2.ActorId == actorChar._0024wgC());
			if (mapActorPose == null)
			{
				if (list.Count == 0)
				{
					DebugUtility._0024WDb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024wgC());
					continue;
				}
				mapActorPose = ((num < list.Count) ? list.get_Item(num++) : list.get_Item(0));
			}
			Grid2D p3 = new Grid2D(mapActorPose.X, mapActorPose.Y);
			Grid2D destPos = Grid2D.Null;
			GridUtility._0024ef(m_compMap._0024XEC(), p3, 1, (BattleGrid battleGrid) =>
			{
				if (actorChar._0024NI(battleGrid))
				{
					destPos = battleGrid._0024DH();
					return true;
				}
				return false;
			});
			if (Grid2D._0024hFb(destPos, Grid2D.Null))
			{
				DebugUtility._0024WDb("AddActorsToGrids failed to find grid for actor:{0}", actorChar._0024wgC());
				continue;
			}
			Grid2D p4 = new Grid2D(mapActorPose.DirX, mapActorPose.DirY);
			BattleDir p5 = p3._0024oFb(p4);
			bool flag = actorChar._0024dGC();
			m_compMap._0024afC(actorChar, destPos, p5);
			actorChar._0024PGC();
			actorChar._0024QGC();
			actorChar._0024qGC();
			actorChar._0024fAb(actorChar, destPos, p4: false, 0, 0);
			actorChar._0024EjC(actorChar);
			actorChar._0024DFC(p1: false);
			((IBattleActorCompOwner)actorChar)._0024TtC()._0024lsC();
			if (!flag)
			{
				actorChar._0024UgC(0);
				actorChar._0024hkC(p1: true);
				actorChar._0024EAb(actorChar);
			}
		}
	}

	public BattleActorChar _0024UVC(Grid2D p1)
	{
		return m_owner._0024SDd()._0024wEC(p1)?._0024JH();
	}

	public BattleActorFacilitie _0024vVC(Grid2D p1)
	{
		return m_owner._0024SDd()._0024wEC(p1)?._0024oH();
	}

	public BattleActorGroundBuf _0024VVC(Grid2D p1)
	{
		return m_owner._0024SDd()._0024wEC(p1)?._0024OH();
	}

	public BattleActorWeatherBuf _0024wVC(Grid2D p1)
	{
		return m_owner._0024SDd()._0024wEC(p1)?._0024pH();
	}

	public int _0024WVC(BattleTeamType p1, bool p2 = false, bool p3 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024VHA() == p1)
			{
				num += _0024CJA(team, p2, p3);
			}
		}
		return num;
	}

	public int _0024xVC(BattleTeamType p1, List<int> p2, bool p3 = false, bool p4 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024VHA() == p1)
			{
				num += _0024dJA(team, p2, p3, p4);
			}
		}
		return num;
	}

	public int _0024XVC(BattleCamp p1, bool p2 = false)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024ciA() == p1)
			{
				num += _0024CJA(team, p2, p3: false);
			}
		}
		return num;
	}

	private int _0024CJA(BattleTeamBase p1, bool p2, bool p3)
	{
		int num = 0;
		if (p1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in p1._0024yHA())
		{
			if (item != null && item._0024FFC() && (p2 || item._0024vgC() != BattleActorSourceType.Summon) && (p3 || !item._0024iGC()))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024dJA(BattleTeamBase p1, List<int> p2, bool p3, bool p4)
	{
		int num = 0;
		if (p1 == null)
		{
			return 0;
		}
		foreach (BattleActorBase item in p1._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && p2.Contains(battleActorChar._0024IJC()) && item._0024FFC() && (p3 || item._0024vgC() != BattleActorSourceType.Summon) && (p4 || !item._0024iGC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024yVC(int p1)
	{
		int num = 0;
		foreach (BattleTeamBase team in m_teamList)
		{
			if (team._0024vHA() == p1)
			{
				num += team._0024xHA();
			}
		}
		return num;
	}

	public void _0024YVC(BattleTeamPlayer p1, string p2)
	{
		p1._0024UIA(p2);
		m_playerCtxKey2PlayerTeam.Add(p2, p1);
		if (!m_teamList.Contains(p1))
		{
			m_teamList.Add(p1);
		}
	}

	public bool _0024zVC(ControllerId p1)
	{
		BattleTeamBase battleTeamBase = _0024nVC(p1);
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024VgC() == BattleActorType.HuanShou && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				return true;
			}
		}
		return false;
	}

	public BattleTeamPlayer _0024ZVC(string p1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(p1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(p1);
		}
		return null;
	}

	public BattleCamp _0024awC(string p1)
	{
		if (m_playerCtxKey2PlayerTeam.ContainsKey(p1))
		{
			return m_playerCtxKey2PlayerTeam.get_Item(p1)._0024ciA();
		}
		return BattleCamp.Invalid;
	}

	public BattleTeamPlayer _0024AwC(BattleTeamType p1, ControllerId p2)
	{
		switch (p1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
		{
			int p3 = _0024mJA(p1, p2);
			return _0024IJA(p1, p3, p2);
		}
		default:
			throw new ArgumentOutOfRangeException("teamType", p1, null);
		}
	}

	public BattleActorPlayer _0024bwC(BattleActorSourceType p1, BattleTeamPlayer p2, CharInstanceInfo p3, BattleActorPose p4, int p5 = 0, int? p6 = null, int? p7 = 0)
	{
		BattleActorChar battleActorChar = _0024FJA(p1, p2._0024VHA(), p3, p5, p6);
		if (!_0024hJA(battleActorChar, p4.m_location, p4.m_battleDir))
		{
			return null;
		}
		p2._0024qvC(battleActorChar);
		if (p7.HasValue)
		{
			battleActorChar._0024cjC(p7.Value);
		}
		return battleActorChar as BattleActorPlayer;
	}

	public BattleActorBase _0024BwC(BattleActorSourceType p1, BattleTeamType p2, int p3, int p4, int p5, int p6, Dictionary<PropertiesId, Fix64> p7, Grid2D p8, int p9 = 0)
	{
		if (p9 != 0 && _0024OVC(p9, p2: true) != null)
		{
			DebugUtility._0024wDb($"CreateActor Fail actorId:{p9} already exist");
			return null;
		}
		BattleActorChar battleActorChar = _0024FJA(p1, p2, _0024lJA(p4, p5, p6), p9, null, p7);
		if (!_0024hJA(battleActorChar, p8, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024wDb($"CreateActor 1 AddActor2Map Fail X:{battleActorChar._0024GGC().m_x}, Y:{battleActorChar._0024GGC().m_y}, ActorId:{battleActorChar._0024wgC()}");
			return null;
		}
		_0024GwC(p3, p2)._0024qvC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorBase _0024cwC(BattleActorSourceType p1, BattleTeamType p2, int p3, CharInstanceInfo p4, int p5, Grid2D p6, int p7 = 0, Dictionary<PropertiesId, Fix64> p8 = null)
	{
		if (p7 != 0 && _0024OVC(p7, p2: true) != null)
		{
			DebugUtility._0024WDb($"CreateActor Fail. actorId:{p7} already exist");
			return null;
		}
		p4.m_hpPercent = p5;
		BattleActorChar battleActorChar = _0024FJA(p1, p2, p4, p7, null, p8);
		if (!_0024hJA(battleActorChar, p6, BattleDir.BattleDir_Right))
		{
			DebugUtility._0024WDb($"CreateActor 2 AddActor2Map Fail X:{battleActorChar._0024GGC().m_x}, Y:{battleActorChar._0024GGC().m_y}, ActorId:{battleActorChar._0024wgC()}");
			return null;
		}
		_0024GwC(p3, p2)._0024qvC(battleActorChar);
		return battleActorChar;
	}

	public BattleActorFaBao _0024CwC(BattleActorSourceType p1, BattleTeamPlayer p2, FaBaoInstanceInfo p3, int p4, int p5 = 0)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p3.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			DebugUtility._0024WDb("CreateFaBaoActor Fail no fabao config:{0}", p3.FaBaoId);
			return null;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoInfo.CharacterID);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb("CreateFaBaoActor Fail no char config:{0}", p3.FaBaoId);
			return null;
		}
		BattleActorFaBao battleActorFaBao = new BattleActorFaBao(configDataFaBaoInfo, configDataCharacterInfo);
		p5 = ((p5 != 0) ? p5 : _0024LJA());
		if (_0024OVC(p5, p2: true) != null)
		{
			DebugUtility._0024wDb($"CreateFaBaoActor Fail actorId:{p5} already exist");
			throw new Exception($"actorId:{p5} is already exist");
		}
		BattleActorFaBaoDataContainer p6 = new BattleActorFaBaoDataContainer(p3, p5);
		if (!battleActorFaBao._0024Gj(p1, p6, (BattleBase)m_owner))
		{
			DebugUtility._0024WDb("CreateFaBaoActor actor init fail");
			throw new Exception("CreateFaBaoActor actor init fail");
		}
		m_compMap._0024bfC(battleActorFaBao);
		p2._0024qvC(battleActorFaBao);
		p2._0024eIA(p3.FaBaoId, p4);
		DebugUtility._0024VDb("CreateFaBaoActor actorId:{0} fabaoId:{1}", battleActorFaBao._0024wgC(), battleActorFaBao._0024Hj());
		return battleActorFaBao;
	}

	public BattleActorBase _0024dwC(BattleActorSourceType p1, int p2, BattleTeamBase p3, Grid2D p4)
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_compFormationSetup._0024dzC(p3._0024CiA());
		if (sBSectHuanShouBattleInstanceInfo == null)
		{
			return null;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p2);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return null;
		}
		int p5 = 10000;
		CharInstanceInfo p6 = _0024lJA(configDataSBSectHuanShouBaseInfo.CharId, sBSectHuanShouBattleInstanceInfo.Level, p5);
		BattleActorChar battleActorChar = _0024GJA(p1, BattleActorType.HuanShou, p6);
		if (!_0024hJA(battleActorChar, p4, BattleDir.BattleDir_Down))
		{
			DebugUtility._0024wDb($"CreateHuanShouActor AddActor2Map Fail pos:{p4}, ActorId:{battleActorChar._0024wgC()}");
			return null;
		}
		if (battleActorChar is BattleActorHuanShou battleActorHuanShou)
		{
			battleActorHuanShou._0024Mj(p2);
		}
		p3._0024qvC(battleActorChar);
		return battleActorChar;
	}

	public void _0024DwC(BattleActorBase p1)
	{
		if (!_0024hJA(p1, p1._0024GGC(), BattleDir.BattleDir_Right))
		{
			DebugUtility._0024WDb($"AddActor AddActor2Map Fail X:{p1._0024GGC().m_x}, Y:{p1._0024GGC().m_y}, ActorId:{p1._0024wgC()}");
			return;
		}
		int p2 = p1._0024bGC();
		BattleTeamType p3 = p1._0024BGC();
		_0024GwC(p2, p3)._0024qvC(p1);
	}

	public void _0024ewC(BattleActorBase p1)
	{
		foreach (BattleTeamBase team in m_teamList)
		{
			team._0024wHA(p1);
		}
		_0024HJA(p1);
	}

	public void _0024EwC()
	{
		List<BattleActorBase> list = null;
		foreach (BattleTeamBase team in m_teamList)
		{
			foreach (BattleActorBase item in team._0024yHA())
			{
				if (item._0024iGC())
				{
					if (list == null)
					{
						list = new List<BattleActorBase>();
					}
					list.Add(item);
				}
			}
		}
		foreach (BattleGrid item2 in m_compMap._0024yEC())
		{
			if (item2 == null || item2._0024cH() == GridType.GridType_Invalid)
			{
				continue;
			}
			BattleActorChar battleActorChar = item2._0024JH();
			if (battleActorChar != null && battleActorChar._0024iGC())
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
				((BattleActorChar)item3)._0024KkC();
			}
		}
	}

	public void _0024fwC(BattleActorChar p1, BattleActorPose p2)
	{
		m_compMap._0024cfC(p1, p2.m_location);
	}

	public void _0024FwC(BattleActorBase p1, BattleActorBase p2)
	{
		Grid2D p3 = p1._0024GGC();
		BattleDir p4 = p1._0024hGC();
		Grid2D p5 = p2._0024GGC();
		BattleDir p6 = p2._0024hGC();
		m_compMap._0024AfC(p1);
		m_compMap._0024AfC(p2);
		m_compMap._0024afC(p1, p5, p6);
		m_compMap._0024afC(p2, p3, p4);
		p1._0024PGC();
		p2._0024PGC();
		p1._0024QGC();
		p2._0024QGC();
		p1._0024qGC();
		p2._0024qGC();
	}

	public BattleActorCharHiddenInfo _0024DJA(BattleActorChar p1, int p2)
	{
		if (!m_mapRefreshGroupActor.TryGetValue(p2, out var value))
		{
			value = new List<BattleActorCharHiddenInfo>();
			m_mapRefreshGroupActor.Add(p2, value);
		}
		BattleActorCharHiddenInfo battleActorCharHiddenInfo = new BattleActorCharHiddenInfo
		{
			actor = p1
		};
		value.Add(battleActorCharHiddenInfo);
		return battleActorCharHiddenInfo;
	}

	public void _0024eJA(int p1)
	{
		m_compProcessQueue._0024hAb();
		if (m_mapRefreshGroupActor.TryGetValue(m_iCurActivatedGroup, out var value))
		{
			foreach (BattleActorCharHiddenInfo item in value)
			{
				if (!item.actor._0024kkC())
				{
					item.actor._0024KkC();
					item.actor._0024uAb(item.actor, p3: false);
				}
			}
		}
		m_iCurActivatedGroup = 0;
		if (m_mapRefreshGroupActor.TryGetValue(p1, out value))
		{
			foreach (BattleActorCharHiddenInfo item2 in value)
			{
				bool flag = false;
				bool flag2;
				if (item2.actor is BattleActorFacilitie)
				{
					flag2 = _0024tjA(item2);
				}
				else
				{
					flag2 = ((!(item2.actor is BattleActorGroundBuf)) ? _0024EJA(item2) : _0024wjA(item2));
				}
				if (flag2)
				{
					item2.actor._0024ZfC();
					m_compProcessQueue._0024QAb(null, item2.actor, 0, 0, null, 0);
				}
			}
		}
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024REC();
		m_iCurActivatedGroup = p1;
		m_owner._0024VDd()._0024Yad();
		m_owner._0024VDd()._0024aAd();
	}

	private bool _0024EJA(BattleActorCharHiddenInfo p1)
	{
		_0024GwC(p1.teamId, p1.teamType)._0024qvC(p1.actor);
		if (!_0024hJA(p1.actor, p1.location, p1.dir))
		{
			DebugUtility._0024WDb($"ActivateBattleActor AddActor2Map Fail Setup X:{p1.location.m_x}, Y:{p1.location.m_y}, ActorId:{p1.actor._0024wgC()}");
			return false;
		}
		return true;
	}

	public override void _0024gwC()
	{
	}

	protected BattleActorChar _0024fJA(BattleActorSourceType p1, BattleSceneActorSetupInfo p2)
	{
		BattleActorChar battleActorChar = _0024FJA(p1, (BattleTeamType)p2.TeamType, _0024KJA(p2), p2.ActorId);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb($"Can't Find ActorId:{p2.ActorId}");
			return null;
		}
		if (!_0024hJA(battleActorChar, new Grid2D(p2.X, p2.Y), BattleDir.BattleDir_Up))
		{
			DebugUtility._0024WDb($"AddActor2Map Fail Setup X:{p2.X}, Y:{p2.Y}, ActorId:{p2.ActorId}");
			return null;
		}
		_0024GwC(p2.TeamId, (BattleTeamType)p2.TeamType)._0024qvC(battleActorChar);
		return battleActorChar;
	}

	protected BattleActorChar _0024FJA(BattleActorSourceType p1, BattleTeamType p2, CharInstanceInfo p3, int p4 = 0, int? p5 = null, Dictionary<PropertiesId, Fix64> p6 = null)
	{
		BattleActorType p7;
		switch (p2)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			p7 = BattleActorType.Player;
			break;
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
			p7 = BattleActorType.Npc;
			break;
		default:
			return null;
		}
		return _0024GJA(p1, p7, p3, p4, p5, p6);
	}

	private void _0024gJA(CharInstanceInfo p1, int p2)
	{
		BattleBase battleBase = (BattleBase)m_owner;
		foreach (KeyValuePair<int, int> item in battleBase._0024wfd())
		{
			if (p2 == item.Key)
			{
				p1.m_hpPercent = item.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item2 in battleBase._0024Wfd())
		{
			if (p1.m_charId == item2.Key)
			{
				p1.m_hpPercent = item2.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item3 in battleBase._0024xfd())
		{
			if (p2 == item3.Key)
			{
				p1.m_hpValue = item3.Value;
				break;
			}
		}
		foreach (KeyValuePair<int, int> item4 in battleBase._0024wyA())
		{
			if (p1.m_charId == item4.Key)
			{
				p1.m_hpValue = item4.Value;
				break;
			}
		}
	}

	private BattleActorChar _0024GJA(BattleActorSourceType p1, BattleActorType p2, CharInstanceInfo p3, int p4 = 0, int? p5 = null, Dictionary<PropertiesId, Fix64> p6 = null)
	{
		ConfigDataCharacterInfo p7 = _0024JJA(p3.m_charId);
		BattleActorChar battleActorChar;
		switch (p2)
		{
		case BattleActorType.Player:
			battleActorChar = new BattleActorPlayer(p7);
			break;
		case BattleActorType.Npc:
			battleActorChar = new BattleActorNpc(p7);
			break;
		case BattleActorType.HuanShou:
			battleActorChar = new BattleActorHuanShou(p7);
			break;
		case BattleActorType.SouShenMonsterRefiner:
			battleActorChar = new BattleActorSouShenMonsterRefiner(p7);
			break;
		case BattleActorType.SouShenPlayerCharacter:
			battleActorChar = new BattleActorSouShenPlayerCharacter(p7);
			break;
		case BattleActorType.SouShenMonster:
			battleActorChar = new BattleActorSouShenMonster(p7);
			break;
		default:
			return null;
		}
		p4 = ((p4 != 0) ? p4 : _0024LJA());
		if (_0024OVC(p4) != null)
		{
			DebugUtility._0024WDb("actorId:{0} is already exist", p4);
			throw new Exception($"actorId:{p4} is already exist");
		}
		if (p1 != BattleActorSourceType.Summon)
		{
			_0024gJA(p3, p4);
		}
		IBattleActorCharacterDataContainer p8 = new BattleActorCharacterDataContainer(p3, p4);
		if (!battleActorChar._0024BJC(p1, p8, (BattleBase)m_owner, p6))
		{
			DebugUtility._0024WDb("CreateCharActorInternal actor init fail");
			throw new Exception("CreateCharActorInternal actor init fail");
		}
		if (p5.HasValue && p5 != 0)
		{
			battleActorChar._0024PI(p5.Value);
		}
		return battleActorChar;
	}

	protected bool _0024hJA(BattleActorBase p1, Grid2D p2, BattleDir p3)
	{
		if (!m_compMap._0024afC(p1, p2, p3))
		{
			return false;
		}
		p1._0024FGC(p2);
		p1._0024gGC(p3);
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		battleActorChar?._0024VI(null, null);
		_0024Qq.Clear();
		_0024rq.Clear();
		_0024sq.Clear();
		int num = battleActorChar?._0024IJC() ?? 0;
		DebugUtility._0024VDb("AddActor2Map actorId:{0}({1}), grid:{2} actorType:{3}", p1._0024wgC(), num, p2, p1._0024VgC());
		return true;
	}

	protected void _0024HJA(BattleActorBase p1)
	{
		m_compMap._0024AfC(p1);
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		if (battleActorChar != null)
		{
			_0024Qq.Remove(battleActorChar);
			_0024rq.Remove(battleActorChar);
			_0024sq.Remove(battleActorChar);
		}
		int num = battleActorChar?._0024IJC() ?? 0;
		DebugUtility._0024VDb("RemoveActorFromMap actorId:{0}({1})", p1._0024wgC(), num);
	}

	public BattleTeamBase _0024GwC(int p1, BattleTeamType p2, bool p3 = false)
	{
		BattleTeamBase battleTeamBase = null;
		if (p3)
		{
			p1 = _0024iJA(p2, p1);
		}
		if (p1 > 0)
		{
			battleTeamBase = _0024MVC(p1);
		}
		else
		{
			foreach (BattleTeamBase team in m_teamList)
			{
				if (team._0024VHA() == p2)
				{
					bool flag = team is BattleTeamEnv;
					if (p3 == flag)
					{
						battleTeamBase = team;
						break;
					}
				}
			}
		}
		if (battleTeamBase != null)
		{
			if (battleTeamBase._0024VHA() != p2)
			{
				DebugUtility._0024wDb("TeamType not Match");
			}
			return battleTeamBase;
		}
		switch (p2)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			if (p1 > 0)
			{
				battleTeamBase = (p3 ? ((BattleTeamBase)new BattleTeamEnv(p1, p2, m_owner as IBattleTeamEnv)) : ((BattleTeamBase)_0024IJA(p2, p1, ControllerId.ControllerId_AttackPlayer0)));
			}
			break;
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
			if (p3)
			{
				battleTeamBase = new BattleTeamEnv(p1, p2, m_owner as IBattleTeamEnv);
			}
			else if (p1 > 0)
			{
				TeamAIInfo teamAIInfo = m_compBasicCtx._0024yeC().TeamAIInfo.Find((TeamAIInfo teamAIInfo2) => teamAIInfo2.TeamId == p1);
				TeamAIType p4 = teamAIInfo?.TeamAIType ?? TeamAIType.TeamAIType_Default;
				battleTeamBase = _0024hwC(p2, p4, p1);
				_0024jJA(battleTeamBase, teamAIInfo);
			}
			else
			{
				battleTeamBase = _0024hwC(p2, TeamAIType.TeamAIType_Default, (int)p2 * 10000);
			}
			break;
		case BattleTeamType.Env:
			if (p1 <= 0)
			{
				p1 = _0024iJA(p2, 0);
			}
			battleTeamBase = new BattleTeamEnv(p1, BattleTeamType.Env, m_owner as IBattleTeamEnv);
			break;
		default:
			throw new ArgumentOutOfRangeException("teamType", p2, null);
		}
		if (battleTeamBase != null)
		{
			m_teamList.Add(battleTeamBase);
		}
		else
		{
			DebugUtility._0024WDb("team is null");
		}
		if (m_owner._0024VDd()._0024iad())
		{
			battleTeamBase._0024liA();
		}
		return battleTeamBase;
	}

	public static int _0024iJA(BattleTeamType p1, int p2)
	{
		return (int)p1 * 100000 + Math.Max(p2, 0);
	}

	protected BattleTeamPlayer _0024IJA(BattleTeamType p1, int p2, ControllerId p3)
	{
		switch (p1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamC:
			return new BattleTeamPlayer(p2, p1, p3, m_owner as IBattleTeamEnv);
		default:
			return null;
		}
	}

	public BattleTeamNpcDefault _0024hwC(BattleTeamType p1, TeamAIType p2, int p3)
	{
		string p4 = $"scene:{m_compBasicCtx._0024yeC().ID},npcTeamId:{p3} must>={NpcTeamIdStart}";
		if (p3 < NpcTeamIdStart)
		{
			DebugUtility._0024WDb(p4);
		}
		switch (p1)
		{
		case BattleTeamType.TeamANpc:
		case BattleTeamType.TeamBNpc:
		case BattleTeamType.TeamCNpc:
		{
			BattleTeamNpcDefault battleTeamNpcDefault = new BattleTeamNpcDefault(p3, p1, p2, m_owner as IBattleTeamEnv);
			if (p1 == BattleTeamType.TeamBNpc)
			{
				battleTeamNpcDefault._0024BiA(m_compBasicCtx._0024gEC());
			}
			return battleTeamNpcDefault;
		}
		default:
			return null;
		}
	}

	private void _0024jJA(BattleTeamBase p1, TeamAIInfo p2)
	{
		if (p2 == null)
		{
			return;
		}
		p1._0024fiA(p2.TeamAIType);
		switch (p2.TeamAIType)
		{
		case TeamAIType.TeamAIType_Sleep:
		{
			int param7 = p2.Param1;
			if (param7 != -1)
			{
				p1._0024FiA(param7 + m_owner._0024VDd()._0024jad());
			}
			else
			{
				p1._0024FiA(-1);
			}
			break;
		}
		case TeamAIType.TeamAIType_Alert:
		case TeamAIType.TeamAIType_Turret:
		{
			int param6 = p2.Param1;
			if (param6 != -1)
			{
				p1._0024FiA(param6 + m_owner._0024VDd()._0024jad());
			}
			else
			{
				p1._0024FiA(-1);
			}
			p1._0024giA(p2.Param2);
			break;
		}
		case TeamAIType.TeamAIType_Follow:
			p1._0024HiA(p2.Param1);
			break;
		case TeamAIType.TeamAIType_Transfer:
		{
			int param5 = p2.Param1;
			p1._0024piA(m_compMap._0024YEC(param5));
			break;
		}
		case TeamAIType.TeamAIType_Dependent:
		{
			int param3 = p2.Param1;
			int param4 = p2.Param2;
			p1._0024PiA(param3, param4);
			break;
		}
		case TeamAIType.TeamAIType_DependentBuf:
		{
			int param = p2.Param1;
			int param2 = p2.Param2;
			p1._0024qiA(param, param2);
			break;
		}
		case TeamAIType.TeamAIType_Default:
		case TeamAIType.TeamAIType_RandomMove:
			break;
		}
	}

	protected ConfigDataCharacterInfo _0024JJA(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
	}

	protected bool _0024kJA(BattleSceneActorSetupInfo p1)
	{
		return p1.UseCharConfInstanceData;
	}

	protected CharInstanceInfo _0024KJA(BattleSceneActorSetupInfo p1)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo(p1.CharacterId);
		charInstanceInfo.m_charId = p1.CharacterId;
		charInstanceInfo.m_level = m_compBasicCtx._0024yeC().DefaultNpcLevel + p1.Level;
		charInstanceInfo.m_hpPercent = p1.HpPercent;
		if (charInstanceInfo.m_level < 1)
		{
			charInstanceInfo.m_level = 1;
		}
		if (p1.BTName != BtName.BtName_Null)
		{
			charInstanceInfo.m_btName = p1.BTName._0024VYA();
		}
		return charInstanceInfo;
	}

	protected CharInstanceInfo _0024lJA(int p1, int p2, int p3, int p4 = 0)
	{
		return new CharInstanceInfo(p1)
		{
			m_level = p2,
			m_hpPercent = p3,
			m_hpValue = p4
		};
	}

	protected int _0024LJA()
	{
		int num = m_usedActorIds.Max();
		m_usedActorIds.Add(++num);
		return num;
	}

	public void _0024HwC(int p1)
	{
		m_usedActorIds.Add(p1);
	}

	public void _0024iwC(int p1)
	{
		m_usedActorIds.Remove(p1);
	}

	protected int _0024mJA(BattleTeamType p1, ControllerId p2)
	{
		return p1 switch
		{
			BattleTeamType.TeamA => (int)(p2 + 1), 
			BattleTeamType.TeamB => (int)(p2 + 3 + 1), 
			_ => throw new ArgumentException("battleTeamType invalid"), 
		};
	}

	protected void _0024MJA(List<BattleActorChar> p1, Action<BattleActorChar> p2)
	{
		if (p1 == null || p1.Count == 0 || p2 == null)
		{
			return;
		}
		ListUsePool<BattleActorChar> listUsePool = _0024Rq._0024Jf(p1.Count);
		listUsePool.AddRange(p1);
		foreach (BattleActorChar item in listUsePool)
		{
			p2(item);
		}
		listUsePool._0024if();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		foreach (BattleTeamBase team in m_teamList)
		{
			stringBuilder.Append("teamId:").Append(team._0024vHA()).Append(",");
			stringBuilder.Append("{");
			foreach (BattleActorBase item in team._0024yHA())
			{
				stringBuilder.Append("{").Append($"actorId:{item._0024wgC()}，x:{item._0024GGC().m_x}, y{item._0024GGC().m_y}, hp:{item.GetCurrHp()}").Append("}");
			}
			stringBuilder.Append("}");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
