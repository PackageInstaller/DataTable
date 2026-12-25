using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;
using Newtonsoft.Json.Linq;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGMCmdBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompGMCmdBase, IGamePlayerComp, IGamePlayerGMCmdBase
{
	protected string m_command;

	protected readonly Dictionary<string, int> m_paramDirt = new Dictionary<string, int>();

	protected readonly Dictionary<string, string> m_paramStrDirt = new Dictionary<string, string>();

	protected readonly List<string> m_paramList = new List<string>();

	protected List<BagItem> m_itemOutputs = new List<BagItem>();

	[CompilerGenerated]
	private Action _0024mlb;

	[CompilerGenerated]
	private Action _0024Mlb;

	private IGamePlayerCompPrestigeBase _0024nlb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private IGamePlayerCompBasicCtxBase _0024Nlb;

	private IGamePlayerCompRiftBase _0024olb;

	private IGamePlayerCompEventPipeBase _0024Olb;

	private IGamePlayerCompWorldMapBase _0024plb;

	private IGamePlayerCompCampsiteBase _0024Plb;

	private IGamePlayerCompFuncOpenBase _0024qlb;

	private IGamePlayerCompComposeBase _0024Qlb;

	private IGamePlayerCompBagBase _0024rlb;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompArenaBase _0024Rlb;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	private IGamePlayerCompRandomStoreBase _0024slb;

	private IGamePlayerCompDelegateMissionBase _0024Slb;

	private IGamePlayerCompMissionBase _0024tlb;

	private IGamePlayerCompCliqueManualBase _0024Tlb;

	private IGamePlayerCompShrineBase _0024ulb;

	private IGamePlayerCompMountainBase _0024Ulb;

	private IGamePlayerCompSelectCardBase _0024vlb;

	private IGamePlayerCompDataStatisticsBase _0024Vlb;

	private IGamePlayerCompGuildBase _0024wlb;

	private IGamePlayerCompResourceBase _0024Wlb;

	private IGamePlayerCompMotseTheoryBase _0024xlb;

	private IGamePlayerCompConditionBase _0024Xlb;

	private IGamePlayerCompSwordCompetitionBase _0024ylb;

	private IGamePlayerCompChasmBase _0024Ylb;

	private IGamePlayerCompBuddhaBase _0024zlb;

	private IGamePlayerCompPeakArenaBase _0024Zlb;

	private IGamePlayerCompShilipoGameBase _0024aLb;

	protected IGamePlayerCompClimbTowerBase m_compClimbTowerBase;

	private IGamePlayerCompOperationalActivityBase _0024ALb;

	private IGamePlayerCompFriendBase _0024bLb;

	private IGamePlayerCompHomeBase _0024BLb;

	private IGamePlayerCompBaoQingTianBase _0024cLb;

	private IGamePlayerCompCliqueChallengeBase _0024CLb;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	private IGamePlayerCompUnrealSeaBase _0024dLb;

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

	private readonly List<int> _0024eLb = new List<int> { 199999998, 199999999 };

	public event Action EventOnResetPlayerInfo
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024mlb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024mlb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mlb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnKickOffLine
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Mlb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Mlb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mlb, value2, action2);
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
		_0024Olb = _0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		_0024Nlb = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024olb = _0024NrB()._0024aQD<GamePlayerCompRiftBase>("Rift");
		_0024nlb = _0024NrB()._0024aQD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024plb = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024qlb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Qlb = _0024NrB()._0024aQD<IGamePlayerCompComposeBase>("Compose");
		_0024rlb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024Rlb = _0024NrB()._0024aQD<IGamePlayerCompArenaBase>("Arena");
		_0024Plb = _0024NrB()._0024aQD<IGamePlayerCompCampsiteBase>("Campsite");
		m_compSecretsDailyCopyBase = _0024NrB()._0024aQD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024slb = _0024NrB()._0024aQD<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024Slb = _0024NrB()._0024aQD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024tlb = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		_0024Tlb = _0024NrB()._0024aQD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024ulb = _0024NrB()._0024aQD<IGamePlayerCompShrineBase>("Shrine");
		_0024Ulb = _0024NrB()._0024aQD<IGamePlayerCompMountainBase>("Mountain");
		_0024vlb = _0024NrB()._0024aQD<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024Vlb = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024wlb = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		_0024Wlb = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		_0024xlb = _0024NrB()._0024aQD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024Xlb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024Ylb = _0024NrB()._0024aQD<IGamePlayerCompChasmBase>("Chasm");
		_0024zlb = _0024NrB()._0024aQD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024Zlb = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024aLb = _0024NrB()._0024aQD<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		m_compClimbTowerBase = _0024NrB()._0024aQD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024ALb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024bLb = _0024NrB()._0024aQD<IGamePlayerCompFriendBase>("Friend");
		_0024BLb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		_0024cLb = _0024NrB()._0024aQD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024CLb = _0024NrB()._0024aQD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compAbysslChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024dLb = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compTianDiJourneyBase = _0024NrB()._0024aQD<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		m_compTearlessGateBase = _0024NrB()._0024aQD<IGamePlayerCompTearlessGateBase>("TearlessGate");
		m_compDunHuangMuralBase = _0024NrB()._0024aQD<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024ylb = _0024NrB()._0024aQD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compFaBaoBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compYunShanBase = _0024NrB()._0024aQD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024NrB()._0024aQD<IGamePlayerCompSouShenBase>("SouShen");
		m_compAppointBase = _0024NrB()._0024aQD<IGamePlayerCompAppointBase>("Appoint");
		m_compXiyouBase = _0024NrB()._0024aQD<IGamePlayerCompXiyouBase>("Xiyou");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compRiftReviewBase = _0024NrB()._0024aQD<IGamePlayerCompRiftReviewBase>("RiftReview");
		m_compCustomizedCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compAbyssReappearBase = _0024NrB()._0024aQD<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		m_compEightDiagramBase = _0024NrB()._0024aQD<IGamePlayerCompEightDiagramBase>("EightDiagram");
		m_compFengShenBase = _0024NrB()._0024aQD<IGamePlayerCompFengShenBase>("FengShen");
		m_compCloudGalleryBase = _0024NrB()._0024aQD<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		m_compCrosswordBase = _0024NrB()._0024aQD<IGamePlayerCompCrosswordBase>("Crossword");
		m_compGDTribulationBase = _0024NrB()._0024aQD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		m_compRelicBattleBase = _0024NrB()._0024aQD<IGamePlayerCompRelicBattleBase>("RelicBattle");
		m_compJiuRuProBase = _0024NrB()._0024aQD<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		m_compCelebrityStoryBase = _0024NrB()._0024aQD<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		m_compDiceBase = _0024NrB()._0024aQD<IGamePlayerCompDiceBase>("Dice");
		m_compSimulationGameBase = _0024NrB()._0024aQD<IGamePlayerCompSimulationGameBase>("SimulationGame");
		m_compWuDaoCupBase = _0024NrB()._0024aQD<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		m_compSixXuanXuBase = _0024NrB()._0024aQD<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		return true;
	}

	public bool _0024iwD(string p1, out int p2, out List<BagItem> p3)
	{
		p3 = null;
		if (!_0024DwB(p1))
		{
			p2 = 4000;
			return false;
		}
		p2 = 4000;
		if (m_itemOutputs != null)
		{
			m_itemOutputs.Clear();
		}
		bool flag = false;
		switch (m_command)
		{
		case "gmthideskin":
			flag = _0024twD(out p2);
			break;
		case "setplatformid":
			flag = _0024hvB(out p2);
			break;
		case "additem":
			flag = _0024LwD(out p2);
			break;
		case "completescenario":
			flag = _0024HvB(out p2);
			break;
		case "addcharacter":
			flag = _0024jvB(out p2);
			break;
		case "reinforceunlock":
			flag = _0024IvB(out p2);
			break;
		case "setplayerlevel":
			flag = _0024kvB(out p2);
			break;
		case "addplayerexp":
			flag = _0024KvB(out p2);
			break;
		case "completeriftchapter":
			flag = _0024lvB(out p2);
			break;
		case "addcurrency":
			flag = _0024LvB(out p2);
			break;
		case "resetcurrencydailylimit":
			flag = _0024mvB(out p2);
			break;
		case "completeriftsection":
			flag = _0024MvB(out p2);
			break;
		case "completerift2section":
			flag = _0024nvB(out p2);
			break;
		case "resetriftchallengenums":
			flag = _0024OvB(out p2);
			break;
		case "completeachievement":
			flag = _0024gyd(out p2);
			break;
		case "posttemplatemail":
			flag = _0024mwD(out p2);
			break;
		case "postcustommail":
			flag = _0024MwD(out p2);
			break;
		case "friendcmd":
			flag = _0024nwD(out p2);
			break;
		case "equipskill":
			flag = _0024pvB(out p2);
			break;
		case "replaceskill":
			flag = _0024PvB(out p2);
			break;
		case "equipenhance":
			flag = _0024qvB(out p2);
			break;
		case "characterstarup":
			flag = _0024QvB(out p2);
			break;
		case "characterlevelup":
			flag = _0024rvB(out p2);
			break;
		case "learninnerpower":
			flag = _0024RvB(out p2);
			break;
		case "weaponenhance":
			flag = _0024SvB(out p2);
			break;
		case "weapongradeup":
			flag = _0024tvB(out p2);
			break;
		case "addprestigeexp":
			flag = _0024uvB(out p2);
			break;
		case "addheadframe":
			flag = _0024aVB(out p2);
			break;
		case "setprestigelevel":
			flag = _0024UvB(out p2);
			break;
		case "adddelegatemission":
			flag = _0024vvB(out p2);
			break;
		case "addalldelegatemission":
			flag = _0024VvB(out p2);
			break;
		case "completedelegatemission":
			flag = _0024wvB(out p2);
			break;
		case "cleardmsharecd":
			flag = _0024WvB(out p2);
			break;
		case "cleardmcooperatecd":
			flag = _0024xvB(out p2);
			break;
		case "addmission":
			flag = _0024XvB(out p2);
			break;
		case "finishmission":
			flag = _0024yvB(out p2);
			break;
		case "removemission":
			flag = _0024YvB(out p2);
			break;
		case "setdailymissionscore":
			flag = _0024zvB(out p2);
			break;
		case "generaterandomevent":
			flag = _0024NwD(out p2);
			break;
		case "removerandomevent":
			flag = _0024AVB(out p2);
			break;
		case "setallgamefuncopen":
			flag = _0024bVB(out p2);
			break;
		case "addenergy":
			flag = _0024BVB(out p2);
			break;
		case "resetenergy":
			flag = _0024cVB(out p2);
			break;
		case "addboxenergy":
			flag = _0024CVB(out p2);
			break;
		case "resetboxenergy":
			flag = _0024dVB(out p2);
			break;
		case "addwakan":
			flag = _0024DVB(out p2);
			break;
		case "addarenaticket":
			flag = _0024eVB(out p2);
			break;
		case "arenaaddexp":
			flag = _0024UXB(out p2);
			break;
		case "arenarefreshseason":
			flag = _0024vXB(out p2);
			break;
		case "refresharenatask":
			flag = _0024VXB(out p2);
			break;
		case "flushopponent":
			flag = _0024txD(out p2);
			break;
		case "setarenadefendsuccesstimes":
			flag = _0024wXB(out p2);
			break;
		case "setarenabattlescene":
			flag = _0024TxD(out p2);
			break;
		case "addsoul":
			flag = _0024owD(out p2);
			break;
		case "inlaysoul":
			flag = _0024EVB(out p2);
			break;
		case "settimeoffset":
			flag = _0024fVB(out p2);
			break;
		case "resetplayerinfo":
			flag = _0024gVB(out p2);
			break;
		case "completebattle":
			flag = _0024FVB(out p2);
			break;
		case "pveplayercontrolnpc":
			flag = _0024Gyd(out p2);
			break;
		case "clearbagbytype":
			flag = _0024OwD(out p2);
			break;
		case "completeswordcompetition":
			flag = _0024pwD(out p2);
			break;
		case "kickoffline":
			flag = _0024iVB(out p2);
			break;
		case "modifycreatetimeday":
			flag = _0024IVB(out p2);
			break;
		case "rj":
			flag = _0024qVB(out p2);
			break;
		case "changearenapoint":
			flag = _0024rVB(out p2);
			break;
		case "cleargamesession":
			flag = _0024RVB(out p2);
			break;
		case "completeuserguide":
			flag = _0024sVB(out p2);
			break;
		case "clearuserguide":
			flag = _0024SVB(out p2);
			break;
		case "clearalluserguide":
			flag = _0024tVB(out p2);
			break;
		case "resetgamesession":
			flag = _0024TVB(out p2);
			break;
		case "secretscompleteall":
			flag = _0024uVB(out p2);
			break;
		case "selectcard":
			flag = _0024PwD(out p2);
			break;
		case "battledropstat":
			flag = _0024jVB(out p2);
			break;
		case "getrandomreward":
			flag = _0024qwD(out p2);
			break;
		case "secretsresetdailytimes":
			flag = _0024JVB(out p2);
			break;
		case "removegainedtreasurebox":
			flag = _0024kVB(out p2);
			break;
		case "removecompletedachievement":
			flag = _0024KVB(out p2);
			break;
		case "selectrecipe":
			flag = _0024lVB(out p2);
			break;
		case "charachievemetcomplete":
			flag = _0024LVB(out p2);
			break;
		case "charfetterlevelup":
			flag = _0024mVB(out p2);
			break;
		case "resetmanualrefreshcount":
			flag = _0024WVB(out p2);
			break;
		case "addcliquemanual":
			flag = _0024UVB(out p2);
			break;
		case "addcliquecharacter":
			flag = _0024vVB(out p2);
			break;
		case "addcliquemission":
			flag = _0024VVB(out p2);
			break;
		case "cliquemissioncomplete":
			flag = _0024wVB(out p2);
			break;
		case "resetmountainseason":
			flag = _0024xVB(out p2);
			break;
		case "setmountaincurnodeindex":
			flag = _0024XVB(out p2);
			break;
		case "sendarenalevelreward":
			flag = _0024IwD(out p2);
			break;
		case "pullselectcardstatistics":
			flag = _0024jwD(out p2);
			break;
		case "addactivity":
			flag = _0024JwD(out p2);
			break;
		case "removeactivity":
			flag = _0024FvB(out p2);
			break;
		case "resetdice":
			flag = _0024KwD(out p2);
			break;
		case "catdiceroll":
			flag = _0024lwD(out p2);
			break;
		case "setdicemax":
			flag = _0024gvB(out p2);
			break;
		case "dicenobagcheck":
			flag = _0024GvB(out p2);
			break;
		case "modifycharachievement":
			flag = _0024pVB(out p2);
			break;
		case "charachievementfinish":
			flag = _0024OVB(out p2);
			break;
		case "fastupgraderes":
			flag = _0024oVB(out p2);
			break;
		case "completemountain":
			flag = _0024swD(out p2);
			break;
		case "resetguildpublishcooperatedelegatemissioncount":
			flag = _0024yVB(out p2);
			break;
		case "resetguildassistcooperatedelegatemissioncount":
			flag = _0024YVB(out p2);
			break;
		case "resetguildpublishsharedassistdelegatemissionCount":
			flag = _0024zVB(out p2);
			break;
		case "resetguildassistshareddelegatemissioncount":
			flag = _0024ZVB(out p2);
			break;
		case "clearguildquitcd":
			flag = _0024awB(out p2);
			break;
		case "finishtribute":
			flag = _0024AwB(out p2);
			break;
		case "addaccumulatetributetimes":
			flag = _0024bwB(out p2);
			break;
		case "setexperience":
			flag = _0024BwB(out p2);
			break;
		case "removecompletedoperationincamp":
			flag = _0024CwB(out p2);
			break;
		case "completeoperationincamp":
			flag = _0024cwB(out p2);
			break;
		case "showwaypointevent":
			flag = _0024lwB(out p2);
			break;
		case "cleardailystatictics":
			flag = _0024LwB(out p2);
			break;
		case "postsurvey":
			flag = _0024SwD(out p2);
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
			flag = _0024fyd(out p2);
			break;
		case "equipenchantment":
			flag = _0024NwB(out p2);
			break;
		case "removemonthcard":
			flag = _0024owB(out p2);
			break;
		case "resetglobalrechargestorestatus":
			flag = _0024twD(out p2);
			break;
		case "deliverrechargestoreitem":
			flag = _0024TwD(out p2);
			break;
		case "delivergiftstoreitem":
			flag = _0024uwD(out p2);
			break;
		case "friendtest":
			flag = _0024UwD(out p2);
			break;
		case "charinlaysoullevelup":
			flag = _0024OwB(out p2);
			break;
		case "webinfo":
			flag = _0024VwD(out p2);
			break;
		case "settimesand":
			flag = _0024PwB(out p2);
			break;
		case "setopponentmanualflushtimes":
			flag = _0024WXB(out p2);
			break;
		case "addtemplatemail":
			flag = _0024vwD(out p2);
			break;
		case "trygetshrinebonusreward":
			flag = _0024wwD(out p2);
			break;
		case "completeunrealsea2chapter":
			flag = _0024qwB(out p2);
			break;
		case "removeunrealsealevelachievement":
			flag = _0024QwB(out p2);
			break;
		case "soullevelup":
			flag = _0024rwB(out p2);
			break;
		case "setfuncprogresspoint":
			flag = _0024WwD(out p2);
			break;
		case "setskinshowprogresspoint":
			flag = _0024xwD(out p2);
			break;
		case "addmozichallengetimes":
			flag = _0024RwB(out p2);
			break;
		case "completemozistory2section":
			flag = _0024swB(out p2);
			break;
		case "resetmozistory":
			flag = _0024SwB(out p2);
			break;
		case "setmoziscore":
			flag = _0024twB(out p2);
			break;
		case "resetmozibossscorereward":
			flag = _0024TwB(out p2);
			break;
		case "resetmozimissionscorereward":
			flag = _0024uwB(out p2);
			break;
		case "resetmozi":
			flag = _0024UwB(out p2);
			break;
		case "startchasm":
		case "resetchasm":
		case "modifyplayerpoint":
			flag = _0024XwD(out p2);
			break;
		case "resetchasmreward":
			flag = _0024vwB(out p2);
			break;
		case "buddhasettodaydailylevel":
			flag = _0024VwB(out p2);
			break;
		case "buddhasetsupportpoint":
			flag = _0024wwB(out p2);
			break;
		case "buddhasetlevelscore":
			flag = _0024WwB(out p2);
			break;
		case "setpeakarenascore":
			flag = _0024xwB(out p2);
			break;
		case "peakarenaplayerinfoprint":
			flag = _0024XwB(out p2);
			break;
		case "resetshilipogamecount":
			flag = _0024YwB(out p2);
			break;
		case "resetshilipogamedata":
			flag = _0024ywB(out p2);
			break;
		case "throwexception":
			flag = _0024ywD(out p2);
			break;
		case "addclimbtowertreasure":
			flag = _0024zwB(out p2);
			break;
		case "addtowercurrency":
			flag = _0024ZwB(out p2);
			break;
		case "setclimbtowerevent":
			flag = _0024aWB(out p2);
			break;
		case "setclimbtowerchallengecount":
			flag = _0024AWB(out p2);
			break;
		case "jumpclimbtowerwaypoint":
			flag = _0024bWB(out p2);
			break;
		case "setclimbtowerunlockeddifficulty":
			flag = _0024BWB(out p2);
			break;
		case "setclimbtowertalentpoints":
			flag = _0024cWB(out p2);
			break;
		case "resetclimbtowertalent":
			flag = _0024CWB(out p2);
			break;
		case "setclimbtowerfinishcount":
			flag = _0024dWB(out p2);
			break;
		case "setstarcrystalslot":
			flag = _0024DWB(out p2);
			break;
		case "setstarcrystalsparkle":
			flag = _0024eWB(out p2);
			break;
		case "starcrystaltestrandom1":
			flag = _0024fWB(out p2);
			break;
		case "starcrystaltestrandom2":
			flag = _0024FWB(out p2);
			break;
		case "setdivineweaponenhancelevel":
			flag = _0024gWB(out p2);
			break;
		case "resetdivineweaponenhancelevel":
			flag = _0024GWB(out p2);
			break;
		case "unlockdivineweapon":
			flag = _0024hWB(out p2);
			break;
		case "jiururesettimes":
			flag = _0024YwD(out p2);
			break;
		case "jiurusetlevel":
			flag = _0024zwD(out p2);
			break;
		case "refreshpeakarenabox":
			flag = _0024ZwD(out p2);
			break;
		case "setbattlereportwallbattlerecordwatchnum":
			flag = _0024aWD(out p2);
			break;
		case "setbattlereportwallbattlerecordlikenum":
			flag = _0024AWD(out p2);
			break;
		case "setstarcrystalslotrecommend":
			flag = _0024EWB(out p2);
			break;
		case "setweekrefresh":
			flag = _0024HWB(out p2);
			break;
		case "cardpoolcustomreset":
			flag = _0024iWB(out p2);
			break;
		case "importranklist":
			flag = _0024bWD(out p2);
			break;
		case "clearfriendgivereputation":
			flag = _0024IWB(out p2);
			break;
		case "guildbattlecmd":
			flag = _0024BWD(out p2);
			break;
		case "enablebanpick":
			flag = _0024cWD(out p2);
			break;
		case "setpeakarenamap":
			flag = _0024CWD(out p2);
			break;
		case "forcerobot":
			flag = _0024dWD(out p2);
			break;
		case "persistentmessagetest":
			flag = _0024DWD(out p2);
			break;
		case "setfestivevalue":
			flag = _0024jWB(out p2);
			break;
		case "addword":
			flag = _0024JWB(out p2);
			break;
		case "receiveword":
			flag = _0024eWD(out p2);
			break;
		case "resetliondancetimes":
			flag = _0024fWD(out p2);
			break;
		case "resetmakemoneytimes":
			flag = _0024EWD(out p2);
			break;
		case "copy_newaccount":
			flag = _0024gWD(out p2);
			break;
		case "copy_newaccount_friendaid":
			flag = _0024GWD(out p2);
			break;
		case "setsoulredefineluckvalue":
			flag = _0024hWD(out p2);
			break;
		case "setmakemoneylevel":
			flag = _0024HWD(out p2);
			break;
		case "clearpeakarenarankinglist":
			flag = _0024iWD(out p2);
			break;
		case "clearcharacterrankinglist":
			flag = _0024IWD(out p2);
			break;
		case "addguildconvenecontribution":
			flag = _0024ZvB(out p2);
			break;
		case "setfoodautocookingstatus":
			flag = _0024jWD(out p2);
			break;
		case "setfoodspecialunlockstatus":
			flag = _0024JWD(out p2);
			break;
		case "setflowerpoolunlockstatus":
			flag = _0024kWD(out p2);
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
			flag = _0024KWD(p1, out p2);
			break;
		case "abysslchallengereset":
		case "abysslchallengesetlevel":
			flag = _0024lWD(out p2);
			break;
		case "abysslchallengerankset":
			flag = _0024kWB(out p2);
			if (flag)
			{
				flag = _0024lWD(out p2);
			}
			break;
		case "homebuildingupgrade":
			flag = _0024KWB(p1, out p2);
			break;
		case "completehometravel":
			flag = _0024mWD(p1, out p2);
			break;
		case "sethomeplantcomplete":
			flag = _0024MWD(p1, out p2);
			break;
		case "settravelcharacterlevel":
			flag = _0024lWB(p1, out p2);
			break;
		case "settravelcitylevel":
			flag = _0024LWB(p1, out p2);
			break;
		case "addtravelcharacterexp":
			flag = _0024mWB(out p2);
			break;
		case "addtravelcityexp":
			flag = _0024MWB(out p2);
			break;
		case "hometraveltest":
			flag = _0024nWD(p1, out p2);
			break;
		case "sethometravelnotecomplete":
			flag = _0024nWB(out p2);
			break;
		case "setbuildingwaitupgradecompleted":
			flag = _0024NWB(out p2);
			break;
		case "sethomecharacterdailymission":
			flag = _0024oWB(out p2);
			break;
		case "resetbaoqingtiancase":
			flag = _0024OWB(out p2);
			break;
		case "setmaxbattletime":
			flag = _0024LWD(out p2);
			break;
		case "removeallglobalmission":
			flag = _0024NWD(out p2);
			break;
		case "setcharacterstargazinglevel":
			flag = _0024pWB(out p2);
			break;
		case "setcharacterbigstarlevel":
			flag = _0024PWB(out p2);
			break;
		case "setinnerforcemax":
			flag = _0024qWB(out p2);
			break;
		case "setinnerforceinfo":
			flag = _0024QWB(out p2);
			break;
		case "setinnerforceskill":
			flag = _0024rWB(out p2);
			break;
		case "unlockallskins":
			flag = _0024RWB(out p2);
			break;
		case "setcliquesweeptimes":
			flag = _0024oWD(out p2);
			break;
		case "setcliquecollecttimes":
			flag = _0024OWD(out p2);
			break;
		case "unlockallcliqueeventlevels":
			flag = _0024pWD(out p2);
			break;
		case "unlockcliquechallengelevels":
			flag = _0024PWD(out p2);
			break;
		case "setcliqueaccumulatesweeptimes":
			flag = _0024qWD(out p2);
			break;
		case "setcliqueaccumulatecollecttimes":
			flag = _0024QWD(out p2);
			break;
		case "setcliquechallengelevel":
			flag = _0024rWD(out p2);
			break;
		case "setcliqueeventedittimes":
			flag = _0024RWD(out p2);
			break;
		case "toggledailyrefresh":
			flag = _0024sWD(out p2);
			break;
		case "abysslchallengesetdamage":
			flag = _0024SWD(out p2);
			break;
		case "abysslchallengesetachid":
			flag = _0024sWB(out p2);
			break;
		case "abysslchallengenewsetdamage":
			flag = _0024SWB(out p2);
			break;
		case "setnovicelevelmissionscore":
			flag = _0024tWB(out p2);
			break;
		case "setnovicelevelmissioncharged":
			flag = _0024TWB(out p2);
			break;
		case "tiandijourneyaddmilestone":
			flag = _0024uWB(out p2);
			break;
		case "TiandiJourneyRemoveMilestoneItem":
			flag = _0024UWB(out p2);
			break;
		case "removeoperationalactivityhistory":
			flag = _0024tWD(out p2);
			break;
		case "tearlessrevealall":
			flag = _0024TWD(out p2);
			break;
		case "tearlesscompleteall":
			flag = _0024uWD(out p2);
			break;
		case "tearlessplacegrid":
			flag = _0024UWD(out p2);
			break;
		case "tearlesscompleteevent":
			flag = _0024vWD(out p2);
			break;
		case "tearlessenterlevel":
			flag = _0024VWD(out p2);
			break;
		case "tearlesssetgridstate":
			flag = _0024wWD(out p2);
			break;
		case "tearlessreset":
			flag = _0024vWB(out p2);
			break;
		case "tearlesssetfatigue":
			flag = _0024VWB(out p2);
			break;
		case "tearlesslogeventtimes":
			flag = _0024WWD(out p2);
			break;
		case "tearlesssetfabaoenergy":
			flag = _0024wWB(out p2);
			break;
		case "tearlessmonsterbufadd":
			flag = _0024WWB(out p2);
			break;
		case "tearlessmonsterbuflist":
			flag = _0024xWB(out p2);
			break;
		case "tearlessplayerbufadd":
			flag = _0024XWB(out p2);
			break;
		case "tearlessplayerbuflist":
			flag = _0024yWB(out p2);
			break;
		case "tearlessfacultyreset":
			flag = _0024YWB(out p2);
			break;
		case "tearlessfacultyset":
			flag = _0024zWB(out p2);
			break;
		case "tearlessgateadditem":
			flag = _0024xWD(out p2);
			break;
		case "triggerlostrewardretrieval":
			flag = _0024ZWB(out p2);
			break;
		case "dunhuangunlockall":
			flag = _0024axB(out p2);
			break;
		case "wudaocupresetentry":
			flag = _0024cxB(out p2);
			break;
		case "wudaocupdiffcomplete":
			flag = _0024CxB(out p2);
			break;
		case "simulationincomeadd":
			flag = _0024AxB(out p2);
			break;
		case "simulationfameadd":
			flag = _0024bxB(out p2);
			break;
		case "simulationunlockall":
			flag = _0024BxB(out p2);
			break;
		case "addactivityactivevalue":
			flag = _0024dxB(out p2);
			break;
		case "removeallactivities":
			flag = _0024XWD(out p2);
			break;
		case "fabaounlock":
			flag = _0024ZWD(out p2);
			break;
		case "fabaolinbaohandbookget":
			flag = _0024yWD(out p2);
			break;
		case "fabaocarryget":
			flag = _0024hyd(out p2);
			break;
		case "fabaoinfo":
			flag = _0024zWD(out p2);
			break;
		case "fabaoreset":
			flag = _0024YWD(out p2);
			break;
		case "fabaoalltop":
			flag = _0024bxD(out p2);
			break;
		case "fabaoaddpoint":
			flag = _0024DxB(out p2);
			break;
		case "fabaolinbaoadditem":
			flag = _0024exB(out p2);
			break;
		case "fabaoforgeslotactive":
			flag = _0024axD(out p2);
			break;
		case "fabaolevelup":
			flag = _0024AxD(out p2);
			break;
		case "fabaosoulslotunlock":
			flag = _0024BxD(out p2);
			break;
		case "fabaosoulslotlevelup":
			flag = _0024cxD(out p2);
			break;
		case "fabaolinbaoequip":
			flag = _0024CxD(out p2);
			break;
		case "fabaoextract":
			flag = _0024ExD(out p2);
			break;
		case "fabaoenchantgetall":
			flag = _0024dxD(out p2);
			break;
		case "fabaoenchant":
			flag = _0024DxD(out p2);
			break;
		case "fabaocarry":
			flag = _0024exD(out p2);
			break;
		case "fabaolimitopenreset":
			flag = _0024ExB(out p2);
			break;
		case "yunshancompleteevent":
			flag = _0024fxB(out p2);
			break;
		case "yunshanresetevent":
			flag = _0024FxB(out p2);
			break;
		case "yunshanaddexp":
			flag = _0024gxB(out p2);
			break;
		case "yunshanchangelevel":
			flag = _0024GxB(out p2);
			break;
		case "yunshanjoinchar":
			flag = _0024hxB(out p2);
			break;
		case "yunshanquitchar":
			flag = _0024HxB(out p2);
			break;
		case "yunshanaddguard":
			flag = _0024ixB(out p2);
			break;
		case "yunshanremoveguard":
			flag = _0024IxB(out p2);
			break;
		case "yunshanremoveallguard":
			flag = _0024jxB(out p2);
			break;
		case "clearpasslevelrecord":
			flag = _0024fxD(out p2);
			break;
		case "querypasslevelrecordcount":
			flag = _0024FxD(out p2);
			break;
		case "copypasslevelrecord":
			flag = _0024gxD(out p2);
			break;
		case "sbsectshowactor":
			flag = _0024Hyd(out p2);
			break;
		case "sbsectjoinseason":
			flag = _0024GxD(out p2);
			break;
		case "sbsectmatchusertype":
			flag = _0024hxD(out p2);
			break;
		case "sbsectresetmatchlimit":
			flag = _0024HxD(out p2);
			break;
		case "sbsectchallengetimeout":
			flag = _0024ixD(out p2);
			break;
		case "sbsectchallengefinish":
			flag = _0024IxD(out p2);
			break;
		case "sbsectmatchspuser":
			flag = _0024jxD(out p2);
			break;
		case "sbsectaddforce":
			flag = _0024JxD(out p2);
			break;
		case "sbsectmatchinfo":
			flag = _0024kxD(out p2);
			break;
		case "sbsectcitydefencesave":
			flag = _0024KxD(out p2);
			break;
		case "sbsectresetmyseason":
			flag = _0024lxD(out p2);
			break;
		case "sbsectgeneratehuanshouprefab":
			flag = _0024LxD(out p2);
			break;
		case "sbsectclearallhuanshoucrystal":
			flag = _0024JxB(out p2);
			break;
		case "sbsectaddcity":
			flag = _0024kxB(out p2);
			break;
		case "sbsectsetcitylevel":
			flag = _0024KxB(out p2);
			break;
		case "sbsectsetbattletimes":
			flag = _0024lxB(out p2);
			break;
		case "sbsectprintcity":
			flag = _0024iyd(out p2);
			break;
		case "sbsectsetorgansurgerystate":
			flag = _0024LxB(out p2);
			break;
		case "sbsectsetorganlevel":
			flag = _0024mxB(out p2);
			break;
		case "sbsecthuanshouclearsavesnapshot":
			flag = _0024MxB(out p2);
			break;
		case "soushenshowchar":
			flag = _0024Iyd(out p2);
			break;
		case "soushenguildhallmrunlock":
			flag = _0024nxB(out p2);
			break;
		case "soushenguildhallmrchange":
			flag = _0024NxB(out p2);
			break;
		case "soushenbossunlock":
			flag = _0024oxB(out p2);
			break;
		case "soushennpcunlock":
			flag = _0024OxB(out p2);
			break;
		case "soushenaddorgcard":
			flag = _0024pxB(out p2);
			break;
		case "soushenselectcardgroup":
			flag = _0024jyd(out p2);
			break;
		case "soushenexplorecompleteevent":
			flag = _0024PxB(out p2);
			break;
		case "soushenguildmonsterrefinerprint":
			flag = _0024qxB(out p2);
			break;
		case "soushenexploreresetevent":
			flag = _0024QxB(out p2);
			break;
		case "soushenunlockdisablecard":
			flag = _0024rxB(out p2);
			break;
		case "soushencardgroupprint":
			flag = _0024RxB(out p2);
			break;
		case "soushenpvpseteffect":
			flag = _0024mxD(out p2);
			break;
		case "soushenselectcardanalysis":
			flag = _0024MxD(out p2);
			break;
		case "appointfastcomplete":
			flag = _0024sxB(out p2);
			break;
		case "xiyoubossunlock":
			flag = _0024xXB(out p2);
			break;
		case "xiyoucurgamesave":
			flag = _0024XXB(out p2);
			break;
		case "xiyoucleargamesave":
			flag = _0024yXB(out p2);
			break;
		case "xiyoucurgameaddmravel":
			flag = _0024YXB(out p2);
			break;
		case "xiyouaddrelic":
			flag = _0024Jyd(out p2);
			break;
		case "xiyouclearrelic":
			flag = _0024zXB(out p2);
			break;
		case "xiyouaddfaculty":
			flag = _0024ZXB(out p2);
			break;
		case "xiyouclearfaculty":
			flag = _0024ayB(out p2);
			break;
		case "xiyousetmonsterrefinercurhp":
			flag = _0024AyB(out p2);
			break;
		case "xiyousetmonsterrefinermaxhp":
			flag = _0024byB(out p2);
			break;
		case "xiyousetwaypointevent":
			flag = _0024wxD(out p2);
			break;
		case "xiyouaddgold":
			flag = _0024ByB(out p2);
			break;
		case "xiyouaddpackcoin":
			flag = _0024cyB(out p2);
			break;
		case "xiyouaddcard":
			flag = _0024CyB(out p2);
			break;
		case "xiyouremovecard":
			flag = _0024dyB(out p2);
			break;
		case "xiyoureset":
			flag = _0024DyB(out p2);
			break;
		case "xiyoucompletewaypoint":
			flag = _0024eyB(out p2);
			break;
		case "xiyoucompletegame":
			flag = _0024EyB(out p2);
			break;
		case "xiyousetbattleextrainfo":
			flag = _0024wxD(out p2);
			break;
		case "ccpvpreset":
			flag = _0024fyB(out p2);
			break;
		case "esdeleteentity":
			flag = _0024FyB(out p2);
			break;
		case "eskongfushowchar":
			flag = _0024kyd(out p2);
			break;
		case "playerdocumentsize":
			flag = _0024nxD(out p2);
			break;
		case "clearheropowerrankinglist":
			flag = _0024NxD(out p2);
			break;
		case "addrankingdata":
			flag = _0024oxD(out p2);
			break;
		case "addbackflowactivity":
			flag = _0024OxD(out p2);
			break;
		case "setbackflowofflinedays":
			flag = _0024uxB(out p2);
			break;
		case "sethomeautostarttime":
			flag = _0024UxB(out p2);
			break;
		case "clearriftreviewinfo":
			flag = _0024vxB(out p2);
			break;
		case "equipkilleffectskin":
			flag = _0024SxB(out p2);
			break;
		case "abyssreappearlevelcomplete":
			flag = _0024txB(out p2);
			break;
		case "abyssreappearreset":
			flag = _0024TxB(out p2);
			break;
		case "eightdiagramresetalldata":
			flag = _0024VxB(out p2);
			break;
		case "fengshenresetalldata":
			flag = _0024wxB(out p2);
			break;
		case "fengshenaddteamexp":
			flag = _0024WxB(out p2);
			break;
		case "fengshenaddgold":
			flag = _0024xxB(out p2);
			break;
		case "fengshensetchieffinishedround":
			flag = _0024XxB(out p2);
			break;
		case "fengshensettrainingproperty":
			flag = _0024yxB(out p2);
			break;
		case "fengshensetschedule":
			flag = _0024YxB(out p2);
			break;
		case "fengshenchangemapeventeffectgroup":
			flag = _0024zxB(out p2);
			break;
		case "fengshenchangetraininginstruction":
			flag = _0024ZxB(out p2);
			break;
		case "fengshenchangetrainingskill":
			flag = _0024aXB(out p2);
			break;
		case "fengshenchangemapevent":
			flag = _0024AXB(out p2);
			break;
		case "cloudgalleryresetalldata":
			flag = _0024bXB(out p2);
			break;
		case "accumulateselectcardresetalldata":
			flag = _0024BXB(out p2);
			break;
		case "crosswordresetdata":
			flag = _0024cXB(out p2);
			break;
		case "hotspringaddbroadcastinfo":
			flag = _0024pxD(out p2);
			break;
		case "queryvoucher":
			flag = _0024uxD(out p2);
			break;
		case "usevoucher":
			flag = _0024UxD(out p2);
			break;
		case "addvoucher":
			flag = _0024vxD(out p2);
			break;
		case "applyvoucher":
			flag = _0024VxD(out p2);
			break;
		case "suhunautoput":
			flag = _0024PxD(out p2);
			break;
		case "taiwuxsreset":
			flag = _0024Kyd(out p2);
			break;
		case "taiwuxsadd":
			flag = _0024qxD(out p2);
			break;
		case "mbfmoveteam":
		case "mbfexecuteevent":
		case "mbfmoveenemy":
		case "mbfaddenemy":
		case "mbfremoveenemy":
		case "mbfaddroute":
		case "mbfremoveroute":
		case "mbfsetroutedirection":
			flag = _0024iXB(out p2);
			break;
		case "mbfreset":
			flag = _0024gXB(out p2);
			break;
		case "mbfresetrewards":
			flag = _0024gXB(out p2);
			break;
		case "mbfsetachievement":
			flag = _0024GXB(out p2);
			break;
		case "mbfcheckconfig":
			flag = _0024hXB(out p2);
			break;
		case "mbfsetsupply":
			flag = _0024HXB(out p2);
			break;
		case "mbfsetusedactions":
			flag = _0024IXB(out p2);
			break;
		case "sixxxdelete":
			flag = _0024fXB(out p2);
			break;
		case "sixxxlevelpass":
			flag = _0024FXB(out p2);
			break;
		case "pvpplusfillbox":
			flag = _0024CXB(out p2);
			break;
		case "pvpplusmatchreset":
			flag = _0024dXB(out p2);
			break;
		case "pvpsetelitepoint":
			flag = _0024DXB(out p2);
			break;
		case "pvpshowreset":
			flag = _0024eXB(out p2);
			break;
		case "pvpshowsetchardata":
			flag = _0024EXB(out p2);
			break;
		case "gdtentrydel":
			flag = _0024QxD(out p2);
			break;
		case "gdtfbpointadd":
			flag = _0024jXB(out p2);
			break;
		case "gdlevelreset":
			flag = _0024JXB(out p2);
			break;
		case "gdlevelpass":
			flag = _0024kXB(out p2);
			break;
		case "relicentrydel":
			flag = _0024KXB(out p2);
			break;
		case "botgamesetrank":
			flag = _0024rxD(out p2);
			break;
		case "jiuruprosetjump":
			flag = _0024lXB(out p2);
			break;
		case "jiuruprodel":
			flag = _0024LXB(out p2);
			break;
		case "jiuruprosettoplevel":
			flag = _0024mXB(out p2);
			break;
		case "celebritysetageevent":
			flag = _0024MXB(out p2);
			break;
		case "celebritydel":
			flag = _0024nXB(out p2);
			break;
		}
		p3 = m_itemOutputs;
		return flag;
	}

	protected virtual bool _0024IwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024jwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024JwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024kwD(int p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	protected bool _0024FvB(out int p1)
	{
		p1 = 0;
		p1 = 0;
		if (m_paramList.Count <= 0)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(result);
		if (configDataOperationalActivityInfo == null)
		{
			p1 = 6902;
			return false;
		}
		IGamePlayerCompOperationalActivityBase gamePlayerCompOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		if (OperationalActivityHelper._0024bkb(configDataOperationalActivityInfo))
		{
			return gamePlayerCompOperationalActivityBase._0024rKe(result);
		}
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayerCompOperationalActivityBase._0024XZD(result);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Mke())
			{
				return gamePlayerCompOperationalActivityBase._0024rKe(result);
			}
		}
		return _0024kwD(result, out p1);
	}

	protected virtual bool _0024KwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024gvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int value = _0024SXB(0);
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(336);
		if (configDataConfigableConst != null)
		{
			configDataConfigableConst.Value = value;
		}
		return true;
	}

	protected virtual bool _0024lwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024GvB(out int p1)
	{
		p1 = 0;
		m_compDiceBase._0024LRD();
		return true;
	}

	protected virtual bool _0024LwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024hvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		string p2 = _0024TXB(0);
		_0024Nlb._0024JKD(p2);
		return true;
	}

	private bool _0024HvB(out int p1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		return _0024ivB(result, out p1);
	}

	private bool _0024ivB(int p1, out int p2)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			Dictionary<int, ConfigDataWorldMapInfo> allConfigDataWorldMapInfo = ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo();
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in allConfigDataWorldMapInfo)
			{
				WorldMapType type = item.Value.Type;
				if ((type._0024PNb() || type == WorldMapType.WorldMapType_Maze || type == WorldMapType.WorldMapType_Maze2) && !_0024gwB(item.Key, out p2))
				{
					_0024OrB("CompleteScenario failed to complete world:{0}", item.Key);
					return false;
				}
			}
			bool flag = true;
			IGamePlayerCompWorldMapBase gamePlayerCompWorldMapBase = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
			int p3 = gamePlayerCompWorldMapBase._0024dXD();
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p3);
			if (configDataWayPointInfo != null)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
				if (configDataWayPointChapterInfo != null)
				{
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
					if (configDataWorldMapInfo != null && configDataWorldMapInfo.Type._0024PNb())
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
						gamePlayerCompWorldMapBase._0024GXD(item2.Key);
						break;
					}
				}
			}
			p2 = 0;
			return true;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		int p4 = _0024plb._0024Vre(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p4);
		if (configDataWorldMapInfo2 == null)
		{
			p2 = 4002;
			return false;
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024gwB(1, out p2))
			{
				return false;
			}
			if (!_0024gwB(2, out p2))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item3.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024gwB(item3.Key, out p2))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_Ghostdom && !_0024gwB(1, out p2))
		{
			return false;
		}
		WayPointNode wayPointNode = _0024plb._0024BRe(wayPointId);
		if (wayPointNode == null)
		{
			p2 = 4002;
			return false;
		}
		return _0024nwB(wayPointNode, out p2);
	}

	private bool _0024IvB(out int p1)
	{
		p1 = 0;
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		m_compCharacterBase._0024soD(result);
		return true;
	}

	private bool _0024jvB(out int p1)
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
				p1 = 4002;
				return false;
			}
		}
		if (array != null && array.Length != 0)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result2) && (!result || !_0024JvB(result2)))
				{
					CharacterInfo characterInfo = CharacterInfo._0024rGb(result2);
					if (characterInfo == null)
					{
						_0024uXB("AddCharacter failed. CharId:{0} ErrCode:{1}", result2, 3101);
					}
					else
					{
						m_compCharacterBase._0024AND(characterInfo, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
			{
				if (!result || !_0024JvB(item.Key))
				{
					CharacterInfo characterInfo2 = CharacterInfo._0024rGb(item.Key);
					if (characterInfo2 == null)
					{
						_0024uXB("AddCharacter failed. CharId:{0} ErrCode:{1}", item.Key, 3101);
					}
					else
					{
						m_compCharacterBase._0024AND(characterInfo2, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024JvB(int p1)
	{
		return _0024eLb.Contains(p1);
	}

	private bool _0024kvB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (result <= _0024Nlb._0024wjD())
		{
			p1 = 0;
			return true;
		}
		int num = _0024Nlb._0024wjD();
		int num2 = _0024Nlb._0024xjD();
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
			_0024Nlb._0024dkD(num3 - num2, GameFunctionType.GameFunctionType_GM);
		}
		p1 = 0;
		return true;
	}

	private bool _0024KvB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Nlb._0024dkD(result, GameFunctionType.GameFunctionType_GM);
		p1 = 0;
		return true;
	}

	private bool _0024lvB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 3;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(RiftSectionGradeType), result2))
		{
			p1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
			{
				if (!_0024olb._0024Cme(item.Key, (RiftSectionGradeType)result2, out p1))
				{
					return false;
				}
			}
			p1 = 0;
			return true;
		}
		return _0024olb._0024Cme(result, (RiftSectionGradeType)result2, out p1);
	}

	private bool _0024LvB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		string[] array = m_paramList.get_Item(0).Split('=');
		if (array.Length < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(array[array.Length - 1], out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CurrencyType), result))
		{
			p1 = 2009;
			return false;
		}
		string[] array2 = m_paramList.get_Item(1).Split('=');
		if (array2.Length < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(array2[array2.Length - 1], out var result2))
		{
			p1 = 4002;
			return false;
		}
		_0024Nlb._0024gJD((CurrencyType)result, result2, GameFunctionType.GameFunctionType_GM, null, p5: true);
		p1 = 0;
		return true;
	}

	private bool _0024mvB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CurrencyType), result))
		{
			p1 = 2009;
			return false;
		}
		p1 = 0;
		_0024Nlb._0024OJD((CurrencyType)result);
		return true;
	}

	private bool _0024MvB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 3;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 == 0)
		{
			p1 = 0;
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
		return _0024olb._0024Dme(result, (RiftSectionGradeType)result2, list, list2, m_itemOutputs, 0, out p1);
	}

	private bool _0024nvB(out int p1)
	{
		int result = int.MaxValue;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0).Trim(), out result))
		{
			p1 = 4002;
			return false;
		}
		return _0024NvB(out p1, result);
	}

	private bool _0024NvB(out int p1, int p2 = int.MaxValue, bool p3 = true)
	{
		if (p3 || p2 == int.MaxValue)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2);
			if (configDataRiftSectionInfo == null)
			{
				foreach (KeyValuePair<int, ConfigDataRiftSectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionInfo())
				{
					if (!_0024olb._0024TXD(item.Key) && !_0024ovB(item.Key, out p1))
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
					if (!_0024olb._0024TXD(configDataRiftSectionInfo2.ID) && !_0024ovB(configDataRiftSectionInfo2.ID, out p1))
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
									if (!_0024olb._0024TXD(riftSectionId) && !_0024ovB(riftSectionId, out p1))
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
		if (_0024Nlb._0024AJD() < 0)
		{
			_0024Nlb._0024fkD();
		}
		p1 = 0;
		return true;
	}

	protected bool _0024ovB(int p1, out int p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			p2 = 4002;
			return false;
		}
		List<int> p3 = null;
		List<int> p4 = null;
		if (configDataRiftSectionInfo.RiftLevelInfo != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId);
			p3 = configDataBattleSceneInfo.BattleAchievementIds;
			p4 = configDataBattleSceneInfo.BattleTreasureBoxIds;
		}
		_0024olb._0024Dme(configDataRiftSectionInfo.ID, RiftSectionGradeType.RiftSectionGradeType_S, p3, p4, m_itemOutputs, 0, out p2);
		return true;
	}

	private bool _0024OvB(out int p1)
	{
		_0024olb._0024Fme();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024gyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024mwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024MwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024nwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024pvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1 || m_paramList.Count > 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			p1 = 3101;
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
					p1 = 4002;
					return false;
				}
				list.Add(result2);
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		if (m_paramList.Count == 1)
		{
			staticActor._0024Rnd();
			return true;
		}
		foreach (int item in list)
		{
			bool flag = staticActor._0024Ond(p1: true, item, out p1);
			bool flag2 = staticActor._0024Ond(p1: false, item, out p1);
			if (flag)
			{
				staticActor._0024GiC(item);
			}
			if (flag2)
			{
				staticActor._0024kiC(item);
			}
			if (!flag && !flag2)
			{
				_0024uXB("EquipSkill Fail. skillId:{0} errCode:{1}", item, p1);
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024PvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1 || m_paramList.Count > 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			p1 = 3101;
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
					p1 = 4002;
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
					p1 = 4002;
					return false;
				}
				list2.Add(result3);
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		staticActor._0024Rnd();
		if (list != null)
		{
			foreach (int item in list)
			{
				if (staticActor._0024Ond(p1: true, item, out p1))
				{
					staticActor._0024GiC(item);
				}
			}
		}
		if (list2 != null)
		{
			foreach (int item2 in list2)
			{
				if (staticActor._0024Ond(p1: false, item2, out p1))
				{
					staticActor._0024kiC(item2);
				}
			}
		}
		return true;
	}

	private bool _0024qvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2 || m_paramList.Count > 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (m_compCharacterBase._0024snD(result) == null)
		{
			p1 = 3200;
			return false;
		}
		bool result2 = true;
		if (m_paramList.Count == 3)
		{
			result2 = _0024GwB(result, out p1);
		}
		else if (m_paramList.Count == 2)
		{
			result2 = _0024hwB(result, out p1);
		}
		return result2;
	}

	private bool _0024QvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(result);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(result);
		if (configDataCharacterStarGrowInfo == null || configDataCharacterBaseInfo == null)
		{
			p1 = 3101;
			return false;
		}
		int fullStarCount = configDataCharacterStarGrowInfo.FullStarCount;
		if (result2 > fullStarCount || result2 <= 0)
		{
			p1 = 3101;
			return false;
		}
		for (int i = staticActor._0024xgC(); i < result2; i++)
		{
			if (!staticActor._0024Imd(out p1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024rvB(out int p1)
	{
		p1 = 0;
		bool result = false;
		if (m_paramList.Count == 2)
		{
			result = _0024iwB(ref p1);
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024IwB(ref p1);
		}
		else
		{
			p1 = 4002;
		}
		return result;
	}

	private bool _0024RvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1 && m_paramList.Count != 2 && m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 10000;
		if (m_paramList.Count == 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		int result3 = 0;
		if (m_paramList.Count == 3)
		{
			if (!int.TryParse(m_paramList.get_Item(1), out result3))
			{
				p1 = 4002;
				return false;
			}
			if (!int.TryParse(m_paramList.get_Item(2), out result2))
			{
				p1 = 4002;
				return false;
			}
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		if (m_paramList.Count == 3)
		{
			int num = ConfigDataLoader.Instance.GetInnerInfo(result, (InnerPowerBranch)result3, result2)?.NeedCharLevel ?? result2;
			if (staticActor._0024xMd((InnerPowerBranch)result3) >= num)
			{
				p1 = 0;
				return true;
			}
			return _0024svB(result, (InnerPowerBranch)result3, num, out p1);
		}
		if (!_0024svB(result, InnerPowerBranch.InnerPowerBranch_Support1, result2, out p1))
		{
			return false;
		}
		if (!_0024svB(result, InnerPowerBranch.InnerPowerBranch_Support2, result2, out p1))
		{
			return false;
		}
		if (!_0024svB(result, InnerPowerBranch.InnerPowerBranch_Main, result2, out p1))
		{
			return false;
		}
		p1 = 0;
		return true;
	}

	private bool _0024svB(int p1, InnerPowerBranch p2, int p3, out int p4)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		do
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = staticActor._0024yMd(p2);
			if (configDataInnerPowerUnitInfo == null || configDataInnerPowerUnitInfo.NeedCharLevel > p3)
			{
				p4 = 0;
				return true;
			}
		}
		while (staticActor._0024zMd(p2, out p4));
		return false;
	}

	private bool _0024SvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(result2) == null)
		{
			p1 = 3101;
			return false;
		}
		if (!staticActor._0024CNd(result2, out p1))
		{
			return false;
		}
		int p2 = -1;
		if (!staticActor._0024dNd(result2, ref p2, out p1))
		{
			return false;
		}
		return true;
	}

	private bool _0024tvB(out int p1)
	{
		int result = 10000;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = -1;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(result2);
			if (staticActor == null)
			{
				p1 = 3200;
				return false;
			}
			return _0024TvB(result, staticActor, out p1);
		}
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			if (!_0024TvB(result, item, out p1))
			{
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024TvB(int p1, IStaticActor p2, out int p3)
	{
		while (true)
		{
			if (p2._0024NjC() >= p1)
			{
				p3 = 0;
				return true;
			}
			if (!p2._0024ENd(out p3))
			{
				break;
			}
			p2._0024fNd();
		}
		return false;
	}

	private bool _0024uvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(DistrictType), result))
		{
			p1 = 4002;
			return false;
		}
		_0024nlb._0024KLe((DistrictType)result, result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024UvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(PrestigeLevel), result2) || !Enum.IsDefined(typeof(DistrictType), result))
		{
			p1 = 4002;
			return false;
		}
		if (_0024nlb._0024KyD((DistrictType)result) == (PrestigeLevel)result2)
		{
			return true;
		}
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == (PrestigeLevel)result2)
			{
				int minValue = item.Value.MinValue;
				int num = _0024nlb._0024kyD((DistrictType)result);
				_0024nlb._0024KLe((DistrictType)result, minValue - num, GameFunctionType.GameFunctionType_GM);
				break;
			}
		}
		return true;
	}

	private bool _0024vvB(out int p1)
	{
		p1 = 0;
		if (!m_paramDirt.ContainsKey("id"))
		{
			p1 = 4002;
			return false;
		}
		int p2 = m_paramDirt.get_Item("id");
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p2);
		if (configDataDelegateMissionInfo == null)
		{
			p1 = 4002;
			return false;
		}
		if (!_0024Slb._0024DrD(configDataDelegateMissionInfo))
		{
			p1 = 4203;
		}
		return true;
	}

	private bool _0024VvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataDelegateMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo())
		{
			_0024Slb._0024DrD(item.Value);
		}
		return true;
	}

	private bool _0024wvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		bool flag = false;
		foreach (ILBProcessingDelegateMissionBase item in _0024Slb._0024yQD())
		{
			if (item._0024wrD() == result)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_0024Slb._0024arD(result);
		}
		return true;
	}

	public bool _0024WvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!_0024Slb._0024prD(result, out p1))
		{
			return false;
		}
		return true;
	}

	public bool _0024xvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!_0024Slb._0024PrD(result, out p1))
		{
			return false;
		}
		return true;
	}

	private bool _0024XvB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (_0024tlb._0024tyD(result))
		{
			_0024tlb._0024MIe(result);
		}
		else if (_0024tlb._0024OYD(result))
		{
			_0024tlb._0024nIe(result);
		}
		ILBGamePlayerProcessingMissionBase p2;
		return _0024tlb._0024VYD(result, out p2, out p1);
	}

	private bool _0024yvB(out int p1)
	{
		p1 = 0;
		IGamePlayerCompMissionBase gamePlayerCompMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		if (m_paramList.Count == 0)
		{
			List<int> list = new List<int>();
			foreach (ILBGamePlayerProcessingMissionBase item in gamePlayerCompMissionBase._0024MyD())
			{
				if (!item._0024ije())
				{
					list.Add(item._0024Hje());
				}
			}
			foreach (int item2 in list)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayerCompMissionBase._0024oyD(item2);
				if (iLBGamePlayerProcessingMissionBase != null)
				{
					gamePlayerCompMissionBase._0024ryD(iLBGamePlayerProcessingMissionBase._0024Hje(), out p1);
				}
			}
		}
		else if (m_paramList.Count >= 1)
		{
			if (m_paramDirt.ContainsKey("type"))
			{
				MissionType missionType = (MissionType)m_paramDirt.get_Item("type");
				List<int> list2 = new List<int>();
				foreach (ILBGamePlayerProcessingMissionBase item3 in gamePlayerCompMissionBase._0024MyD())
				{
					if (!item3._0024ije() && item3._0024Gje().MissionType == missionType)
					{
						list2.Add(item3._0024Hje());
					}
				}
				foreach (int item4 in list2)
				{
					ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = gamePlayerCompMissionBase._0024oyD(item4);
					if (iLBGamePlayerProcessingMissionBase2 != null)
					{
						gamePlayerCompMissionBase._0024ryD(iLBGamePlayerProcessingMissionBase2._0024Hje(), out p1);
					}
				}
			}
			else
			{
				int result = 0;
				if (!int.TryParse(m_paramList.get_Item(0), out result))
				{
					p1 = 4002;
					return false;
				}
				if (result > 0 && !gamePlayerCompMissionBase._0024ryD(result, out p1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024YvB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (_0024tlb._0024tyD(result))
		{
			_0024tlb._0024MIe(result);
		}
		else if (_0024tlb._0024OYD(result))
		{
			_0024tlb._0024nIe(result);
		}
		return true;
	}

	private bool _0024zvB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num < 0)
		{
			p1 = 4002;
			return false;
		}
		_0024tlb._0024NIe(num);
		p1 = 0;
		return true;
	}

	private bool _0024ZvB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		return _0024ALb._0024Fle(result, out p1);
	}

	private bool _0024aVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		return _0024Nlb._0024mJD(result, out p1);
	}

	protected virtual bool _0024NwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024AVB(out int p1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count > 1)
		{
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				p1 = 4002;
				return false;
			}
			if (!int.TryParse(m_paramList.get_Item(1), out result2))
			{
				p1 = 4002;
				return false;
			}
		}
		if (result > 0)
		{
			_0024plb._0024ARe(result, result2, p3: false);
		}
		else
		{
			_0024plb._0024bRe();
		}
		p1 = 0;
		return true;
	}

	private bool _0024bVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		HashSet<GameFunctionType> hashSet = new HashSet<GameFunctionType>();
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			hashSet.Add(value);
		}
		_0024Nlb._0024OkD(hashSet);
		return true;
	}

	private bool _0024BVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Nlb._0024DkD(result, GameFunctionType.GameFunctionType_GM, p3: true);
		return true;
	}

	private bool _0024cVB(out int p1)
	{
		p1 = 0;
		_0024Nlb._0024fkD();
		return true;
	}

	private bool _0024CVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Nlb._0024ekD(result, GameFunctionType.GameFunctionType_GM, p3: false, "2");
		return true;
	}

	private bool _0024dVB(out int p1)
	{
		p1 = 0;
		_0024Nlb._0024FkD();
		return true;
	}

	private bool _0024DVB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Qlb.AddWakan(result);
		p1 = 0;
		return true;
	}

	private bool _0024eVB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Rlb._0024rHD(result, GameFunctionType.GameFunctionType_GM);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024owD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024EVB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		int num = -1;
		if (m_paramList.Count > 2)
		{
			num = int.Parse(m_paramList.get_Item(2));
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		IEnumerable<SoulItemInfo> source = _0024rlb._0024MiD<SoulItemInfo>(ItemType.ItemType_Soul, result2);
		if (!source.Any())
		{
			p1 = 3708;
			return false;
		}
		SoulItemInfo soulItemInfo = source.FirstOrDefault((SoulItemInfo soulItemInfo2) => !_0024rlb._0024ZID(soulItemInfo2.InstanceId));
		if (soulItemInfo == null)
		{
			p1 = 3708;
			return false;
		}
		if (num >= 0)
		{
			if (!m_compCharacterBase._0024lOD(result, soulItemInfo.InstanceId, num, out p1))
			{
				return false;
			}
			return m_compCharacterBase._0024mOD(result, soulItemInfo.InstanceId, num, out p1);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024iNd();
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (m_compCharacterBase._0024lOD(result, soulItemInfo.InstanceId, num2, out p1) && m_compCharacterBase._0024mOD(result, soulItemInfo.InstanceId, num2, out p1))
			{
				return true;
			}
		}
		p1 = 3709;
		return false;
	}

	private bool _0024fVB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			result = 0;
		}
		_0024Nlb._0024dKD(result);
		p1 = 0;
		return true;
	}

	private bool _0024FVB(out int p1)
	{
		m_compBattleBase._0024Dld(p1: false);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024Gyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024gVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		if (_0024mlb != null)
		{
			_0024mlb();
		}
		return true;
	}

	protected virtual bool _0024OwD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count > 1)
		{
			p1 = 4002;
			return false;
		}
		bool result = false;
		if (m_paramList.Count == 0)
		{
			result = _0024HVB();
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024hVB(out p1);
		}
		return result;
	}

	protected virtual bool _0024pwD(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		return _0024GVB(result, out p1);
	}

	private bool _0024GVB(int p1, out int p2)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			p2 = 12400;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			p2 = 12401;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !_0024ylb._0024SCe(configDataSwordCompetitionPointInfo.PrePointId) && !_0024GVB(configDataSwordCompetitionPointInfo.PrePointId, out p2))
		{
			return false;
		}
		_0024ylb._0024dpe(p1);
		_0024OrB("CompleteSwordCompetitionPointId pointId={0}", p1);
		p2 = 0;
		return true;
	}

	private bool _0024hVB(out int p1)
	{
		p1 = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(BagType), result))
		{
			p1 = 3011;
			return false;
		}
		_0024rlb._0024BID((BagType)result, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024HVB()
	{
		foreach (int value in Enum.GetValues(typeof(BagType)))
		{
			_0024rlb._0024BID((BagType)value, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024iVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		if (_0024Mlb != null)
		{
			_0024Mlb();
		}
		return true;
	}

	private bool _0024IVB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		DateTime p2 = _0024Nlb._0024eJD().AddDays(result);
		_0024Nlb._0024NkD(p2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024PwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024jVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		switch (result)
		{
		case 0:
			return _0024rwD(out p1);
		case 1:
			return _0024PVB(out p1);
		case 2:
			return _0024RwD(out p1);
		default:
			p1 = 4002;
			return false;
		}
	}

	protected virtual bool _0024qwD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		return true;
	}

	private bool _0024JVB(out int p1)
	{
		p1 = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(SecretsCopyType), result))
		{
			p1 = 4002;
			return false;
		}
		m_compSecretsDailyCopyBase._0024Sme((SecretsCopyType)result);
		return true;
	}

	private bool _0024kVB(out int p1)
	{
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		p1 = 0;
		m_compBattleBase._0024Bld(result);
		return true;
	}

	private bool _0024KVB(out int p1)
	{
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		p1 = 0;
		m_compBattleBase._0024zKd(result);
		return true;
	}

	private bool _0024lVB(out int p1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var _))
		{
			p1 = 4002;
			return false;
		}
		bool result2 = true;
		if (m_paramList.Count >= 2 && !bool.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		p1 = 0;
		return true;
	}

	private bool _0024LVB(out int p1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			staticActor._0024nLd(result2);
		}
		else
		{
			staticActor._0024MLd();
		}
		p1 = 0;
		return true;
	}

	private bool _0024mVB(out int p1)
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
			return _0024QwD(result, result2, result3, out p1);
		}
		if (m_paramList.Count == 2)
		{
			return _0024MVB(result, result2, out p1);
		}
		if (m_paramList.Count == 1)
		{
			return _0024nVB(result, out p1);
		}
		if (m_paramList.Count == 0)
		{
			return _0024NVB(out p1);
		}
		p1 = 4002;
		return false;
	}

	protected virtual bool _0024QwD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	private bool _0024MVB(int p1, int p2, out int p3)
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2);
		if (configDataCharacterStargazingStepInfo == null)
		{
			p3 = 3101;
			return false;
		}
		int levelNum = configDataCharacterStargazingStepInfo.LevelNum;
		return _0024QwD(p1, p2, levelNum, out p3);
	}

	private bool _0024nVB(int p1, out int p2)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			p2 = 1026;
			return false;
		}
		foreach (CharacterStargazingStepInfo item in staticActor._0024cOC())
		{
			if (!_0024MVB(p1, item.StepId, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	private bool _0024NVB(out int p1)
	{
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			if (!_0024nVB(item._0024IJC(), out p1))
			{
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024oVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count < 2 || !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (!m_compCharacterBase._0024EoD(result, result2, out var p2))
		{
			p1 = 4002;
			return false;
		}
		if (p2._0024NGb())
		{
			foreach (KeyValuePair<int, int> item in p2._0024oGb())
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				if (configDataItemInfo != null)
				{
					_0024rlb._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_GM);
				}
			}
		}
		return true;
	}

	private bool _0024OVB(out int p1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && (!int.TryParse(m_paramList.get_Item(1), out result2) || result2 <= 0))
		{
			p1 = 4002;
			return false;
		}
		staticActor._0024OLd(result2);
		staticActor._0024nLd(result2);
		p1 = 0;
		return true;
	}

	private bool _0024pVB(out int p1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 > 0)
		{
			staticActor._0024pLd(result2);
		}
		else
		{
			staticActor._0024PLd();
		}
		p1 = 0;
		return true;
	}

	protected virtual bool _0024rwD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(1);
		int num2 = _0024SXB(2);
		if (num <= 0 || num2 <= 0)
		{
			p1 = 4002;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num);
		if (configDataWayPointEventInfo == null)
		{
			p1 = 3101;
			return false;
		}
		m_itemOutputs.Clear();
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		for (int i = 1; i <= num2; i++)
		{
			if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous && !_0024plb._0024UED(wayPointId, num, -1, out p1, m_itemOutputs, out var _))
			{
				return false;
			}
		}
		int num3 = _0024Nlb._0024AJD();
		if (num3 < 0)
		{
			_0024Nlb._0024DkD(-num3, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024PVB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		int result3 = 3;
		if (m_paramList.Count > 3)
		{
			int.TryParse(m_paramList.get_Item(3), out result3);
		}
		if (result3 == 0)
		{
			p1 = 0;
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
			if (!_0024olb._0024Dme(result, (RiftSectionGradeType)result3, list, list2, m_itemOutputs, 0, out p1))
			{
				_0024uXB($"CompleteRiftSection Fail! ErrCode:{p1} SectionId:{result} Grade:{result3}");
			}
		}
		p1 = 0;
		return true;
	}

	protected virtual bool _0024RwD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 4 || !int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(SecretsCopyType), result))
		{
			p1 = 4002;
			return false;
		}
		if (!m_compSecretsDailyCopyBase._0024Tme((SecretsCopyType)result, result2))
		{
			return false;
		}
		return true;
	}

	private bool _0024qVB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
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
		p1 = 0;
		switch (text)
		{
		case "-s":
			return _0024jwB(result, out p1);
		case "-c":
			if (result == 0)
			{
				_0024JwB();
				return true;
			}
			return _0024kwB(result, out p1);
		case "-rs":
			return _0024olb._0024eme(result, out p1);
		case "-rc":
			return _0024olb._0024Eme(result, out p1);
		case "-r":
			return _0024olb._0024fme(out p1);
		case "-camp":
			_0024dwB(result, result2);
			return true;
		case "-experience":
			_0024Plb._0024HMD();
			return true;
		case "-worldgroup":
			return _0024KwB(result, out p1);
		case "-event":
			_0024plb._0024ore(result);
			return true;
		case "-selectcard":
			_0024QVB(result);
			p1 = 0;
			return true;
		case "-a":
			_0024JwB();
			_0024jwB(result, out p1);
			_0024Nlb._0024PkD(result);
			return true;
		default:
			p1 = 4002;
			return false;
		}
	}

	private void _0024QVB(int p1)
	{
		_0024vlb._0024dMe(p1);
		_0024ALb._0024Ele();
	}

	private bool _0024rVB(out int p1)
	{
		if (!_0024EwB(0, out var p2))
		{
			p1 = 4002;
			return false;
		}
		if (p2 > 65535)
		{
			p2 = 65535;
		}
		_0024Rlb._0024UHD((ushort)p2);
		p1 = 0;
		return true;
	}

	private bool _0024RVB(out int p1)
	{
		m_compBattleBase._0024wKd(0uL);
		p1 = 0;
		return true;
	}

	private bool _0024sVB(out int p1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		return _0024Nlb._0024tJD(list, out p1);
	}

	private bool _0024SVB(out int p1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		_0024Nlb._0024UJD(list);
		p1 = 0;
		return true;
	}

	private bool _0024tVB(out int p1)
	{
		_0024Nlb._0024vJD();
		p1 = 0;
		return true;
	}

	private bool _0024TVB(out int p1)
	{
		m_compBattleBase._0024wKd(0uL);
		p1 = 0;
		return true;
	}

	private bool _0024uVB(out int p1)
	{
		p1 = 0;
		m_compSecretsDailyCopyBase._0024tme(SecretsCopyType.SecretsCopyType_CreateLife);
		m_compSecretsDailyCopyBase._0024tme(SecretsCopyType.SecretsCopyType_SpiritLight);
		m_compSecretsDailyCopyBase._0024tme(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		m_compSecretsDailyCopyBase._0024tme(SecretsCopyType.SecretsCopyType_ExpInstance);
		return true;
	}

	private bool _0024UVB(out int p1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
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
			if (!_0024Tlb._0024LqD(item, out p1))
			{
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024vVB(out int p1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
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
			if (!_0024Tlb._0024mqD(item, out p1))
			{
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024VVB(out int p1)
	{
		int result = -1;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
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
			if (!_0024Tlb._0024MqD(item, out p1))
			{
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	private bool _0024wVB(out int p1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (!_0024Tlb._0024nqD(result, out p1))
		{
			return false;
		}
		p1 = 0;
		return true;
	}

	private bool _0024WVB(out int p1)
	{
		_0024slb._0024MLe();
		p1 = 0;
		return true;
	}

	private bool _0024xVB(out int p1)
	{
		_0024Ulb._0024aJe();
		p1 = 0;
		return true;
	}

	private bool _0024XVB(out int p1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		_0024Ulb._0024AJe(result);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024swD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024yVB(out int p1)
	{
		p1 = 0;
		_0024Slb._0024qrD();
		return true;
	}

	private bool _0024YVB(out int p1)
	{
		p1 = 0;
		_0024Vlb._0024vQD(StatisticalDataType.AssistCooperateDelegateMission);
		return true;
	}

	private bool _0024zVB(out int p1)
	{
		p1 = 0;
		_0024Slb._0024QrD();
		return true;
	}

	private bool _0024ZVB(out int p1)
	{
		p1 = 0;
		_0024Vlb._0024vQD(StatisticalDataType.AssistSharedDelegateMission);
		return true;
	}

	protected virtual bool _0024fyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024awB(out int p1)
	{
		p1 = 0;
		DateTime p2 = _0024Nlb._0024PUd();
		_0024wlb._0024Jhe(p2);
		return true;
	}

	private bool _0024AwB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		_0024ulb._0024Joe();
		return true;
	}

	private bool _0024bwB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		p1 = 0;
		return _0024ulb._0024koe(result, out p1);
	}

	private bool _0024BwB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Plb._0024iMD(result);
		return true;
	}

	protected bool _0024cwB(out int p1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		sbyte result3 = -1;
		if (m_paramList.Count > 2 && !sbyte.TryParse(m_paramList.get_Item(2), out result3))
		{
			p1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterInCamp())
			{
				foreach (int operationID in item.Value.OperationIDs)
				{
					_0024Plb._0024jMD(item.Key, operationID, result3);
				}
			}
		}
		else
		{
			_0024Plb._0024jMD(result2, result, result3);
		}
		p1 = 0;
		return true;
	}

	protected bool _0024CwB(out int p1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		_0024dwB(result, result2);
		p1 = 0;
		return true;
	}

	private void _0024dwB(int p1, int p2)
	{
		ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p1);
		if (p1 == 0 || configDataCharacterInCamp == null)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterInCamp())
			{
				foreach (int operationID in item.Value.OperationIDs)
				{
					_0024Plb._0024IMD(item.Key, operationID);
				}
			}
			return;
		}
		if (p2 == 0)
		{
			foreach (int operationID2 in configDataCharacterInCamp.OperationIDs)
			{
				_ = operationID2;
				_0024Plb._0024IMD(p1, p2);
			}
			return;
		}
		_0024Plb._0024IMD(p1, p2);
	}

	protected virtual bool _0024SwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024DwB(string p1)
	{
		m_paramDirt.Clear();
		m_paramStrDirt.Clear();
		m_paramList.Clear();
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		string[] array = _0024ewB(p1);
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

	private string[] _0024ewB(string p1)
	{
		string[] array = p1.Split(' ');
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

	private bool _0024EwB(int p1, out int p2)
	{
		p2 = 0;
		if (m_paramList.Count <= p1)
		{
			return false;
		}
		return int.TryParse(m_paramList.get_Item(p1), out p2);
	}

	protected bool _0024fwB(int p1, out int p2)
	{
		p2 = 0;
		if (_0024FwB(p1, out var p3))
		{
			return int.TryParse(p3, out p2);
		}
		return false;
	}

	private bool _0024FwB(int p1, out string p2)
	{
		p2 = string.Empty;
		if (m_paramList.Count <= p1)
		{
			return false;
		}
		p2 = m_paramList.get_Item(p1).Trim();
		return true;
	}

	private bool _0024gwB(int p1, out int p2)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (configDataWorldMapInfo == null)
		{
			p2 = 4002;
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
				if (!_0024plb._0024fXD(iD) && @event.EventType != WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = @event.GetWayPointId();
					if (wayPointId > 0 && !_0024plb._0024UED(wayPointId, iD, 0, out p2, m_itemOutputs, out var _))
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
		int num2 = _0024Nlb._0024AJD();
		if (num2 < 0)
		{
			_0024Nlb._0024DkD(-num2, GameFunctionType.GameFunctionType_GM);
		}
		p2 = 0;
		return true;
	}

	private bool _0024GwB(int p1, out int p2)
	{
		p2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out var result) || !int.TryParse(m_paramList.get_Item(2), out var result2))
		{
			p2 = 4002;
			return false;
		}
		if (!Enum.IsDefined(typeof(CharacterEquipType), result))
		{
			p2 = 3101;
			return false;
		}
		int equipSectionMax = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item((CharacterEquipType)result).GetEquipSectionMax();
		if (result2 > equipSectionMax)
		{
			result2 = equipSectionMax;
		}
		_0024HwB(result2, (CharacterEquipType)result, p1);
		return true;
	}

	private bool _0024hwB(int p1, out int p2)
	{
		p2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out var result))
		{
			p2 = 4002;
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		foreach (int value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			int equipSectionMax = configDataCharacterBaseInfo.EquipType2Infos.get_Item((CharacterEquipType)value).GetEquipSectionMax();
			if (result > equipSectionMax)
			{
				result = equipSectionMax;
			}
			_0024HwB(result, (CharacterEquipType)value, p1);
		}
		return true;
	}

	private void _0024HwB(int p1, CharacterEquipType p2, int p3)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p3);
		for (int num = staticActor._0024NoC(p2); num < p1; num = staticActor._0024NoC(p2))
		{
			if (!staticActor._0024DMd(p2, out var p4))
			{
				_0024uXB("EquipEnhanceDetail fail. charId:{0} equipType:{1} errCode:{2}", p3, p2, p4);
				break;
			}
			if (!staticActor._0024eMd(p2, out p4))
			{
				_0024uXB("EquipEnhanceDetail fail. charId:{0} equipType:{1} section:{2} errCode:{3}", p3, p2, num, p4);
				break;
			}
		}
	}

	private bool _0024iwB(ref int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(result2) == null)
		{
			p1 = 3101;
			return false;
		}
		int num = _0024Nlb._0024wjD();
		if (result2 >= num + 1)
		{
			p1 = 3220;
			return false;
		}
		staticActor._0024hmd(result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024IwB(ref int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int num = _0024Nlb._0024wjD();
		if (result >= num + 1)
		{
			p1 = 3220;
			return false;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			item._0024hmd(result, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024jwB(int p1, out int p2)
	{
		_0024plb._0024nre();
		return _0024ivB(p1, out p2);
	}

	private void _0024JwB()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			(item as StaticActor)._0024sOB();
		}
	}

	private bool _0024kwB(int p1, out int p2)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			p2 = 3200;
			return false;
		}
		(staticActor as StaticActor)._0024sOB();
		p2 = 0;
		return true;
	}

	private bool _0024KwB(int p1, out int p2)
	{
		List<int> worldIds = new List<int>();
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(p1);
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
			_0024plb._0024Nre(item2);
		}
		p2 = 0;
		return true;
	}

	protected bool _0024lwB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		_0024plb._0024nre();
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(result);
		if (configDataWayPointEventInfo == null)
		{
			p1 = 4002;
			return false;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		int p2 = _0024plb._0024Vre(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
		if (configDataWorldMapInfo == null)
		{
			p1 = 4002;
			return false;
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024gwB(1, out p1))
			{
				return false;
			}
			if (!_0024gwB(2, out p1))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024gwB(item.Key, out p1))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Ghostdom && !_0024gwB(1, out p1))
		{
			return false;
		}
		WayPointNode p3 = _0024plb._0024BRe(wayPointId);
		if (!_0024nwB(p3, out p1, p3: false))
		{
			return false;
		}
		p1 = 0;
		return true;
	}

	protected bool _0024LwB(out int p1)
	{
		p1 = 0;
		_0024NrB()._0024aQD<GamePlayerCompDataStatisticsBase>("DataStatistics")._0024TQD();
		return true;
	}

	private bool _0024mwB(int p1, int p2, out int p3)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			p3 = 4002;
			return false;
		}
		foreach (ConditionInfo item in configDataWayPointInfo.AppearCondition)
		{
			if (!_0024MwB(item, out p3))
			{
				return false;
			}
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo == null)
		{
			p3 = 4002;
			return false;
		}
		foreach (ConditionInfo item2 in configDataWayPointEventInfo.UnlockCondition)
		{
			if (!_0024MwB(item2, out p3))
			{
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	private bool _0024MwB(ConditionInfo p1, out int p2)
	{
		if (_0024Xlb._0024BQD(p1, out p2))
		{
			return true;
		}
		switch (p1.CondType)
		{
		case ConditionType.ConditionType_Achievement:
			m_compBattleBase._0024YKd(p1.P1);
			break;
		case ConditionType.ConditionType_Scenario:
		{
			if (_0024plb._0024fXD(p1.P1))
			{
				break;
			}
			int wayPointId = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.P1).GetWayPointId();
			if (wayPointId >= 0)
			{
				WayPointNode p3 = _0024plb._0024BRe(wayPointId);
				if (!_0024nwB(p3, out p2))
				{
					return false;
				}
			}
			break;
		}
		case ConditionType.ConditionType_CampDialog:
			_0024Plb._0024jMD(0, p1.P1, -1);
			break;
		case ConditionType.ConditionType_Rift:
			if (!_0024NvB(out p2, p1.P1))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private bool _0024nwB(WayPointNode p1, out int p2, bool p3 = true)
	{
		_0024OrB("CompleteWayPointEvent Start");
		while (p1 != null)
		{
			_0024OrB(p1.WayPointId.ToString());
			int p4 = 0;
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1.WayPointId);
			if (configDataWayPointInfo.Events.Count > 0)
			{
				int iD = configDataWayPointInfo.Events.get_Item(0).ID;
				if (_0024plb._0024fXD(iD))
				{
					p1 = p1.NextNode;
					continue;
				}
				if (!_0024mwB(p1.WayPointId, iD, out p2))
				{
					return false;
				}
				if (!p3 && p1.NextNode == null)
				{
					break;
				}
				if (!_0024plb._0024fXD(iD) && !_0024plb._0024UED(p1.WayPointId, iD, 0, out p2, m_itemOutputs, out p4))
				{
					return false;
				}
			}
			p1 = p1.NextNode;
		}
		int num = _0024Nlb._0024AJD();
		if (num < 0)
		{
			_0024Nlb._0024DkD(-num, GameFunctionType.GameFunctionType_GM);
		}
		_0024OrB("CompleteWayPointEvent End");
		p2 = 0;
		return true;
	}

	private bool _0024NwB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		foreach (BagItem item in _0024rlb._0024MiD<BagItem>(ItemType.ItemType_EnchantmentScroll, p3))
		{
			if (_0024rlb._0024cID(item.InstanceId) <= 0 && m_compCharacterBase._0024aoD(p2, item.InstanceId, p3: false, out p1))
			{
				return true;
			}
		}
		p1 = 3502;
		return false;
	}

	protected bool _0024owB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		p1 = 0;
		_0024Wlb._0024bme(result);
		return true;
	}

	protected virtual bool _0024twD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024TwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024uwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024UwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024OwB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 == 0)
		{
			foreach (IStaticActor item in m_compCharacterBase._0024SnD())
			{
				_0024pwB(item, result);
			}
		}
		else
		{
			IStaticActor p2 = m_compCharacterBase._0024snD(result2);
			_0024pwB(p2, result);
		}
		p1 = 0;
		return true;
	}

	protected virtual bool _0024vwD(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		p1 = 0;
		return true;
	}

	private void _0024pwB(IStaticActor p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		SoulItemInfo[] array = p1._0024njC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo == null || soulItemInfo.Level >= p2)
			{
				continue;
			}
			int num = 50;
			while (num > 0 && soulItemInfo.Level < p2)
			{
				num--;
				ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
				if (configDataSoulLevelInfo == null || configDataSoulLevelInfo.Exp == 0)
				{
					break;
				}
				_0024rlb._0024vID(soulItemInfo.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
	}

	protected virtual bool _0024VwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024PwB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		_0024vlb._0024eMe(result, result2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024wwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024qwB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		return _0024dLb._0024Bre(result, out p1);
	}

	private bool _0024QwB(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(result);
		if (configDataUnrealSeaLevelInfo == null)
		{
			p1 = 3101;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			p1 = 3101;
			return false;
		}
		configDataBattleSceneInfo.BattleAchievementIds?.ForEach((int p2) =>
		{
			m_compBattleBase._0024zKd(p2);
		});
		p1 = 0;
		return true;
	}

	private bool _0024rwB(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		foreach (SoulItemInfo item in _0024rlb._0024niD<SoulItemInfo>())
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
				_0024rlb._0024vID(item.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
		p1 = 0;
		return true;
	}

	protected virtual bool _0024WwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024xwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024RwB(out int p1)
	{
		int p2 = _0024SXB(0);
		int num = _0024SXB(1);
		_0024xlb._0024nje(p2, (num != int.MinValue) ? num : 0);
		p1 = 0;
		return true;
	}

	protected bool _0024swB(out int p1)
	{
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		_0024xlb._0024Nje(p2, p3);
		p1 = 0;
		return true;
	}

	protected bool _0024SwB(out int p1)
	{
		int p2 = _0024SXB(0);
		_0024xlb._0024oje(p2);
		p1 = 0;
		return true;
	}

	protected bool _0024twB(out int p1)
	{
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		_0024xlb._0024Oje(p2, p3);
		p1 = 0;
		return true;
	}

	protected bool _0024TwB(out int p1)
	{
		int p2 = _0024SXB(0);
		_0024xlb._0024pje(p2);
		p1 = 0;
		return true;
	}

	protected bool _0024uwB(out int p1)
	{
		int p2 = _0024SXB(0);
		_0024xlb._0024Pje(p2);
		p1 = 0;
		return true;
	}

	protected bool _0024UwB(out int p1)
	{
		int p2 = _0024SXB(0);
		_0024xlb._0024qje(p2);
		p1 = 0;
		return true;
	}

	protected bool _0024vwB(out int p1)
	{
		_0024Ylb._0024zOD();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024XwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024VwB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			p1 = 4002;
			return false;
		}
		_0024zlb._0024SLD(configDataBuddhaAffixLevelInfo.BuddhaId, num);
		p1 = 0;
		return true;
	}

	protected bool _0024wwB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p2) == null)
		{
			p1 = 4002;
			return false;
		}
		_0024zlb._0024OLD(p2, p3);
		p1 = 0;
		return true;
	}

	private bool _0024WwB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p2) == null)
		{
			p1 = 4002;
			return false;
		}
		_0024zlb._0024pLD(p2, p3);
		p1 = 0;
		return true;
	}

	private bool _0024xwB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return _0024Zlb._0024vAe(p2, p3);
	}

	private bool _0024XwB(out int p1)
	{
		p1 = 0;
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024Zlb._0024CGD();
		if (peakArenaPlayerInfo != null)
		{
			_0024OrB("GM peakarenaplayerinfoprint: {0}", peakArenaPlayerInfo.ToString());
		}
		else
		{
			_0024OrB("GM peakarenaplayerinfoprint, playerInfo is null");
		}
		return true;
	}

	protected bool _0024ywB(out int p1)
	{
		_0024uXB("GamePlayerCompGMCmdBase::ResetShilipoGameData");
		_0024aLb._0024Ioe(0);
		_0024aLb._0024Hoe(1);
		_0024aLb._0024ioe(0);
		_0024aLb._0024joe(0);
		p1 = 0;
		return true;
	}

	protected bool _0024YwB(out int p1)
	{
		_0024uXB("GamePlayerCompGMCmdBase::ResetShilipoGameCount");
		_0024aLb._0024Ioe(0);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024ywD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024zwB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024GpD(p2);
		if (climbTowerGame == null)
		{
			p1 = 10005;
			return false;
		}
		int p3 = _0024SXB(1);
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(p3);
		if (configDataClimbTowerTreasureCardInfo == null)
		{
			p1 = 10004;
			return false;
		}
		if (!climbTowerGame.CanGetTreasureCard(configDataClimbTowerTreasureCardInfo, out p1))
		{
			return false;
		}
		climbTowerGame.AddGameTreasureCard(p3);
		p1 = 0;
		return true;
	}

	protected bool _0024ZwB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024GpD(result);
		if (climbTowerGame == null)
		{
			p1 = 10005;
			return false;
		}
		climbTowerGame.AddGameCurrencyCount((CurrencyType)result2, result3);
		return true;
	}

	protected bool _0024aWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024GpD(result);
		if (climbTowerGame == null)
		{
			p1 = 10005;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(result2) == null)
		{
			p1 = -33;
			return false;
		}
		IEnumerable<ClimbTowerWayPointInitInfo> nextFloorWayPointInitInfos = climbTowerGame.GetNextFloorWayPointInitInfos();
		if (nextFloorWayPointInitInfos.Count() == 0)
		{
			p1 = -33;
			return false;
		}
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = nextFloorWayPointInitInfos.First();
		if (!climbTowerGame.SetClimbTowerWayPointInitEvent(climbTowerWayPointInitInfo.WayPointId, result2))
		{
			p1 = 10004;
			return false;
		}
		return true;
	}

	private bool _0024AWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 < 0 || result <= 0)
		{
			p1 = 4002;
			return false;
		}
		m_compClimbTowerBase._0024RpD(result, result2);
		return true;
	}

	protected bool _0024bWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		if (result2 < 0 || result <= 0 || result3 <= 0)
		{
			p1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024spD(result, result2, result3, out p1);
	}

	protected bool _0024BWB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024SpD(result, result2, out p1);
	}

	protected bool _0024cWB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (result < 0)
		{
			p1 = 4002;
			return false;
		}
		m_compClimbTowerBase._0024tpD(result);
		p1 = 0;
		return true;
	}

	protected bool _0024CWB(out int p1)
	{
		m_compClimbTowerBase._0024TpD();
		p1 = 0;
		return true;
	}

	protected bool _0024dWB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 < 0)
		{
			p1 = 4002;
			return false;
		}
		return m_compClimbTowerBase._0024upD(result, result2, out p1);
	}

	protected bool _0024DWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		_0024OrB("GM SetStarCrystalSlot charId:{0} slotId:{1} starCrystalId:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		_0024OrB(staticActor._0024Xnd().ToString());
		if (!staticActor._0024ANd(result2, result3, out p1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024eWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		_0024OrB("GM SetStarCrystalSparkle charId:{0} slotType:{1} val:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		_0024OrB(staticActor._0024Xnd().ToString());
		if (!staticActor._0024znd(result2, result3, out p1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024EWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		List<int> list = new List<int>();
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		_0024OrB("GM SetStarCrystalSlotRecommend charId:{0} recommend:{1}", result, result2);
		if (result != 0)
		{
			list.Add(result);
		}
		else
		{
			foreach (IStaticActor item in m_compCharacterBase._0024SnD())
			{
				list.Add(item._0024IJC());
			}
		}
		foreach (int item2 in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item2);
			if (staticActor == null)
			{
				p1 = 3200;
				return false;
			}
			foreach (int item3 in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(staticActor._0024IJC()))
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item3);
				switch (result2)
				{
				case 1:
					if (staticActor._0024ANd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend1, out p1))
					{
					}
					break;
				case 2:
					staticActor._0024ANd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend2, out p1);
					break;
				}
			}
			staticActor._0024bMd();
			_0024OrB("charId:{0} ", item2);
			_0024OrB(staticActor._0024Xnd().ToString());
		}
		return true;
	}

	protected bool _0024fWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024OrB("GM StarCrystalTestRandom1 count:{0}", result);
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
				int randomBumberByAccumulateWeight = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(weightDict);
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
		_0024OrB(stringBuilder.ToString());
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
					int randomBumberByAccumulateWeight2 = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(weightDict2);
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
					int randomBumberByAccumulateWeight3 = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(weightDict3);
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
		_0024OrB(stringBuilder.ToString());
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
						int randomBumberByAccumulateWeight4 = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(weightDict4);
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
					int randomBumberByAccumulateWeight5 = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(weightDict5);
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
		_0024OrB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024FWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024OrB("GM StarCrystalTestRandom2 count:{0}", result);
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
				int randomBumberByAccumulateWeight = _0024Nlb._0024YJD().GetRandomBumberByAccumulateWeight(levelupWeightDict);
				stringBuilder.Append(randomBumberByAccumulateWeight);
				stringBuilder.Append(",");
			}
			stringBuilder.AppendLine();
		}
		_0024OrB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024gWB(out int p1)
	{
		p1 = 0;
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		if (m_paramList.Count < 4)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out result3))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(3), out result4))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 4002;
			return false;
		}
		staticActor._0024BMd((DivineWeaponEnhanceGroupType)result2, result3 - 1, result4);
		return true;
	}

	protected bool _0024GWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 4002;
			return false;
		}
		staticActor._0024cMd();
		return true;
	}

	protected bool _0024hWB(out int p1)
	{
		p1 = 0;
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count >= 2 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		m_compCharacterBase._0024vND(result, result2);
		return true;
	}

	protected virtual bool _0024YwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024zwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024ZwD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024aWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024AWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024HWB(out int p1)
	{
		p1 = 0;
		_0024Nlb._0024HKD();
		return true;
	}

	protected bool _0024iWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024vlb._0024cyD(result);
		if (cardPoolInfo == null)
		{
			p1 = 3101;
			return false;
		}
		if (!cardPoolInfo._0024vlb())
		{
			p1 = 3615;
			return false;
		}
		cardPoolInfo._0024Ylb();
		return true;
	}

	protected virtual bool _0024bWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024IWB(out int p1)
	{
		p1 = 0;
		_0024bLb._0024OvD();
		return true;
	}

	protected virtual bool _0024BWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024cWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024CWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024dWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024DWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024jWB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024ALb._0024Gle(result);
		p1 = 0;
		return true;
	}

	private bool _0024JWB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		_0024bLb._0024bVD(result, result2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024eWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024EWD(out int p1)
	{
		_0024ALb._0024Hle();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024fWD(out int p1)
	{
		_0024ALb._0024hle();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024FWD(int p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	protected virtual bool _0024gWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024GWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024hWD(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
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
		_0024rlb._0024qID(result);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024HWD(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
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
		_0024ALb._0024ile(result);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024iWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024IWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024jWD(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024whe(result, result2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024JWD(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024Whe(result, result2 != 0);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024kWD(out int p1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024Xhe(result, result2 != 0);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024KWD(string p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	protected virtual bool _0024lWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024LWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024kWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result) || result < 0)
		{
			p1 = 4002;
			return false;
		}
		ConfigDataAbysslChallengeRankInfo configDataAbysslChallengeRankInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(result);
		if (configDataAbysslChallengeRankInfo == null)
		{
			p1 = 4002;
			return false;
		}
		ConfigDataAbysslChallengeInfo.Default.CurRankIndex = result;
		ConfigDataAbysslChallengeInfo.Default.RankConfig = configDataAbysslChallengeRankInfo;
		m_compAbysslChallengeBase._0024WGD();
		return true;
	}

	protected bool _0024KWB(string p1, out int p2)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 1)
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p2 = 4002;
			return false;
		}
		if (m_paramList.Count == 2)
		{
			if (!int.TryParse(m_paramList.get_Item(1), out result2))
			{
				p2 = 4002;
				return false;
			}
			if (result2 < 0)
			{
				p2 = 4002;
				return false;
			}
		}
		_0024BLb._0024Uhe(result, result2);
		p2 = 0;
		return true;
	}

	protected virtual bool _0024mWD(string p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	protected virtual bool _0024MWD(string p1, out int p2)
	{
		bool flag = true;
		int result = 0;
		if (m_paramList.Count < 2)
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result2))
		{
			p2 = 4002;
			return false;
		}
		flag = result2 == 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result))
		{
			p2 = 4002;
			return false;
		}
		PlantHomeBuilding plantHomeBuilding = _0024BLb._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (flag)
		{
			_0024BLb._0024BCe(plantHomeBuilding.GetId(), result);
		}
		else
		{
			_0024BLb._0024CCe(plantHomeBuilding.GetId(), result);
		}
		p2 = 0;
		return true;
	}

	protected bool _0024lWB(string p1, out int p2)
	{
		int result = 0;
		int result2 = 1;
		if (m_paramList.Count < 2)
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p2 = 4002;
			return false;
		}
		_0024BLb._0024cHe(result, result2);
		p2 = 0;
		return true;
	}

	protected bool _0024LWB(string p1, out int p2)
	{
		int result = 0;
		int result2 = 1;
		if (m_paramList.Count < 2)
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p2 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p2 = 4002;
			return false;
		}
		_0024BLb._0024CHe(result, result2);
		p2 = 0;
		return true;
	}

	protected bool _0024mWB(out int p1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024dHe(result, result2);
		p1 = 0;
		return true;
	}

	protected bool _0024MWB(out int p1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024DHe(result, result2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024nWD(string p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	protected bool _0024nWB(out int p1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (m_paramList.Count > 1 && !int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024eHe(result, result2);
		p1 = 0;
		return true;
	}

	protected bool _0024NWB(out int p1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		_0024BLb._0024vhe(result);
		p1 = 0;
		return true;
	}

	protected bool _0024oWB(out int p1)
	{
		int result = 0;
		int result2 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		try
		{
			_0024BLb._0024Pce(result, result2, p3: false);
		}
		catch (Exception)
		{
			p1 = int.MinValue;
			return false;
		}
		p1 = 0;
		return true;
	}

	protected bool _0024OWB(out int p1)
	{
		int result = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		_0024cLb._0024TjD(result);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024NWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024pWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		return staticActor._0024vLd(result2, result3, out p1);
	}

	protected bool _0024PWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		return staticActor._0024cmd(result2, result3, out p1);
	}

	protected bool _0024qWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (result == 0)
		{
			foreach (IStaticActor item in m_compCharacterBase._0024SnD())
			{
				if (!_0024svB(item._0024IJC(), InnerPowerBranch.InnerPowerBranch_Main, 60, out p1))
				{
					return false;
				}
				if (!_0024svB(item._0024IJC(), InnerPowerBranch.InnerPowerBranch_Support1, 60, out p1))
				{
					return false;
				}
				if (!_0024svB(item._0024IJC(), InnerPowerBranch.InnerPowerBranch_Support2, 60, out p1))
				{
					return false;
				}
			}
		}
		m_compCharacterBase._0024loD(result, result2);
		return true;
	}

	protected bool _0024QWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 4)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(3), out var result4))
		{
			p1 = 4002;
			return false;
		}
		m_compCharacterBase._0024LoD(result, result2, result3, result4);
		return true;
	}

	protected bool _0024rWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		m_compCharacterBase._0024moD(result, result2, result3);
		return true;
	}

	protected bool _0024RWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compCharacterBase._0024MoD(result);
		return true;
	}

	protected virtual bool _0024oWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024VPD(result);
		return true;
	}

	protected virtual bool _0024OWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024vPD(result);
		return true;
	}

	protected virtual bool _0024pWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024wPD(result);
		return true;
	}

	protected virtual bool _0024PWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024WPD(result);
		return true;
	}

	protected virtual bool _0024qWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024xPD(result);
		return true;
	}

	protected virtual bool _0024QWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024XPD(result);
		return true;
	}

	protected virtual bool _0024rWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !Enum.IsDefined(typeof(CliqueChallengeMode), result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2) || !Enum.IsDefined(typeof(CliqueChallengeCliqueType), result2))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024yPD((CliqueChallengeMode)result, (CliqueChallengeCliqueType)result2, result3);
		return true;
	}

	protected virtual bool _0024RWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024CLb._0024YPD(result);
		return true;
	}

	protected virtual bool _0024sWD(out int p1)
	{
		_0024Nlb._0024ZkD();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024SWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		return m_compAbysslChallengeBase._0024wGD(result, result2, out p1);
	}

	protected bool _0024sWB(out int p1)
	{
		p1 = 0;
		List<int> p2 = new List<int>();
		if (m_paramList.Count == 1 && m_paramList.get_Item(0) != null)
		{
			string[] array = m_paramList.get_Item(0).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result) && result > 0)
				{
					p2.AddUnique(result);
				}
			}
		}
		return m_compAbysslChallengeBase._0024xGD(p2, out p1);
	}

	protected bool _0024SWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		return m_compAbysslChallengeBase._0024XGD(result, out p1);
	}

	private bool _0024tWB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num < 0)
		{
			p1 = 4002;
			return false;
		}
		return _0024tlb._0024rIe(num, out p1);
	}

	private bool _0024TWB(out int p1)
	{
		return _0024tlb._0024RIe(out p1);
	}

	private bool _0024uWB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 3)
		{
			p1 = 4002;
			return false;
		}
		TianDiJourneyMilestoneItem p2 = TianDiJourneyMilestoneItemGenHelper._0024Ynb(m_paramList.ToArray());
		m_compTianDiJourneyBase._0024kQe(p2);
		p1 = 0;
		return true;
	}

	private bool _0024UWB(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024tWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024TWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024uWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024UWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024vWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024VWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024wWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024vWB(out int p1)
	{
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024ype();
		p1 = 0;
		return true;
	}

	protected bool _0024VWB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024Ype(_0024SXB(0));
		p1 = 0;
		return true;
	}

	protected virtual bool _0024WWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024wWB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024zpe(_0024SXB(0));
		p1 = 0;
		return true;
	}

	protected bool _0024WWB(out int p1)
	{
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num < 0)
		{
			p1 = 4002;
			return false;
		}
		int num2 = _0024SXB(1);
		if (num2 < 0)
		{
			p1 = 4002;
			return false;
		}
		int num3 = _0024SXB(2);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(num3) == null)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024Zpe(new Grid2D(num, num2), num3);
		p1 = 0;
		return true;
	}

	protected bool _0024xWB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num < 0)
		{
			p1 = 4002;
			return false;
		}
		int num2 = _0024SXB(1);
		if (num2 < 0)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024aPe(new Grid2D(num, num2));
		p1 = 0;
		return true;
	}

	protected bool _0024XWB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(p2) == null)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024APe(p2);
		p1 = 0;
		return true;
	}

	protected bool _0024yWB(out int p1)
	{
		m_compTearlessGateBase._0024bPe();
		p1 = 0;
		return true;
	}

	protected bool _0024YWB(out int p1)
	{
		m_compTearlessGateBase._0024BPe();
		p1 = 0;
		return true;
	}

	protected bool _0024zWB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num < 0)
		{
			p1 = 4002;
			return false;
		}
		int num2 = _0024SXB(1);
		if (num2 < 0)
		{
			p1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024cPe(num, num2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024xWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024ZWB(out int p1)
	{
		if (m_paramList.Count == 0)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		p1 = 0;
		if (num > 0)
		{
			num = Math.Max(2, num);
			_0024Nlb._0024XkD(_0024Nlb._0024PUd(), num);
		}
		else
		{
			_0024Nlb._0024XkD(DateTime.MinValue, 0);
		}
		return true;
	}

	private bool _0024axB(out int p1)
	{
		m_compDunHuangMuralBase._0024PRD();
		m_compDunHuangMuralBase._0024qRD();
		p1 = 0;
		return true;
	}

	private bool _0024AxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024ooe(result, result2);
		return true;
	}

	private bool _0024bxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 <= 0)
		{
			p1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024Ooe(result, result2);
		return true;
	}

	private bool _0024BxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compSimulationGameBase._0024poe(result);
		return true;
	}

	private bool _0024cxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compWuDaoCupBase._0024gRe(result);
		return true;
	}

	private bool _0024CxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compWuDaoCupBase._0024GRe(result, result2);
		return true;
	}

	private bool _0024dxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		_0024tlb._0024qIe(p2, p3);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024XWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024yWD(out int p1)
	{
		p1 = 0;
		_0024OrB("[fabao]-----fabao handbooks----begin--");
		foreach (FaBaoLinbaoHandBookInfo item in m_compFaBaoBase._0024DTD())
		{
			_0024OrB("[fabao] handbookId:{0} linbaoId:{1}", item.LinbaoHandBookId, item.LinbaoId);
		}
		_0024OrB("[fabao]-----fabao handbooks----end--");
		return true;
	}

	protected virtual bool _0024hyd(out int p1)
	{
		p1 = 0;
		_0024OrB("[fabao]-----fabao carry----begin--");
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_compFaBaoBase._0024qTD();
		if (configDataFaBaoCarry != null)
		{
			foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
			{
				bool flag = m_compFaBaoBase._0024FTD(carrySlot.SlotId);
				int num = m_compFaBaoBase._0024gTD(carrySlot.SlotId);
				_0024OrB("[fabao] carry slotId:{0} isUnlock:{1} fabaoId:{2}", carrySlot.SlotId, flag, num);
			}
		}
		_0024OrB("[fabao]-----fabao carry----end--");
		return true;
	}

	protected virtual bool _0024YWD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024zWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		IFaBaoActor faBaoActor = m_compFaBaoBase._0024YtD(p2);
		if (faBaoActor == null)
		{
			return true;
		}
		faBaoActor._0024cQd();
		return true;
	}

	protected bool _0024DxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFaBaoBase._0024QTD(p2, p3);
		return true;
	}

	protected bool _0024exB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int num = _0024SXB(1);
		if (num < 1)
		{
			num = 1;
		}
		m_compFaBaoBase._0024rTD(p2, num);
		return true;
	}

	protected virtual bool _0024ZWD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		m_compFaBaoBase._0024kTD(p2);
		return true;
	}

	protected virtual bool _0024axD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFaBaoBase._0024KTD(p2, p3);
		return true;
	}

	protected virtual bool _0024AxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		m_compFaBaoBase._0024lTD(p2);
		return true;
	}

	protected virtual bool _0024bxD(out int p1)
	{
		p1 = 0;
		m_compFaBaoBase._0024LTD();
		return true;
	}

	protected virtual bool _0024BxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFaBaoBase._0024mTD(p2, p3);
		return true;
	}

	protected virtual bool _0024cxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFaBaoBase._0024MTD(p2, p3);
		return true;
	}

	protected virtual bool _0024CxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		m_compFaBaoBase._0024nTD(p2, p3, p4);
		return true;
	}

	protected virtual bool _0024dxD(out int p1)
	{
		p1 = 0;
		_0024OrB("[fabao]-----fabao enchants----begin--");
		foreach (KeyValuePair<int, IFaBaoActor> item in m_compFaBaoBase._0024fTD())
		{
			_0024OrB("[fabao] enchant characterId:{0} fabaoId:{1}", item.Key, item.Value._0024qOC());
		}
		_0024OrB("[fabao]-----fabao enchants----end--");
		return true;
	}

	protected virtual bool _0024DxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		m_compFaBaoBase._0024NTD(p2, p3, p4);
		return true;
	}

	protected virtual bool _0024exD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFaBaoBase._0024kxd(p2, p3);
		return true;
	}

	protected virtual bool _0024ExD(out int p1)
	{
		p1 = 0;
		return false;
	}

	protected bool _0024ExB(out int p1)
	{
		p1 = 0;
		m_compFaBaoBase._0024oTD();
		return true;
	}

	private bool _0024fxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024gSe(p2, p3, out p1);
	}

	private bool _0024FxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024GSe(p2, p3, out p1);
	}

	private bool _0024gxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024hSe(p2, p3, out p1);
	}

	private bool _0024GxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024HSe(p2, p3, out p1);
	}

	private bool _0024hxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024iSe(p2, p3, out p1);
	}

	private bool _0024HxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024ISe(p2, p3, out p1);
	}

	private bool _0024ixB(out int p1)
	{
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		if (!m_compYunShanBase._0024fSe(p2, p3, out p1))
		{
			return false;
		}
		m_compYunShanBase._0024FSe(p2, p3, p4);
		return true;
	}

	private bool _0024IxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compYunShanBase._0024jSe(p2, p3, out p1);
	}

	private bool _0024jxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compYunShanBase._0024JSe(p2, out p1);
	}

	protected virtual bool _0024fxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024FxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024gxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024Hyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024GxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024hxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024HxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024ixD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024IxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024jxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024JxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024kxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024KxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024lxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024LxD(out int p1)
	{
		p1 = 0;
		int result;
		if (m_paramList.Count != 0)
		{
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				p1 = 4002;
				return false;
			}
		}
		else
		{
			result = 1;
		}
		m_compSelfBuildSectBase._0024RMe(result);
		return true;
	}

	protected bool _0024JxB(out int p1)
	{
		p1 = 0;
		m_compSelfBuildSectBase._0024sMe();
		return true;
	}

	private bool _0024kxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		m_compSelfBuildSectBase._0024PMe(p2);
		p1 = 0;
		return true;
	}

	private bool _0024KxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compSelfBuildSectBase._0024qMe(p2, p3, out p1);
	}

	private bool _0024lxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		num = configDataConfigableConstInt - num;
		if (num >= configDataConfigableConstInt)
		{
			p1 = 4002;
			return false;
		}
		return m_compSelfBuildSectBase._0024QMe(num, out p1);
	}

	protected virtual bool _0024iyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024LxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		SBSectOrganSurgeryState p3 = (SBSectOrganSurgeryState)_0024SXB(1);
		m_compSelfBuildSectBase._0024XMe(p2, p3);
		p1 = 0;
		return true;
	}

	protected bool _0024mxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compSelfBuildSectBase._0024yMe(p2, p3);
		p1 = 0;
		return true;
	}

	protected bool _0024MxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		m_compSelfBuildSectBase._0024SMe(p2);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024Iyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024nxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024IOe(p2, out p1);
	}

	protected bool _0024NxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		bool p3 = _0024SXB(1) == 1;
		return m_compSouShenBase._0024jOe(p2, p3, out p1);
	}

	protected bool _0024oxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024JOe(p2, out p1);
	}

	protected bool _0024OxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024kOe(p2, out p1);
	}

	protected bool _0024pxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		int num2 = _0024SXB(1);
		if (num2 == 0 || num < 0 || (num == 0 && num2 <= 0))
		{
			p1 = 4002;
			return false;
		}
		return m_compSouShenBase._0024KOe(num, num2, out p1);
	}

	protected virtual bool _0024jyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024PxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024lOe(p2, out p1);
	}

	protected bool _0024qxB(out int p1)
	{
		p1 = 0;
		m_compSouShenBase._0024LOe();
		return true;
	}

	protected bool _0024QxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024mOe(p2, out p1);
	}

	protected bool _0024rxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
		if (configDataSouShenCardInfo == null)
		{
			p1 = 13811;
			return false;
		}
		configDataSouShenCardInfo.IsDisabled = false;
		return true;
	}

	protected bool _0024RxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return m_compSouShenBase._0024MOe(p2, out p1);
	}

	protected virtual bool _0024mxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024MxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024sxB(out int p1)
	{
		m_compAppointBase._0024zhD();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024nxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024NxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024oxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024SxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2 && m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(result) == null)
		{
			p1 = 3101;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(result);
		if (staticActor == null)
		{
			p1 = 3200;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		if (result2 != 0 && ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(result2) == null)
		{
			p1 = 3101;
			return false;
		}
		int result3 = 0;
		if (m_paramList.Count > 2)
		{
			if (!int.TryParse(m_paramList.get_Item(2), out result3))
			{
				p1 = 4002;
				return false;
			}
			if (m_compCharacterBase._0024snD(result) == null)
			{
				p1 = 3200;
				return false;
			}
		}
		if (result2 == 0)
		{
			int p2 = staticActor._0024kJC();
			m_compCharacterBase._0024poD(result, p2);
		}
		else
		{
			if (m_compCharacterBase._0024qoD(result2) == null)
			{
				p1 = 14704;
				return false;
			}
			if (!m_compCharacterBase._0024NoD(result, result2, result3, out p1))
			{
				return false;
			}
			m_compCharacterBase._0024OoD(result, result2, result3);
		}
		p1 = 0;
		return true;
	}

	protected bool _0024txB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!m_compAbyssReappearBase._0024HGD(result, out p1))
		{
			return false;
		}
		m_compAbyssReappearBase._0024iGD(result);
		return true;
	}

	protected bool _0024TxB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compAbyssReappearBase._0024IGD(result);
		return true;
	}

	protected virtual bool _0024OxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024uxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		return _0024ALb._0024sKe(p2, out p1);
	}

	private bool _0024UxB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		DateTime p2;
		try
		{
			p2 = DateTime.Parse(m_paramList.get_Item(0));
		}
		catch (Exception)
		{
			p1 = 4013;
			return false;
		}
		_0024BLb._0024Vhe(p2);
		p1 = 0;
		return true;
	}

	private bool _0024vxB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(result) == null)
		{
			p1 = -111;
			return false;
		}
		m_compRiftReviewBase._0024Ome(result);
		p1 = 0;
		return true;
	}

	private bool _0024VxB(out int p1)
	{
		m_compEightDiagramBase._0024sRD();
		p1 = 0;
		return true;
	}

	private bool _0024wxB(out int p1)
	{
		m_compFengShenBase._0024suD();
		p1 = 0;
		return true;
	}

	private bool _0024WxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num <= 0)
		{
			p1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024SuD(num, out p1);
	}

	private bool _0024xxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		if (num <= 0)
		{
			p1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024tuD(num, out p1);
	}

	private bool _0024XxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return m_compFengShenBase._0024TuD(p2, p3, out p1);
	}

	private bool _0024yxB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		int num2 = _0024SXB(1);
		if (!Enum.IsDefined(typeof(FengShenTrainingPropertyType), num))
		{
			p1 = 4002;
			return false;
		}
		if (num2 < 0)
		{
			p1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024uuD((FengShenTrainingPropertyType)num, num2, out p1);
	}

	private bool _0024YxB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		m_compFengShenBase._0024UuD(p2);
		p1 = 0;
		return true;
	}

	private bool _0024zxB(out int p1)
	{
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		bool p2 = _0024SXB(0) == 1;
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		m_compFengShenBase._0024vuD(p2, p3, p4);
		p1 = 0;
		return true;
	}

	private bool _0024ZxB(out int p1)
	{
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		bool p2 = _0024SXB(0) == 1;
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		m_compFengShenBase._0024VuD(p2, p3, p4);
		p1 = 0;
		return true;
	}

	private bool _0024aXB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		bool p2 = _0024SXB(0) == 1;
		int p3 = _0024SXB(1);
		m_compFengShenBase._0024wuD(p2, p3);
		p1 = 0;
		return true;
	}

	private bool _0024AXB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		m_compFengShenBase._0024WuD(p2, p3);
		p1 = 0;
		return true;
	}

	private bool _0024bXB(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		if (ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(p2) == null)
		{
			p1 = 14830;
			return false;
		}
		m_compCloudGalleryBase._0024tqD(p2);
		p1 = 0;
		return true;
	}

	private bool _0024BXB(out int p1)
	{
		_0024ALb._0024SKe();
		p1 = 0;
		return true;
	}

	private bool _0024cXB(out int p1)
	{
		m_compCrosswordBase._0024FQD();
		p1 = 0;
		return true;
	}

	protected virtual bool _0024pxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024PxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024CXB(out int p1)
	{
		p1 = 0;
		_0024Zlb._0024BLe();
		return true;
	}

	private bool _0024dXB(out int p1)
	{
		p1 = 0;
		_0024Zlb._0024cLe();
		return true;
	}

	private bool _0024DXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		_0024Zlb._0024CLe(p2, p3);
		return true;
	}

	private bool _0024eXB(out int p1)
	{
		p1 = 0;
		_0024Zlb._0024dLe();
		return true;
	}

	private bool _0024EXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 6 && m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		_0024SXB(0);
		if (m_paramList.Count == 6)
		{
			new List<int>
			{
				_0024SXB(1),
				_0024SXB(2),
				_0024SXB(3),
				_0024SXB(4),
				_0024SXB(5)
			};
		}
		else
		{
			new List<int>();
		}
		return true;
	}

	protected virtual bool _0024Kyd(out int p1)
	{
		p1 = 4001;
		return false;
	}

	protected virtual bool _0024qxD(out int p1)
	{
		p1 = 4001;
		return false;
	}

	private bool _0024fXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compSixXuanXuBase._0024zfe(result);
		return true;
	}

	private bool _0024FXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compSixXuanXuBase._0024Zfe(result, result2);
		return true;
	}

	private bool _0024gXB(out int p1)
	{
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		return _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField")._0024QOE(result, m_command == "mbfreset", out p1);
	}

	private bool _0024GXB(out int p1)
	{
		if (m_paramList.Count != 3 || !int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2) || !bool.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		return _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField")._0024tie(result, result2, result3, out p1);
	}

	private bool _0024hXB(out int p1)
	{
		p1 = 4002;
		if (m_paramList.Count != 5 || !int.TryParse(m_paramList.get_Item(1), out var result) || !bool.TryParse(m_paramList.get_Item(4), out var result2))
		{
			return false;
		}
		try
		{
			IConfigDataLoader instance = ConfigDataLoader.Instance;
			if (!JObject.Parse((string)instance.GetType().GetMethod("CheckMajorBattleFieldTemporaryConfiguration").Invoke(instance, new object[5]
			{
				m_paramList.get_Item(0),
				result,
				m_paramList.get_Item(2),
				m_paramList.get_Item(3),
				result2
			})).Value<bool>("Matched"))
			{
				return false;
			}
			p1 = 0;
			return true;
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb("MajorBattleField temporary configuration check failed: {0}", ex);
			return false;
		}
	}

	private bool _0024HXB(out int p1)
	{
		if (m_paramList.Count != 2 || !int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		return _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField")._0024Tie(result, result2, out p1);
	}

	private bool _0024iXB(out int p1)
	{
		int result = 0;
		int num = ((m_command == "mbfmoveteam" || m_command == "mbfaddenemy" || m_command == "mbfmoveenemy" || m_command == "mbfsetroutedirection") ? 3 : 2);
		p1 = 4002;
		if (m_paramList.Count != num || !int.TryParse(m_paramList.get_Item(0), out var result2) || !int.TryParse(m_paramList.get_Item(1), out var result3) || result2 <= 0 || result3 <= 0 || (num == 3 && !int.TryParse(m_paramList.get_Item(2), out result)))
		{
			return false;
		}
		IGamePlayerCompMajorBattleFieldBase gamePlayerCompMajorBattleFieldBase = _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField");
		return m_command switch
		{
			"mbfmoveteam" => gamePlayerCompMajorBattleFieldBase._0024rOE(result2, result3, result, out p1), 
			"mbfexecuteevent" => gamePlayerCompMajorBattleFieldBase._0024Uie(result2, result3, out p1), 
			"mbfmoveenemy" => gamePlayerCompMajorBattleFieldBase._0024Vie(result2, result3, result, out p1), 
			"mbfaddenemy" => gamePlayerCompMajorBattleFieldBase._0024vie(result2, result3, result, p4: true, out p1), 
			"mbfremoveenemy" => gamePlayerCompMajorBattleFieldBase._0024vie(result2, result3, 0, p4: false, out p1), 
			"mbfaddroute" => gamePlayerCompMajorBattleFieldBase._0024wie(result2, result3, p3: true, out p1), 
			"mbfremoveroute" => gamePlayerCompMajorBattleFieldBase._0024wie(result2, result3, p3: false, out p1), 
			"mbfsetroutedirection" => gamePlayerCompMajorBattleFieldBase._0024Wie(result2, result3, result, out p1), 
			_ => false, 
		};
	}

	private bool _0024IXB(out int p1)
	{
		if (m_paramList.Count != 3 || !int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2) || !int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		return _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField")._0024uie(result, result2, result3, out p1);
	}

	protected virtual bool _0024QxD(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024OVD(result);
		return true;
	}

	private bool _0024jXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024pVD(result, result2);
		return true;
	}

	private bool _0024JXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024PVD(result);
		return true;
	}

	private bool _0024kXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compGDTribulationBase._0024qVD(result, result2);
		return true;
	}

	protected bool _0024KXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compRelicBattleBase._0024NLe(result);
		return true;
	}

	protected virtual bool _0024rxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024lXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024nHe(result, result2);
		return true;
	}

	protected bool _0024LXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024NHe(result);
		return true;
	}

	protected bool _0024mXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			p1 = 4002;
			return false;
		}
		m_compJiuRuProBase._0024oHe(result, result2);
		return true;
	}

	protected bool _0024MXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(1), out var result2) || result2 <= 0)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(2), out var result3))
		{
			p1 = 4002;
			return false;
		}
		m_compCelebrityStoryBase._0024NMD(result, result2, result3);
		return true;
	}

	protected bool _0024nXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compCelebrityStoryBase._0024oMD(result);
		return true;
	}

	protected int _0024SXB(int p1)
	{
		if (m_paramList.Count > p1)
		{
			int result = int.MinValue;
			if (int.TryParse(m_paramList.get_Item(p1).Trim(), out result))
			{
				return result;
			}
		}
		return int.MinValue;
	}

	protected ulong _0024tXB(int p1)
	{
		if (m_paramList.Count > p1)
		{
			ulong result = 0uL;
			if (ulong.TryParse(m_paramList.get_Item(p1).Trim(), out result))
			{
				return result;
			}
		}
		return 0uL;
	}

	protected string _0024TXB(int p1)
	{
		if (m_paramList.Count > p1)
		{
			return m_paramList.get_Item(p1).Trim();
		}
		return string.Empty;
	}

	private void _0024uXB(string p1, params object[] p2)
	{
		p1 = $"[GmCmd] {p1}";
		_0024qrB(p1, p2);
	}

	public bool _0024UXB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		_0024Rlb._0024YHD(result);
		p1 = 0;
		return true;
	}

	public bool _0024vXB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (m_paramList.Count >= 0)
		{
			int.TryParse(m_paramList.get_Item(0), out result);
		}
		p1 = 0;
		return true;
	}

	public bool _0024VXB(out int p1)
	{
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		return _0024tlb._0024lIe(out p1);
	}

	public virtual bool _0024txD(out int p1)
	{
		p1 = 0;
		return true;
	}

	public bool _0024wXB(out int p1)
	{
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		return _0024Rlb._0024ZHD(p2, p3, out p1);
	}

	public bool _0024WXB(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		_0024Rlb._0024aiD(-result);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024TxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024uxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024UxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected virtual bool _0024vxD(out int p1)
	{
		if (m_paramList.Count <= 0)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		int num = _0024Nlb._0024kKD() + result;
		if (num < 0)
		{
			num = 0;
		}
		_0024Nlb._0024KKD(num);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024VxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	protected bool _0024xXB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024bse();
		return true;
	}

	protected bool _0024XXB(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		if (!m_compXiyouBase._0024Bse(p2, p3, out p1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024yXB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024cse();
		return true;
	}

	protected bool _0024YXB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024Cse();
		return true;
	}

	protected virtual bool _0024Jyd(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024zXB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024dse();
		return true;
	}

	private bool _0024ZXB(out int p1)
	{
		int p2 = _0024SXB(0);
		p1 = 0;
		m_compXiyouBase._0024Dse(p2);
		return true;
	}

	private bool _0024ayB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024ese();
		return true;
	}

	private bool _0024AyB(out int p1)
	{
		p1 = 0;
		int p2 = _0024SXB(0);
		m_compXiyouBase._0024Ese(p2);
		return true;
	}

	private bool _0024byB(out int p1)
	{
		p1 = 0;
		int p2 = _0024SXB(0);
		m_compXiyouBase._0024fse(p2);
		return true;
	}

	protected virtual bool _0024wxD(out int p1)
	{
		p1 = 0;
		return true;
	}

	private bool _0024ByB(out int p1)
	{
		int p2 = _0024SXB(0);
		p1 = 0;
		m_compXiyouBase._0024nRe(p2);
		return true;
	}

	private bool _0024cyB(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		p1 = 0;
		m_compXiyouBase._0024Fse(p2, p3);
		return true;
	}

	private bool _0024CyB(out int p1)
	{
		int p2 = _0024SXB(0);
		p1 = 0;
		m_compXiyouBase._0024gse(p2);
		return true;
	}

	private bool _0024dyB(out int p1)
	{
		int p2 = _0024SXB(0);
		p1 = 0;
		m_compXiyouBase._0024Gse(p2);
		return true;
	}

	private bool _0024DyB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024hse();
		return true;
	}

	private bool _0024eyB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024Hse();
		return true;
	}

	private bool _0024EyB(out int p1)
	{
		p1 = 0;
		m_compXiyouBase._0024ise();
		return true;
	}

	protected virtual bool _0024WxD(out int p1)
	{
		int p2 = _0024SXB(0);
		p1 = 0;
		m_compXiyouBase._0024Ise(p2);
		return true;
	}

	protected bool _0024fyB(out int p1)
	{
		p1 = 0;
		m_compCustomizedCharacterBase._0024mQD();
		return true;
	}

	protected bool _0024FyB(out int p1)
	{
		p1 = 0;
		EquipSeparatorType p2 = (EquipSeparatorType)_0024SXB(0);
		m_compEquipSeparatorBase._0024otD(p2);
		return true;
	}

	protected virtual bool _0024kyd(out int p1)
	{
		p1 = 0;
		return true;
	}
}
