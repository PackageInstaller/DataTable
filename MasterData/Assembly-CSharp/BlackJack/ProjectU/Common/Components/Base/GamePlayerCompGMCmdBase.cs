using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGMCmdBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompGMCmdBase, IGamePlayerComp, IGamePlayerGMCmdBase
{
	protected string m_command;

	protected readonly Dictionary<string, int> m_paramDirt = new Dictionary<string, int>();

	protected readonly Dictionary<string, string> m_paramStrDirt = new Dictionary<string, string>();

	protected readonly List<string> m_paramList = new List<string>();

	protected List<BagItem> m_itemOutputs = new List<BagItem>();

	[CompilerGenerated]
	private Action _0024OKb;

	[CompilerGenerated]
	private Action _0024pKb;

	private IGamePlayerCompPrestigeBase _0024PKb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private IGamePlayerCompBasicCtxBase _0024qKb;

	private IGamePlayerCompRiftBase _0024QKb;

	private IGamePlayerCompEventPipeBase _0024rKb;

	private IGamePlayerCompWorldMapBase _0024RKb;

	private IGamePlayerCompCampsiteBase _0024sKb;

	private IGamePlayerCompFuncOpenBase _0024SKb;

	private IGamePlayerCompComposeBase _0024tKb;

	private IGamePlayerCompBagBase _0024TKb;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompArenaBase _0024uKb;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	private IGamePlayerCompRandomStoreBase _0024UKb;

	private IGamePlayerCompDelegateMissionBase _0024vKb;

	private IGamePlayerCompMissionBase _0024VKb;

	private IGamePlayerCompCliqueManualBase _0024wKb;

	private IGamePlayerCompShrineBase _0024WKb;

	private IGamePlayerCompMountainBase _0024xKb;

	private IGamePlayerCompSelectCardBase _0024XKb;

	private IGamePlayerCompDataStatisticsBase _0024yKb;

	private IGamePlayerCompGuildBase _0024YKb;

	private IGamePlayerCompResourceBase _0024zKb;

	private IGamePlayerCompMotseTheoryBase _0024ZKb;

	private IGamePlayerCompConditionBase _0024alb;

	private IGamePlayerCompSwordCompetitionBase _0024Alb;

	private IGamePlayerCompChasmBase _0024blb;

	private IGamePlayerCompBuddhaBase _0024Blb;

	private IGamePlayerCompPeakArenaBase _0024clb;

	private IGamePlayerCompShilipoGameBase _0024Clb;

	protected IGamePlayerCompClimbTowerBase m_compClimbTowerBase;

	private IGamePlayerCompOperationalActivityBase _0024dlb;

	private IGamePlayerCompFriendBase _0024Dlb;

	private IGamePlayerCompHomeBase _0024elb;

	private IGamePlayerCompBaoQingTianBase _0024Elb;

	private IGamePlayerCompCliqueChallengeBase _0024flb;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	private IGamePlayerCompUnrealSeaBase _0024Flb;

	protected IGamePlayerCompTianDiJourneyBase m_compTianDiJourneyBase;

	protected IGamePlayerCompTearlessGateBase m_compTearlessGateBase;

	protected IGamePlayerCompDunHuangMuralBase m_compDunHuangMuralBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	protected IGamePlayerCompYunShanBase m_compYunShanBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSelfBuildSectBase;

	protected IGamePlayerCompSouShenBase m_compSouShenBase;

	protected IGamePlayerCompAppointBase m_compAppointBase;

	protected IGamePlayerCompXiyouBase m_compXiyouBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompRiftReviewBase m_compRiftReviewBase;

	protected IGamePlayerCompCustomizedCharacterBase m_compCustomizedCharacterBase;

	protected IGamePlayerCompAbyssReappearBase m_compAbyssReappearBase;

	protected IGamePlayerCompEightDiagramBase m_compEightDiagramBase;

	protected IGamePlayerCompDiceBase m_compDiceBase;

	protected IGamePlayerCompFengShenBase m_compFengShenBase;

	protected IGamePlayerCompCloudGalleryBase m_compCloudGalleryBase;

	protected IGamePlayerCompCrosswordBase m_compCrosswordBase;

	protected IGamePlayerCompGDTribulationBase m_compGDTribulationBase;

	protected IGamePlayerCompRelicBattleBase m_compRelicBattleBase;

	protected IGamePlayerCompJiuRuProBase m_compJiuRuProBase;

	protected IGamePlayerCompCelebrityStoryBase m_compCelebrityStoryBase;

	protected IGamePlayerCompSimulationGameBase m_compSimulationGameBase;

	protected IGamePlayerCompWuDaoCupBase m_compWuDaoCupBase;

	protected IGamePlayerCompSixXuanXuBase m_compSixXuanXuBase;

	private readonly List<int> _0024Glb = new List<int> { 199999998, 199999999 };

	public event Action EventOnResetPlayerInfo
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024OKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024OKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnKickOffLine
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "GMCmd";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rKb = _0024fQB()._0024ypD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		_0024qKb = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024QKb = _0024fQB()._0024ypD<GamePlayerCompRiftBase>("Rift");
		_0024PKb = _0024fQB()._0024ypD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024RKb = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024SKb = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024tKb = _0024fQB()._0024ypD<IGamePlayerCompComposeBase>("Compose");
		_0024TKb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024uKb = _0024fQB()._0024ypD<IGamePlayerCompArenaBase>("Arena");
		_0024sKb = _0024fQB()._0024ypD<IGamePlayerCompCampsiteBase>("Campsite");
		m_compSecretsDailyCopyBase = _0024fQB()._0024ypD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024UKb = _0024fQB()._0024ypD<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024vKb = _0024fQB()._0024ypD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024VKb = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		_0024wKb = _0024fQB()._0024ypD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024WKb = _0024fQB()._0024ypD<IGamePlayerCompShrineBase>("Shrine");
		_0024xKb = _0024fQB()._0024ypD<IGamePlayerCompMountainBase>("Mountain");
		_0024XKb = _0024fQB()._0024ypD<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024yKb = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024YKb = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		_0024zKb = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		_0024ZKb = _0024fQB()._0024ypD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024alb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024blb = _0024fQB()._0024ypD<IGamePlayerCompChasmBase>("Chasm");
		_0024Blb = _0024fQB()._0024ypD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024clb = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024Clb = _0024fQB()._0024ypD<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		m_compClimbTowerBase = _0024fQB()._0024ypD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024dlb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Dlb = _0024fQB()._0024ypD<IGamePlayerCompFriendBase>("Friend");
		_0024elb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		_0024Elb = _0024fQB()._0024ypD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024flb = _0024fQB()._0024ypD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compAbysslChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024Flb = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compTianDiJourneyBase = _0024fQB()._0024ypD<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		m_compTearlessGateBase = _0024fQB()._0024ypD<IGamePlayerCompTearlessGateBase>("TearlessGate");
		m_compDunHuangMuralBase = _0024fQB()._0024ypD<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024Alb = _0024fQB()._0024ypD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compFaBaoBase = _0024fQB()._0024ypD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compYunShanBase = _0024fQB()._0024ypD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024fQB()._0024ypD<IGamePlayerCompSouShenBase>("SouShen");
		m_compAppointBase = _0024fQB()._0024ypD<IGamePlayerCompAppointBase>("Appoint");
		m_compXiyouBase = _0024fQB()._0024ypD<IGamePlayerCompXiyouBase>("Xiyou");
		m_compEquipSeparatorBase = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compRiftReviewBase = _0024fQB()._0024ypD<IGamePlayerCompRiftReviewBase>("RiftReview");
		m_compCustomizedCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compAbyssReappearBase = _0024fQB()._0024ypD<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		m_compEightDiagramBase = _0024fQB()._0024ypD<IGamePlayerCompEightDiagramBase>("EightDiagram");
		m_compFengShenBase = _0024fQB()._0024ypD<IGamePlayerCompFengShenBase>("FengShen");
		m_compCloudGalleryBase = _0024fQB()._0024ypD<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		m_compCrosswordBase = _0024fQB()._0024ypD<IGamePlayerCompCrosswordBase>("Crossword");
		m_compGDTribulationBase = _0024fQB()._0024ypD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		m_compRelicBattleBase = _0024fQB()._0024ypD<IGamePlayerCompRelicBattleBase>("RelicBattle");
		m_compJiuRuProBase = _0024fQB()._0024ypD<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		m_compCelebrityStoryBase = _0024fQB()._0024ypD<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		m_compDiceBase = _0024fQB()._0024ypD<IGamePlayerCompDiceBase>("Dice");
		m_compSimulationGameBase = _0024fQB()._0024ypD<IGamePlayerCompSimulationGameBase>("SimulationGame");
		m_compWuDaoCupBase = _0024fQB()._0024ypD<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		m_compSixXuanXuBase = _0024fQB()._0024ypD<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		return true;
	}

	public bool _0024gvD(string _1, out int _1, out List<BagItem> _1)
	{
		_1 = null;
		if (!_0024vvB(_1))
		{
			_1 = 4000;
			return false;
		}
		_1 = 4000;
		if (m_itemOutputs != null)
		{
			m_itemOutputs.Clear();
		}
		bool flag = false;
		switch (m_command)
		{
		case "setplatformid":
			flag = _0024YuB(out _1);
			break;
		case "additem":
			flag = _0024JvD(out _1);
			break;
		case "completescenario":
			flag = _0024zuB(out _1);
			break;
		case "addcharacter":
			flag = _0024AUB(out _1);
			break;
		case "reinforceunlock":
			flag = _0024aUB(out _1);
			break;
		case "setplayerlevel":
			flag = _0024BUB(out _1);
			break;
		case "addplayerexp":
			flag = _0024cUB(out _1);
			break;
		case "completeriftchapter":
			flag = _0024CUB(out _1);
			break;
		case "addcurrency":
			flag = _0024dUB(out _1);
			break;
		case "resetcurrencydailylimit":
			flag = _0024DUB(out _1);
			break;
		case "completeriftsection":
			flag = _0024eUB(out _1);
			break;
		case "completerift2section":
			flag = _0024EUB(out _1);
			break;
		case "resetriftchallengenums":
			flag = _0024gUB(out _1);
			break;
		case "completeachievement":
			flag = _0024exd(out _1);
			break;
		case "posttemplatemail":
			flag = _0024kvD(out _1);
			break;
		case "postcustommail":
			flag = _0024KvD(out _1);
			break;
		case "friendcmd":
			flag = _0024lvD(out _1);
			break;
		case "equipskill":
			flag = _0024GUB(out _1);
			break;
		case "replaceskill":
			flag = _0024hUB(out _1);
			break;
		case "equipenhance":
			flag = _0024HUB(out _1);
			break;
		case "characterstarup":
			flag = _0024iUB(out _1);
			break;
		case "characterlevelup":
			flag = _0024IUB(out _1);
			break;
		case "learninnerpower":
			flag = _0024jUB(out _1);
			break;
		case "weaponenhance":
			flag = _0024kUB(out _1);
			break;
		case "weapongradeup":
			flag = _0024KUB(out _1);
			break;
		case "addprestigeexp":
			flag = _0024LUB(out _1);
			break;
		case "addheadframe":
			flag = _0024RUB(out _1);
			break;
		case "setprestigelevel":
			flag = _0024mUB(out _1);
			break;
		case "adddelegatemission":
			flag = _0024MUB(out _1);
			break;
		case "addalldelegatemission":
			flag = _0024nUB(out _1);
			break;
		case "completedelegatemission":
			flag = _0024NUB(out _1);
			break;
		case "cleardmsharecd":
			flag = _0024oUB(out _1);
			break;
		case "cleardmcooperatecd":
			flag = _0024OUB(out _1);
			break;
		case "addmission":
			flag = _0024pUB(out _1);
			break;
		case "finishmission":
			flag = _0024PUB(out _1);
			break;
		case "removemission":
			flag = _0024qUB(out _1);
			break;
		case "setdailymissionscore":
			flag = _0024QUB(out _1);
			break;
		case "generaterandomevent":
			flag = _0024LvD(out _1);
			break;
		case "removerandomevent":
			flag = _0024sUB(out _1);
			break;
		case "setallgamefuncopen":
			flag = _0024SUB(out _1);
			break;
		case "addenergy":
			flag = _0024tUB(out _1);
			break;
		case "resetenergy":
			flag = _0024TUB(out _1);
			break;
		case "addboxenergy":
			flag = _0024uUB(out _1);
			break;
		case "resetboxenergy":
			flag = _0024UUB(out _1);
			break;
		case "addwakan":
			flag = _0024vUB(out _1);
			break;
		case "addarenaticket":
			flag = _0024VUB(out _1);
			break;
		case "arenaaddexp":
			flag = _0024jxB(out _1);
			break;
		case "arenarefreshseason":
			flag = _0024JxB(out _1);
			break;
		case "refresharenatask":
			flag = _0024kxB(out _1);
			break;
		case "flushopponent":
			flag = _0024rwD(out _1);
			break;
		case "setarenadefendsuccesstimes":
			flag = _0024KxB(out _1);
			break;
		case "setarenabattlescene":
			flag = _0024RwD(out _1);
			break;
		case "addsoul":
			flag = _0024mvD(out _1);
			break;
		case "inlaysoul":
			flag = _0024wUB(out _1);
			break;
		case "settimeoffset":
			flag = _0024WUB(out _1);
			break;
		case "resetplayerinfo":
			flag = _0024XUB(out _1);
			break;
		case "completebattle":
			flag = _0024xUB(out _1);
			break;
		case "pveplayercontrolnpc":
			flag = _0024Exd(out _1);
			break;
		case "clearbagbytype":
			flag = _0024MvD(out _1);
			break;
		case "completeswordcompetition":
			flag = _0024nvD(out _1);
			break;
		case "kickoffline":
			flag = _0024ZUB(out _1);
			break;
		case "modifycreatetimeday":
			flag = _0024avB(out _1);
			break;
		case "rj":
			flag = _0024HvB(out _1);
			break;
		case "changearenapoint":
			flag = _0024IvB(out _1);
			break;
		case "cleargamesession":
			flag = _0024jvB(out _1);
			break;
		case "completeuserguide":
			flag = _0024JvB(out _1);
			break;
		case "clearuserguide":
			flag = _0024kvB(out _1);
			break;
		case "clearalluserguide":
			flag = _0024KvB(out _1);
			break;
		case "resetgamesession":
			flag = _0024lvB(out _1);
			break;
		case "secretscompleteall":
			flag = _0024LvB(out _1);
			break;
		case "selectcard":
			flag = _0024NvD(out _1);
			break;
		case "battledropstat":
			flag = _0024AvB(out _1);
			break;
		case "getrandomreward":
			flag = _0024ovD(out _1);
			break;
		case "secretsresetdailytimes":
			flag = _0024bvB(out _1);
			break;
		case "removegainedtreasurebox":
			flag = _0024BvB(out _1);
			break;
		case "removecompletedachievement":
			flag = _0024cvB(out _1);
			break;
		case "selectrecipe":
			flag = _0024CvB(out _1);
			break;
		case "charachievemetcomplete":
			flag = _0024dvB(out _1);
			break;
		case "charfetterlevelup":
			flag = _0024DvB(out _1);
			break;
		case "resetmanualrefreshcount":
			flag = _0024ovB(out _1);
			break;
		case "addcliquemanual":
			flag = _0024mvB(out _1);
			break;
		case "addcliquecharacter":
			flag = _0024MvB(out _1);
			break;
		case "addcliquemission":
			flag = _0024nvB(out _1);
			break;
		case "cliquemissioncomplete":
			flag = _0024NvB(out _1);
			break;
		case "resetmountainseason":
			flag = _0024OvB(out _1);
			break;
		case "setmountaincurnodeindex":
			flag = _0024pvB(out _1);
			break;
		case "sendarenalevelreward":
			flag = _0024GvD(out _1);
			break;
		case "pullselectcardstatistics":
			flag = _0024hvD(out _1);
			break;
		case "addactivity":
			flag = _0024HvD(out _1);
			break;
		case "removeactivity":
			flag = _0024xuB(out _1);
			break;
		case "resetdice":
			flag = _0024IvD(out _1);
			break;
		case "catdiceroll":
			flag = _0024jvD(out _1);
			break;
		case "setdicemax":
			flag = _0024XuB(out _1);
			break;
		case "dicenobagcheck":
			flag = _0024yuB(out _1);
			break;
		case "modifycharachievement":
			flag = _0024GvB(out _1);
			break;
		case "charachievementfinish":
			flag = _0024gvB(out _1);
			break;
		case "fastupgraderes":
			flag = _0024FvB(out _1);
			break;
		case "completemountain":
			flag = _0024qvD(out _1);
			break;
		case "resetguildpublishcooperatedelegatemissioncount":
			flag = _0024PvB(out _1);
			break;
		case "resetguildassistcooperatedelegatemissioncount":
			flag = _0024qvB(out _1);
			break;
		case "resetguildpublishsharedassistdelegatemissionCount":
			flag = _0024QvB(out _1);
			break;
		case "resetguildassistshareddelegatemissioncount":
			flag = _0024rvB(out _1);
			break;
		case "clearguildquitcd":
			flag = _0024RvB(out _1);
			break;
		case "finishtribute":
			flag = _0024svB(out _1);
			break;
		case "addaccumulatetributetimes":
			flag = _0024SvB(out _1);
			break;
		case "setexperience":
			flag = _0024tvB(out _1);
			break;
		case "removecompletedoperationincamp":
			flag = _0024uvB(out _1);
			break;
		case "completeoperationincamp":
			flag = _0024TvB(out _1);
			break;
		case "showwaypointevent":
			flag = _0024CVB(out _1);
			break;
		case "cleardailystatictics":
			flag = _0024dVB(out _1);
			break;
		case "postsurvey":
			flag = _0024QvD(out _1);
			break;
		case "guildaddmission":
		case "guildremovemission":
		case "guildchangemissionprocess":
		case "clearguilddemisecd":
		case "clearguildimpeachcd":
		case "guildexpeditionsetfight":
		case "guildexpeditionuserresetfight":
		case "guildexpeditionuserresetreward":
		case "guildexpeditionresetboss":
		case "openguildchangename":
		case "closeguildchangename":
		case "resetguildexpeditionteamcd":
		case "guildfakepower":
		case "guildsetsuggestparams":
			flag = _0024dxd(out _1);
			break;
		case "equipenchantment":
			flag = _0024fVB(out _1);
			break;
		case "removemonthcard":
			flag = _0024FVB(out _1);
			break;
		case "resetglobalrechargestorestatus":
			flag = _0024rvD(out _1);
			break;
		case "deliverrechargestoreitem":
			flag = _0024RvD(out _1);
			break;
		case "delivergiftstoreitem":
			flag = _0024svD(out _1);
			break;
		case "friendtest":
			flag = _0024SvD(out _1);
			break;
		case "charinlaysoullevelup":
			flag = _0024gVB(out _1);
			break;
		case "webinfo":
			flag = _0024TvD(out _1);
			break;
		case "settimesand":
			flag = _0024hVB(out _1);
			break;
		case "setopponentmanualflushtimes":
			flag = _0024lxB(out _1);
			break;
		case "addtemplatemail":
			flag = _0024tvD(out _1);
			break;
		case "trygetshrinebonusreward":
			flag = _0024uvD(out _1);
			break;
		case "completeunrealsea2chapter":
			flag = _0024HVB(out _1);
			break;
		case "removeunrealsealevelachievement":
			flag = _0024iVB(out _1);
			break;
		case "soullevelup":
			flag = _0024IVB(out _1);
			break;
		case "setfuncprogresspoint":
			flag = _0024UvD(out _1);
			break;
		case "setskinshowprogresspoint":
			flag = _0024vvD(out _1);
			break;
		case "addmozichallengetimes":
			flag = _0024jVB(out _1);
			break;
		case "completemozistory2section":
			flag = _0024JVB(out _1);
			break;
		case "resetmozistory":
			flag = _0024kVB(out _1);
			break;
		case "setmoziscore":
			flag = _0024KVB(out _1);
			break;
		case "resetmozibossscorereward":
			flag = _0024lVB(out _1);
			break;
		case "resetmozimissionscorereward":
			flag = _0024LVB(out _1);
			break;
		case "resetmozi":
			flag = _0024mVB(out _1);
			break;
		case "startchasm":
		case "resetchasm":
		case "modifyplayerpoint":
			flag = _0024VvD(out _1);
			break;
		case "resetchasmreward":
			flag = _0024MVB(out _1);
			break;
		case "buddhasettodaydailylevel":
			flag = _0024nVB(out _1);
			break;
		case "buddhasetsupportpoint":
			flag = _0024NVB(out _1);
			break;
		case "buddhasetlevelscore":
			flag = _0024oVB(out _1);
			break;
		case "setpeakarenascore":
			flag = _0024OVB(out _1);
			break;
		case "peakarenaplayerinfoprint":
			flag = _0024pVB(out _1);
			break;
		case "resetshilipogamecount":
			flag = _0024qVB(out _1);
			break;
		case "resetshilipogamedata":
			flag = _0024PVB(out _1);
			break;
		case "throwexception":
			flag = _0024wvD(out _1);
			break;
		case "addclimbtowertreasure":
			flag = _0024QVB(out _1);
			break;
		case "addtowercurrency":
			flag = _0024rVB(out _1);
			break;
		case "setclimbtowerevent":
			flag = _0024RVB(out _1);
			break;
		case "setclimbtowerchallengecount":
			flag = _0024sVB(out _1);
			break;
		case "jumpclimbtowerwaypoint":
			flag = _0024SVB(out _1);
			break;
		case "setclimbtowerunlockeddifficulty":
			flag = _0024tVB(out _1);
			break;
		case "setclimbtowertalentpoints":
			flag = _0024TVB(out _1);
			break;
		case "resetclimbtowertalent":
			flag = _0024uVB(out _1);
			break;
		case "setclimbtowerfinishcount":
			flag = _0024UVB(out _1);
			break;
		case "setstarcrystalslot":
			flag = _0024vVB(out _1);
			break;
		case "setstarcrystalsparkle":
			flag = _0024VVB(out _1);
			break;
		case "starcrystaltestrandom1":
			flag = _0024WVB(out _1);
			break;
		case "starcrystaltestrandom2":
			flag = _0024xVB(out _1);
			break;
		case "setdivineweaponenhancelevel":
			flag = _0024XVB(out _1);
			break;
		case "resetdivineweaponenhancelevel":
			flag = _0024yVB(out _1);
			break;
		case "unlockdivineweapon":
			flag = _0024YVB(out _1);
			break;
		case "jiururesettimes":
			flag = _0024WvD(out _1);
			break;
		case "jiurusetlevel":
			flag = _0024xvD(out _1);
			break;
		case "refreshpeakarenabox":
			flag = _0024XvD(out _1);
			break;
		case "setbattlereportwallbattlerecordwatchnum":
			flag = _0024yvD(out _1);
			break;
		case "setbattlereportwallbattlerecordlikenum":
			flag = _0024YvD(out _1);
			break;
		case "setstarcrystalslotrecommend":
			flag = _0024wVB(out _1);
			break;
		case "setweekrefresh":
			flag = _0024zVB(out _1);
			break;
		case "cardpoolcustomreset":
			flag = _0024ZVB(out _1);
			break;
		case "importranklist":
			flag = _0024zvD(out _1);
			break;
		case "clearfriendgivereputation":
			flag = _0024awB(out _1);
			break;
		case "guildbattlecmd":
			flag = _0024ZvD(out _1);
			break;
		case "enablebanpick":
			flag = _0024aVD(out _1);
			break;
		case "setpeakarenamap":
			flag = _0024AVD(out _1);
			break;
		case "forcerobot":
			flag = _0024bVD(out _1);
			break;
		case "persistentmessagetest":
			flag = _0024BVD(out _1);
			break;
		case "setfestivevalue":
			flag = _0024AwB(out _1);
			break;
		case "addword":
			flag = _0024bwB(out _1);
			break;
		case "receiveword":
			flag = _0024cVD(out _1);
			break;
		case "resetliondancetimes":
			flag = _0024dVD(out _1);
			break;
		case "resetmakemoneytimes":
			flag = _0024CVD(out _1);
			break;
		case "copy_newaccount":
			flag = _0024eVD(out _1);
			break;
		case "copy_newaccount_friendaid":
			flag = _0024EVD(out _1);
			break;
		case "setsoulredefineluckvalue":
			flag = _0024fVD(out _1);
			break;
		case "setmakemoneylevel":
			flag = _0024FVD(out _1);
			break;
		case "clearpeakarenarankinglist":
			flag = _0024gVD(out _1);
			break;
		case "clearcharacterrankinglist":
			flag = _0024GVD(out _1);
			break;
		case "addguildconvenecontribution":
			flag = _0024rUB(out _1);
			break;
		case "setfoodautocookingstatus":
			flag = _0024hVD(out _1);
			break;
		case "setfoodspecialunlockstatus":
			flag = _0024HVD(out _1);
			break;
		case "setflowerpoolunlockstatus":
			flag = _0024iVD(out _1);
			break;
		case "peakarena_set_user_at_specified_position":
		case "peakarena_clear_current_season":
		case "peakarena_set_current_playoff_start_time":
		case "peakarena_force_set_stage":
		case "peakarena_playoff_set_match_winner":
		case "peakarena_playoff_set_current_player_ready":
		case "peakarena_playoff_set_battle_wins":
		case "peakarena_freeze_playoff":
		case "peakarena_send_playoff_reward":
		case "peakarena_clear_playoff_reward":
		case "peakarena_finish_stage":
		case "peakarena_reset_playoff_start_time":
		case "peakarena_force_set_bo_num":
		case "peakarena_ban_battle_player":
		case "peakarena_restart_battle":
		case "peakarena_set_jetton_num":
		case "peakarena_set_playoff_scene":
			flag = _0024IVD(_1, out _1);
			break;
		case "abysslchallengereset":
		case "abysslchallengesetlevel":
			flag = _0024jVD(out _1);
			break;
		case "abysslchallengerankset":
			flag = _0024BwB(out _1);
			if (flag)
			{
				flag = _0024jVD(out _1);
			}
			break;
		case "homebuildingupgrade":
			flag = _0024cwB(_1, out _1);
			break;
		case "completehometravel":
			flag = _0024kVD(_1, out _1);
			break;
		case "sethomeplantcomplete":
			flag = _0024KVD(_1, out _1);
			break;
		case "settravelcharacterlevel":
			flag = _0024CwB(_1, out _1);
			break;
		case "settravelcitylevel":
			flag = _0024dwB(_1, out _1);
			break;
		case "addtravelcharacterexp":
			flag = _0024DwB(out _1);
			break;
		case "addtravelcityexp":
			flag = _0024ewB(out _1);
			break;
		case "hometraveltest":
			flag = _0024lVD(_1, out _1);
			break;
		case "sethometravelnotecomplete":
			flag = _0024EwB(out _1);
			break;
		case "setbuildingwaitupgradecompleted":
			flag = _0024fwB(out _1);
			break;
		case "sethomecharacterdailymission":
			flag = _0024FwB(out _1);
			break;
		case "resetbaoqingtiancase":
			flag = _0024gwB(out _1);
			break;
		case "setmaxbattletime":
			flag = _0024JVD(out _1);
			break;
		case "removeallglobalmission":
			flag = _0024LVD(out _1);
			break;
		case "setcharacterstargazinglevel":
			flag = _0024GwB(out _1);
			break;
		case "setcharacterbigstarlevel":
			flag = _0024hwB(out _1);
			break;
		case "setinnerforcemax":
			flag = _0024HwB(out _1);
			break;
		case "setinnerforceinfo":
			flag = _0024iwB(out _1);
			break;
		case "setinnerforceskill":
			flag = _0024IwB(out _1);
			break;
		case "unlockallskins":
			flag = _0024jwB(out _1);
			break;
		case "setcliquesweeptimes":
			flag = _0024mVD(out _1);
			break;
		case "setcliquecollecttimes":
			flag = _0024MVD(out _1);
			break;
		case "unlockallcliqueeventlevels":
			flag = _0024nVD(out _1);
			break;
		case "unlockcliquechallengelevels":
			flag = _0024NVD(out _1);
			break;
		case "setcliqueaccumulatesweeptimes":
			flag = _0024oVD(out _1);
			break;
		case "setcliqueaccumulatecollecttimes":
			flag = _0024OVD(out _1);
			break;
		case "setcliquechallengelevel":
			flag = _0024pVD(out _1);
			break;
		case "setcliqueeventedittimes":
			flag = _0024PVD(out _1);
			break;
		case "toggledailyrefresh":
			flag = _0024qVD(out _1);
			break;
		case "abysslchallengesetdamage":
			flag = _0024QVD(out _1);
			break;
		case "abysslchallengesetachid":
			flag = _0024JwB(out _1);
			break;
		case "abysslchallengenewsetdamage":
			flag = _0024kwB(out _1);
			break;
		case "setnovicelevelmissionscore":
			flag = _0024KwB(out _1);
			break;
		case "setnovicelevelmissioncharged":
			flag = _0024lwB(out _1);
			break;
		case "tiandijourneyaddmilestone":
			flag = _0024LwB(out _1);
			break;
		case "TiandiJourneyRemoveMilestoneItem":
			flag = _0024mwB(out _1);
			break;
		case "removeoperationalactivityhistory":
			flag = _0024rVD(out _1);
			break;
		case "tearlessrevealall":
			flag = _0024RVD(out _1);
			break;
		case "tearlesscompleteall":
			flag = _0024sVD(out _1);
			break;
		case "tearlessplacegrid":
			flag = _0024SVD(out _1);
			break;
		case "tearlesscompleteevent":
			flag = _0024tVD(out _1);
			break;
		case "tearlessenterlevel":
			flag = _0024TVD(out _1);
			break;
		case "tearlesssetgridstate":
			flag = _0024uVD(out _1);
			break;
		case "tearlessreset":
			flag = _0024MwB(out _1);
			break;
		case "tearlesssetfatigue":
			flag = _0024nwB(out _1);
			break;
		case "tearlesslogeventtimes":
			flag = _0024UVD(out _1);
			break;
		case "tearlesssetfabaoenergy":
			flag = _0024NwB(out _1);
			break;
		case "tearlessmonsterbufadd":
			flag = _0024owB(out _1);
			break;
		case "tearlessmonsterbuflist":
			flag = _0024OwB(out _1);
			break;
		case "tearlessplayerbufadd":
			flag = _0024pwB(out _1);
			break;
		case "tearlessplayerbuflist":
			flag = _0024PwB(out _1);
			break;
		case "tearlessfacultyreset":
			flag = _0024qwB(out _1);
			break;
		case "tearlessfacultyset":
			flag = _0024QwB(out _1);
			break;
		case "tearlessgateadditem":
			flag = _0024vVD(out _1);
			break;
		case "triggerlostrewardretrieval":
			flag = _0024rwB(out _1);
			break;
		case "dunhuangunlockall":
			flag = _0024RwB(out _1);
			break;
		case "wudaocupresetentry":
			flag = _0024TwB(out _1);
			break;
		case "wudaocupdiffcomplete":
			flag = _0024uwB(out _1);
			break;
		case "simulationincomeadd":
			flag = _0024swB(out _1);
			break;
		case "simulationfameadd":
			flag = _0024SwB(out _1);
			break;
		case "simulationunlockall":
			flag = _0024twB(out _1);
			break;
		case "addactivityactivevalue":
			flag = _0024UwB(out _1);
			break;
		case "removeallactivities":
			flag = _0024VVD(out _1);
			break;
		case "fabaounlock":
			flag = _0024XVD(out _1);
			break;
		case "fabaolinbaohandbookget":
			flag = _0024wVD(out _1);
			break;
		case "fabaocarryget":
			flag = _0024fxd(out _1);
			break;
		case "fabaoinfo":
			flag = _0024xVD(out _1);
			break;
		case "fabaoreset":
			flag = _0024WVD(out _1);
			break;
		case "fabaoalltop":
			flag = _0024zVD(out _1);
			break;
		case "fabaoaddpoint":
			flag = _0024vwB(out _1);
			break;
		case "fabaolinbaoadditem":
			flag = _0024VwB(out _1);
			break;
		case "fabaoforgeslotactive":
			flag = _0024yVD(out _1);
			break;
		case "fabaolevelup":
			flag = _0024YVD(out _1);
			break;
		case "fabaosoulslotunlock":
			flag = _0024ZVD(out _1);
			break;
		case "fabaosoulslotlevelup":
			flag = _0024awD(out _1);
			break;
		case "fabaolinbaoequip":
			flag = _0024AwD(out _1);
			break;
		case "fabaoextract":
			flag = _0024CwD(out _1);
			break;
		case "fabaoenchantgetall":
			flag = _0024bwD(out _1);
			break;
		case "fabaoenchant":
			flag = _0024BwD(out _1);
			break;
		case "fabaocarry":
			flag = _0024cwD(out _1);
			break;
		case "fabaolimitopenreset":
			flag = _0024wwB(out _1);
			break;
		case "yunshancompleteevent":
			flag = _0024WwB(out _1);
			break;
		case "yunshanresetevent":
			flag = _0024xwB(out _1);
			break;
		case "yunshanaddexp":
			flag = _0024XwB(out _1);
			break;
		case "yunshanchangelevel":
			flag = _0024ywB(out _1);
			break;
		case "yunshanjoinchar":
			flag = _0024YwB(out _1);
			break;
		case "yunshanquitchar":
			flag = _0024zwB(out _1);
			break;
		case "yunshanaddguard":
			flag = _0024ZwB(out _1);
			break;
		case "yunshanremoveguard":
			flag = _0024aWB(out _1);
			break;
		case "yunshanremoveallguard":
			flag = _0024AWB(out _1);
			break;
		case "clearpasslevelrecord":
			flag = _0024dwD(out _1);
			break;
		case "querypasslevelrecordcount":
			flag = _0024DwD(out _1);
			break;
		case "copypasslevelrecord":
			flag = _0024ewD(out _1);
			break;
		case "sbsectshowactor":
			flag = _0024Fxd(out _1);
			break;
		case "sbsectjoinseason":
			flag = _0024EwD(out _1);
			break;
		case "sbsectmatchusertype":
			flag = _0024fwD(out _1);
			break;
		case "sbsectresetmatchlimit":
			flag = _0024FwD(out _1);
			break;
		case "sbsectchallengetimeout":
			flag = _0024gwD(out _1);
			break;
		case "sbsectchallengefinish":
			flag = _0024GwD(out _1);
			break;
		case "sbsectmatchspuser":
			flag = _0024hwD(out _1);
			break;
		case "sbsectaddforce":
			flag = _0024HwD(out _1);
			break;
		case "sbsectmatchinfo":
			flag = _0024iwD(out _1);
			break;
		case "sbsectcitydefencesave":
			flag = _0024IwD(out _1);
			break;
		case "sbsectresetmyseason":
			flag = _0024jwD(out _1);
			break;
		case "sbsectgeneratehuanshouprefab":
			flag = _0024JwD(out _1);
			break;
		case "sbsectclearallhuanshoucrystal":
			flag = _0024bWB(out _1);
			break;
		case "sbsectaddcity":
			flag = _0024BWB(out _1);
			break;
		case "sbsectsetcitylevel":
			flag = _0024cWB(out _1);
			break;
		case "sbsectsetbattletimes":
			flag = _0024CWB(out _1);
			break;
		case "sbsectprintcity":
			flag = _0024gxd(out _1);
			break;
		case "sbsectsetorgansurgerystate":
			flag = _0024dWB(out _1);
			break;
		case "sbsectsetorganlevel":
			flag = _0024DWB(out _1);
			break;
		case "sbsecthuanshouclearsavesnapshot":
			flag = _0024eWB(out _1);
			break;
		case "soushenshowchar":
			flag = _0024Gxd(out _1);
			break;
		case "soushenguildhallmrunlock":
			flag = _0024EWB(out _1);
			break;
		case "soushenguildhallmrchange":
			flag = _0024fWB(out _1);
			break;
		case "soushenbossunlock":
			flag = _0024FWB(out _1);
			break;
		case "soushennpcunlock":
			flag = _0024gWB(out _1);
			break;
		case "soushenaddorgcard":
			flag = _0024GWB(out _1);
			break;
		case "soushenselectcardgroup":
			flag = _0024hxd(out _1);
			break;
		case "soushenexplorecompleteevent":
			flag = _0024hWB(out _1);
			break;
		case "soushenguildmonsterrefinerprint":
			flag = _0024HWB(out _1);
			break;
		case "soushenexploreresetevent":
			flag = _0024iWB(out _1);
			break;
		case "soushenunlockdisablecard":
			flag = _0024IWB(out _1);
			break;
		case "soushencardgroupprint":
			flag = _0024jWB(out _1);
			break;
		case "soushenpvpseteffect":
			flag = _0024kwD(out _1);
			break;
		case "soushenselectcardanalysis":
			flag = _0024KwD(out _1);
			break;
		case "appointfastcomplete":
			flag = _0024JWB(out _1);
			break;
		case "xiyoubossunlock":
			flag = _0024LxB(out _1);
			break;
		case "xiyoucurgamesave":
			flag = _0024mxB(out _1);
			break;
		case "xiyoucleargamesave":
			flag = _0024MxB(out _1);
			break;
		case "xiyoucurgameaddmravel":
			flag = _0024nxB(out _1);
			break;
		case "xiyouaddrelic":
			flag = _0024Hxd(out _1);
			break;
		case "xiyouclearrelic":
			flag = _0024NxB(out _1);
			break;
		case "xiyouaddfaculty":
			flag = _0024oxB(out _1);
			break;
		case "xiyouclearfaculty":
			flag = _0024OxB(out _1);
			break;
		case "xiyousetmonsterrefinercurhp":
			flag = _0024pxB(out _1);
			break;
		case "xiyousetmonsterrefinermaxhp":
			flag = _0024PxB(out _1);
			break;
		case "xiyousetwaypointevent":
			flag = _0024uwD(out _1);
			break;
		case "xiyouaddgold":
			flag = _0024qxB(out _1);
			break;
		case "xiyouaddpackcoin":
			flag = _0024QxB(out _1);
			break;
		case "xiyouaddcard":
			flag = _0024rxB(out _1);
			break;
		case "xiyouremovecard":
			flag = _0024RxB(out _1);
			break;
		case "xiyoureset":
			flag = _0024sxB(out _1);
			break;
		case "xiyoucompletewaypoint":
			flag = _0024SxB(out _1);
			break;
		case "xiyoucompletegame":
			flag = _0024txB(out _1);
			break;
		case "xiyousetbattleextrainfo":
			flag = _0024uwD(out _1);
			break;
		case "ccpvpreset":
			flag = _0024TxB(out _1);
			break;
		case "esdeleteentity":
			flag = _0024uxB(out _1);
			break;
		case "eskongfushowchar":
			flag = _0024ixd(out _1);
			break;
		case "playerdocumentsize":
			flag = _0024lwD(out _1);
			break;
		case "clearheropowerrankinglist":
			flag = _0024LwD(out _1);
			break;
		case "addrankingdata":
			flag = _0024mwD(out _1);
			break;
		case "addbackflowactivity":
			flag = _0024MwD(out _1);
			break;
		case "setbackflowofflinedays":
			flag = _0024LWB(out _1);
			break;
		case "sethomeautostarttime":
			flag = _0024mWB(out _1);
			break;
		case "clearriftreviewinfo":
			flag = _0024MWB(out _1);
			break;
		case "equipkilleffectskin":
			flag = _0024kWB(out _1);
			break;
		case "abyssreappearlevelcomplete":
			flag = _0024KWB(out _1);
			break;
		case "abyssreappearreset":
			flag = _0024lWB(out _1);
			break;
		case "eightdiagramresetalldata":
			flag = _0024nWB(out _1);
			break;
		case "fengshenresetalldata":
			flag = _0024NWB(out _1);
			break;
		case "fengshenaddteamexp":
			flag = _0024oWB(out _1);
			break;
		case "fengshenaddgold":
			flag = _0024OWB(out _1);
			break;
		case "fengshensetchieffinishedround":
			flag = _0024pWB(out _1);
			break;
		case "fengshensettrainingproperty":
			flag = _0024PWB(out _1);
			break;
		case "fengshensetschedule":
			flag = _0024qWB(out _1);
			break;
		case "fengshenchangemapeventeffectgroup":
			flag = _0024QWB(out _1);
			break;
		case "fengshenchangetraininginstruction":
			flag = _0024rWB(out _1);
			break;
		case "fengshenchangetrainingskill":
			flag = _0024RWB(out _1);
			break;
		case "fengshenchangemapevent":
			flag = _0024sWB(out _1);
			break;
		case "cloudgalleryresetalldata":
			flag = _0024SWB(out _1);
			break;
		case "accumulateselectcardresetalldata":
			flag = _0024tWB(out _1);
			break;
		case "crosswordresetdata":
			flag = _0024TWB(out _1);
			break;
		case "hotspringaddbroadcastinfo":
			flag = _0024nwD(out _1);
			break;
		case "queryvoucher":
			flag = _0024swD(out _1);
			break;
		case "usevoucher":
			flag = _0024SwD(out _1);
			break;
		case "addvoucher":
			flag = _0024twD(out _1);
			break;
		case "applyvoucher":
			flag = _0024TwD(out _1);
			break;
		case "suhunautoput":
			flag = _0024NwD(out _1);
			break;
		case "taiwuxsreset":
			flag = _0024Ixd(out _1);
			break;
		case "taiwuxsadd":
			flag = _0024owD(out _1);
			break;
		case "sixxxdelete":
			flag = _0024WWB(out _1);
			break;
		case "sixxxlevelpass":
			flag = _0024xWB(out _1);
			break;
		case "pvpplusfillbox":
			flag = _0024uWB(out _1);
			break;
		case "pvpplusmatchreset":
			flag = _0024UWB(out _1);
			break;
		case "pvpsetelitepoint":
			flag = _0024vWB(out _1);
			break;
		case "pvpshowreset":
			flag = _0024VWB(out _1);
			break;
		case "pvpshowsetchardata":
			flag = _0024wWB(out _1);
			break;
		case "gdtentrydel":
			flag = _0024OwD(out _1);
			break;
		case "gdtfbpointadd":
			flag = _0024XWB(out _1);
			break;
		case "gdlevelreset":
			flag = _0024yWB(out _1);
			break;
		case "gdlevelpass":
			flag = _0024YWB(out _1);
			break;
		case "relicentrydel":
			flag = _0024zWB(out _1);
			break;
		case "botgamesetrank":
			flag = _0024pwD(out _1);
			break;
		case "jiuruprosetjump":
			flag = _0024ZWB(out _1);
			break;
		case "jiuruprodel":
			flag = _0024axB(out _1);
			break;
		case "jiuruprosettoplevel":
			flag = _0024AxB(out _1);
			break;
		case "celebritysetageevent":
			flag = _0024bxB(out _1);
			break;
		case "celebritydel":
			flag = _0024BxB(out _1);
			break;
		}
		_1 = m_itemOutputs;
		return flag;
	}

	protected virtual bool _0024GvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024hvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024HvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024ivD(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024xuB(out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (m_paramList.Count <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(result);
		if (configDataOperationalActivityInfo == null)
		{
			_1 = 6902;
			return false;
		}
		IGamePlayerCompOperationalActivityBase gamePlayerCompOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		if (OperationalActivityHelper._0024vjb(configDataOperationalActivityInfo))
		{
			return gamePlayerCompOperationalActivityBase._0024cJe(result);
		}
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayerCompOperationalActivityBase._0024VYD(result);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024XIe())
			{
				return gamePlayerCompOperationalActivityBase._0024cJe(result);
			}
		}
		return _0024ivD(result, out _1);
	}

	protected virtual bool _0024IvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024XuB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int value = _0024hxB(0);
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(336);
		if (configDataConfigableConst != null)
		{
			configDataConfigableConst.Value = value;
		}
		return true;
	}

	protected virtual bool _0024jvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024yuB(out int _1)
	{
		_1 = 0;
		m_compDiceBase._0024JQD();
		return true;
	}

	protected virtual bool _0024JvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024YuB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		string text = _0024ixB(0);
		_0024qKb._0024HJD(text);
		return true;
	}

	private bool _0024zuB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		return _0024ZuB(result, out _1);
	}

	private bool _0024ZuB(int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			Dictionary<int, ConfigDataWorldMapInfo> allConfigDataWorldMapInfo = ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo();
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in allConfigDataWorldMapInfo)
			{
				WorldMapType type = item.Value.Type;
				if ((type._0024Jnb() || type == WorldMapType.WorldMapType_Maze || type == WorldMapType.WorldMapType_Maze2) && !_0024XvB(item.Key, out _1))
				{
					_0024gQB("CompleteScenario failed to complete world:{0}", item.Key);
					return false;
				}
			}
			bool flag = true;
			IGamePlayerCompWorldMapBase gamePlayerCompWorldMapBase = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
			int num = gamePlayerCompWorldMapBase._0024bWD();
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num);
			if (configDataWayPointInfo != null)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
				if (configDataWayPointChapterInfo != null)
				{
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
					if (configDataWorldMapInfo != null && configDataWorldMapInfo.Type._0024Jnb())
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item2 in allConfigDataWorldMapInfo)
				{
					if (item2.Value.Type == WorldMapType.WorldMapType_Normal)
					{
						gamePlayerCompWorldMapBase._0024EWD(item2.Key);
						break;
					}
				}
			}
			_1 = 0;
			return true;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		int num2 = _0024RKb._0024Gqe(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num2);
		if (configDataWorldMapInfo2 == null)
		{
			_1 = 4002;
			return false;
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024XvB(1, out _1))
			{
				return false;
			}
			if (!_0024XvB(2, out _1))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item3.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024XvB(item3.Key, out _1))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_Ghostdom && !_0024XvB(1, out _1))
		{
			return false;
		}
		WayPointNode wayPointNode = _0024RKb._0024Mqe(wayPointId);
		if (wayPointNode == null)
		{
			_1 = 4002;
			return false;
		}
		return _0024EVB(wayPointNode, out _1);
	}

	private bool _0024aUB(out int _1)
	{
		_1 = 0;
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024qnD(result);
		return true;
	}

	private bool _0024AUB(out int _1)
	{
		string[] array = null;
		bool result = true;
		if (m_paramStrDirt.ContainsKey("charids"))
		{
			array = m_paramStrDirt.get_Item("charids").Split('|');
		}
		else if (m_paramList.Count > 0)
		{
			if (!string.IsNullOrEmpty(m_paramList.get_Item(0)))
			{
				array = m_paramList.get_Item(0).Split('|');
			}
			if (m_paramList.Count > 1 && !bool.TryParse(m_paramList.get_Item(1), out result))
			{
				_1 = 4002;
				return false;
			}
		}
		if (array != null && array.Length != 0)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result2) && (!result || !_0024bUB(result2)))
				{
					CharacterInfo characterInfo = CharacterInfo._0024lgb(result2);
					if (characterInfo == null)
					{
						_0024IxB("AddCharacter failed. CharId:{0} ErrCode:{1}", result2, 3101);
					}
					else
					{
						m_compCharacterBase._0024YmD(characterInfo, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
			{
				if (!result || !_0024bUB(item.Key))
				{
					CharacterInfo characterInfo2 = CharacterInfo._0024lgb(item.Key);
					if (characterInfo2 == null)
					{
						_0024IxB("AddCharacter failed. CharId:{0} ErrCode:{1}", item.Key, 3101);
					}
					else
					{
						m_compCharacterBase._0024YmD(characterInfo2, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024bUB(int _1)
	{
		return _0024Glb.Contains(_1);
	}

	private bool _0024BUB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (result <= _0024qKb._0024uiD())
		{
			_1 = 0;
			return true;
		}
		int num = _0024qKb._0024uiD();
		int num2 = _0024qKb._0024viD();
		int num3 = 0;
		for (int i = num; i < result; i++)
		{
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(i);
			if (configDataPlayerLevelInfo != null && configDataPlayerLevelInfo.Exp > 0)
			{
				num3 += configDataPlayerLevelInfo.Exp;
			}
		}
		if (num3 > num2)
		{
			_0024qKb._0024bjD(num3 - num2, GameFunctionType.GameFunctionType_GM);
		}
		_1 = 0;
		return true;
	}

	private bool _0024cUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024qKb._0024bjD(result, GameFunctionType.GameFunctionType_GM);
		_1 = 0;
		return true;
	}

	private bool _0024CUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 3;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(RiftSectionGradeType), result2))
		{
			_1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
			{
				if (!_0024QKb._0024NKe(item.Key, (RiftSectionGradeType)result2, out _1))
				{
					return false;
				}
			}
			_1 = 0;
			return true;
		}
		return _0024QKb._0024NKe(result, (RiftSectionGradeType)result2, out _1);
	}

	private bool _0024dUB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		string[] array = m_paramList.get_Item(0).Split('=');
		if (array.Length < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(array[array.Length - 1], out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CurrencyType), result))
		{
			_1 = 2009;
			return false;
		}
		string[] array2 = m_paramList.get_Item(1).Split('=');
		if (array2.Length < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(array2[array2.Length - 1], out var result2))
		{
			_1 = 4002;
			return false;
		}
		_0024qKb._0024eID((CurrencyType)result, result2, GameFunctionType.GameFunctionType_GM, null, true);
		_1 = 0;
		return true;
	}

	private bool _0024DUB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CurrencyType), result))
		{
			_1 = 2009;
			return false;
		}
		_1 = 0;
		_0024qKb._0024MID((CurrencyType)result);
		return true;
	}

	private bool _0024eUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 3;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 == 0)
		{
			_1 = 0;
			return true;
		}
		List<int> list = new List<int>();
		if (m_paramList.Count > 2)
		{
			string[] array = m_paramList.get_Item(2).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result3))
				{
					list.Add(result3);
				}
			}
		}
		List<int> list2 = new List<int>();
		if (m_paramList.Count > 3)
		{
			string[] array = m_paramList.get_Item(3).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result4))
				{
					list2.Add(result4);
				}
			}
		}
		return _0024QKb._0024OKe(result, (RiftSectionGradeType)result2, list, list2, m_itemOutputs, 0, out _1);
	}

	private bool _0024EUB(out int _1)
	{
		int result = int.MaxValue;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0).Trim(), out result))
		{
			_1 = 4002;
			return false;
		}
		return _0024fUB(out _1, result);
	}

	private bool _0024fUB(out int _1, int _1 = int.MaxValue, bool _1 = true)
	{
		if (_1 || _1 == int.MaxValue)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
			if (configDataRiftSectionInfo == null)
			{
				foreach (KeyValuePair<int, ConfigDataRiftSectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionInfo())
				{
					if (!_0024QKb._0024RWD(item.Key) && !_0024FUB(item.Key, out _1))
					{
						return false;
					}
				}
			}
			else
			{
				new List<ConfigDataRiftSectionInfo>();
				ConfigDataRiftSectionInfo configDataRiftSectionInfo2 = configDataRiftSectionInfo;
				do
				{
					if (!_0024QKb._0024RWD(configDataRiftSectionInfo2.ID) && !_0024FUB(configDataRiftSectionInfo2.ID, out _1))
					{
						return false;
					}
					if (configDataRiftSectionInfo2.PreSectionId == 0)
					{
						if (configDataRiftSectionInfo2.ChapterInfo == null)
						{
							break;
						}
						ConfigDataRiftChapterInfo configDataRiftChapterInfo = configDataRiftSectionInfo2.ChapterInfo;
						bool flag = false;
						configDataRiftSectionInfo2 = null;
						while (configDataRiftChapterInfo != null)
						{
							foreach (ConditionInfo unlockCondition in configDataRiftChapterInfo.UnlockConditions)
							{
								flag = false;
								if (unlockCondition.CondType == ConditionType.ConditionType_Rift)
								{
									configDataRiftSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(unlockCondition.P1);
									break;
								}
								if (unlockCondition.CondType != ConditionType.ConditionType_RiftChapterGotStarCount)
								{
									continue;
								}
								configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(unlockCondition.P1);
								if (configDataRiftChapterInfo == null)
								{
									break;
								}
								foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
								{
									if (!_0024QKb._0024RWD(riftSectionId) && !_0024FUB(riftSectionId, out _1))
									{
										return false;
									}
								}
								flag = true;
							}
							if (!flag)
							{
								break;
							}
						}
					}
					else
					{
						configDataRiftSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(configDataRiftSectionInfo2.PreSectionId);
					}
				}
				while (configDataRiftSectionInfo2 != null);
			}
		}
		if (_0024qKb._0024YiD() < 0)
		{
			_0024qKb._0024djD();
		}
		_1 = 0;
		return true;
	}

	protected bool _0024FUB(int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			_1 = 4002;
			return false;
		}
		List<int> list = null;
		List<int> list2 = null;
		if (configDataRiftSectionInfo.RiftLevelInfo != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId);
			list = configDataBattleSceneInfo.BattleAchievementIds;
			list2 = configDataBattleSceneInfo.BattleTreasureBoxIds;
		}
		_0024QKb._0024OKe(configDataRiftSectionInfo.ID, RiftSectionGradeType.RiftSectionGradeType_S, list, list2, m_itemOutputs, 0, out _1);
		return true;
	}

	private bool _0024gUB(out int _1)
	{
		_0024QKb._0024QKe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024exd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024kvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024KvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024lvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024GUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1 || m_paramList.Count > 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		List<int> list = new List<int>();
		if (m_paramList.Count == 2)
		{
			string[] array = m_paramList.get_Item(1).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (!int.TryParse(array[i], out var result2))
				{
					_1 = 4002;
					return false;
				}
				list.Add(result2);
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (m_paramList.Count == 1)
		{
			staticActor._0024Pmd();
			return true;
		}
		foreach (int item in list)
		{
			bool flag = staticActor._0024Mmd(_1: true, item, out _1);
			bool flag2 = staticActor._0024Mmd(_1: false, item, out _1);
			if (flag)
			{
				staticActor._0024KhC(item);
			}
			if (flag2)
			{
				staticActor._0024ohC(item);
			}
			if (!flag && !flag2)
			{
				_0024IxB("EquipSkill Fail. skillId:{0} errCode:{1}", item, _1);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024hUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1 || m_paramList.Count > 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		List<int> list = null;
		if (m_paramList.Count > 1 && !string.IsNullOrEmpty(m_paramList.get_Item(1)))
		{
			string[] array = m_paramList.get_Item(1).Split('|');
			list = new List<int>(array.Length);
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (!int.TryParse(array2[i], out var result2))
				{
					_1 = 4002;
					return false;
				}
				list.Add(result2);
			}
		}
		List<int> list2 = null;
		if (m_paramList.Count == 3 && !string.IsNullOrEmpty(m_paramList.get_Item(2)))
		{
			string[] array3 = m_paramList.get_Item(2).Split('|');
			list2 = new List<int>(array3.Length);
			string[] array2 = array3;
			for (int i = 0; i < array2.Length; i++)
			{
				if (!int.TryParse(array2[i], out var result3))
				{
					_1 = 4002;
					return false;
				}
				list2.Add(result3);
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		staticActor._0024Pmd();
		if (list != null)
		{
			foreach (int item in list)
			{
				if (staticActor._0024Mmd(_1: true, item, out _1))
				{
					staticActor._0024KhC(item);
				}
			}
		}
		if (list2 != null)
		{
			foreach (int item2 in list2)
			{
				if (staticActor._0024Mmd(_1: false, item2, out _1))
				{
					staticActor._0024ohC(item2);
				}
			}
		}
		return true;
	}

	private bool _0024HUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2 || m_paramList.Count > 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (m_compCharacterBase._0024qmD(result) == null)
		{
			_1 = 3200;
			return false;
		}
		bool result2 = true;
		if (m_paramList.Count == 3)
		{
			result2 = _0024yvB(result, out _1);
		}
		else if (m_paramList.Count == 2)
		{
			result2 = _0024YvB(result, out _1);
		}
		return result2;
	}

	private bool _0024iUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(result);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(result);
		if (configDataCharacterStarGrowInfo == null || configDataCharacterBaseInfo == null)
		{
			_1 = 3101;
			return false;
		}
		int fullStarCount = configDataCharacterStarGrowInfo.FullStarCount;
		if (result2 > fullStarCount || result2 <= 0)
		{
			_1 = 3101;
			return false;
		}
		for (int i = staticActor._0024BFC(); i < result2; i++)
		{
			if (!staticActor._0024Gld(out _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024IUB(out int _1)
	{
		_1 = 0;
		bool result = false;
		if (m_paramList.Count == 2)
		{
			result = _0024ZvB(ref _1);
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024aVB(ref _1);
		}
		else
		{
			_1 = 4002;
		}
		return result;
	}

	private bool _0024jUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1 && m_paramList.Count != 2 && m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 10000;
		if (m_paramList.Count == 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		int result3 = 0;
		if (m_paramList.Count == 3)
		{
			if (!int.TryParse(m_paramList.get_Item(1), out result3))
			{
				_1 = 4002;
				return false;
			}
			if (!int.TryParse(m_paramList.get_Item(2), out result2))
			{
				_1 = 4002;
				return false;
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (m_paramList.Count == 3)
		{
			int num = ConfigDataLoader.Instance.GetInnerInfo(result, (InnerPowerBranch)result3, result2)?.NeedCharLevel ?? result2;
			if (staticActor._0024vLd((InnerPowerBranch)result3) >= num)
			{
				_1 = 0;
				return true;
			}
			return _0024JUB(result, (InnerPowerBranch)result3, num, out _1);
		}
		if (!_0024JUB(result, InnerPowerBranch.InnerPowerBranch_Support1, result2, out _1))
		{
			return false;
		}
		if (!_0024JUB(result, InnerPowerBranch.InnerPowerBranch_Support2, result2, out _1))
		{
			return false;
		}
		if (!_0024JUB(result, InnerPowerBranch.InnerPowerBranch_Main, result2, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024JUB(int _1, InnerPowerBranch _1, int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		do
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = staticActor._0024wLd(_1);
			if (configDataInnerPowerUnitInfo == null || configDataInnerPowerUnitInfo.NeedCharLevel > _1)
			{
				_1 = 0;
				return true;
			}
		}
		while (staticActor._0024xLd(_1, out _1));
		return false;
	}

	private bool _0024kUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(result2) == null)
		{
			_1 = 3101;
			return false;
		}
		if (!staticActor._0024AMd(result2, out _1))
		{
			return false;
		}
		int _2 = -1;
		if (!staticActor._0024bMd(result2, ref _2, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024KUB(out int _1)
	{
		int result = 10000;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = -1;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(result2);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			return _0024lUB(result, staticActor, out _1);
		}
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			if (!_0024lUB(result, item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024lUB(int _1, IStaticActor _1, out int _1)
	{
		while (true)
		{
			if (_1._0024RiC() >= _1)
			{
				_1 = 0;
				return true;
			}
			if (!_1._0024CMd(out _1))
			{
				break;
			}
			_1._0024dMd();
		}
		return false;
	}

	private bool _0024LUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(DistrictType), result))
		{
			_1 = 4002;
			return false;
		}
		_0024PKb._0024Vke((DistrictType)result, result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024mUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(PrestigeLevel), result2) || !Enum.IsDefined(typeof(DistrictType), result))
		{
			_1 = 4002;
			return false;
		}
		if (_0024PKb._0024IxD((DistrictType)result) == (PrestigeLevel)result2)
		{
			return true;
		}
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == (PrestigeLevel)result2)
			{
				int minValue = item.Value.MinValue;
				int num = _0024PKb._0024ixD((DistrictType)result);
				_0024PKb._0024Vke((DistrictType)result, minValue - num, GameFunctionType.GameFunctionType_GM);
				break;
			}
		}
		return true;
	}

	private bool _0024MUB(out int _1)
	{
		_1 = 0;
		if (!m_paramDirt.ContainsKey("id"))
		{
			_1 = 4002;
			return false;
		}
		int num = m_paramDirt.get_Item("id");
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(num);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = 4002;
			return false;
		}
		if (!_0024vKb._0024BqD(configDataDelegateMissionInfo))
		{
			_1 = 4203;
		}
		return true;
	}

	private bool _0024nUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataDelegateMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo())
		{
			_0024vKb._0024BqD(item.Value);
		}
		return true;
	}

	private bool _0024NUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		bool flag = false;
		foreach (ILBProcessingDelegateMissionBase item in _0024vKb._0024wPD())
		{
			if (item._0024uqD() == result)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_0024vKb._0024yPD(result);
		}
		return true;
	}

	public bool _0024oUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!_0024vKb._0024nqD(result, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024OUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!_0024vKb._0024NqD(result, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024pUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (_0024VKb._0024rxD(result))
		{
			_0024VKb._0024Xhe(result);
		}
		else if (_0024VKb._0024MXD(result))
		{
			_0024VKb._0024yhe(result);
		}
		ILBGamePlayerProcessingMissionBase _2;
		return _0024VKb._0024TXD(result, out _2, out _1);
	}

	private bool _0024PUB(out int _1)
	{
		_1 = 0;
		IGamePlayerCompMissionBase gamePlayerCompMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		if (m_paramList.Count == 0)
		{
			List<int> list = new List<int>();
			foreach (ILBGamePlayerProcessingMissionBase item in gamePlayerCompMissionBase._0024KxD())
			{
				if (!item._0024tHe())
				{
					list.Add(item._0024SHe());
				}
			}
			foreach (int item2 in list)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayerCompMissionBase._0024mxD(item2);
				if (iLBGamePlayerProcessingMissionBase != null)
				{
					gamePlayerCompMissionBase._0024pxD(iLBGamePlayerProcessingMissionBase._0024SHe(), out _1);
				}
			}
		}
		else if (m_paramList.Count >= 1)
		{
			if (m_paramDirt.ContainsKey("type"))
			{
				MissionType missionType = (MissionType)m_paramDirt.get_Item("type");
				List<int> list2 = new List<int>();
				foreach (ILBGamePlayerProcessingMissionBase item3 in gamePlayerCompMissionBase._0024KxD())
				{
					if (!item3._0024tHe() && item3._0024RHe().MissionType == missionType)
					{
						list2.Add(item3._0024SHe());
					}
				}
				foreach (int item4 in list2)
				{
					ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = gamePlayerCompMissionBase._0024mxD(item4);
					if (iLBGamePlayerProcessingMissionBase2 != null)
					{
						gamePlayerCompMissionBase._0024pxD(iLBGamePlayerProcessingMissionBase2._0024SHe(), out _1);
					}
				}
			}
			else
			{
				int result = 0;
				if (!int.TryParse(m_paramList.get_Item(0), out result))
				{
					_1 = 4002;
					return false;
				}
				if (result > 0 && !gamePlayerCompMissionBase._0024pxD(result, out _1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024qUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (_0024VKb._0024rxD(result))
		{
			_0024VKb._0024Xhe(result);
		}
		else if (_0024VKb._0024MXD(result))
		{
			_0024VKb._0024yhe(result);
		}
		return true;
	}

	private bool _0024QUB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		_0024VKb._0024Yhe(num);
		_1 = 0;
		return true;
	}

	private bool _0024rUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		return _0024dlb._0024QJe(result, out _1);
	}

	private bool _0024RUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		return _0024qKb._0024kID(result, out _1);
	}

	protected virtual bool _0024LvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024sUB(out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count > 1)
		{
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				_1 = 4002;
				return false;
			}
			if (!int.TryParse(m_paramList.get_Item(1), out result2))
			{
				_1 = 4002;
				return false;
			}
		}
		if (result > 0)
		{
			_0024RKb._0024Lqe(result, result2, _1: false);
		}
		else
		{
			_0024RKb._0024mqe();
		}
		_1 = 0;
		return true;
	}

	private bool _0024SUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		HashSet<GameFunctionType> hashSet = new HashSet<GameFunctionType>();
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			hashSet.Add(value);
		}
		_0024qKb._0024MjD(hashSet);
		return true;
	}

	private bool _0024tUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024qKb._0024BjD(result, GameFunctionType.GameFunctionType_GM, true);
		return true;
	}

	private bool _0024TUB(out int _1)
	{
		_1 = 0;
		_0024qKb._0024djD();
		return true;
	}

	private bool _0024uUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024qKb._0024cjD(result, GameFunctionType.GameFunctionType_GM, _1: false, "2");
		return true;
	}

	private bool _0024UUB(out int _1)
	{
		_1 = 0;
		_0024qKb._0024DjD();
		return true;
	}

	private bool _0024vUB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024tKb.AddWakan(result);
		_1 = 0;
		return true;
	}

	private bool _0024VUB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024uKb._0024pGD(result, GameFunctionType.GameFunctionType_GM);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024mvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024wUB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		int num = -1;
		if (m_paramList.Count > 2)
		{
			num = int.Parse(m_paramList.get_Item(2));
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		IEnumerable<SoulItemInfo> source = _0024TKb._0024KhD<SoulItemInfo>(ItemType.ItemType_Soul, result2);
		if (!source.Any())
		{
			_1 = 3708;
			return false;
		}
		SoulItemInfo soulItemInfo = source.FirstOrDefault((SoulItemInfo soulItemInfo2) => !_0024TKb._0024XHD(soulItemInfo2.InstanceId));
		if (soulItemInfo == null)
		{
			_1 = 3708;
			return false;
		}
		if (num >= 0)
		{
			if (!m_compCharacterBase._0024jND(result, soulItemInfo.InstanceId, num, out _1))
			{
				return false;
			}
			return m_compCharacterBase._0024kND(result, soulItemInfo.InstanceId, num, out _1);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024gMd();
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (m_compCharacterBase._0024jND(result, soulItemInfo.InstanceId, num2, out _1) && m_compCharacterBase._0024kND(result, soulItemInfo.InstanceId, num2, out _1))
			{
				return true;
			}
		}
		_1 = 3709;
		return false;
	}

	private bool _0024WUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			result = 0;
		}
		_0024qKb._0024bJD(result);
		_1 = 0;
		return true;
	}

	private bool _0024xUB(out int _1)
	{
		m_compBattleBase._0024Bkd(_1: false);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024Exd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024XUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024OKb != null)
		{
			_0024OKb();
		}
		return true;
	}

	protected virtual bool _0024MvD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count > 1)
		{
			_1 = 4002;
			return false;
		}
		bool result = false;
		if (m_paramList.Count == 0)
		{
			result = _0024zUB();
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024YUB(out _1);
		}
		return result;
	}

	protected virtual bool _0024nvD(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		return _0024yUB(result, out _1);
	}

	private bool _0024yUB(int _1, out int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			_1 = 12400;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			_1 = 12401;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !_0024Alb._0024QBe(configDataSwordCompetitionPointInfo.PrePointId) && !_0024yUB(configDataSwordCompetitionPointInfo.PrePointId, out _1))
		{
			return false;
		}
		_0024Alb._0024oNe(_1);
		_0024gQB("CompleteSwordCompetitionPointId pointId={0}", _1);
		_1 = 0;
		return true;
	}

	private bool _0024YUB(out int _1)
	{
		_1 = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(BagType), result))
		{
			_1 = 3011;
			return false;
		}
		_0024TKb._0024ZhD((BagType)result, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024zUB()
	{
		foreach (int value in Enum.GetValues(typeof(BagType)))
		{
			_0024TKb._0024ZhD((BagType)value, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024ZUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024pKb != null)
		{
			_0024pKb();
		}
		return true;
	}

	private bool _0024avB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		DateTime dateTime = _0024qKb._0024cID().AddDays(result);
		_0024qKb._0024LjD(dateTime);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024NvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024AvB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		switch (result)
		{
		case 0:
			return _0024pvD(out _1);
		case 1:
			return _0024hvB(out _1);
		case 2:
			return _0024PvD(out _1);
		default:
			_1 = 4002;
			return false;
		}
	}

	protected virtual bool _0024ovD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		return true;
	}

	private bool _0024bvB(out int _1)
	{
		_1 = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(SecretsCopyType), result))
		{
			_1 = 4002;
			return false;
		}
		m_compSecretsDailyCopyBase._0024Dle((SecretsCopyType)result);
		return true;
	}

	private bool _0024BvB(out int _1)
	{
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		_1 = 0;
		m_compBattleBase._0024ZJd(result);
		return true;
	}

	private bool _0024cvB(out int _1)
	{
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		_1 = 0;
		m_compBattleBase._0024xJd(result);
		return true;
	}

	private bool _0024CvB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var _))
		{
			_1 = 4002;
			return false;
		}
		bool result2 = true;
		if (m_paramList.Count >= 2 && !bool.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024dvB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			staticActor._0024lKd(result2);
		}
		else
		{
			staticActor._0024KKd();
		}
		_1 = 0;
		return true;
	}

	private bool _0024DvB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0)
		{
			int.TryParse(m_paramList.get_Item(0), out result);
		}
		int result2 = 0;
		if (m_paramList.Count > 1)
		{
			int.TryParse(m_paramList.get_Item(1), out result2);
		}
		int result3 = 0;
		if (m_paramList.Count > 2)
		{
			int.TryParse(m_paramList.get_Item(2), out result3);
		}
		if (m_paramList.Count == 3)
		{
			return _0024OvD(result, result2, result3, out _1);
		}
		if (m_paramList.Count == 2)
		{
			return _0024evB(result, result2, out _1);
		}
		if (m_paramList.Count == 1)
		{
			return _0024EvB(result, out _1);
		}
		if (m_paramList.Count == 0)
		{
			return _0024fvB(out _1);
		}
		_1 = 4002;
		return false;
	}

	protected virtual bool _0024OvD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024evB(int _1, int _1, out int _1)
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (configDataCharacterStargazingStepInfo == null)
		{
			_1 = 3101;
			return false;
		}
		int levelNum = configDataCharacterStargazingStepInfo.LevelNum;
		return _0024OvD(_1, _1, levelNum, out _1);
	}

	private bool _0024EvB(int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 1026;
			return false;
		}
		foreach (CharacterStargazingStepInfo item in staticActor._0024DNC())
		{
			if (!_0024evB(_1, item.StepId, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024fvB(out int _1)
	{
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			if (!_0024EvB(item._0024MIC(), out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024FvB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count < 2 || !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (!m_compCharacterBase._0024CnD(result, result2, out var _2))
		{
			_1 = 4002;
			return false;
		}
		if (_2._0024Hgb())
		{
			foreach (KeyValuePair<int, int> item in _2._0024igb())
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				if (configDataItemInfo != null)
				{
					_0024TKb._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_GM);
				}
			}
		}
		return true;
	}

	private bool _0024gvB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && (!int.TryParse(m_paramList.get_Item(1), out result2) || result2 <= 0))
		{
			_1 = 4002;
			return false;
		}
		staticActor._0024MKd(result2);
		staticActor._0024lKd(result2);
		_1 = 0;
		return true;
	}

	private bool _0024GvB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			staticActor._0024nKd(result2);
		}
		else
		{
			staticActor._0024NKd();
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024pvD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(1);
		int num2 = _0024hxB(2);
		if (num <= 0 || num2 <= 0)
		{
			_1 = 4002;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		m_itemOutputs.Clear();
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		for (int i = 1; i <= num2; i++)
		{
			if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous && !_0024RKb._0024SDD(wayPointId, num, -1, out _1, m_itemOutputs, out var _))
			{
				return false;
			}
		}
		int num3 = _0024qKb._0024YiD();
		if (num3 < 0)
		{
			_0024qKb._0024BjD(-num3, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024hvB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		int result3 = 3;
		if (m_paramList.Count > 3)
		{
			int.TryParse(m_paramList.get_Item(3), out result3);
		}
		if (result3 == 0)
		{
			_1 = 0;
			return true;
		}
		List<int> list = new List<int>();
		if (m_paramList.Count > 4)
		{
			string[] array = m_paramList.get_Item(4).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result4))
				{
					list.Add(result4);
				}
			}
		}
		List<int> list2 = new List<int>();
		if (m_paramList.Count > 5)
		{
			string[] array = m_paramList.get_Item(4).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result5))
				{
					list2.Add(result5);
				}
			}
		}
		m_itemOutputs.Clear();
		for (int j = 1; j <= result2; j++)
		{
			if (!_0024QKb._0024OKe(result, (RiftSectionGradeType)result3, list, list2, m_itemOutputs, 0, out _1))
			{
				_0024IxB($"CompleteRiftSection Fail! ErrCode:{_1} SectionId:{result} Grade:{result3}");
			}
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024PvD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 4 || !int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(SecretsCopyType), result))
		{
			_1 = 4002;
			return false;
		}
		if (!m_compSecretsDailyCopyBase._0024Ele((SecretsCopyType)result, result2))
		{
			return false;
		}
		return true;
	}

	private bool _0024HvB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		string text = m_paramList.get_Item(0).Trim();
		int result = 0;
		if (m_paramList.Count > 1)
		{
			int.TryParse(m_paramList.get_Item(1), out result);
		}
		int result2 = 0;
		if (m_paramList.Count > 2)
		{
			int.TryParse(m_paramList.get_Item(2), out result2);
		}
		_1 = 0;
		switch (text)
		{
		case "-s":
			return _0024AVB(result, out _1);
		case "-c":
			if (result == 0)
			{
				_0024bVB();
				return true;
			}
			return _0024BVB(result, out _1);
		case "-rs":
			return _0024QKb._0024pKe(result, out _1);
		case "-rc":
			return _0024QKb._0024PKe(result, out _1);
		case "-r":
			return _0024QKb._0024qKe(out _1);
		case "-camp":
			_0024UvB(result, result2);
			return true;
		case "-experience":
			_0024sKb._0024FLD();
			return true;
		case "-worldgroup":
			return _0024cVB(result, out _1);
		case "-event":
			_0024RKb._0024zPe(result);
			return true;
		case "-selectcard":
			_0024ivB(result);
			_1 = 0;
			return true;
		case "-a":
			_0024bVB();
			_0024AVB(result, out _1);
			_0024qKb._0024NjD(result);
			return true;
		default:
			_1 = 4002;
			return false;
		}
	}

	private void _0024ivB(int _1)
	{
		_0024XKb._0024ole(_1);
		_0024dlb._0024PJe();
	}

	private bool _0024IvB(out int _1)
	{
		if (!_0024wvB(0, out var _2))
		{
			_1 = 4002;
			return false;
		}
		if (_2 > 65535)
		{
			_2 = 65535;
		}
		_0024uKb._0024SGD((ushort)_2);
		_1 = 0;
		return true;
	}

	private bool _0024jvB(out int _1)
	{
		m_compBattleBase._0024uJd(0uL);
		_1 = 0;
		return true;
	}

	private bool _0024JvB(out int _1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		return _0024qKb._0024rID(list, out _1);
	}

	private bool _0024kvB(out int _1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		_0024qKb._0024SID(list);
		_1 = 0;
		return true;
	}

	private bool _0024KvB(out int _1)
	{
		_0024qKb._0024tID();
		_1 = 0;
		return true;
	}

	private bool _0024lvB(out int _1)
	{
		m_compBattleBase._0024uJd(0uL);
		_1 = 0;
		return true;
	}

	private bool _0024LvB(out int _1)
	{
		_1 = 0;
		m_compSecretsDailyCopyBase._0024ele(SecretsCopyType.SecretsCopyType_CreateLife);
		m_compSecretsDailyCopyBase._0024ele(SecretsCopyType.SecretsCopyType_SpiritLight);
		m_compSecretsDailyCopyBase._0024ele(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		m_compSecretsDailyCopyBase._0024ele(SecretsCopyType.SecretsCopyType_ExpInstance);
		return true;
	}

	private bool _0024mvB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		List<int> list = new List<int>();
		if (result != -1)
		{
			list.Add(result);
		}
		else
		{
			IEnumerable<int> collection = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual()
				select keyValuePair.Key;
			list.AddRange(collection);
		}
		foreach (int item in list)
		{
			if (!_0024wKb._0024JpD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024MvB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		List<int> list = new List<int>();
		if (result != -1)
		{
			list.Add(result);
		}
		else
		{
			IEnumerable<int> collection = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCliqueCharacter()
				select keyValuePair.Key;
			list.AddRange(collection);
		}
		foreach (int item in list)
		{
			if (!_0024wKb._0024kpD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024nvB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		List<int> list = new List<int>();
		if (result != -1)
		{
			list.Add(result);
		}
		else
		{
			IEnumerable<int> collection = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCliqueMission()
				select keyValuePair.Key;
			list.AddRange(collection);
		}
		foreach (int item in list)
		{
			if (!_0024wKb._0024KpD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024NvB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!_0024wKb._0024lpD(result, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024ovB(out int _1)
	{
		_0024UKb._0024Xke();
		_1 = 0;
		return true;
	}

	private bool _0024OvB(out int _1)
	{
		_0024xKb._0024lie();
		_1 = 0;
		return true;
	}

	private bool _0024pvB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024xKb._0024Lie(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024qvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024PvB(out int _1)
	{
		_1 = 0;
		_0024vKb._0024oqD();
		return true;
	}

	private bool _0024qvB(out int _1)
	{
		_1 = 0;
		_0024yKb._0024tPD(StatisticalDataType.AssistCooperateDelegateMission);
		return true;
	}

	private bool _0024QvB(out int _1)
	{
		_1 = 0;
		_0024vKb._0024OqD();
		return true;
	}

	private bool _0024rvB(out int _1)
	{
		_1 = 0;
		_0024yKb._0024tPD(StatisticalDataType.AssistSharedDelegateMission);
		return true;
	}

	protected virtual bool _0024dxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024RvB(out int _1)
	{
		_1 = 0;
		DateTime dateTime = _0024qKb._0024NTd();
		_0024YKb._0024zFe(dateTime);
		return true;
	}

	private bool _0024svB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		_0024WKb._0024UMe();
		return true;
	}

	private bool _0024SvB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_1 = 0;
		return _0024WKb._0024vMe(result, out _1);
	}

	private bool _0024tvB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024sKb._0024gLD(result);
		return true;
	}

	protected bool _0024TvB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		sbyte result3 = -1;
		if (m_paramList.Count > 2 && !sbyte.TryParse(m_paramList.get_Item(2), out result3))
		{
			_1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterInCamp())
			{
				foreach (int operationID in item.Value.OperationIDs)
				{
					_0024sKb._0024hLD(item.Key, operationID, result3);
				}
			}
		}
		else
		{
			_0024sKb._0024hLD(result2, result, result3);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024uvB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024UvB(result, result2);
		_1 = 0;
		return true;
	}

	private void _0024UvB(int _1, int _1)
	{
		ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1);
		if (_1 == 0 || configDataCharacterInCamp == null)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterInCamp())
			{
				foreach (int operationID in item.Value.OperationIDs)
				{
					_0024sKb._0024GLD(item.Key, operationID);
				}
			}
			return;
		}
		if (_1 == 0)
		{
			foreach (int operationID2 in configDataCharacterInCamp.OperationIDs)
			{
				_ = operationID2;
				_0024sKb._0024GLD(_1, _1);
			}
			return;
		}
		_0024sKb._0024GLD(_1, _1);
	}

	protected virtual bool _0024QvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024vvB(string _1)
	{
		m_paramDirt.Clear();
		m_paramStrDirt.Clear();
		m_paramList.Clear();
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		string[] array = _0024VvB(_1);
		if (array.Length < 1)
		{
			return false;
		}
		m_command = array[0].Trim().ToLower();
		for (int i = 1; i < array.Length; i++)
		{
			m_paramList.Add(array[i].Trim());
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2)
			{
				if (int.TryParse(array2[1].Trim(), out var result))
				{
					m_paramDirt.set_Item(array2[0].Trim().ToLower(), result);
				}
				m_paramStrDirt.set_Item(array2[0].Trim().ToLower(), array2[1].Trim());
			}
		}
		return true;
	}

	private string[] _0024VvB(string _1)
	{
		string[] array = _1.Split(' ');
		List<string> list = new List<string>();
		bool flag = false;
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (flag)
			{
				text = text + " " + text2;
				if (text2.EndsWith("\""))
				{
					list.Add(text.Trim('"'));
					flag = false;
					text = "";
				}
			}
			else if (text2.StartsWith("\""))
			{
				if (text2.EndsWith("\""))
				{
					list.Add(text2.Trim('"'));
				}
				else
				{
					flag = true;
					text = text2;
				}
			}
			else
			{
				list.Add(text2);
			}
		}
		return list.ToArray();
	}

	private bool _0024wvB(int _1, out int _1)
	{
		_1 = 0;
		if (m_paramList.Count <= _1)
		{
			return false;
		}
		return int.TryParse(m_paramList.get_Item(_1), out _1);
	}

	protected bool _0024WvB(int _1, out int _1)
	{
		_1 = 0;
		if (_0024xvB(_1, out var _2))
		{
			return int.TryParse(_2, out _1);
		}
		return false;
	}

	private bool _0024xvB(int _1, out string _1)
	{
		_1 = string.Empty;
		if (m_paramList.Count <= _1)
		{
			return false;
		}
		_1 = m_paramList.get_Item(_1).Trim();
		return true;
	}

	private bool _0024XvB(int _1, out int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		if (configDataWorldMapInfo == null)
		{
			_1 = 4002;
			return false;
		}
		Queue<int> queue = new Queue<int>();
		queue.Enqueue(configDataWorldMapInfo.StartWayPoint);
		HashSet<int> hashSet = new HashSet<int>();
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num);
			if (configDataWayPointInfo == null)
			{
				break;
			}
			foreach (ConfigDataWayPointEventInfo @event in configDataWayPointInfo.Events)
			{
				int iD = @event.ID;
				if (!_0024RKb._0024dWD(iD) && @event.EventType != WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = @event.GetWayPointId();
					if (wayPointId > 0 && !_0024RKb._0024SDD(wayPointId, iD, 0, out _1, m_itemOutputs, out var _))
					{
						return false;
					}
				}
			}
			hashSet.Add(num);
			foreach (int allLinkedPoint in configDataWayPointInfo.AllLinkedPoints)
			{
				if (!hashSet.Contains(allLinkedPoint) && !queue.Contains(allLinkedPoint))
				{
					queue.Enqueue(allLinkedPoint);
				}
			}
		}
		int num2 = _0024qKb._0024YiD();
		if (num2 < 0)
		{
			_0024qKb._0024BjD(-num2, GameFunctionType.GameFunctionType_GM);
		}
		_1 = 0;
		return true;
	}

	private bool _0024yvB(int _1, out int _1)
	{
		_1 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CharacterEquipType), result))
		{
			_1 = 3101;
			return false;
		}
		int equipSectionMax = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item((CharacterEquipType)result).GetEquipSectionMax();
		if (result2 > equipSectionMax)
		{
			result2 = equipSectionMax;
		}
		_0024zvB(result2, (CharacterEquipType)result, _1);
		return true;
	}

	private bool _0024YvB(int _1, out int _1)
	{
		_1 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out var result))
		{
			_1 = 4002;
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		foreach (int value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			int equipSectionMax = configDataCharacterBaseInfo.EquipType2Infos.get_Item((CharacterEquipType)value).GetEquipSectionMax();
			if (result > equipSectionMax)
			{
				result = equipSectionMax;
			}
			_0024zvB(result, (CharacterEquipType)value, _1);
		}
		return true;
	}

	private void _0024zvB(int _1, CharacterEquipType _1, int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		for (int num = staticActor._0024pnC(_1); num < _1; num = staticActor._0024pnC(_1))
		{
			if (!staticActor._0024BLd(_1, out var _2))
			{
				_0024IxB("EquipEnhanceDetail fail. charId:{0} equipType:{1} errCode:{2}", _1, _1, _2);
				break;
			}
			if (!staticActor._0024cLd(_1, out _2))
			{
				_0024IxB("EquipEnhanceDetail fail. charId:{0} equipType:{1} section:{2} errCode:{3}", _1, _1, num, _2);
				break;
			}
		}
	}

	private bool _0024ZvB(ref int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(result2) == null)
		{
			_1 = 3101;
			return false;
		}
		int num = _0024qKb._0024uiD();
		if (result2 >= num + 1)
		{
			_1 = 3220;
			return false;
		}
		staticActor._0024fld(result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024aVB(ref int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int num = _0024qKb._0024uiD();
		if (result >= num + 1)
		{
			_1 = 3220;
			return false;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			item._0024fld(result, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024AVB(int _1, out int _1)
	{
		_0024RKb._0024yPe();
		return _0024ZuB(_1, out _1);
	}

	private void _0024bVB()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			(item as StaticActor)._0024JoB();
		}
	}

	private bool _0024BVB(int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		(staticActor as StaticActor)._0024JoB();
		_1 = 0;
		return true;
	}

	private bool _0024cVB(int _1, out int _1)
	{
		List<int> worldIds = new List<int>();
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1);
		if (configDataWorldGroupInfo == null)
		{
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item.Value.Type == WorldMapType.WorldMapType_Maze || item.Value.Type == WorldMapType.WorldMapType_Maze2 || item.Value.Type == WorldMapType.WorldMapType_StrangeMaze)
				{
					worldIds.Add(item.Key);
				}
			}
		}
		else
		{
			configDataWorldGroupInfo.Worlds.ForEach((ConfigDataWorldMapInfo configDataWorldMapInfo) =>
			{
				worldIds.Add(configDataWorldMapInfo.ID);
			});
		}
		foreach (int item2 in worldIds)
		{
			_0024RKb._0024YPe(item2);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024CVB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		_0024RKb._0024yPe();
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(result);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 4002;
			return false;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		int num = _0024RKb._0024Gqe(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null)
		{
			_1 = 4002;
			return false;
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024XvB(1, out _1))
			{
				return false;
			}
			if (!_0024XvB(2, out _1))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024XvB(item.Key, out _1))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Ghostdom && !_0024XvB(1, out _1))
		{
			return false;
		}
		WayPointNode wayPointNode = _0024RKb._0024Mqe(wayPointId);
		if (!_0024EVB(wayPointNode, out _1, _1: false))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024dVB(out int _1)
	{
		_1 = 0;
		_0024fQB()._0024ypD<GamePlayerCompDataStatisticsBase>("DataStatistics")._0024RPD();
		return true;
	}

	private bool _0024DVB(int _1, int _1, out int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			_1 = 4002;
			return false;
		}
		foreach (ConditionInfo item in configDataWayPointInfo.AppearCondition)
		{
			if (!_0024eVB(item, out _1))
			{
				return false;
			}
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 4002;
			return false;
		}
		foreach (ConditionInfo item2 in configDataWayPointEventInfo.UnlockCondition)
		{
			if (!_0024eVB(item2, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024eVB(ConditionInfo _1, out int _1)
	{
		if (_0024alb._0024ZpD(_1, out _1))
		{
			return true;
		}
		switch (_1.CondType)
		{
		case ConditionType.ConditionType_Achievement:
			m_compBattleBase._0024WJd(_1.P1);
			break;
		case ConditionType.ConditionType_Scenario:
		{
			if (_0024RKb._0024dWD(_1.P1))
			{
				break;
			}
			int wayPointId = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.P1).GetWayPointId();
			if (wayPointId >= 0)
			{
				WayPointNode wayPointNode = _0024RKb._0024Mqe(wayPointId);
				if (!_0024EVB(wayPointNode, out _1))
				{
					return false;
				}
			}
			break;
		}
		case ConditionType.ConditionType_CampDialog:
			_0024sKb._0024hLD(0, _1.P1, -1);
			break;
		case ConditionType.ConditionType_Rift:
			if (!_0024fUB(out _1, _1.P1))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private bool _0024EVB(WayPointNode _1, out int _1, bool _1 = true)
	{
		_0024gQB("CompleteWayPointEvent Start");
		while (_1 != null)
		{
			_0024gQB(_1.WayPointId.ToString());
			int _2 = 0;
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1.WayPointId);
			if (configDataWayPointInfo.Events.Count > 0)
			{
				int iD = configDataWayPointInfo.Events.get_Item(0).ID;
				if (_0024RKb._0024dWD(iD))
				{
					_1 = _1.NextNode;
					continue;
				}
				if (!_0024DVB(_1.WayPointId, iD, out _1))
				{
					return false;
				}
				if (!_1 && _1.NextNode == null)
				{
					break;
				}
				if (!_0024RKb._0024dWD(iD) && !_0024RKb._0024SDD(_1.WayPointId, iD, 0, out _1, m_itemOutputs, out _2))
				{
					return false;
				}
			}
			_1 = _1.NextNode;
		}
		int num = _0024qKb._0024YiD();
		if (num < 0)
		{
			_0024qKb._0024BjD(-num, GameFunctionType.GameFunctionType_GM);
		}
		_0024gQB("CompleteWayPointEvent End");
		_1 = 0;
		return true;
	}

	private bool _0024fVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		foreach (BagItem item in _0024TKb._0024KhD<BagItem>(ItemType.ItemType_EnchantmentScroll, num2))
		{
			if (_0024TKb._0024aHD(item.InstanceId) <= 0 && m_compCharacterBase._0024yMD(num, item.InstanceId, _1: false, out _1))
			{
				return true;
			}
		}
		_1 = 3502;
		return false;
	}

	protected bool _0024FVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_1 = 0;
		_0024zKb._0024mKe(result);
		return true;
	}

	protected virtual bool _0024rvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024svD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024SvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024gVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 == 0)
		{
			foreach (IStaticActor item in m_compCharacterBase._0024QmD())
			{
				_0024GVB(item, result);
			}
		}
		else
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(result2);
			_0024GVB(staticActor, result);
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024tvD(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024GVB(IStaticActor _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		SoulItemInfo[] array = _1._0024riC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo == null || soulItemInfo.Level >= _1)
			{
				continue;
			}
			int num = 50;
			while (num > 0 && soulItemInfo.Level < _1)
			{
				num--;
				ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
				if (configDataSoulLevelInfo == null || configDataSoulLevelInfo.Exp == 0)
				{
					break;
				}
				_0024TKb._0024tHD(soulItemInfo.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
	}

	protected virtual bool _0024TvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024hVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024XKb._0024ple(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024uvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024HVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		return _0024Flb._0024MPe(result, out _1);
	}

	private bool _0024iVB(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(result);
		if (configDataUnrealSeaLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			_1 = 3101;
			return false;
		}
		configDataBattleSceneInfo.BattleAchievementIds?.ForEach((int num) =>
		{
			m_compBattleBase._0024xJd(num);
		});
		_1 = 0;
		return true;
	}

	private bool _0024IVB(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		foreach (SoulItemInfo item in _0024TKb._0024lhD<SoulItemInfo>())
		{
			if (item == null || item.Level >= result)
			{
				continue;
			}
			int num = 50;
			while (num > 0 && item.Level < result)
			{
				num--;
				ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(item.Level);
				if (configDataSoulLevelInfo == null || configDataSoulLevelInfo.Exp == 0)
				{
					break;
				}
				_0024TKb._0024tHD(item.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024UvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024vvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024jVB(out int _1)
	{
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_0024ZKb._0024yHe(num, (num2 != int.MinValue) ? num2 : 0);
		_1 = 0;
		return true;
	}

	protected bool _0024JVB(out int _1)
	{
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_0024ZKb._0024YHe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024kVB(out int _1)
	{
		int num = _0024hxB(0);
		_0024ZKb._0024zHe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024KVB(out int _1)
	{
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_0024ZKb._0024ZHe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024lVB(out int _1)
	{
		int num = _0024hxB(0);
		_0024ZKb._0024aie(num);
		_1 = 0;
		return true;
	}

	protected bool _0024LVB(out int _1)
	{
		int num = _0024hxB(0);
		_0024ZKb._0024Aie(num);
		_1 = 0;
		return true;
	}

	protected bool _0024mVB(out int _1)
	{
		int num = _0024hxB(0);
		_0024ZKb._0024bie(num);
		_1 = 0;
		return true;
	}

	protected bool _0024MVB(out int _1)
	{
		_0024blb._0024xND();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024VvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024nVB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Blb._0024QKD(configDataBuddhaAffixLevelInfo.BuddhaId, num);
		_1 = 0;
		return true;
	}

	protected bool _0024NVB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Blb._0024MKD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024oVB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Blb._0024nKD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024OVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return _0024clb._0024tZD(num, num2);
	}

	private bool _0024pVB(out int _1)
	{
		_1 = 0;
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024clb._0024AFD();
		if (peakArenaPlayerInfo != null)
		{
			_0024gQB("GM peakarenaplayerinfoprint: {0}", peakArenaPlayerInfo.ToString());
		}
		else
		{
			_0024gQB("GM peakarenaplayerinfoprint, playerInfo is null");
		}
		return true;
	}

	protected bool _0024PVB(out int _1)
	{
		_0024IxB("GamePlayerCompGMCmdBase::ResetShilipoGameData");
		_0024Clb._0024TMe(0);
		_0024Clb._0024SMe(1);
		_0024Clb._0024tMe(0);
		_0024Clb._0024uMe(0);
		_1 = 0;
		return true;
	}

	protected bool _0024qVB(out int _1)
	{
		_0024IxB("GamePlayerCompGMCmdBase::ResetShilipoGameCount");
		_0024Clb._0024TMe(0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024wvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024QVB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024EoD(num);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		int num2 = _0024hxB(1);
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(num2);
		if (configDataClimbTowerTreasureCardInfo == null)
		{
			_1 = 10004;
			return false;
		}
		if (!climbTowerGame.CanGetTreasureCard(configDataClimbTowerTreasureCardInfo, out _1))
		{
			return false;
		}
		climbTowerGame.AddGameTreasureCard(num2);
		_1 = 0;
		return true;
	}

	protected bool _0024rVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024EoD(result);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		climbTowerGame.AddGameCurrencyCount((CurrencyType)result2, result3);
		return true;
	}

	protected bool _0024RVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024EoD(result);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(result2) == null)
		{
			_1 = -33;
			return false;
		}
		IEnumerable<ClimbTowerWayPointInitInfo> nextFloorWayPointInitInfos = climbTowerGame.GetNextFloorWayPointInitInfos();
		if (nextFloorWayPointInitInfos.Count() == 0)
		{
			_1 = -33;
			return false;
		}
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = nextFloorWayPointInitInfos.First();
		if (!climbTowerGame.SetClimbTowerWayPointInitEvent(climbTowerWayPointInitInfo.WayPointId, result2))
		{
			_1 = 10004;
			return false;
		}
		return true;
	}

	private bool _0024sVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 < 0 || result <= 0)
		{
			_1 = 4002;
			return false;
		}
		m_compClimbTowerBase._0024PoD(result, result2);
		return true;
	}

	protected bool _0024SVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		if (result2 < 0 || result <= 0 || result3 <= 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024qoD(result, result2, result3, out _1);
	}

	protected bool _0024tVB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024QoD(result, result2, out _1);
	}

	protected bool _0024TVB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (result < 0)
		{
			_1 = 4002;
			return false;
		}
		m_compClimbTowerBase._0024roD(result);
		_1 = 0;
		return true;
	}

	protected bool _0024uVB(out int _1)
	{
		m_compClimbTowerBase._0024RoD();
		_1 = 0;
		return true;
	}

	protected bool _0024UVB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 < 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024soD(result, result2, out _1);
	}

	protected bool _0024vVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		_0024gQB("GM SetStarCrystalSlot charId:{0} slotId:{1} starCrystalId:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		_0024gQB(staticActor._0024Vmd().ToString());
		if (!staticActor._0024Ymd(result2, result3, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024VVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		_0024gQB("GM SetStarCrystalSparkle charId:{0} slotType:{1} val:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		_0024gQB(staticActor._0024Vmd().ToString());
		if (!staticActor._0024xmd(result2, result3, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024wVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		List<int> list = new List<int>();
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		_0024gQB("GM SetStarCrystalSlotRecommend charId:{0} recommend:{1}", result, result2);
		if (result != 0)
		{
			list.Add(result);
		}
		else
		{
			foreach (IStaticActor item in m_compCharacterBase._0024QmD())
			{
				list.Add(item._0024MIC());
			}
		}
		foreach (int item2 in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item2);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			foreach (int item3 in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(staticActor._0024MIC()))
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item3);
				switch (result2)
				{
				case 1:
					if (staticActor._0024Ymd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend1, out _1))
					{
					}
					break;
				case 2:
					staticActor._0024Ymd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend2, out _1);
					break;
				}
			}
			staticActor._0024zld();
			_0024gQB("charId:{0} ", item2);
			_0024gQB(staticActor._0024Vmd().ToString());
		}
		return true;
	}

	protected bool _0024WVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024gQB("GM StarCrystalTestRandom1 count:{0}", result);
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<int, ConfigDataStarCrystalCondense> allConfigDataStarCrystalCondense = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense();
		stringBuilder.Append(" 测试方式1:每种品质得材料，都随机 count 次:");
		stringBuilder.AppendLine();
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item in allConfigDataStarCrystalCondense)
		{
			stringBuilder.Append(" id:");
			stringBuilder.Append(item.Value.ID);
			stringBuilder.Append(" SlotType:");
			stringBuilder.Append(item.Value.SlotType);
			stringBuilder.Append(" ConsumeItemID:");
			stringBuilder.Append(item.Value.ConsumeItemID);
			stringBuilder.Append(" SparkleAdd:");
			stringBuilder.Append(item.Value.SparkleAdd);
			stringBuilder.Append("品质:");
			string value = "";
			if (item.Value.SparkleAdd == 10)
			{
				value = "卓";
			}
			else if (item.Value.SparkleAdd == 30)
			{
				value = "极";
			}
			else if (item.Value.SparkleAdd == 40)
			{
				value = "绝";
			}
			stringBuilder.Append(value);
			stringBuilder.Append(" (starCrystalId,level):");
			for (int i = 0; i < result; i++)
			{
				Dictionary<int, int> weightDict = new Dictionary<int, int>();
				item.Value.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
				{
					weightDict.set_Item(starCrystalWeight.StarCrystalID, starCrystalWeight.Weight);
				});
				int randomBumberByAccumulateWeight = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(weightDict);
				ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(randomBumberByAccumulateWeight);
				stringBuilder.Append("(");
				stringBuilder.Append(randomBumberByAccumulateWeight);
				stringBuilder.Append(",");
				stringBuilder.Append(configDataStarCrystalInfo.Level);
				stringBuilder.Append(")");
				stringBuilder.Append(",");
			}
			stringBuilder.AppendLine();
		}
		_0024gQB(stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("  测试方式2: 6次卓1次绝，执行 count 次:");
		stringBuilder.AppendLine();
		for (int num = 0; num < result; num++)
		{
			int num2 = 0;
			int num3 = 0;
			foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item2 in allConfigDataStarCrystalCondense)
			{
				if (item2.Value.SparkleAdd == 10)
				{
					if (num2 >= 6)
					{
						break;
					}
					num2++;
					stringBuilder.Append(" id:");
					stringBuilder.Append(item2.Value.ID);
					stringBuilder.Append(" SlotType:");
					stringBuilder.Append(item2.Value.SlotType);
					stringBuilder.Append(" ConsumeItemID:");
					stringBuilder.Append(item2.Value.ConsumeItemID);
					stringBuilder.Append(" SparkleAdd:");
					stringBuilder.Append(item2.Value.SparkleAdd);
					stringBuilder.Append("品质:");
					string value2 = "";
					if (item2.Value.SparkleAdd == 10)
					{
						value2 = "卓";
					}
					else if (item2.Value.SparkleAdd == 30)
					{
						value2 = "极";
					}
					else if (item2.Value.SparkleAdd == 40)
					{
						value2 = "绝";
					}
					stringBuilder.Append(value2);
					stringBuilder.Append(" (starCrystalId,level):");
					Dictionary<int, int> weightDict2 = new Dictionary<int, int>();
					item2.Value.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
					{
						weightDict2.set_Item(starCrystalWeight.StarCrystalID, starCrystalWeight.Weight);
					});
					int randomBumberByAccumulateWeight2 = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(weightDict2);
					ConfigDataStarCrystalInfo configDataStarCrystalInfo2 = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(randomBumberByAccumulateWeight2);
					stringBuilder.Append("(");
					stringBuilder.Append(randomBumberByAccumulateWeight2);
					stringBuilder.Append(",");
					stringBuilder.Append(configDataStarCrystalInfo2.Level);
					stringBuilder.Append(")");
					stringBuilder.Append(",");
					stringBuilder.AppendLine();
				}
			}
			foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item3 in allConfigDataStarCrystalCondense)
			{
				if (item3.Value.SparkleAdd == 40)
				{
					if (num3 >= 1)
					{
						break;
					}
					num3++;
					stringBuilder.Append(" id:");
					stringBuilder.Append(item3.Value.ID);
					stringBuilder.Append(" SlotType:");
					stringBuilder.Append(item3.Value.SlotType);
					stringBuilder.Append(" ConsumeItemID:");
					stringBuilder.Append(item3.Value.ConsumeItemID);
					stringBuilder.Append(" SparkleAdd:");
					stringBuilder.Append(item3.Value.SparkleAdd);
					stringBuilder.Append("品质:");
					string value3 = "";
					if (item3.Value.SparkleAdd == 10)
					{
						value3 = "卓";
					}
					else if (item3.Value.SparkleAdd == 30)
					{
						value3 = "极";
					}
					else if (item3.Value.SparkleAdd == 40)
					{
						value3 = "绝";
					}
					stringBuilder.Append(value3);
					stringBuilder.Append(" (starCrystalId,level):");
					Dictionary<int, int> weightDict3 = new Dictionary<int, int>();
					item3.Value.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
					{
						weightDict3.set_Item(starCrystalWeight.StarCrystalID, starCrystalWeight.Weight);
					});
					int randomBumberByAccumulateWeight3 = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(weightDict3);
					ConfigDataStarCrystalInfo configDataStarCrystalInfo3 = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(randomBumberByAccumulateWeight3);
					stringBuilder.Append("(");
					stringBuilder.Append(randomBumberByAccumulateWeight3);
					stringBuilder.Append(",");
					stringBuilder.Append(configDataStarCrystalInfo3.Level);
					stringBuilder.Append(")");
					stringBuilder.Append(",");
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.Append("============");
			stringBuilder.AppendLine();
		}
		_0024gQB(stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("测试方式3: 9次卓(全level<=3为低，level>=4为高)1次绝(level<=9为低,level>=10为高)，执行 count 次. 看是否必然 9次卓(全level<=3)时,1次绝(level>=10)");
		stringBuilder.AppendLine();
		for (int num4 = 0; num4 < result; num4++)
		{
			int num5 = 0;
			Queue<int> queue = new Queue<int>();
			Queue<string> queue2 = new Queue<string>();
			while (queue.Count < 9 || queue.Contains(4) || queue.Contains(5) || queue.Contains(6))
			{
				foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item4 in allConfigDataStarCrystalCondense)
				{
					if (item4.Value.SparkleAdd == 10)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append(" id:");
						stringBuilder2.Append(item4.Value.ID);
						stringBuilder2.Append(" SlotType:");
						stringBuilder2.Append(item4.Value.SlotType);
						stringBuilder2.Append(" ConsumeItemID:");
						stringBuilder2.Append(item4.Value.ConsumeItemID);
						stringBuilder2.Append(" SparkleAdd:");
						stringBuilder2.Append(item4.Value.SparkleAdd);
						stringBuilder2.Append("品质:");
						string value4 = "";
						if (item4.Value.SparkleAdd == 10)
						{
							value4 = "卓";
						}
						else if (item4.Value.SparkleAdd == 30)
						{
							value4 = "极";
						}
						else if (item4.Value.SparkleAdd == 40)
						{
							value4 = "绝";
						}
						stringBuilder2.Append(value4);
						stringBuilder2.Append(" (starCrystalId,level):");
						Dictionary<int, int> weightDict4 = new Dictionary<int, int>();
						item4.Value.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
						{
							weightDict4.set_Item(starCrystalWeight.StarCrystalID, starCrystalWeight.Weight);
						});
						int randomBumberByAccumulateWeight4 = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(weightDict4);
						ConfigDataStarCrystalInfo configDataStarCrystalInfo4 = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(randomBumberByAccumulateWeight4);
						stringBuilder2.Append("(");
						stringBuilder2.Append(randomBumberByAccumulateWeight4);
						stringBuilder2.Append(",");
						stringBuilder2.Append(configDataStarCrystalInfo4.Level);
						stringBuilder2.Append(")");
						stringBuilder2.Append(",");
						stringBuilder2.AppendLine();
						queue.Enqueue(configDataStarCrystalInfo4.Level);
						queue2.Enqueue(stringBuilder2.ToString());
						if (queue.Count == 10)
						{
							queue.Dequeue();
							queue2.Dequeue();
						}
						num5++;
					}
				}
			}
			stringBuilder.Append(" 为了让卓9连低需要凝集多少次:");
			stringBuilder.Append(num5);
			stringBuilder.AppendLine();
			stringBuilder.Append(" 卓9连低具体信息:");
			stringBuilder.AppendLine();
			foreach (string item5 in queue2)
			{
				stringBuilder.Append(item5);
				stringBuilder.AppendLine();
			}
			stringBuilder.Append(" 下次绝1次结果:");
			stringBuilder.AppendLine();
			int num6 = 0;
			foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item6 in allConfigDataStarCrystalCondense)
			{
				if (item6.Value.SparkleAdd == 40)
				{
					if (num6 >= 1)
					{
						break;
					}
					num6++;
					stringBuilder.Append(" id:");
					stringBuilder.Append(item6.Value.ID);
					stringBuilder.Append(" SlotType:");
					stringBuilder.Append(item6.Value.SlotType);
					stringBuilder.Append(" ConsumeItemID:");
					stringBuilder.Append(item6.Value.ConsumeItemID);
					stringBuilder.Append(" SparkleAdd:");
					stringBuilder.Append(item6.Value.SparkleAdd);
					stringBuilder.Append("品质:");
					string value5 = "";
					if (item6.Value.SparkleAdd == 10)
					{
						value5 = "卓";
					}
					else if (item6.Value.SparkleAdd == 30)
					{
						value5 = "极";
					}
					else if (item6.Value.SparkleAdd == 40)
					{
						value5 = "绝";
					}
					stringBuilder.Append(value5);
					stringBuilder.Append(" (starCrystalId,level):");
					Dictionary<int, int> weightDict5 = new Dictionary<int, int>();
					item6.Value.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
					{
						weightDict5.set_Item(starCrystalWeight.StarCrystalID, starCrystalWeight.Weight);
					});
					int randomBumberByAccumulateWeight5 = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(weightDict5);
					ConfigDataStarCrystalInfo configDataStarCrystalInfo5 = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(randomBumberByAccumulateWeight5);
					stringBuilder.Append("(");
					stringBuilder.Append(randomBumberByAccumulateWeight5);
					stringBuilder.Append(",");
					stringBuilder.Append(configDataStarCrystalInfo5.Level);
					stringBuilder.Append(")");
					stringBuilder.Append(",");
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.Append("============");
			stringBuilder.AppendLine();
		}
		_0024gQB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024xVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024gQB("GM StarCrystalTestRandom2 count:{0}", result);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, ConfigDataStarCrystalInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalInfo())
		{
			stringBuilder.Append(" id:");
			stringBuilder.Append(item.Value.ID);
			stringBuilder.Append(" levelUp:");
			for (int i = 0; i < result; i++)
			{
				Dictionary<int, int> levelupWeightDict = new Dictionary<int, int>();
				item.Value.SparkleRandomLevelUp.ForEach((LevelUpWeight levelUpWeight) =>
				{
					levelupWeightDict.set_Item(levelUpWeight.LevelUpValue, levelUpWeight.Weight);
				});
				int randomBumberByAccumulateWeight = _0024qKb._0024WID().GetRandomBumberByAccumulateWeight(levelupWeightDict);
				stringBuilder.Append(randomBumberByAccumulateWeight);
				stringBuilder.Append(",");
			}
			stringBuilder.AppendLine();
		}
		_0024gQB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024XVB(out int _1)
	{
		_1 = 0;
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		if (m_paramList.Count < 4)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out result3))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(3), out result4))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		staticActor._0024Zld((DivineWeaponEnhanceGroupType)result2, result3 - 1, result4);
		return true;
	}

	protected bool _0024yVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		staticActor._0024aLd();
		return true;
	}

	protected bool _0024YVB(out int _1)
	{
		_1 = 0;
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024tMD(result, result2);
		return true;
	}

	protected virtual bool _0024WvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024xvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024XvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024yvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024YvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024zVB(out int _1)
	{
		_1 = 0;
		_0024qKb._0024FJD();
		return true;
	}

	protected bool _0024ZVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024XKb._0024axD(result);
		if (cardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!cardPoolInfo._0024pKb())
		{
			_1 = 3615;
			return false;
		}
		cardPoolInfo._0024SKb();
		return true;
	}

	protected virtual bool _0024zvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024awB(out int _1)
	{
		_1 = 0;
		_0024Dlb._0024MuD();
		return true;
	}

	protected virtual bool _0024ZvD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024aVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024AVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024bVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024BVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024AwB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024dlb._0024RJe(result);
		_1 = 0;
		return true;
	}

	private bool _0024bwB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		_0024Dlb._0024zuD(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024cVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024CVD(out int _1)
	{
		_0024dlb._0024SJe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024dVD(out int _1)
	{
		_0024dlb._0024sJe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024DVD(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024eVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024EVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024fVD(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (result > 100)
		{
			result = 100;
		}
		if (result < 0)
		{
			result = 0;
		}
		_0024TKb._0024oHD(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024FVD(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (result > 100)
		{
			result = 100;
		}
		if (result < 0)
		{
			result = 0;
		}
		_0024dlb._0024tJe(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024gVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024GVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024hVD(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024Lge(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024HVD(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024mge(result, result2 != 0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024iVD(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024nge(result, result2 != 0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024IVD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024jVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024JVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024BwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result) || result < 0)
		{
			_1 = 4002;
			return false;
		}
		ConfigDataAbysslChallengeRankInfo configDataAbysslChallengeRankInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(result);
		if (configDataAbysslChallengeRankInfo == null)
		{
			_1 = 4002;
			return false;
		}
		ConfigDataAbysslChallengeInfo.Default.CurRankIndex = result;
		ConfigDataAbysslChallengeInfo.Default.RankConfig = configDataAbysslChallengeRankInfo;
		m_compAbysslChallengeBase._0024UFD();
		return true;
	}

	protected bool _0024cwB(string _1, out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count == 2)
		{
			if (!int.TryParse(m_paramList.get_Item(1), out result2))
			{
				_1 = 4002;
				return false;
			}
			if (result2 < 0)
			{
				_1 = 4002;
				return false;
			}
		}
		_0024elb._0024kge(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024kVD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024KVD(string _1, out int _1)
	{
		bool flag = true;
		int result = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result2))
		{
			_1 = 4002;
			return false;
		}
		flag = result2 == 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result))
		{
			_1 = 4002;
			return false;
		}
		PlantHomeBuilding plantHomeBuilding = _0024elb._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (flag)
		{
			_0024elb._0024Zbe(plantHomeBuilding.GetId(), result);
		}
		else
		{
			_0024elb._0024ABe(plantHomeBuilding.GetId(), result);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024CwB(string _1, out int _1)
	{
		int result = 0;
		int result2 = 1;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024Rge(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024dwB(string _1, out int _1)
	{
		int result = 0;
		int result2 = 1;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024sge(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024DwB(out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024Sge(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024ewB(out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024tge(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024lVD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024EwB(out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024Tge(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024fwB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024elb._0024Kge(result);
		_1 = 0;
		return true;
	}

	protected bool _0024FwB(out int _1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		try
		{
			_0024elb._0024Nbe(result, result2, _1: false);
		}
		catch (Exception)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024gwB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024Elb._0024RiD(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024LVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024GwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024tKd(result2, result3, out _1);
	}

	protected bool _0024hwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024ald(result2, result3, out _1);
	}

	protected bool _0024HwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (IStaticActor item in m_compCharacterBase._0024QmD())
			{
				if (!_0024JUB(item._0024MIC(), InnerPowerBranch.InnerPowerBranch_Main, 60, out _1))
				{
					return false;
				}
				if (!_0024JUB(item._0024MIC(), InnerPowerBranch.InnerPowerBranch_Support1, 60, out _1))
				{
					return false;
				}
				if (!_0024JUB(item._0024MIC(), InnerPowerBranch.InnerPowerBranch_Support2, 60, out _1))
				{
					return false;
				}
			}
		}
		m_compCharacterBase._0024jnD(result, result2);
		return true;
	}

	protected bool _0024iwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 4)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(3), out var result4))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024JnD(result, result2, result3, result4);
		return true;
	}

	protected bool _0024IwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024knD(result, result2, result3);
		return true;
	}

	protected bool _0024jwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024KnD(result);
		return true;
	}

	protected virtual bool _0024mVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024TOD(result);
		return true;
	}

	protected virtual bool _0024MVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024tOD(result);
		return true;
	}

	protected virtual bool _0024nVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024uOD(result);
		return true;
	}

	protected virtual bool _0024NVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024UOD(result);
		return true;
	}

	protected virtual bool _0024oVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024vOD(result);
		return true;
	}

	protected virtual bool _0024OVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024VOD(result);
		return true;
	}

	protected virtual bool _0024pVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !Enum.IsDefined(typeof(CliqueChallengeMode), result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2) || !Enum.IsDefined(typeof(CliqueChallengeCliqueType), result2))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024wOD((CliqueChallengeMode)result, (CliqueChallengeCliqueType)result2, result3);
		return true;
	}

	protected virtual bool _0024PVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024flb._0024WOD(result);
		return true;
	}

	protected virtual bool _0024qVD(out int _1)
	{
		_0024qKb._0024XjD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024QVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		return m_compAbysslChallengeBase._0024uFD(result, result2, out _1);
	}

	protected bool _0024JwB(out int _1)
	{
		_1 = 0;
		List<int> list = new List<int>();
		if (m_paramList.Count == 1 && m_paramList.get_Item(0) != null)
		{
			string[] array = m_paramList.get_Item(0).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result) && result > 0)
				{
					list.AddUnique(result);
				}
			}
		}
		return m_compAbysslChallengeBase._0024vFD(list, out _1);
	}

	protected bool _0024kwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		return m_compAbysslChallengeBase._0024VFD(result, out _1);
	}

	private bool _0024KwB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		return _0024VKb._0024cHe(num, out _1);
	}

	private bool _0024lwB(out int _1)
	{
		return _0024VKb._0024CHe(out _1);
	}

	private bool _0024LwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = TianDiJourneyMilestoneItemGenHelper._0024SMb(m_paramList.ToArray());
		m_compTianDiJourneyBase._0024vpe(tianDiJourneyMilestoneItem);
		_1 = 0;
		return true;
	}

	private bool _0024mwB(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024rVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024sVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024SVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024tVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024TVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024uVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024MwB(out int _1)
	{
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024joe();
		_1 = 0;
		return true;
	}

	protected bool _0024nwB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024Joe(_0024hxB(0));
		_1 = 0;
		return true;
	}

	protected virtual bool _0024UVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024NwB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024koe(_0024hxB(0));
		_1 = 0;
		return true;
	}

	protected bool _0024owB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hxB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		int num3 = _0024hxB(2);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(num3) == null)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024Koe(new Grid2D(num, num2), num3);
		_1 = 0;
		return true;
	}

	protected bool _0024OwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hxB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024loe(new Grid2D(num, num2));
		_1 = 0;
		return true;
	}

	protected bool _0024pwB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024Loe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024PwB(out int _1)
	{
		m_compTearlessGateBase._0024moe();
		_1 = 0;
		return true;
	}

	protected bool _0024qwB(out int _1)
	{
		m_compTearlessGateBase._0024Moe();
		_1 = 0;
		return true;
	}

	protected bool _0024QwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hxB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024noe(num, num2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024vVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024rwB(out int _1)
	{
		if (m_paramList.Count == 0)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		_1 = 0;
		if (num > 0)
		{
			num = Math.Max(2, num);
			_0024qKb._0024VjD(_0024qKb._0024NTd(), num);
		}
		else
		{
			_0024qKb._0024VjD(DateTime.MinValue, 0);
		}
		return true;
	}

	private bool _0024RwB(out int _1)
	{
		m_compDunHuangMuralBase._0024NQD();
		m_compDunHuangMuralBase._0024oQD();
		_1 = 0;
		return true;
	}

	private bool _0024swB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024zMe(result, result2);
		return true;
	}

	private bool _0024SwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 <= 0)
		{
			_1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024ZMe(result, result2);
		return true;
	}

	private bool _0024twB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024ane(result);
		return true;
	}

	private bool _0024TwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compWuDaoCupBase._0024rqe(result);
		return true;
	}

	private bool _0024uwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compWuDaoCupBase._0024Rqe(result, result2);
		return true;
	}

	private bool _0024UwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_0024VKb._0024bHe(num, num2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024VVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024wVD(out int _1)
	{
		_1 = 0;
		_0024gQB("[fabao]-----fabao handbooks----begin--");
		foreach (FaBaoLinbaoHandBookInfo item in m_compFaBaoBase._0024BSD())
		{
			_0024gQB("[fabao] handbookId:{0} linbaoId:{1}", item.LinbaoHandBookId, item.LinbaoId);
		}
		_0024gQB("[fabao]-----fabao handbooks----end--");
		return true;
	}

	protected virtual bool _0024fxd(out int _1)
	{
		_1 = 0;
		_0024gQB("[fabao]-----fabao carry----begin--");
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_compFaBaoBase._0024oSD();
		if (configDataFaBaoCarry != null)
		{
			foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
			{
				bool flag = m_compFaBaoBase._0024DSD(carrySlot.SlotId);
				int num = m_compFaBaoBase._0024eSD(carrySlot.SlotId);
				_0024gQB("[fabao] carry slotId:{0} isUnlock:{1} fabaoId:{2}", carrySlot.SlotId, flag, num);
			}
		}
		_0024gQB("[fabao]-----fabao carry----end--");
		return true;
	}

	protected virtual bool _0024WVD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024xVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		IFaBaoActor faBaoActor = m_compFaBaoBase._0024WsD(num);
		if (faBaoActor == null)
		{
			return true;
		}
		faBaoActor._0024aPd();
		return true;
	}

	protected bool _0024vwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFaBaoBase._0024OSD(num, num2);
		return true;
	}

	protected bool _0024VwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (num2 < 1)
		{
			num2 = 1;
		}
		m_compFaBaoBase._0024pSD(num, num2);
		return true;
	}

	protected virtual bool _0024XVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		m_compFaBaoBase._0024iSD(num);
		return true;
	}

	protected virtual bool _0024yVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFaBaoBase._0024ISD(num, num2);
		return true;
	}

	protected virtual bool _0024YVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		m_compFaBaoBase._0024jSD(num);
		return true;
	}

	protected virtual bool _0024zVD(out int _1)
	{
		_1 = 0;
		m_compFaBaoBase._0024JSD();
		return true;
	}

	protected virtual bool _0024ZVD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFaBaoBase._0024kSD(num, num2);
		return true;
	}

	protected virtual bool _0024awD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFaBaoBase._0024KSD(num, num2);
		return true;
	}

	protected virtual bool _0024AwD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		int num3 = _0024hxB(2);
		m_compFaBaoBase._0024lSD(num, num2, num3);
		return true;
	}

	protected virtual bool _0024bwD(out int _1)
	{
		_1 = 0;
		_0024gQB("[fabao]-----fabao enchants----begin--");
		foreach (KeyValuePair<int, IFaBaoActor> item in m_compFaBaoBase._0024dSD())
		{
			_0024gQB("[fabao] enchant characterId:{0} fabaoId:{1}", item.Key, item.Value._0024RNC());
		}
		_0024gQB("[fabao]-----fabao enchants----end--");
		return true;
	}

	protected virtual bool _0024BwD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		int num3 = _0024hxB(2);
		m_compFaBaoBase._0024LSD(num, num2, num3);
		return true;
	}

	protected virtual bool _0024cwD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFaBaoBase._0024iwd(num, num2);
		return true;
	}

	protected virtual bool _0024CwD(out int _1)
	{
		_1 = 0;
		return false;
	}

	protected bool _0024wwB(out int _1)
	{
		_1 = 0;
		m_compFaBaoBase._0024mSD();
		return true;
	}

	private bool _0024WwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024rre(num, num2, out _1);
	}

	private bool _0024xwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024Rre(num, num2, out _1);
	}

	private bool _0024XwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024sre(num, num2, out _1);
	}

	private bool _0024ywB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024Sre(num, num2, out _1);
	}

	private bool _0024YwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024tre(num, num2, out _1);
	}

	private bool _0024zwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024Tre(num, num2, out _1);
	}

	private bool _0024ZwB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		int num3 = _0024hxB(2);
		if (!m_compYunShanBase._0024qre(num, num2, out _1))
		{
			return false;
		}
		m_compYunShanBase._0024Qre(num, num2, num3);
		return true;
	}

	private bool _0024aWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compYunShanBase._0024ure(num, num2, out _1);
	}

	private bool _0024AWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compYunShanBase._0024Ure(num, out _1);
	}

	protected virtual bool _0024dwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024DwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024ewD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024Fxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024EwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024fwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024FwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024gwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024GwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024hwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024HwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024iwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024IwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024jwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024JwD(out int _1)
	{
		_1 = 0;
		int result;
		if (m_paramList.Count != 0)
		{
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				_1 = 4002;
				return false;
			}
		}
		else
		{
			result = 1;
		}
		m_compSelfBuildSectBase._0024CLe(result);
		return true;
	}

	protected bool _0024bWB(out int _1)
	{
		_1 = 0;
		m_compSelfBuildSectBase._0024dLe();
		return true;
	}

	private bool _0024BWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		m_compSelfBuildSectBase._0024ALe(num);
		_1 = 0;
		return true;
	}

	private bool _0024cWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compSelfBuildSectBase._0024bLe(num, num2, out _1);
	}

	private bool _0024CWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		num = configDataConfigableConstInt - num;
		if (num >= configDataConfigableConstInt)
		{
			_1 = 4002;
			return false;
		}
		return m_compSelfBuildSectBase._0024BLe(num, out _1);
	}

	protected virtual bool _0024gxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024dWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		SBSectOrganSurgeryState sBSectOrganSurgeryState = (SBSectOrganSurgeryState)_0024hxB(1);
		m_compSelfBuildSectBase._0024ILe(num, sBSectOrganSurgeryState);
		_1 = 0;
		return true;
	}

	protected bool _0024DWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compSelfBuildSectBase._0024jLe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024eWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		m_compSelfBuildSectBase._0024DLe(num);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024Gxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024EWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024Tne(num, out _1);
	}

	protected bool _0024fWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		bool flag = _0024hxB(1) == 1;
		return m_compSouShenBase._0024une(num, flag, out _1);
	}

	protected bool _0024FWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024Une(num, out _1);
	}

	protected bool _0024gWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024vne(num, out _1);
	}

	protected bool _0024GWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (num2 == 0 || num < 0 || (num == 0 && num2 <= 0))
		{
			_1 = 4002;
			return false;
		}
		return m_compSouShenBase._0024Vne(num, num2, out _1);
	}

	protected virtual bool _0024hxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024hWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024wne(num, out _1);
	}

	protected bool _0024HWB(out int _1)
	{
		_1 = 0;
		m_compSouShenBase._0024Wne();
		return true;
	}

	protected bool _0024iWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024xne(num, out _1);
	}

	protected bool _0024IWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
		if (configDataSouShenCardInfo == null)
		{
			_1 = 13811;
			return false;
		}
		configDataSouShenCardInfo.IsDisabled = false;
		return true;
	}

	protected bool _0024jWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return m_compSouShenBase._0024Xne(num, out _1);
	}

	protected virtual bool _0024kwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024KwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024JWB(out int _1)
	{
		m_compAppointBase._0024xgD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024lwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024LwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024mwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024kWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2 && m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			_1 = 3101;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		if (result2 != 0 && ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(result2) == null)
		{
			_1 = 3101;
			return false;
		}
		int result3 = 0;
		if (m_paramList.Count > 2)
		{
			if (!int.TryParse(m_paramList.get_Item(2), out result3))
			{
				_1 = 4002;
				return false;
			}
			if (m_compCharacterBase._0024qmD(result) == null)
			{
				_1 = 3200;
				return false;
			}
		}
		if (result2 == 0)
		{
			int num = staticActor._0024oIC();
			m_compCharacterBase._0024nnD(result, num);
		}
		else
		{
			if (m_compCharacterBase._0024onD(result2) == null)
			{
				_1 = 14704;
				return false;
			}
			if (!m_compCharacterBase._0024LnD(result, result2, result3, out _1))
			{
				return false;
			}
			m_compCharacterBase._0024MnD(result, result2, result3);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024KWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!m_compAbyssReappearBase._0024FFD(result, out _1))
		{
			return false;
		}
		m_compAbyssReappearBase._0024gFD(result);
		return true;
	}

	protected bool _0024lWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compAbyssReappearBase._0024GFD(result);
		return true;
	}

	protected virtual bool _0024MwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024LWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		return _0024dlb._0024dJe(num, out _1);
	}

	private bool _0024mWB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		DateTime dateTime;
		try
		{
			dateTime = DateTime.Parse(m_paramList.get_Item(0));
		}
		catch (Exception)
		{
			_1 = 4013;
			return false;
		}
		_0024elb._0024lge(dateTime);
		_1 = 0;
		return true;
	}

	private bool _0024MWB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(result) == null)
		{
			_1 = -111;
			return false;
		}
		m_compRiftReviewBase._0024ZKe(result);
		_1 = 0;
		return true;
	}

	private bool _0024nWB(out int _1)
	{
		m_compEightDiagramBase._0024qQD();
		_1 = 0;
		return true;
	}

	private bool _0024NWB(out int _1)
	{
		m_compFengShenBase._0024qtD();
		_1 = 0;
		return true;
	}

	private bool _0024oWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num <= 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024QtD(num, out _1);
	}

	private bool _0024OWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (num <= 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024rtD(num, out _1);
	}

	private bool _0024pWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return m_compFengShenBase._0024RtD(num, num2, out _1);
	}

	private bool _0024PWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (!Enum.IsDefined(typeof(FengShenTrainingPropertyType), num))
		{
			_1 = 4002;
			return false;
		}
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024stD((FengShenTrainingPropertyType)num, num2, out _1);
	}

	private bool _0024qWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		m_compFengShenBase._0024StD(num);
		_1 = 0;
		return true;
	}

	private bool _0024QWB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hxB(0) == 1;
		int num = _0024hxB(1);
		int num2 = _0024hxB(2);
		m_compFengShenBase._0024ttD(flag, num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024rWB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hxB(0) == 1;
		int num = _0024hxB(1);
		int num2 = _0024hxB(2);
		m_compFengShenBase._0024TtD(flag, num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024RWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hxB(0) == 1;
		int num = _0024hxB(1);
		m_compFengShenBase._0024utD(flag, num);
		_1 = 0;
		return true;
	}

	private bool _0024sWB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		m_compFengShenBase._0024UtD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024SWB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		if (ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(num) == null)
		{
			_1 = 14830;
			return false;
		}
		m_compCloudGalleryBase._0024rpD(num);
		_1 = 0;
		return true;
	}

	private bool _0024tWB(out int _1)
	{
		_0024dlb._0024DJe();
		_1 = 0;
		return true;
	}

	private bool _0024TWB(out int _1)
	{
		m_compCrosswordBase._0024DPD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024nwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024NwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024uWB(out int _1)
	{
		_1 = 0;
		_0024clb._0024Mke();
		return true;
	}

	private bool _0024UWB(out int _1)
	{
		_1 = 0;
		_0024clb._0024nke();
		return true;
	}

	private bool _0024vWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_0024clb._0024Nke(num, num2);
		return true;
	}

	private bool _0024VWB(out int _1)
	{
		_1 = 0;
		_0024clb._0024oke();
		return true;
	}

	private bool _0024wWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 6 && m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		_0024hxB(0);
		if (m_paramList.Count == 6)
		{
			new List<int>
			{
				_0024hxB(1),
				_0024hxB(2),
				_0024hxB(3),
				_0024hxB(4),
				_0024hxB(5)
			};
		}
		else
		{
			new List<int>();
		}
		return true;
	}

	protected virtual bool _0024Ixd(out int _1)
	{
		_1 = 4001;
		return false;
	}

	protected virtual bool _0024owD(out int _1)
	{
		_1 = 4001;
		return false;
	}

	private bool _0024WWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compSixXuanXuBase._0024Qee(result);
		return true;
	}

	private bool _0024xWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compSixXuanXuBase._0024ree(result, result2);
		return true;
	}

	protected virtual bool _0024OwD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024MUD(result);
		return true;
	}

	private bool _0024XWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024nUD(result, result2);
		return true;
	}

	private bool _0024yWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024NUD(result);
		return true;
	}

	private bool _0024YWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024oUD(result, result2);
		return true;
	}

	protected bool _0024zWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compRelicBattleBase._0024Yke(result);
		return true;
	}

	protected virtual bool _0024pwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024ZWB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024CGe(result, result2);
		return true;
	}

	protected bool _0024axB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024dGe(result);
		return true;
	}

	protected bool _0024AxB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024DGe(result, result2);
		return true;
	}

	protected bool _0024bxB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2) || result2 <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			_1 = 4002;
			return false;
		}
		m_compCelebrityStoryBase._0024LLD(result, result2, result3);
		return true;
	}

	protected bool _0024BxB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compCelebrityStoryBase._0024mLD(result);
		return true;
	}

	protected int _0024hxB(int _1)
	{
		if (m_paramList.Count > _1)
		{
			int result = int.MinValue;
			if (int.TryParse(m_paramList.get_Item(_1).Trim(), out result))
			{
				return result;
			}
		}
		return int.MinValue;
	}

	protected ulong _0024HxB(int _1)
	{
		if (m_paramList.Count > _1)
		{
			ulong result = 0uL;
			if (ulong.TryParse(m_paramList.get_Item(_1).Trim(), out result))
			{
				return result;
			}
		}
		return 0uL;
	}

	protected string _0024ixB(int _1)
	{
		if (m_paramList.Count > _1)
		{
			return m_paramList.get_Item(_1).Trim();
		}
		return string.Empty;
	}

	private void _0024IxB(string _1, params object[] _1)
	{
		_1 = $"[GmCmd] {_1}";
		_0024HQB(_1, _1);
	}

	public bool _0024jxB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		_0024uKb._0024WGD(result);
		_1 = 0;
		return true;
	}

	public bool _0024JxB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (m_paramList.Count >= 0)
		{
			int.TryParse(m_paramList.get_Item(0), out result);
		}
		_1 = 0;
		return true;
	}

	public bool _0024kxB(out int _1)
	{
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		return _0024VKb._0024whe(out _1);
	}

	public virtual bool _0024rwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024KxB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		return _0024uKb._0024XGD(num, num2, out _1);
	}

	public bool _0024lxB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024uKb._0024yGD(-result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024swD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024SwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024twD(out int _1)
	{
		if (m_paramList.Count <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int num = _0024qKb._0024iJD() + result;
		if (num < 0)
		{
			num = 0;
		}
		_0024qKb._0024IJD(num);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024TwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024LxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024mQe();
		return true;
	}

	protected bool _0024mxB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		if (!m_compXiyouBase._0024MQe(num, num2, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024MxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024nQe();
		return true;
	}

	protected bool _0024nxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024NQe();
		return true;
	}

	protected virtual bool _0024Hxd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024NxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024oQe();
		return true;
	}

	private bool _0024oxB(out int _1)
	{
		int num = _0024hxB(0);
		_1 = 0;
		m_compXiyouBase._0024OQe(num);
		return true;
	}

	private bool _0024OxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024pQe();
		return true;
	}

	private bool _0024pxB(out int _1)
	{
		_1 = 0;
		int num = _0024hxB(0);
		m_compXiyouBase._0024PQe(num);
		return true;
	}

	private bool _0024PxB(out int _1)
	{
		_1 = 0;
		int num = _0024hxB(0);
		m_compXiyouBase._0024qQe(num);
		return true;
	}

	protected virtual bool _0024uwD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024qxB(out int _1)
	{
		int num = _0024hxB(0);
		_1 = 0;
		m_compXiyouBase._0024yqe(num);
		return true;
	}

	private bool _0024QxB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_1 = 0;
		m_compXiyouBase._0024QQe(num, num2);
		return true;
	}

	private bool _0024rxB(out int _1)
	{
		int num = _0024hxB(0);
		_1 = 0;
		m_compXiyouBase._0024rQe(num);
		return true;
	}

	private bool _0024RxB(out int _1)
	{
		int num = _0024hxB(0);
		_1 = 0;
		m_compXiyouBase._0024RQe(num);
		return true;
	}

	private bool _0024sxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024sQe();
		return true;
	}

	private bool _0024SxB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024SQe();
		return true;
	}

	private bool _0024txB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024tQe();
		return true;
	}

	protected virtual bool _0024UwD(out int _1)
	{
		int num = _0024hxB(0);
		_1 = 0;
		m_compXiyouBase._0024TQe(num);
		return true;
	}

	protected bool _0024TxB(out int _1)
	{
		_1 = 0;
		m_compCustomizedCharacterBase._0024kPD();
		return true;
	}

	protected bool _0024uxB(out int _1)
	{
		_1 = 0;
		EquipSeparatorType equipSeparatorType = (EquipSeparatorType)_0024hxB(0);
		m_compEquipSeparatorBase._0024msD(equipSeparatorType);
		return true;
	}

	protected virtual bool _0024ixd(out int _1)
	{
		_1 = 0;
		return true;
	}
}
