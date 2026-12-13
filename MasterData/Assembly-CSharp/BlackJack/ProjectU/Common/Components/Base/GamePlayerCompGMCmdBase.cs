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
	private Action _0024OIb;

	[CompilerGenerated]
	private Action _0024pIb;

	private IGamePlayerCompPrestigeBase _0024PIb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private IGamePlayerCompBasicCtxBase _0024qIb;

	private IGamePlayerCompRiftBase _0024QIb;

	private IGamePlayerCompEventPipeBase _0024rIb;

	private IGamePlayerCompWorldMapBase _0024RIb;

	private IGamePlayerCompCampsiteBase _0024sIb;

	private IGamePlayerCompFuncOpenBase _0024SIb;

	private IGamePlayerCompComposeBase _0024tIb;

	private IGamePlayerCompBagBase _0024TIb;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompArenaBase _0024uIb;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	private IGamePlayerCompRandomStoreBase _0024UIb;

	private IGamePlayerCompDelegateMissionBase _0024vIb;

	private IGamePlayerCompMissionBase _0024VIb;

	private IGamePlayerCompCliqueManualBase _0024wIb;

	private IGamePlayerCompShrineBase _0024WIb;

	private IGamePlayerCompMountainBase _0024xIb;

	private IGamePlayerCompSelectCardBase _0024XIb;

	private IGamePlayerCompDataStatisticsBase _0024yIb;

	private IGamePlayerCompGuildBase _0024YIb;

	private IGamePlayerCompResourceBase _0024zIb;

	private IGamePlayerCompMotseTheoryBase _0024ZIb;

	private IGamePlayerCompConditionBase _0024ajb;

	private IGamePlayerCompSwordCompetitionBase _0024Ajb;

	private IGamePlayerCompChasmBase _0024bjb;

	private IGamePlayerCompBuddhaBase _0024Bjb;

	private IGamePlayerCompPeakArenaBase _0024cjb;

	private IGamePlayerCompShilipoGameBase _0024Cjb;

	protected IGamePlayerCompClimbTowerBase m_compClimbTowerBase;

	private IGamePlayerCompOperationalActivityBase _0024djb;

	private IGamePlayerCompFriendBase _0024Djb;

	private IGamePlayerCompHomeBase _0024ejb;

	private IGamePlayerCompBaoQingTianBase _0024Ejb;

	private IGamePlayerCompCliqueChallengeBase _0024fjb;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	private IGamePlayerCompUnrealSeaBase _0024Fjb;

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

	private readonly List<int> _0024gjb = new List<int> { 199999998, 199999999 };

	public event Action EventOnResetPlayerInfo
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024OIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024OIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnKickOffLine
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pIb, value2, action2);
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
		_0024rIb = _0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		_0024qIb = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024QIb = _0024kPB()._0024ikD<GamePlayerCompRiftBase>("Rift");
		_0024PIb = _0024kPB()._0024ikD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024RIb = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024SIb = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024tIb = _0024kPB()._0024ikD<IGamePlayerCompComposeBase>("Compose");
		_0024TIb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024uIb = _0024kPB()._0024ikD<IGamePlayerCompArenaBase>("Arena");
		_0024sIb = _0024kPB()._0024ikD<IGamePlayerCompCampsiteBase>("Campsite");
		m_compSecretsDailyCopyBase = _0024kPB()._0024ikD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024UIb = _0024kPB()._0024ikD<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024vIb = _0024kPB()._0024ikD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024VIb = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		_0024wIb = _0024kPB()._0024ikD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024WIb = _0024kPB()._0024ikD<IGamePlayerCompShrineBase>("Shrine");
		_0024xIb = _0024kPB()._0024ikD<IGamePlayerCompMountainBase>("Mountain");
		_0024XIb = _0024kPB()._0024ikD<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024yIb = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024YIb = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		_0024zIb = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		_0024ZIb = _0024kPB()._0024ikD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024ajb = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024bjb = _0024kPB()._0024ikD<IGamePlayerCompChasmBase>("Chasm");
		_0024Bjb = _0024kPB()._0024ikD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024cjb = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024Cjb = _0024kPB()._0024ikD<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		m_compClimbTowerBase = _0024kPB()._0024ikD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024djb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Djb = _0024kPB()._0024ikD<IGamePlayerCompFriendBase>("Friend");
		_0024ejb = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		_0024Ejb = _0024kPB()._0024ikD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024fjb = _0024kPB()._0024ikD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compAbysslChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024Fjb = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compTianDiJourneyBase = _0024kPB()._0024ikD<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		m_compTearlessGateBase = _0024kPB()._0024ikD<IGamePlayerCompTearlessGateBase>("TearlessGate");
		m_compDunHuangMuralBase = _0024kPB()._0024ikD<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024Ajb = _0024kPB()._0024ikD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compFaBaoBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compYunShanBase = _0024kPB()._0024ikD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024kPB()._0024ikD<IGamePlayerCompSouShenBase>("SouShen");
		m_compAppointBase = _0024kPB()._0024ikD<IGamePlayerCompAppointBase>("Appoint");
		m_compXiyouBase = _0024kPB()._0024ikD<IGamePlayerCompXiyouBase>("Xiyou");
		m_compEquipSeparatorBase = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compRiftReviewBase = _0024kPB()._0024ikD<IGamePlayerCompRiftReviewBase>("RiftReview");
		m_compCustomizedCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compAbyssReappearBase = _0024kPB()._0024ikD<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		m_compEightDiagramBase = _0024kPB()._0024ikD<IGamePlayerCompEightDiagramBase>("EightDiagram");
		m_compFengShenBase = _0024kPB()._0024ikD<IGamePlayerCompFengShenBase>("FengShen");
		m_compCloudGalleryBase = _0024kPB()._0024ikD<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		m_compCrosswordBase = _0024kPB()._0024ikD<IGamePlayerCompCrosswordBase>("Crossword");
		m_compGDTribulationBase = _0024kPB()._0024ikD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		m_compRelicBattleBase = _0024kPB()._0024ikD<IGamePlayerCompRelicBattleBase>("RelicBattle");
		m_compJiuRuProBase = _0024kPB()._0024ikD<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		m_compCelebrityStoryBase = _0024kPB()._0024ikD<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		m_compDiceBase = _0024kPB()._0024ikD<IGamePlayerCompDiceBase>("Dice");
		m_compSimulationGameBase = _0024kPB()._0024ikD<IGamePlayerCompSimulationGameBase>("SimulationGame");
		m_compWuDaoCupBase = _0024kPB()._0024ikD<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		m_compSixXuanXuBase = _0024kPB()._0024ikD<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		return true;
	}

	public bool _0024qPD(string _1, out int _1, out List<BagItem> _1)
	{
		_1 = null;
		if (!_0024aUB(_1))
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
			flag = _0024DTB(out _1);
			break;
		case "additem":
			flag = _0024TPD(out _1);
			break;
		case "completescenario":
			flag = _0024eTB(out _1);
			break;
		case "addcharacter":
			flag = _0024FTB(out _1);
			break;
		case "reinforceunlock":
			flag = _0024fTB(out _1);
			break;
		case "setplayerlevel":
			flag = _0024GTB(out _1);
			break;
		case "addplayerexp":
			flag = _0024hTB(out _1);
			break;
		case "completeriftchapter":
			flag = _0024HTB(out _1);
			break;
		case "addcurrency":
			flag = _0024iTB(out _1);
			break;
		case "resetcurrencydailylimit":
			flag = _0024ITB(out _1);
			break;
		case "completeriftsection":
			flag = _0024jTB(out _1);
			break;
		case "completerift2section":
			flag = _0024JTB(out _1);
			break;
		case "resetriftchallengenums":
			flag = _0024lTB(out _1);
			break;
		case "completeachievement":
			flag = _0024Zsd(out _1);
			break;
		case "posttemplatemail":
			flag = _0024uPD(out _1);
			break;
		case "postcustommail":
			flag = _0024UPD(out _1);
			break;
		case "friendcmd":
			flag = _0024vPD(out _1);
			break;
		case "equipskill":
			flag = _0024LTB(out _1);
			break;
		case "replaceskill":
			flag = _0024mTB(out _1);
			break;
		case "equipenhance":
			flag = _0024MTB(out _1);
			break;
		case "characterstarup":
			flag = _0024nTB(out _1);
			break;
		case "characterlevelup":
			flag = _0024NTB(out _1);
			break;
		case "learninnerpower":
			flag = _0024oTB(out _1);
			break;
		case "weaponenhance":
			flag = _0024pTB(out _1);
			break;
		case "weapongradeup":
			flag = _0024PTB(out _1);
			break;
		case "addprestigeexp":
			flag = _0024QTB(out _1);
			break;
		case "addheadframe":
			flag = _0024WTB(out _1);
			break;
		case "setprestigelevel":
			flag = _0024rTB(out _1);
			break;
		case "adddelegatemission":
			flag = _0024RTB(out _1);
			break;
		case "addalldelegatemission":
			flag = _0024sTB(out _1);
			break;
		case "completedelegatemission":
			flag = _0024STB(out _1);
			break;
		case "cleardmsharecd":
			flag = _0024tTB(out _1);
			break;
		case "cleardmcooperatecd":
			flag = _0024TTB(out _1);
			break;
		case "addmission":
			flag = _0024uTB(out _1);
			break;
		case "finishmission":
			flag = _0024UTB(out _1);
			break;
		case "removemission":
			flag = _0024vTB(out _1);
			break;
		case "setdailymissionscore":
			flag = _0024VTB(out _1);
			break;
		case "generaterandomevent":
			flag = _0024VPD(out _1);
			break;
		case "removerandomevent":
			flag = _0024xTB(out _1);
			break;
		case "setallgamefuncopen":
			flag = _0024XTB(out _1);
			break;
		case "addenergy":
			flag = _0024yTB(out _1);
			break;
		case "resetenergy":
			flag = _0024YTB(out _1);
			break;
		case "addboxenergy":
			flag = _0024zTB(out _1);
			break;
		case "resetboxenergy":
			flag = _0024ZTB(out _1);
			break;
		case "addwakan":
			flag = _0024auB(out _1);
			break;
		case "addarenaticket":
			flag = _0024AuB(out _1);
			break;
		case "arenaaddexp":
			flag = _0024jwB(out _1);
			break;
		case "arenarefreshseason":
			flag = _0024JwB(out _1);
			break;
		case "refresharenatask":
			flag = _0024kwB(out _1);
			break;
		case "flushopponent":
			flag = _0024ZQD(out _1);
			break;
		case "setarenadefendsuccesstimes":
			flag = _0024KwB(out _1);
			break;
		case "setarenabattlescene":
			flag = _0024arD(out _1);
			break;
		case "addsoul":
			flag = _0024wPD(out _1);
			break;
		case "inlaysoul":
			flag = _0024buB(out _1);
			break;
		case "settimeoffset":
			flag = _0024BuB(out _1);
			break;
		case "resetplayerinfo":
			flag = _0024CuB(out _1);
			break;
		case "completebattle":
			flag = _0024cuB(out _1);
			break;
		case "pveplayercontrolnpc":
			flag = _0024aSd(out _1);
			break;
		case "clearbagbytype":
			flag = _0024WPD(out _1);
			break;
		case "completeswordcompetition":
			flag = _0024xPD(out _1);
			break;
		case "kickoffline":
			flag = _0024EuB(out _1);
			break;
		case "modifycreatetimeday":
			flag = _0024fuB(out _1);
			break;
		case "rj":
			flag = _0024MuB(out _1);
			break;
		case "changearenapoint":
			flag = _0024NuB(out _1);
			break;
		case "cleargamesession":
			flag = _0024ouB(out _1);
			break;
		case "completeuserguide":
			flag = _0024OuB(out _1);
			break;
		case "clearuserguide":
			flag = _0024puB(out _1);
			break;
		case "clearalluserguide":
			flag = _0024PuB(out _1);
			break;
		case "resetgamesession":
			flag = _0024quB(out _1);
			break;
		case "secretscompleteall":
			flag = _0024QuB(out _1);
			break;
		case "selectcard":
			flag = _0024XPD(out _1);
			break;
		case "battledropstat":
			flag = _0024FuB(out _1);
			break;
		case "getrandomreward":
			flag = _0024yPD(out _1);
			break;
		case "secretsresetdailytimes":
			flag = _0024guB(out _1);
			break;
		case "removegainedtreasurebox":
			flag = _0024GuB(out _1);
			break;
		case "removecompletedachievement":
			flag = _0024huB(out _1);
			break;
		case "selectrecipe":
			flag = _0024HuB(out _1);
			break;
		case "charachievemetcomplete":
			flag = _0024iuB(out _1);
			break;
		case "charfetterlevelup":
			flag = _0024IuB(out _1);
			break;
		case "resetmanualrefreshcount":
			flag = _0024tuB(out _1);
			break;
		case "addcliquemanual":
			flag = _0024ruB(out _1);
			break;
		case "addcliquecharacter":
			flag = _0024RuB(out _1);
			break;
		case "addcliquemission":
			flag = _0024suB(out _1);
			break;
		case "cliquemissioncomplete":
			flag = _0024SuB(out _1);
			break;
		case "resetmountainseason":
			flag = _0024TuB(out _1);
			break;
		case "setmountaincurnodeindex":
			flag = _0024uuB(out _1);
			break;
		case "sendarenalevelreward":
			flag = _0024QPD(out _1);
			break;
		case "pullselectcardstatistics":
			flag = _0024rPD(out _1);
			break;
		case "addactivity":
			flag = _0024RPD(out _1);
			break;
		case "removeactivity":
			flag = _0024cTB(out _1);
			break;
		case "resetdice":
			flag = _0024SPD(out _1);
			break;
		case "catdiceroll":
			flag = _0024tPD(out _1);
			break;
		case "setdicemax":
			flag = _0024CTB(out _1);
			break;
		case "dicenobagcheck":
			flag = _0024dTB(out _1);
			break;
		case "modifycharachievement":
			flag = _0024LuB(out _1);
			break;
		case "charachievementfinish":
			flag = _0024luB(out _1);
			break;
		case "fastupgraderes":
			flag = _0024KuB(out _1);
			break;
		case "completemountain":
			flag = _0024aqD(out _1);
			break;
		case "resetguildpublishcooperatedelegatemissioncount":
			flag = _0024UuB(out _1);
			break;
		case "resetguildassistcooperatedelegatemissioncount":
			flag = _0024vuB(out _1);
			break;
		case "resetguildpublishsharedassistdelegatemissionCount":
			flag = _0024VuB(out _1);
			break;
		case "resetguildassistshareddelegatemissioncount":
			flag = _0024wuB(out _1);
			break;
		case "clearguildquitcd":
			flag = _0024WuB(out _1);
			break;
		case "finishtribute":
			flag = _0024xuB(out _1);
			break;
		case "addaccumulatetributetimes":
			flag = _0024XuB(out _1);
			break;
		case "setexperience":
			flag = _0024yuB(out _1);
			break;
		case "removecompletedoperationincamp":
			flag = _0024zuB(out _1);
			break;
		case "completeoperationincamp":
			flag = _0024YuB(out _1);
			break;
		case "showwaypointevent":
			flag = _0024HUB(out _1);
			break;
		case "cleardailystatictics":
			flag = _0024iUB(out _1);
			break;
		case "postsurvey":
			flag = _0024AqD(out _1);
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
			flag = _0024zsd(out _1);
			break;
		case "equipenchantment":
			flag = _0024kUB(out _1);
			break;
		case "removemonthcard":
			flag = _0024KUB(out _1);
			break;
		case "resetglobalrechargestorestatus":
			flag = _0024bqD(out _1);
			break;
		case "deliverrechargestoreitem":
			flag = _0024BqD(out _1);
			break;
		case "delivergiftstoreitem":
			flag = _0024cqD(out _1);
			break;
		case "friendtest":
			flag = _0024CqD(out _1);
			break;
		case "charinlaysoullevelup":
			flag = _0024lUB(out _1);
			break;
		case "webinfo":
			flag = _0024DqD(out _1);
			break;
		case "settimesand":
			flag = _0024mUB(out _1);
			break;
		case "setopponentmanualflushtimes":
			flag = _0024lwB(out _1);
			break;
		case "addtemplatemail":
			flag = _0024dqD(out _1);
			break;
		case "trygetshrinebonusreward":
			flag = _0024eqD(out _1);
			break;
		case "completeunrealsea2chapter":
			flag = _0024MUB(out _1);
			break;
		case "removeunrealsealevelachievement":
			flag = _0024nUB(out _1);
			break;
		case "soullevelup":
			flag = _0024NUB(out _1);
			break;
		case "setfuncprogresspoint":
			flag = _0024EqD(out _1);
			break;
		case "setskinshowprogresspoint":
			flag = _0024fqD(out _1);
			break;
		case "addmozichallengetimes":
			flag = _0024oUB(out _1);
			break;
		case "completemozistory2section":
			flag = _0024OUB(out _1);
			break;
		case "resetmozistory":
			flag = _0024pUB(out _1);
			break;
		case "setmoziscore":
			flag = _0024PUB(out _1);
			break;
		case "resetmozibossscorereward":
			flag = _0024qUB(out _1);
			break;
		case "resetmozimissionscorereward":
			flag = _0024QUB(out _1);
			break;
		case "resetmozi":
			flag = _0024rUB(out _1);
			break;
		case "startchasm":
		case "resetchasm":
		case "modifyplayerpoint":
			flag = _0024FqD(out _1);
			break;
		case "resetchasmreward":
			flag = _0024RUB(out _1);
			break;
		case "buddhasettodaydailylevel":
			flag = _0024sUB(out _1);
			break;
		case "buddhasetsupportpoint":
			flag = _0024SUB(out _1);
			break;
		case "buddhasetlevelscore":
			flag = _0024tUB(out _1);
			break;
		case "setpeakarenascore":
			flag = _0024TUB(out _1);
			break;
		case "peakarenaplayerinfoprint":
			flag = _0024uUB(out _1);
			break;
		case "resetshilipogamecount":
			flag = _0024vUB(out _1);
			break;
		case "resetshilipogamedata":
			flag = _0024UUB(out _1);
			break;
		case "throwexception":
			flag = _0024gqD(out _1);
			break;
		case "addclimbtowertreasure":
			flag = _0024VUB(out _1);
			break;
		case "addtowercurrency":
			flag = _0024wUB(out _1);
			break;
		case "setclimbtowerevent":
			flag = _0024WUB(out _1);
			break;
		case "setclimbtowerchallengecount":
			flag = _0024xUB(out _1);
			break;
		case "jumpclimbtowerwaypoint":
			flag = _0024XUB(out _1);
			break;
		case "setclimbtowerunlockeddifficulty":
			flag = _0024yUB(out _1);
			break;
		case "setclimbtowertalentpoints":
			flag = _0024YUB(out _1);
			break;
		case "resetclimbtowertalent":
			flag = _0024zUB(out _1);
			break;
		case "setclimbtowerfinishcount":
			flag = _0024ZUB(out _1);
			break;
		case "setstarcrystalslot":
			flag = _0024avB(out _1);
			break;
		case "setstarcrystalsparkle":
			flag = _0024AvB(out _1);
			break;
		case "starcrystaltestrandom1":
			flag = _0024BvB(out _1);
			break;
		case "starcrystaltestrandom2":
			flag = _0024cvB(out _1);
			break;
		case "setdivineweaponenhancelevel":
			flag = _0024CvB(out _1);
			break;
		case "resetdivineweaponenhancelevel":
			flag = _0024dvB(out _1);
			break;
		case "unlockdivineweapon":
			flag = _0024DvB(out _1);
			break;
		case "jiururesettimes":
			flag = _0024GqD(out _1);
			break;
		case "jiurusetlevel":
			flag = _0024hqD(out _1);
			break;
		case "refreshpeakarenabox":
			flag = _0024HqD(out _1);
			break;
		case "setbattlereportwallbattlerecordwatchnum":
			flag = _0024iqD(out _1);
			break;
		case "setbattlereportwallbattlerecordlikenum":
			flag = _0024IqD(out _1);
			break;
		case "setstarcrystalslotrecommend":
			flag = _0024bvB(out _1);
			break;
		case "setweekrefresh":
			flag = _0024evB(out _1);
			break;
		case "cardpoolcustomreset":
			flag = _0024EvB(out _1);
			break;
		case "importranklist":
			flag = _0024jqD(out _1);
			break;
		case "clearfriendgivereputation":
			flag = _0024fvB(out _1);
			break;
		case "guildbattlecmd":
			flag = _0024JqD(out _1);
			break;
		case "enablebanpick":
			flag = _0024kqD(out _1);
			break;
		case "setpeakarenamap":
			flag = _0024KqD(out _1);
			break;
		case "forcerobot":
			flag = _0024lqD(out _1);
			break;
		case "persistentmessagetest":
			flag = _0024LqD(out _1);
			break;
		case "setfestivevalue":
			flag = _0024FvB(out _1);
			break;
		case "addword":
			flag = _0024gvB(out _1);
			break;
		case "receiveword":
			flag = _0024mqD(out _1);
			break;
		case "resetliondancetimes":
			flag = _0024nqD(out _1);
			break;
		case "resetmakemoneytimes":
			flag = _0024MqD(out _1);
			break;
		case "copy_newaccount":
			flag = _0024oqD(out _1);
			break;
		case "copy_newaccount_friendaid":
			flag = _0024OqD(out _1);
			break;
		case "setsoulredefineluckvalue":
			flag = _0024pqD(out _1);
			break;
		case "setmakemoneylevel":
			flag = _0024PqD(out _1);
			break;
		case "clearpeakarenarankinglist":
			flag = _0024qqD(out _1);
			break;
		case "clearcharacterrankinglist":
			flag = _0024QqD(out _1);
			break;
		case "addguildconvenecontribution":
			flag = _0024wTB(out _1);
			break;
		case "setfoodautocookingstatus":
			flag = _0024rqD(out _1);
			break;
		case "setfoodspecialunlockstatus":
			flag = _0024RqD(out _1);
			break;
		case "setflowerpoolunlockstatus":
			flag = _0024sqD(out _1);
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
			flag = _0024SqD(_1, out _1);
			break;
		case "abysslchallengereset":
		case "abysslchallengesetlevel":
			flag = _0024tqD(out _1);
			break;
		case "abysslchallengerankset":
			flag = _0024GvB(out _1);
			if (flag)
			{
				flag = _0024tqD(out _1);
			}
			break;
		case "homebuildingupgrade":
			flag = _0024hvB(_1, out _1);
			break;
		case "completehometravel":
			flag = _0024uqD(_1, out _1);
			break;
		case "sethomeplantcomplete":
			flag = _0024UqD(_1, out _1);
			break;
		case "settravelcharacterlevel":
			flag = _0024HvB(_1, out _1);
			break;
		case "settravelcitylevel":
			flag = _0024ivB(_1, out _1);
			break;
		case "addtravelcharacterexp":
			flag = _0024IvB(out _1);
			break;
		case "addtravelcityexp":
			flag = _0024jvB(out _1);
			break;
		case "hometraveltest":
			flag = _0024vqD(_1, out _1);
			break;
		case "sethometravelnotecomplete":
			flag = _0024JvB(out _1);
			break;
		case "setbuildingwaitupgradecompleted":
			flag = _0024kvB(out _1);
			break;
		case "sethomecharacterdailymission":
			flag = _0024KvB(out _1);
			break;
		case "resetbaoqingtiancase":
			flag = _0024lvB(out _1);
			break;
		case "setmaxbattletime":
			flag = _0024TqD(out _1);
			break;
		case "removeallglobalmission":
			flag = _0024VqD(out _1);
			break;
		case "setcharacterstargazinglevel":
			flag = _0024LvB(out _1);
			break;
		case "setcharacterbigstarlevel":
			flag = _0024mvB(out _1);
			break;
		case "setinnerforcemax":
			flag = _0024MvB(out _1);
			break;
		case "setinnerforceinfo":
			flag = _0024nvB(out _1);
			break;
		case "setinnerforceskill":
			flag = _0024NvB(out _1);
			break;
		case "unlockallskins":
			flag = _0024ovB(out _1);
			break;
		case "setcliquesweeptimes":
			flag = _0024wqD(out _1);
			break;
		case "setcliquecollecttimes":
			flag = _0024WqD(out _1);
			break;
		case "unlockallcliqueeventlevels":
			flag = _0024xqD(out _1);
			break;
		case "unlockcliquechallengelevels":
			flag = _0024XqD(out _1);
			break;
		case "setcliqueaccumulatesweeptimes":
			flag = _0024yqD(out _1);
			break;
		case "setcliqueaccumulatecollecttimes":
			flag = _0024YqD(out _1);
			break;
		case "setcliquechallengelevel":
			flag = _0024zqD(out _1);
			break;
		case "setcliqueeventedittimes":
			flag = _0024ZqD(out _1);
			break;
		case "toggledailyrefresh":
			flag = _0024aQD(out _1);
			break;
		case "abysslchallengesetdamage":
			flag = _0024AQD(out _1);
			break;
		case "abysslchallengesetachid":
			flag = _0024OvB(out _1);
			break;
		case "abysslchallengenewsetdamage":
			flag = _0024pvB(out _1);
			break;
		case "setnovicelevelmissionscore":
			flag = _0024PvB(out _1);
			break;
		case "setnovicelevelmissioncharged":
			flag = _0024qvB(out _1);
			break;
		case "tiandijourneyaddmilestone":
			flag = _0024QvB(out _1);
			break;
		case "TiandiJourneyRemoveMilestoneItem":
			flag = _0024rvB(out _1);
			break;
		case "removeoperationalactivityhistory":
			flag = _0024bQD(out _1);
			break;
		case "tearlessrevealall":
			flag = _0024BQD(out _1);
			break;
		case "tearlesscompleteall":
			flag = _0024cQD(out _1);
			break;
		case "tearlessplacegrid":
			flag = _0024CQD(out _1);
			break;
		case "tearlesscompleteevent":
			flag = _0024dQD(out _1);
			break;
		case "tearlessenterlevel":
			flag = _0024DQD(out _1);
			break;
		case "tearlesssetgridstate":
			flag = _0024eQD(out _1);
			break;
		case "tearlessreset":
			flag = _0024RvB(out _1);
			break;
		case "tearlesssetfatigue":
			flag = _0024svB(out _1);
			break;
		case "tearlesslogeventtimes":
			flag = _0024EQD(out _1);
			break;
		case "tearlesssetfabaoenergy":
			flag = _0024SvB(out _1);
			break;
		case "tearlessmonsterbufadd":
			flag = _0024tvB(out _1);
			break;
		case "tearlessmonsterbuflist":
			flag = _0024TvB(out _1);
			break;
		case "tearlessplayerbufadd":
			flag = _0024uvB(out _1);
			break;
		case "tearlessplayerbuflist":
			flag = _0024UvB(out _1);
			break;
		case "tearlessfacultyreset":
			flag = _0024vvB(out _1);
			break;
		case "tearlessfacultyset":
			flag = _0024VvB(out _1);
			break;
		case "tearlessgateadditem":
			flag = _0024fQD(out _1);
			break;
		case "triggerlostrewardretrieval":
			flag = _0024wvB(out _1);
			break;
		case "dunhuangunlockall":
			flag = _0024WvB(out _1);
			break;
		case "wudaocupresetentry":
			flag = _0024YvB(out _1);
			break;
		case "wudaocupdiffcomplete":
			flag = _0024zvB(out _1);
			break;
		case "simulationincomeadd":
			flag = _0024xvB(out _1);
			break;
		case "simulationfameadd":
			flag = _0024XvB(out _1);
			break;
		case "simulationunlockall":
			flag = _0024yvB(out _1);
			break;
		case "addactivityactivevalue":
			flag = _0024ZvB(out _1);
			break;
		case "removeallactivities":
			flag = _0024FQD(out _1);
			break;
		case "fabaounlock":
			flag = _0024HQD(out _1);
			break;
		case "fabaolinbaohandbookget":
			flag = _0024gQD(out _1);
			break;
		case "fabaocarryget":
			flag = _0024ASd(out _1);
			break;
		case "fabaoinfo":
			flag = _0024hQD(out _1);
			break;
		case "fabaoreset":
			flag = _0024GQD(out _1);
			break;
		case "fabaoalltop":
			flag = _0024jQD(out _1);
			break;
		case "fabaoaddpoint":
			flag = _0024aVB(out _1);
			break;
		case "fabaolinbaoadditem":
			flag = _0024AVB(out _1);
			break;
		case "fabaoforgeslotactive":
			flag = _0024iQD(out _1);
			break;
		case "fabaolevelup":
			flag = _0024IQD(out _1);
			break;
		case "fabaosoulslotunlock":
			flag = _0024JQD(out _1);
			break;
		case "fabaosoulslotlevelup":
			flag = _0024kQD(out _1);
			break;
		case "fabaolinbaoequip":
			flag = _0024KQD(out _1);
			break;
		case "fabaoextract":
			flag = _0024MQD(out _1);
			break;
		case "fabaoenchantgetall":
			flag = _0024lQD(out _1);
			break;
		case "fabaoenchant":
			flag = _0024LQD(out _1);
			break;
		case "fabaocarry":
			flag = _0024mQD(out _1);
			break;
		case "fabaolimitopenreset":
			flag = _0024bVB(out _1);
			break;
		case "yunshancompleteevent":
			flag = _0024BVB(out _1);
			break;
		case "yunshanresetevent":
			flag = _0024cVB(out _1);
			break;
		case "yunshanaddexp":
			flag = _0024CVB(out _1);
			break;
		case "yunshanchangelevel":
			flag = _0024dVB(out _1);
			break;
		case "yunshanjoinchar":
			flag = _0024DVB(out _1);
			break;
		case "yunshanquitchar":
			flag = _0024eVB(out _1);
			break;
		case "yunshanaddguard":
			flag = _0024EVB(out _1);
			break;
		case "yunshanremoveguard":
			flag = _0024fVB(out _1);
			break;
		case "yunshanremoveallguard":
			flag = _0024FVB(out _1);
			break;
		case "clearpasslevelrecord":
			flag = _0024nQD(out _1);
			break;
		case "querypasslevelrecordcount":
			flag = _0024NQD(out _1);
			break;
		case "copypasslevelrecord":
			flag = _0024oQD(out _1);
			break;
		case "sbsectshowactor":
			flag = _0024bSd(out _1);
			break;
		case "sbsectjoinseason":
			flag = _0024OQD(out _1);
			break;
		case "sbsectmatchusertype":
			flag = _0024pQD(out _1);
			break;
		case "sbsectresetmatchlimit":
			flag = _0024PQD(out _1);
			break;
		case "sbsectchallengetimeout":
			flag = _0024qQD(out _1);
			break;
		case "sbsectchallengefinish":
			flag = _0024QQD(out _1);
			break;
		case "sbsectmatchspuser":
			flag = _0024rQD(out _1);
			break;
		case "sbsectaddforce":
			flag = _0024RQD(out _1);
			break;
		case "sbsectmatchinfo":
			flag = _0024sQD(out _1);
			break;
		case "sbsectcitydefencesave":
			flag = _0024SQD(out _1);
			break;
		case "sbsectresetmyseason":
			flag = _0024tQD(out _1);
			break;
		case "sbsectgeneratehuanshouprefab":
			flag = _0024TQD(out _1);
			break;
		case "sbsectclearallhuanshoucrystal":
			flag = _0024gVB(out _1);
			break;
		case "sbsectaddcity":
			flag = _0024GVB(out _1);
			break;
		case "sbsectsetcitylevel":
			flag = _0024hVB(out _1);
			break;
		case "sbsectsetbattletimes":
			flag = _0024HVB(out _1);
			break;
		case "sbsectprintcity":
			flag = _0024BSd(out _1);
			break;
		case "sbsectsetorgansurgerystate":
			flag = _0024iVB(out _1);
			break;
		case "sbsectsetorganlevel":
			flag = _0024IVB(out _1);
			break;
		case "sbsecthuanshouclearsavesnapshot":
			flag = _0024jVB(out _1);
			break;
		case "soushenshowchar":
			flag = _0024cSd(out _1);
			break;
		case "soushenguildhallmrunlock":
			flag = _0024JVB(out _1);
			break;
		case "soushenguildhallmrchange":
			flag = _0024kVB(out _1);
			break;
		case "soushenbossunlock":
			flag = _0024KVB(out _1);
			break;
		case "soushennpcunlock":
			flag = _0024lVB(out _1);
			break;
		case "soushenaddorgcard":
			flag = _0024LVB(out _1);
			break;
		case "soushenselectcardgroup":
			flag = _0024CSd(out _1);
			break;
		case "soushenexplorecompleteevent":
			flag = _0024mVB(out _1);
			break;
		case "soushenguildmonsterrefinerprint":
			flag = _0024MVB(out _1);
			break;
		case "soushenexploreresetevent":
			flag = _0024nVB(out _1);
			break;
		case "soushenunlockdisablecard":
			flag = _0024NVB(out _1);
			break;
		case "soushencardgroupprint":
			flag = _0024oVB(out _1);
			break;
		case "soushenpvpseteffect":
			flag = _0024uQD(out _1);
			break;
		case "soushenselectcardanalysis":
			flag = _0024UQD(out _1);
			break;
		case "appointfastcomplete":
			flag = _0024OVB(out _1);
			break;
		case "xiyoubossunlock":
			flag = _0024LwB(out _1);
			break;
		case "xiyoucurgamesave":
			flag = _0024mwB(out _1);
			break;
		case "xiyoucleargamesave":
			flag = _0024MwB(out _1);
			break;
		case "xiyoucurgameaddmravel":
			flag = _0024nwB(out _1);
			break;
		case "xiyouaddrelic":
			flag = _0024dSd(out _1);
			break;
		case "xiyouclearrelic":
			flag = _0024NwB(out _1);
			break;
		case "xiyouaddfaculty":
			flag = _0024owB(out _1);
			break;
		case "xiyouclearfaculty":
			flag = _0024OwB(out _1);
			break;
		case "xiyousetmonsterrefinercurhp":
			flag = _0024pwB(out _1);
			break;
		case "xiyousetmonsterrefinermaxhp":
			flag = _0024PwB(out _1);
			break;
		case "xiyousetwaypointevent":
			flag = _0024CrD(out _1);
			break;
		case "xiyouaddgold":
			flag = _0024qwB(out _1);
			break;
		case "xiyouaddpackcoin":
			flag = _0024QwB(out _1);
			break;
		case "xiyouaddcard":
			flag = _0024rwB(out _1);
			break;
		case "xiyouremovecard":
			flag = _0024RwB(out _1);
			break;
		case "xiyoureset":
			flag = _0024swB(out _1);
			break;
		case "xiyoucompletewaypoint":
			flag = _0024SwB(out _1);
			break;
		case "xiyoucompletegame":
			flag = _0024twB(out _1);
			break;
		case "xiyousetbattleextrainfo":
			flag = _0024CrD(out _1);
			break;
		case "ccpvpreset":
			flag = _0024TwB(out _1);
			break;
		case "esdeleteentity":
			flag = _0024uwB(out _1);
			break;
		case "eskongfushowchar":
			flag = _0024DSd(out _1);
			break;
		case "playerdocumentsize":
			flag = _0024vQD(out _1);
			break;
		case "clearheropowerrankinglist":
			flag = _0024VQD(out _1);
			break;
		case "addrankingdata":
			flag = _0024wQD(out _1);
			break;
		case "addbackflowactivity":
			flag = _0024WQD(out _1);
			break;
		case "setbackflowofflinedays":
			flag = _0024QVB(out _1);
			break;
		case "sethomeautostarttime":
			flag = _0024rVB(out _1);
			break;
		case "clearriftreviewinfo":
			flag = _0024RVB(out _1);
			break;
		case "equipkilleffectskin":
			flag = _0024pVB(out _1);
			break;
		case "abyssreappearlevelcomplete":
			flag = _0024PVB(out _1);
			break;
		case "abyssreappearreset":
			flag = _0024qVB(out _1);
			break;
		case "eightdiagramresetalldata":
			flag = _0024sVB(out _1);
			break;
		case "fengshenresetalldata":
			flag = _0024SVB(out _1);
			break;
		case "fengshenaddteamexp":
			flag = _0024tVB(out _1);
			break;
		case "fengshenaddgold":
			flag = _0024TVB(out _1);
			break;
		case "fengshensetchieffinishedround":
			flag = _0024uVB(out _1);
			break;
		case "fengshensettrainingproperty":
			flag = _0024UVB(out _1);
			break;
		case "fengshensetschedule":
			flag = _0024vVB(out _1);
			break;
		case "fengshenchangemapeventeffectgroup":
			flag = _0024VVB(out _1);
			break;
		case "fengshenchangetraininginstruction":
			flag = _0024wVB(out _1);
			break;
		case "fengshenchangetrainingskill":
			flag = _0024WVB(out _1);
			break;
		case "fengshenchangemapevent":
			flag = _0024xVB(out _1);
			break;
		case "cloudgalleryresetalldata":
			flag = _0024XVB(out _1);
			break;
		case "accumulateselectcardresetalldata":
			flag = _0024yVB(out _1);
			break;
		case "crosswordresetdata":
			flag = _0024YVB(out _1);
			break;
		case "hotspringaddbroadcastinfo":
			flag = _0024xQD(out _1);
			break;
		case "queryvoucher":
			flag = _0024ArD(out _1);
			break;
		case "usevoucher":
			flag = _0024brD(out _1);
			break;
		case "addvoucher":
			flag = _0024BrD(out _1);
			break;
		case "applyvoucher":
			flag = _0024crD(out _1);
			break;
		case "suhunautoput":
			flag = _0024XQD(out _1);
			break;
		case "taiwuxsreset":
			flag = _0024eSd(out _1);
			break;
		case "taiwuxsadd":
			flag = _0024yQD(out _1);
			break;
		case "sixxxdelete":
			flag = _0024BwB(out _1);
			break;
		case "sixxxlevelpass":
			flag = _0024cwB(out _1);
			break;
		case "pvpplusfillbox":
			flag = _0024zVB(out _1);
			break;
		case "pvpplusmatchreset":
			flag = _0024ZVB(out _1);
			break;
		case "pvpsetelitepoint":
			flag = _0024awB(out _1);
			break;
		case "pvpshowreset":
			flag = _0024AwB(out _1);
			break;
		case "pvpshowsetchardata":
			flag = _0024bwB(out _1);
			break;
		case "gdtentrydel":
			flag = _0024YQD(out _1);
			break;
		case "gdtfbpointadd":
			flag = _0024CwB(out _1);
			break;
		case "gdlevelreset":
			flag = _0024dwB(out _1);
			break;
		case "gdlevelpass":
			flag = _0024DwB(out _1);
			break;
		case "relicentrydel":
			flag = _0024ewB(out _1);
			break;
		case "botgamesetrank":
			flag = _0024zQD(out _1);
			break;
		case "jiuruprosetjump":
			flag = _0024EwB(out _1);
			break;
		case "jiuruprodel":
			flag = _0024fwB(out _1);
			break;
		case "jiuruprosettoplevel":
			flag = _0024FwB(out _1);
			break;
		case "celebritysetageevent":
			flag = _0024gwB(out _1);
			break;
		case "celebritydel":
			flag = _0024GwB(out _1);
			break;
		}
		_1 = m_itemOutputs;
		return flag;
	}

	protected virtual bool _0024QPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024rPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024sPD(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024cTB(out int _1)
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
		IGamePlayerCompOperationalActivityBase gamePlayerCompOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		if (OperationalActivityHelper._0024Rjb(configDataOperationalActivityInfo))
		{
			return gamePlayerCompOperationalActivityBase._0024qde(result);
		}
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayerCompOperationalActivityBase._0024eTD(result);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024LCe())
			{
				return gamePlayerCompOperationalActivityBase._0024qde(result);
			}
		}
		return _0024sPD(result, out _1);
	}

	protected virtual bool _0024SPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024CTB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int value = _0024hwB(0);
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(336);
		if (configDataConfigableConst != null)
		{
			configDataConfigableConst.Value = value;
		}
		return true;
	}

	protected virtual bool _0024tPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024dTB(out int _1)
	{
		_1 = 0;
		m_compDiceBase._0024TlD();
		return true;
	}

	protected virtual bool _0024TPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024DTB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		string text = _0024iwB(0);
		_0024qIb._0024jED(text);
		return true;
	}

	private bool _0024eTB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		return _0024ETB(result, out _1);
	}

	private bool _0024ETB(int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			Dictionary<int, ConfigDataWorldMapInfo> allConfigDataWorldMapInfo = ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo();
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in allConfigDataWorldMapInfo)
			{
				WorldMapType type = item.Value.Type;
				if ((type._0024gnb() || type == WorldMapType.WorldMapType_Maze || type == WorldMapType.WorldMapType_Maze2) && !_0024CUB(item.Key, out _1))
				{
					_0024lPB("CompleteScenario failed to complete world:{0}", item.Key);
					return false;
				}
			}
			bool flag = true;
			IGamePlayerCompWorldMapBase gamePlayerCompWorldMapBase = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
			int num = gamePlayerCompWorldMapBase._0024JrD();
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num);
			if (configDataWayPointInfo != null)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
				if (configDataWayPointChapterInfo != null)
				{
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
					if (configDataWorldMapInfo != null && configDataWorldMapInfo.Type._0024gnb())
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
						gamePlayerCompWorldMapBase._0024nrD(item2.Key);
						break;
					}
				}
			}
			_1 = 0;
			return true;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		int num2 = _0024RIb._0024MJe(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num2);
		if (configDataWorldMapInfo2 == null)
		{
			_1 = 4002;
			return false;
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024CUB(1, out _1))
			{
				return false;
			}
			if (!_0024CUB(2, out _1))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item3.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024CUB(item3.Key, out _1))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo2.Type == WorldMapType.WorldMapType_Ghostdom && !_0024CUB(1, out _1))
		{
			return false;
		}
		WayPointNode wayPointNode = _0024RIb._0024SJe(wayPointId);
		if (wayPointNode == null)
		{
			_1 = 4002;
			return false;
		}
		return _0024JUB(wayPointNode, out _1);
	}

	private bool _0024fTB(out int _1)
	{
		_1 = 0;
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		m_compCharacterBase._0024aiD(result);
		return true;
	}

	private bool _0024FTB(out int _1)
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
				if (int.TryParse(array2[i], out var result2) && (!result || !_0024gTB(result2)))
				{
					CharacterInfo characterInfo = CharacterInfo._0024Igb(result2);
					if (characterInfo == null)
					{
						_0024IwB("AddCharacter failed. CharId:{0} ErrCode:{1}", result2, 3101);
					}
					else
					{
						m_compCharacterBase._0024IhD(characterInfo, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
			{
				if (!result || !_0024gTB(item.Key))
				{
					CharacterInfo characterInfo2 = CharacterInfo._0024Igb(item.Key);
					if (characterInfo2 == null)
					{
						_0024IwB("AddCharacter failed. CharId:{0} ErrCode:{1}", item.Key, 3101);
					}
					else
					{
						m_compCharacterBase._0024IhD(characterInfo2, GameFunctionType.GameFunctionType_GM);
					}
				}
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024gTB(int _1)
	{
		return _0024gjb.Contains(_1);
	}

	private bool _0024GTB(out int _1)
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
		if (result <= _0024qIb._0024VdD())
		{
			_1 = 0;
			return true;
		}
		int num = _0024qIb._0024VdD();
		int num2 = _0024qIb._0024WdD();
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
			_0024qIb._0024CeD(num3 - num2, GameFunctionType.GameFunctionType_GM);
		}
		_1 = 0;
		return true;
	}

	private bool _0024hTB(out int _1)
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
		_0024qIb._0024CeD(result, GameFunctionType.GameFunctionType_GM);
		_1 = 0;
		return true;
	}

	private bool _0024HTB(out int _1)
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
				if (!_0024QIb._0024BEe(item.Key, (RiftSectionGradeType)result2, out _1))
				{
					return false;
				}
			}
			_1 = 0;
			return true;
		}
		return _0024QIb._0024BEe(result, (RiftSectionGradeType)result2, out _1);
	}

	private bool _0024iTB(out int _1)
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
		_0024qIb._0024FDD((CurrencyType)result, result2, GameFunctionType.GameFunctionType_GM, null, true);
		_1 = 0;
		return true;
	}

	private bool _0024ITB(out int _1)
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
		_0024qIb._0024oDD((CurrencyType)result);
		return true;
	}

	private bool _0024jTB(out int _1)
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
		return _0024QIb._0024CEe(result, (RiftSectionGradeType)result2, list, list2, m_itemOutputs, 0, out _1);
	}

	private bool _0024JTB(out int _1)
	{
		int result = int.MaxValue;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0).Trim(), out result))
		{
			_1 = 4002;
			return false;
		}
		return _0024kTB(out _1, result);
	}

	private bool _0024kTB(out int _1, int _1 = int.MaxValue, bool _1 = true)
	{
		if (_1 || _1 == int.MaxValue)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
			if (configDataRiftSectionInfo == null)
			{
				foreach (KeyValuePair<int, ConfigDataRiftSectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionInfo())
				{
					if (!_0024QIb._0024aRD(item.Key) && !_0024KTB(item.Key, out _1))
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
					if (!_0024QIb._0024aRD(configDataRiftSectionInfo2.ID) && !_0024KTB(configDataRiftSectionInfo2.ID, out _1))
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
									if (!_0024QIb._0024aRD(riftSectionId) && !_0024KTB(riftSectionId, out _1))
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
		if (_0024qIb._0024aDD() < 0)
		{
			_0024qIb._0024EeD();
		}
		_1 = 0;
		return true;
	}

	protected bool _0024KTB(int _1, out int _1)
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
		_0024QIb._0024CEe(configDataRiftSectionInfo.ID, RiftSectionGradeType.RiftSectionGradeType_S, list, list2, m_itemOutputs, 0, out _1);
		return true;
	}

	private bool _0024lTB(out int _1)
	{
		_0024QIb._0024EEe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024Zsd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024uPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024UPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024vPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024LTB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (m_paramList.Count == 1)
		{
			staticActor._0024nHd();
			return true;
		}
		foreach (int item in list)
		{
			bool flag = staticActor._0024kHd(_1: true, item, out _1);
			bool flag2 = staticActor._0024kHd(_1: false, item, out _1);
			if (flag)
			{
				staticActor._0024pCC(item);
			}
			if (flag2)
			{
				staticActor._0024SCC(item);
			}
			if (!flag && !flag2)
			{
				_0024IwB("EquipSkill Fail. skillId:{0} errCode:{1}", item, _1);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024mTB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		staticActor._0024nHd();
		if (list != null)
		{
			foreach (int item in list)
			{
				if (staticActor._0024kHd(_1: true, item, out _1))
				{
					staticActor._0024pCC(item);
				}
			}
		}
		if (list2 != null)
		{
			foreach (int item2 in list2)
			{
				if (staticActor._0024kHd(_1: false, item2, out _1))
				{
					staticActor._0024SCC(item2);
				}
			}
		}
		return true;
	}

	private bool _0024MTB(out int _1)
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
		if (m_compCharacterBase._0024ahD(result) == null)
		{
			_1 = 3200;
			return false;
		}
		bool result2 = true;
		if (m_paramList.Count == 3)
		{
			result2 = _0024dUB(result, out _1);
		}
		else if (m_paramList.Count == 2)
		{
			result2 = _0024DUB(result, out _1);
		}
		return result2;
	}

	private bool _0024nTB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
		for (int i = staticActor._0024FbC(); i < result2; i++)
		{
			if (!staticActor._0024eGd(out _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024NTB(out int _1)
	{
		_1 = 0;
		bool result = false;
		if (m_paramList.Count == 2)
		{
			result = _0024EUB(ref _1);
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024fUB(ref _1);
		}
		else
		{
			_1 = 4002;
		}
		return result;
	}

	private bool _0024oTB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (m_paramList.Count == 3)
		{
			int num = ConfigDataLoader.Instance.GetInnerInfo(result, (InnerPowerBranch)result3, result2)?.NeedCharLevel ?? result2;
			if (staticActor._0024Shd((InnerPowerBranch)result3) >= num)
			{
				_1 = 0;
				return true;
			}
			return _0024OTB(result, (InnerPowerBranch)result3, num, out _1);
		}
		if (!_0024OTB(result, InnerPowerBranch.InnerPowerBranch_Support1, result2, out _1))
		{
			return false;
		}
		if (!_0024OTB(result, InnerPowerBranch.InnerPowerBranch_Support2, result2, out _1))
		{
			return false;
		}
		if (!_0024OTB(result, InnerPowerBranch.InnerPowerBranch_Main, result2, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024OTB(int _1, InnerPowerBranch _1, int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		do
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = staticActor._0024Thd(_1);
			if (configDataInnerPowerUnitInfo == null || configDataInnerPowerUnitInfo.NeedCharLevel > _1)
			{
				_1 = 0;
				return true;
			}
		}
		while (staticActor._0024Uhd(_1, out _1));
		return false;
	}

	private bool _0024pTB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
		if (!staticActor._0024yHd(result2, out _1))
		{
			return false;
		}
		int _2 = -1;
		if (!staticActor._0024YHd(result2, ref _2, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024PTB(out int _1)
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
			IStaticActor staticActor = m_compCharacterBase._0024ahD(result2);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			return _0024qTB(result, staticActor, out _1);
		}
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			if (!_0024qTB(result, item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024qTB(int _1, IStaticActor _1, out int _1)
	{
		while (true)
		{
			if (_1._0024wDC() >= _1)
			{
				_1 = 0;
				return true;
			}
			if (!_1._0024aid(out _1))
			{
				break;
			}
			_1._0024Aid();
		}
		return false;
	}

	private bool _0024QTB(out int _1)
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
		_0024PIb._0024Jee((DistrictType)result, result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024rTB(out int _1)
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
		if (_0024PIb._0024rRD((DistrictType)result) == (PrestigeLevel)result2)
		{
			return true;
		}
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == (PrestigeLevel)result2)
			{
				int minValue = item.Value.MinValue;
				int num = _0024PIb._0024QRD((DistrictType)result);
				_0024PIb._0024Jee((DistrictType)result, minValue - num, GameFunctionType.GameFunctionType_GM);
				break;
			}
		}
		return true;
	}

	private bool _0024RTB(out int _1)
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
		if (!_0024vIb._0024LKD(configDataDelegateMissionInfo))
		{
			_1 = 4203;
		}
		return true;
	}

	private bool _0024sTB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataDelegateMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo())
		{
			_0024vIb._0024LKD(item.Value);
		}
		return true;
	}

	private bool _0024STB(out int _1)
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
		foreach (ILBProcessingDelegateMissionBase item in _0024vIb._0024gKD())
		{
			if (item._0024elD() == result)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_0024vIb._0024iKD(result);
		}
		return true;
	}

	public bool _0024tTB(out int _1)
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
		if (!_0024vIb._0024xKD(result, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024TTB(out int _1)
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
		if (!_0024vIb._0024XKD(result, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024uTB(out int _1)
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
		if (_0024VIb._0024ZRD(result))
		{
			_0024VIb._0024Lbe(result);
		}
		else if (_0024VIb._0024vsD(result))
		{
			_0024VIb._0024mbe(result);
		}
		ILBGamePlayerProcessingMissionBase _2;
		return _0024VIb._0024cSD(result, out _2, out _1);
	}

	private bool _0024UTB(out int _1)
	{
		_1 = 0;
		IGamePlayerCompMissionBase gamePlayerCompMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		if (m_paramList.Count == 0)
		{
			List<int> list = new List<int>();
			foreach (ILBGamePlayerProcessingMissionBase item in gamePlayerCompMissionBase._0024tRD())
			{
				if (!item._0024hBe())
				{
					list.Add(item._0024GBe());
				}
			}
			foreach (int item2 in list)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayerCompMissionBase._0024URD(item2);
				if (iLBGamePlayerProcessingMissionBase != null)
				{
					gamePlayerCompMissionBase._0024XRD(iLBGamePlayerProcessingMissionBase._0024GBe(), out _1);
				}
			}
		}
		else if (m_paramList.Count >= 1)
		{
			if (m_paramDirt.ContainsKey("type"))
			{
				MissionType missionType = (MissionType)m_paramDirt.get_Item("type");
				List<int> list2 = new List<int>();
				foreach (ILBGamePlayerProcessingMissionBase item3 in gamePlayerCompMissionBase._0024tRD())
				{
					if (!item3._0024hBe() && item3._0024FBe().MissionType == missionType)
					{
						list2.Add(item3._0024GBe());
					}
				}
				foreach (int item4 in list2)
				{
					ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = gamePlayerCompMissionBase._0024URD(item4);
					if (iLBGamePlayerProcessingMissionBase2 != null)
					{
						gamePlayerCompMissionBase._0024XRD(iLBGamePlayerProcessingMissionBase2._0024GBe(), out _1);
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
				if (result > 0 && !gamePlayerCompMissionBase._0024XRD(result, out _1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024vTB(out int _1)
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
		if (_0024VIb._0024ZRD(result))
		{
			_0024VIb._0024Lbe(result);
		}
		else if (_0024VIb._0024vsD(result))
		{
			_0024VIb._0024mbe(result);
		}
		return true;
	}

	private bool _0024VTB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		_0024VIb._0024Mbe(num);
		_1 = 0;
		return true;
	}

	private bool _0024wTB(out int _1)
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
		return _0024djb._0024EDe(result, out _1);
	}

	private bool _0024WTB(out int _1)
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
		return _0024qIb._0024LDD(result, out _1);
	}

	protected virtual bool _0024VPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024xTB(out int _1)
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
			_0024RIb._0024RJe(result, result2, _1: false);
		}
		else
		{
			_0024RIb._0024sJe();
		}
		_1 = 0;
		return true;
	}

	private bool _0024XTB(out int _1)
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
		_0024qIb._0024oeD(hashSet);
		return true;
	}

	private bool _0024yTB(out int _1)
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
		_0024qIb._0024deD(result, GameFunctionType.GameFunctionType_GM, true);
		return true;
	}

	private bool _0024YTB(out int _1)
	{
		_1 = 0;
		_0024qIb._0024EeD();
		return true;
	}

	private bool _0024zTB(out int _1)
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
		_0024qIb._0024DeD(result, GameFunctionType.GameFunctionType_GM, _1: false, "2");
		return true;
	}

	private bool _0024ZTB(out int _1)
	{
		_1 = 0;
		_0024qIb._0024feD();
		return true;
	}

	private bool _0024auB(out int _1)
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
		_0024tIb.AddWakan(result);
		_1 = 0;
		return true;
	}

	private bool _0024AuB(out int _1)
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
		_0024uIb._0024QBD(result, GameFunctionType.GameFunctionType_GM);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024wPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024buB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		IEnumerable<SoulItemInfo> source = _0024TIb._0024mcD<SoulItemInfo>(ItemType.ItemType_Soul, result2);
		if (!source.Any())
		{
			_1 = 3708;
			return false;
		}
		SoulItemInfo soulItemInfo = source.FirstOrDefault((SoulItemInfo soulItemInfo2) => !_0024TIb._0024zCD(soulItemInfo2.InstanceId));
		if (soulItemInfo == null)
		{
			_1 = 3708;
			return false;
		}
		if (num >= 0)
		{
			if (!m_compCharacterBase._0024tiD(result, soulItemInfo.InstanceId, num, out _1))
			{
				return false;
			}
			return m_compCharacterBase._0024uiD(result, soulItemInfo.InstanceId, num, out _1);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024Did();
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (m_compCharacterBase._0024tiD(result, soulItemInfo.InstanceId, num2, out _1) && m_compCharacterBase._0024uiD(result, soulItemInfo.InstanceId, num2, out _1))
			{
				return true;
			}
		}
		_1 = 3709;
		return false;
	}

	private bool _0024BuB(out int _1)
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
		_0024qIb._0024CED(result);
		_1 = 0;
		return true;
	}

	private bool _0024cuB(out int _1)
	{
		m_compBattleBase._0024zfd(_1: false);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024aSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024CuB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024OIb != null)
		{
			_0024OIb();
		}
		return true;
	}

	protected virtual bool _0024WPD(out int _1)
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
			result = _0024euB();
		}
		else if (m_paramList.Count == 1)
		{
			result = _0024DuB(out _1);
		}
		return result;
	}

	protected virtual bool _0024xPD(out int _1)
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
		return _0024duB(result, out _1);
	}

	private bool _0024duB(int _1, out int _1)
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
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !_0024Ajb._0024zwD(configDataSwordCompetitionPointInfo.PrePointId) && !_0024duB(configDataSwordCompetitionPointInfo.PrePointId, out _1))
		{
			return false;
		}
		_0024Ajb._0024cHe(_1);
		_0024lPB("CompleteSwordCompetitionPointId pointId={0}", _1);
		_1 = 0;
		return true;
	}

	private bool _0024DuB(out int _1)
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
		_0024TIb._0024bCD((BagType)result, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024euB()
	{
		foreach (int value in Enum.GetValues(typeof(BagType)))
		{
			_0024TIb._0024bCD((BagType)value, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024EuB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0 || m_paramDirt.Count != 0 || m_paramStrDirt.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024pIb != null)
		{
			_0024pIb();
		}
		return true;
	}

	private bool _0024fuB(out int _1)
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
		DateTime dateTime = _0024qIb._0024DDD().AddDays(result);
		_0024qIb._0024neD(dateTime);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024XPD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024FuB(out int _1)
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
			return _0024zPD(out _1);
		case 1:
			return _0024muB(out _1);
		case 2:
			return _0024ZPD(out _1);
		default:
			_1 = 4002;
			return false;
		}
	}

	protected virtual bool _0024yPD(out int _1)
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

	private bool _0024guB(out int _1)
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
		m_compSecretsDailyCopyBase._0024REe((SecretsCopyType)result);
		return true;
	}

	private bool _0024GuB(out int _1)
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
		m_compBattleBase._0024Xfd(result);
		return true;
	}

	private bool _0024huB(out int _1)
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
		m_compBattleBase._0024vfd(result);
		return true;
	}

	private bool _0024HuB(out int _1)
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

	private bool _0024iuB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
			staticActor._0024Igd(result2);
		}
		else
		{
			staticActor._0024igd();
		}
		_1 = 0;
		return true;
	}

	private bool _0024IuB(out int _1)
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
			return _0024YPD(result, result2, result3, out _1);
		}
		if (m_paramList.Count == 2)
		{
			return _0024juB(result, result2, out _1);
		}
		if (m_paramList.Count == 1)
		{
			return _0024JuB(result, out _1);
		}
		if (m_paramList.Count == 0)
		{
			return _0024kuB(out _1);
		}
		_1 = 4002;
		return false;
	}

	protected virtual bool _0024YPD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024juB(int _1, int _1, out int _1)
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (configDataCharacterStargazingStepInfo == null)
		{
			_1 = 3101;
			return false;
		}
		int levelNum = configDataCharacterStargazingStepInfo.LevelNum;
		return _0024YPD(_1, _1, levelNum, out _1);
	}

	private bool _0024JuB(int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 1026;
			return false;
		}
		foreach (CharacterStargazingStepInfo item in staticActor._0024hjC())
		{
			if (!_0024juB(_1, item.StepId, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024kuB(out int _1)
	{
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			if (!_0024JuB(item._0024QeC(), out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024KuB(out int _1)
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
		if (!m_compCharacterBase._0024MHD(result, result2, out var _2))
		{
			_1 = 4002;
			return false;
		}
		if (_2._0024fgb())
		{
			foreach (KeyValuePair<int, int> item in _2._0024Fgb())
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				if (configDataItemInfo != null)
				{
					_0024TIb._0024NcD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_GM);
				}
			}
		}
		return true;
	}

	private bool _0024luB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
		staticActor._0024kgd(result2);
		staticActor._0024Igd(result2);
		_1 = 0;
		return true;
	}

	private bool _0024LuB(out int _1)
	{
		if (m_paramList.Count < 1 || !int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
			staticActor._0024Kgd(result2);
		}
		else
		{
			staticActor._0024lgd();
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024zPD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(1);
		int num2 = _0024hwB(2);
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
			if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous && !_0024RIb._0024vYd(wayPointId, num, -1, out _1, m_itemOutputs, out var _))
			{
				return false;
			}
		}
		int num3 = _0024qIb._0024aDD();
		if (num3 < 0)
		{
			_0024qIb._0024deD(-num3, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024muB(out int _1)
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
			if (!_0024QIb._0024CEe(result, (RiftSectionGradeType)result3, list, list2, m_itemOutputs, 0, out _1))
			{
				_0024IwB($"CompleteRiftSection Fail! ErrCode:{_1} SectionId:{result} Grade:{result3}");
			}
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024ZPD(out int _1)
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
		if (!m_compSecretsDailyCopyBase._0024SEe((SecretsCopyType)result, result2))
		{
			return false;
		}
		return true;
	}

	private bool _0024MuB(out int _1)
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
			return _0024FUB(result, out _1);
		case "-c":
			if (result == 0)
			{
				_0024gUB();
				return true;
			}
			return _0024GUB(result, out _1);
		case "-rs":
			return _0024QIb._0024dEe(result, out _1);
		case "-rc":
			return _0024QIb._0024DEe(result, out _1);
		case "-r":
			return _0024QIb._0024eEe(out _1);
		case "-camp":
			_0024ZuB(result, result2);
			return true;
		case "-experience":
			_0024sIb._0024hGD();
			return true;
		case "-worldgroup":
			return _0024hUB(result, out _1);
		case "-event":
			_0024RIb._0024fJe(result);
			return true;
		case "-selectcard":
			_0024nuB(result);
			_1 = 0;
			return true;
		case "-a":
			_0024gUB();
			_0024FUB(result, out _1);
			_0024qIb._0024peD(result);
			return true;
		default:
			_1 = 4002;
			return false;
		}
	}

	private void _0024nuB(int _1)
	{
		_0024XIb._0024cfe(_1);
		_0024djb._0024DDe();
	}

	private bool _0024NuB(out int _1)
	{
		if (!_0024bUB(0, out var _2))
		{
			_1 = 4002;
			return false;
		}
		if (_2 > 65535)
		{
			_2 = 65535;
		}
		_0024uIb._0024uBD((ushort)_2);
		_1 = 0;
		return true;
	}

	private bool _0024ouB(out int _1)
	{
		m_compBattleBase._0024sfd(0uL);
		_1 = 0;
		return true;
	}

	private bool _0024OuB(out int _1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		return _0024qIb._0024SDD(list, out _1);
	}

	private bool _0024puB(out int _1)
	{
		List<int> list = new List<int>();
		foreach (string param in m_paramList)
		{
			if (int.TryParse(param, out var result))
			{
				list.Add(result);
			}
		}
		_0024qIb._0024uDD(list);
		_1 = 0;
		return true;
	}

	private bool _0024PuB(out int _1)
	{
		_0024qIb._0024UDD();
		_1 = 0;
		return true;
	}

	private bool _0024quB(out int _1)
	{
		m_compBattleBase._0024sfd(0uL);
		_1 = 0;
		return true;
	}

	private bool _0024QuB(out int _1)
	{
		_1 = 0;
		m_compSecretsDailyCopyBase._0024sEe(SecretsCopyType.SecretsCopyType_CreateLife);
		m_compSecretsDailyCopyBase._0024sEe(SecretsCopyType.SecretsCopyType_SpiritLight);
		m_compSecretsDailyCopyBase._0024sEe(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		m_compSecretsDailyCopyBase._0024sEe(SecretsCopyType.SecretsCopyType_ExpInstance);
		return true;
	}

	private bool _0024ruB(out int _1)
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
			if (!_0024wIb._0024TJD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024RuB(out int _1)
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
			if (!_0024wIb._0024uJD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024suB(out int _1)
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
			if (!_0024wIb._0024UJD(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024SuB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (!_0024wIb._0024vJD(result, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024tuB(out int _1)
	{
		_0024UIb._0024Lee();
		_1 = 0;
		return true;
	}

	private bool _0024TuB(out int _1)
	{
		_0024xIb._0024zBe();
		_1 = 0;
		return true;
	}

	private bool _0024uuB(out int _1)
	{
		int result = -1;
		if (m_paramList.Count != 1 || !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024xIb._0024ZBe(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024aqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024UuB(out int _1)
	{
		_1 = 0;
		_0024vIb._0024yKD();
		return true;
	}

	private bool _0024vuB(out int _1)
	{
		_1 = 0;
		_0024yIb._0024dKD(StatisticalDataType.AssistCooperateDelegateMission);
		return true;
	}

	private bool _0024VuB(out int _1)
	{
		_1 = 0;
		_0024vIb._0024YKD();
		return true;
	}

	private bool _0024wuB(out int _1)
	{
		_1 = 0;
		_0024yIb._0024dKD(StatisticalDataType.AssistSharedDelegateMission);
		return true;
	}

	protected virtual bool _0024zsd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024WuB(out int _1)
	{
		_1 = 0;
		DateTime dateTime = _0024qIb._0024Jpd();
		_0024YIb._0024cae(dateTime);
		return true;
	}

	private bool _0024xuB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		_0024WIb._0024IGe();
		return true;
	}

	private bool _0024XuB(out int _1)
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
		return _0024WIb._0024jGe(result, out _1);
	}

	private bool _0024yuB(out int _1)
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
		_0024sIb._0024HGD(result);
		return true;
	}

	protected bool _0024YuB(out int _1)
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
					_0024sIb._0024IGD(item.Key, operationID, result3);
				}
			}
		}
		else
		{
			_0024sIb._0024IGD(result2, result, result3);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024zuB(out int _1)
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
		_0024ZuB(result, result2);
		_1 = 0;
		return true;
	}

	private void _0024ZuB(int _1, int _1)
	{
		ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1);
		if (_1 == 0 || configDataCharacterInCamp == null)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterInCamp())
			{
				foreach (int operationID in item.Value.OperationIDs)
				{
					_0024sIb._0024iGD(item.Key, operationID);
				}
			}
			return;
		}
		if (_1 == 0)
		{
			foreach (int operationID2 in configDataCharacterInCamp.OperationIDs)
			{
				_ = operationID2;
				_0024sIb._0024iGD(_1, _1);
			}
			return;
		}
		_0024sIb._0024iGD(_1, _1);
	}

	protected virtual bool _0024AqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024aUB(string _1)
	{
		m_paramDirt.Clear();
		m_paramStrDirt.Clear();
		m_paramList.Clear();
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		string[] array = _0024AUB(_1);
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

	private string[] _0024AUB(string _1)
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

	private bool _0024bUB(int _1, out int _1)
	{
		_1 = 0;
		if (m_paramList.Count <= _1)
		{
			return false;
		}
		return int.TryParse(m_paramList.get_Item(_1), out _1);
	}

	protected bool _0024BUB(int _1, out int _1)
	{
		_1 = 0;
		if (_0024cUB(_1, out var _2))
		{
			return int.TryParse(_2, out _1);
		}
		return false;
	}

	private bool _0024cUB(int _1, out string _1)
	{
		_1 = string.Empty;
		if (m_paramList.Count <= _1)
		{
			return false;
		}
		_1 = m_paramList.get_Item(_1).Trim();
		return true;
	}

	private bool _0024CUB(int _1, out int _1)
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
				if (!_0024RIb._0024LrD(iD) && @event.EventType != WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = @event.GetWayPointId();
					if (wayPointId > 0 && !_0024RIb._0024vYd(wayPointId, iD, 0, out _1, m_itemOutputs, out var _))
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
		int num2 = _0024qIb._0024aDD();
		if (num2 < 0)
		{
			_0024qIb._0024deD(-num2, GameFunctionType.GameFunctionType_GM);
		}
		_1 = 0;
		return true;
	}

	private bool _0024dUB(int _1, out int _1)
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
		_0024eUB(result2, (CharacterEquipType)result, _1);
		return true;
	}

	private bool _0024DUB(int _1, out int _1)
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
			_0024eUB(result, (CharacterEquipType)value, _1);
		}
		return true;
	}

	private void _0024eUB(int _1, CharacterEquipType _1, int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		for (int num = staticActor._0024SIC(_1); num < _1; num = staticActor._0024SIC(_1))
		{
			if (!staticActor._0024zGd(_1, out var _2))
			{
				_0024IwB("EquipEnhanceDetail fail. charId:{0} equipType:{1} errCode:{2}", _1, _1, _2);
				break;
			}
			if (!staticActor._0024ZGd(_1, out _2))
			{
				_0024IwB("EquipEnhanceDetail fail. charId:{0} equipType:{1} section:{2} errCode:{3}", _1, _1, num, _2);
				break;
			}
		}
	}

	private bool _0024EUB(ref int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result) || !int.TryParse(m_paramList.get_Item(1), out var result2))
		{
			_1 = 4002;
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
		int num = _0024qIb._0024VdD();
		if (result2 >= num + 1)
		{
			_1 = 3220;
			return false;
		}
		staticActor._0024CGd(result2, GameFunctionType.GameFunctionType_GM);
		return true;
	}

	private bool _0024fUB(ref int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		int num = _0024qIb._0024VdD();
		if (result >= num + 1)
		{
			_1 = 3220;
			return false;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			item._0024CGd(result, GameFunctionType.GameFunctionType_GM);
		}
		return true;
	}

	private bool _0024FUB(int _1, out int _1)
	{
		_0024RIb._0024eJe();
		return _0024ETB(_1, out _1);
	}

	private void _0024gUB()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			(item as StaticActor)._0024OnB();
		}
	}

	private bool _0024GUB(int _1, out int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		(staticActor as StaticActor)._0024OnB();
		_1 = 0;
		return true;
	}

	private bool _0024hUB(int _1, out int _1)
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
			_0024RIb._0024EJe(item2);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024HUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		_0024RIb._0024eJe();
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
		int num = _0024RIb._0024MJe(wayPointId);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null)
		{
			_1 = 4002;
			return false;
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_NewNormal)
		{
			if (!_0024CUB(1, out _1))
			{
				return false;
			}
			if (!_0024CUB(2, out _1))
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
			{
				if (item.Value.Type == WorldMapType.WorldMapType_Maze2 && !_0024CUB(item.Key, out _1))
				{
					return false;
				}
			}
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Ghostdom && !_0024CUB(1, out _1))
		{
			return false;
		}
		WayPointNode wayPointNode = _0024RIb._0024SJe(wayPointId);
		if (!_0024JUB(wayPointNode, out _1, _1: false))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024iUB(out int _1)
	{
		_1 = 0;
		_0024kPB()._0024ikD<GamePlayerCompDataStatisticsBase>("DataStatistics")._0024BKD();
		return true;
	}

	private bool _0024IUB(int _1, int _1, out int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			_1 = 4002;
			return false;
		}
		foreach (ConditionInfo item in configDataWayPointInfo.AppearCondition)
		{
			if (!_0024jUB(item, out _1))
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
			if (!_0024jUB(item2, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024jUB(ConditionInfo _1, out int _1)
	{
		if (_0024ajb._0024JkD(_1, out _1))
		{
			return true;
		}
		switch (_1.CondType)
		{
		case ConditionType.ConditionType_Achievement:
			m_compBattleBase._0024Ufd(_1.P1);
			break;
		case ConditionType.ConditionType_Scenario:
		{
			if (_0024RIb._0024LrD(_1.P1))
			{
				break;
			}
			int wayPointId = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.P1).GetWayPointId();
			if (wayPointId >= 0)
			{
				WayPointNode wayPointNode = _0024RIb._0024SJe(wayPointId);
				if (!_0024JUB(wayPointNode, out _1))
				{
					return false;
				}
			}
			break;
		}
		case ConditionType.ConditionType_CampDialog:
			_0024sIb._0024IGD(0, _1.P1, -1);
			break;
		case ConditionType.ConditionType_Rift:
			if (!_0024kTB(out _1, _1.P1))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private bool _0024JUB(WayPointNode _1, out int _1, bool _1 = true)
	{
		_0024lPB("CompleteWayPointEvent Start");
		while (_1 != null)
		{
			_0024lPB(_1.WayPointId.ToString());
			int _2 = 0;
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1.WayPointId);
			if (configDataWayPointInfo.Events.Count > 0)
			{
				int iD = configDataWayPointInfo.Events.get_Item(0).ID;
				if (_0024RIb._0024LrD(iD))
				{
					_1 = _1.NextNode;
					continue;
				}
				if (!_0024IUB(_1.WayPointId, iD, out _1))
				{
					return false;
				}
				if (!_1 && _1.NextNode == null)
				{
					break;
				}
				if (!_0024RIb._0024LrD(iD) && !_0024RIb._0024vYd(_1.WayPointId, iD, 0, out _1, m_itemOutputs, out _2))
				{
					return false;
				}
			}
			_1 = _1.NextNode;
		}
		int num = _0024qIb._0024aDD();
		if (num < 0)
		{
			_0024qIb._0024deD(-num, GameFunctionType.GameFunctionType_GM);
		}
		_0024lPB("CompleteWayPointEvent End");
		_1 = 0;
		return true;
	}

	private bool _0024kUB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		foreach (BagItem item in _0024TIb._0024mcD<BagItem>(ItemType.ItemType_EnchantmentScroll, num2))
		{
			if (_0024TIb._0024BCD(item.InstanceId) <= 0 && m_compCharacterBase._0024iHD(num, item.InstanceId, _1: false, out _1))
			{
				return true;
			}
		}
		_1 = 3502;
		return false;
	}

	protected bool _0024KUB(out int _1)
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
		_0024zIb._0024aEe(result);
		return true;
	}

	protected virtual bool _0024bqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024BqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024cqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024CqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024lUB(out int _1)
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
			foreach (IStaticActor item in m_compCharacterBase._0024AhD())
			{
				_0024LUB(item, result);
			}
		}
		else
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(result2);
			_0024LUB(staticActor, result);
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024dqD(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024LUB(IStaticActor _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		SoulItemInfo[] array = _1._0024VDC();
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
				_0024TIb._0024UCD(soulItemInfo.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
	}

	protected virtual bool _0024DqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024mUB(out int _1)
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
		_0024XIb._0024dfe(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024eqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024MUB(out int _1)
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
		return _0024Fjb._0024Sje(result, out _1);
	}

	private bool _0024nUB(out int _1)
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
			m_compBattleBase._0024vfd(num);
		});
		_1 = 0;
		return true;
	}

	private bool _0024NUB(out int _1)
	{
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		foreach (SoulItemInfo item in _0024TIb._0024McD<SoulItemInfo>())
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
				_0024TIb._0024UCD(item.InstanceId, configDataSoulLevelInfo.Exp);
			}
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024EqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024fqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024oUB(out int _1)
	{
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_0024ZIb._0024mBe(num, (num2 != int.MinValue) ? num2 : 0);
		_1 = 0;
		return true;
	}

	protected bool _0024OUB(out int _1)
	{
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_0024ZIb._0024MBe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024pUB(out int _1)
	{
		int num = _0024hwB(0);
		_0024ZIb._0024nBe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024PUB(out int _1)
	{
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_0024ZIb._0024NBe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024qUB(out int _1)
	{
		int num = _0024hwB(0);
		_0024ZIb._0024oBe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024QUB(out int _1)
	{
		int num = _0024hwB(0);
		_0024ZIb._0024OBe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024rUB(out int _1)
	{
		int num = _0024hwB(0);
		_0024ZIb._0024pBe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024RUB(out int _1)
	{
		_0024bjb._0024hID();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024FqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024sUB(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Bjb._0024sFD(configDataBuddhaAffixLevelInfo.BuddhaId, num);
		_1 = 0;
		return true;
	}

	protected bool _0024SUB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Bjb._0024oFD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024tUB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024Bjb._0024OFD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024TUB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return _0024cjb._0024BUD(num, num2);
	}

	private bool _0024uUB(out int _1)
	{
		_1 = 0;
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024cjb._0024cAD();
		if (peakArenaPlayerInfo != null)
		{
			_0024lPB("GM peakarenaplayerinfoprint: {0}", peakArenaPlayerInfo.ToString());
		}
		else
		{
			_0024lPB("GM peakarenaplayerinfoprint, playerInfo is null");
		}
		return true;
	}

	protected bool _0024UUB(out int _1)
	{
		_0024IwB("GamePlayerCompGMCmdBase::ResetShilipoGameData");
		_0024Cjb._0024HGe(0);
		_0024Cjb._0024GGe(1);
		_0024Cjb._0024hGe(0);
		_0024Cjb._0024iGe(0);
		_1 = 0;
		return true;
	}

	protected bool _0024vUB(out int _1)
	{
		_0024IwB("GamePlayerCompGMCmdBase::ResetShilipoGameCount");
		_0024Cjb._0024HGe(0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024gqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024VUB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024OID(num);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		int num2 = _0024hwB(1);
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

	protected bool _0024wUB(out int _1)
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
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024OID(result);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		climbTowerGame.AddGameCurrencyCount((CurrencyType)result2, result3);
		return true;
	}

	protected bool _0024WUB(out int _1)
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
		IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024OID(result);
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

	private bool _0024xUB(out int _1)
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
		m_compClimbTowerBase._0024ZID(result, result2);
		return true;
	}

	protected bool _0024XUB(out int _1)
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
		return m_compClimbTowerBase._0024ajD(result, result2, result3, out _1);
	}

	protected bool _0024yUB(out int _1)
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
		return m_compClimbTowerBase._0024AjD(result, result2, out _1);
	}

	protected bool _0024YUB(out int _1)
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
		m_compClimbTowerBase._0024bjD(result);
		_1 = 0;
		return true;
	}

	protected bool _0024zUB(out int _1)
	{
		m_compClimbTowerBase._0024BjD();
		_1 = 0;
		return true;
	}

	protected bool _0024ZUB(out int _1)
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
		return m_compClimbTowerBase._0024cjD(result, result2, out _1);
	}

	protected bool _0024avB(out int _1)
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
		_0024lPB("GM SetStarCrystalSlot charId:{0} slotId:{1} starCrystalId:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		_0024lPB(staticActor._0024tHd().ToString());
		if (!staticActor._0024wHd(result2, result3, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024AvB(out int _1)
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
		_0024lPB("GM SetStarCrystalSparkle charId:{0} slotType:{1} val:{2}", result, result2, result3);
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		_0024lPB(staticActor._0024tHd().ToString());
		if (!staticActor._0024UHd(result2, result3, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024bvB(out int _1)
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
		_0024lPB("GM SetStarCrystalSlotRecommend charId:{0} recommend:{1}", result, result2);
		if (result != 0)
		{
			list.Add(result);
		}
		else
		{
			foreach (IStaticActor item in m_compCharacterBase._0024AhD())
			{
				list.Add(item._0024QeC());
			}
		}
		foreach (int item2 in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item2);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			foreach (int item3 in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(staticActor._0024QeC()))
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item3);
				switch (result2)
				{
				case 1:
					if (staticActor._0024wHd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend1, out _1))
					{
					}
					break;
				case 2:
					staticActor._0024wHd(item3, configDataDivineWeaponEnhanceUnitInfo.SlotRecommend2, out _1);
					break;
				}
			}
			staticActor._0024WGd();
			_0024lPB("charId:{0} ", item2);
			_0024lPB(staticActor._0024tHd().ToString());
		}
		return true;
	}

	protected bool _0024BvB(out int _1)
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
		_0024lPB("GM StarCrystalTestRandom1 count:{0}", result);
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
				int randomBumberByAccumulateWeight = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(weightDict);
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
		_0024lPB(stringBuilder.ToString());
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
					int randomBumberByAccumulateWeight2 = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(weightDict2);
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
					int randomBumberByAccumulateWeight3 = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(weightDict3);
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
		_0024lPB(stringBuilder.ToString());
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
						int randomBumberByAccumulateWeight4 = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(weightDict4);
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
					int randomBumberByAccumulateWeight5 = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(weightDict5);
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
		_0024lPB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024cvB(out int _1)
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
		_0024lPB("GM StarCrystalTestRandom2 count:{0}", result);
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
				int randomBumberByAccumulateWeight = _0024qIb._0024yDD().GetRandomBumberByAccumulateWeight(levelupWeightDict);
				stringBuilder.Append(randomBumberByAccumulateWeight);
				stringBuilder.Append(",");
			}
			stringBuilder.AppendLine();
		}
		_0024lPB(stringBuilder.ToString());
		return true;
	}

	protected bool _0024CvB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		staticActor._0024xGd((DivineWeaponEnhanceGroupType)result2, result3 - 1, result4);
		return true;
	}

	protected bool _0024dvB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 4002;
			return false;
		}
		staticActor._0024XGd();
		return true;
	}

	protected bool _0024DvB(out int _1)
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
		m_compCharacterBase._0024dHD(result, result2);
		return true;
	}

	protected virtual bool _0024GqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024hqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024HqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024iqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024IqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024evB(out int _1)
	{
		_1 = 0;
		_0024qIb._0024hED();
		return true;
	}

	protected bool _0024EvB(out int _1)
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
		CardPoolInfo cardPoolInfo = _0024XIb._0024IRD(result);
		if (cardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!cardPoolInfo._0024LKb())
		{
			_1 = 3615;
			return false;
		}
		cardPoolInfo._0024pKb();
		return true;
	}

	protected virtual bool _0024jqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024fvB(out int _1)
	{
		_1 = 0;
		_0024Djb._0024WOD();
		return true;
	}

	protected virtual bool _0024JqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024kqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024KqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024lqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024LqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024FvB(out int _1)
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
		_0024djb._0024FDe(result);
		_1 = 0;
		return true;
	}

	private bool _0024gvB(out int _1)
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
		_0024Djb._0024jpD(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024mqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024MqD(out int _1)
	{
		_0024djb._0024GDe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024nqD(out int _1)
	{
		_0024djb._0024gDe();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024NqD(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024oqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024OqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024pqD(out int _1)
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
		_0024TIb._0024PCD(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024PqD(out int _1)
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
		_0024djb._0024hDe(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024qqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024QqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024rqD(out int _1)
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
		_0024ejb._0024Oae(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RqD(out int _1)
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
		_0024ejb._0024pae(result, result2 != 0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024sqD(out int _1)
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
		_0024ejb._0024qae(result, result2 != 0);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024SqD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024tqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024TqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024GvB(out int _1)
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
		m_compAbysslChallengeBase._0024wAD();
		return true;
	}

	protected bool _0024hvB(string _1, out int _1)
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
		_0024ejb._0024nae(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024uqD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024UqD(string _1, out int _1)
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
		PlantHomeBuilding plantHomeBuilding = _0024ejb._0024HVD<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (flag)
		{
			_0024ejb._0024iwD(plantHomeBuilding.GetId(), result);
		}
		else
		{
			_0024ejb._0024jwD(plantHomeBuilding.GetId(), result);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024HvB(string _1, out int _1)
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
		_0024ejb._0024Uae(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024ivB(string _1, out int _1)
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
		_0024ejb._0024vae(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024IvB(out int _1)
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
		_0024ejb._0024Vae(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024jvB(out int _1)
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
		_0024ejb._0024wae(result, result2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024vqD(string _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024JvB(out int _1)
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
		_0024ejb._0024Wae(result, result2);
		_1 = 0;
		return true;
	}

	protected bool _0024kvB(out int _1)
	{
		int result = 0;
		if (m_paramList.Count > 0 && !int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		_0024ejb._0024Nae(result);
		_1 = 0;
		return true;
	}

	protected bool _0024KvB(out int _1)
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
			_0024ejb._0024wVD(result, result2, _1: false);
		}
		catch (Exception)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024lvB(out int _1)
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
		_0024Ejb._0024tdD(result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024VqD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024LvB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024Qgd(result2, result3, out _1);
	}

	protected bool _0024mvB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024Xgd(result2, result3, out _1);
	}

	protected bool _0024MvB(out int _1)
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
			foreach (IStaticActor item in m_compCharacterBase._0024AhD())
			{
				if (!_0024OTB(item._0024QeC(), InnerPowerBranch.InnerPowerBranch_Main, 60, out _1))
				{
					return false;
				}
				if (!_0024OTB(item._0024QeC(), InnerPowerBranch.InnerPowerBranch_Support1, 60, out _1))
				{
					return false;
				}
				if (!_0024OTB(item._0024QeC(), InnerPowerBranch.InnerPowerBranch_Support2, 60, out _1))
				{
					return false;
				}
			}
		}
		m_compCharacterBase._0024tHD(result, result2);
		return true;
	}

	protected bool _0024nvB(out int _1)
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
		m_compCharacterBase._0024THD(result, result2, result3, result4);
		return true;
	}

	protected bool _0024NvB(out int _1)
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
		m_compCharacterBase._0024uHD(result, result2, result3);
		return true;
	}

	protected bool _0024ovB(out int _1)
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
		m_compCharacterBase._0024UHD(result);
		return true;
	}

	protected virtual bool _0024wqD(out int _1)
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
		_0024fjb._0024DJD(result);
		return true;
	}

	protected virtual bool _0024WqD(out int _1)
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
		_0024fjb._0024dJD(result);
		return true;
	}

	protected virtual bool _0024xqD(out int _1)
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
		_0024fjb._0024eJD(result);
		return true;
	}

	protected virtual bool _0024XqD(out int _1)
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
		_0024fjb._0024EJD(result);
		return true;
	}

	protected virtual bool _0024yqD(out int _1)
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
		_0024fjb._0024fJD(result);
		return true;
	}

	protected virtual bool _0024YqD(out int _1)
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
		_0024fjb._0024FJD(result);
		return true;
	}

	protected virtual bool _0024zqD(out int _1)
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
		_0024fjb._0024gJD((CliqueChallengeMode)result, (CliqueChallengeCliqueType)result2, result3);
		return true;
	}

	protected virtual bool _0024ZqD(out int _1)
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
		_0024fjb._0024GJD(result);
		return true;
	}

	protected virtual bool _0024aQD(out int _1)
	{
		_0024qIb._0024zeD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024AQD(out int _1)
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
		return m_compAbysslChallengeBase._0024VAD(result, result2, out _1);
	}

	protected bool _0024OvB(out int _1)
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
		return m_compAbysslChallengeBase._0024WAD(list, out _1);
	}

	protected bool _0024pvB(out int _1)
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
		return m_compAbysslChallengeBase._0024xAD(result, out _1);
	}

	private bool _0024PvB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		return _0024VIb._0024qbe(num, out _1);
	}

	private bool _0024qvB(out int _1)
	{
		return _0024VIb._0024Qbe(out _1);
	}

	private bool _0024QvB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 3)
		{
			_1 = 4002;
			return false;
		}
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = TianDiJourneyMilestoneItemGenHelper._0024pMb(m_paramList.ToArray());
		m_compTianDiJourneyBase._0024jje(tianDiJourneyMilestoneItem);
		_1 = 0;
		return true;
	}

	private bool _0024rvB(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024bQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024BQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024cQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024CQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024dQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024DQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024eQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024RvB(out int _1)
	{
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024xHe();
		_1 = 0;
		return true;
	}

	protected bool _0024svB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024XHe(_0024hwB(0));
		_1 = 0;
		return true;
	}

	protected virtual bool _0024EQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024SvB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024yHe(_0024hwB(0));
		_1 = 0;
		return true;
	}

	protected bool _0024tvB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hwB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		int num3 = _0024hwB(2);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(num3) == null)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024YHe(new Grid2D(num, num2), num3);
		_1 = 0;
		return true;
	}

	protected bool _0024TvB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hwB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024zHe(new Grid2D(num, num2));
		_1 = 0;
		return true;
	}

	protected bool _0024uvB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(num) == null)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024ZHe(num);
		_1 = 0;
		return true;
	}

	protected bool _0024UvB(out int _1)
	{
		m_compTearlessGateBase._0024aie();
		_1 = 0;
		return true;
	}

	protected bool _0024vvB(out int _1)
	{
		m_compTearlessGateBase._0024Aie();
		_1 = 0;
		return true;
	}

	protected bool _0024VvB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num < 0)
		{
			_1 = 4002;
			return false;
		}
		int num2 = _0024hwB(1);
		if (num2 < 0)
		{
			_1 = 4002;
			return false;
		}
		m_compTearlessGateBase._0024bie(num, num2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024fQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024wvB(out int _1)
	{
		if (m_paramList.Count == 0)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		_1 = 0;
		if (num > 0)
		{
			num = Math.Max(2, num);
			_0024qIb._0024xeD(_0024qIb._0024Jpd(), num);
		}
		else
		{
			_0024qIb._0024xeD(DateTime.MinValue, 0);
		}
		return true;
	}

	private bool _0024WvB(out int _1)
	{
		m_compDunHuangMuralBase._0024XlD();
		m_compDunHuangMuralBase._0024ylD();
		_1 = 0;
		return true;
	}

	private bool _0024xvB(out int _1)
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
		m_compSimulationGameBase._0024nGe(result, result2);
		return true;
	}

	private bool _0024XvB(out int _1)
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
		m_compSimulationGameBase._0024NGe(result, result2);
		return true;
	}

	private bool _0024yvB(out int _1)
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
		m_compSimulationGameBase._0024oGe(result);
		return true;
	}

	private bool _0024YvB(out int _1)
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
		m_compWuDaoCupBase._0024xJe(result);
		return true;
	}

	private bool _0024zvB(out int _1)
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
		m_compWuDaoCupBase._0024XJe(result, result2);
		return true;
	}

	private bool _0024ZvB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_0024VIb._0024pbe(num, num2);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024FQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024gQD(out int _1)
	{
		_1 = 0;
		_0024lPB("[fabao]-----fabao handbooks----begin--");
		foreach (FaBaoLinbaoHandBookInfo item in m_compFaBaoBase._0024LnD())
		{
			_0024lPB("[fabao] handbookId:{0} linbaoId:{1}", item.LinbaoHandBookId, item.LinbaoId);
		}
		_0024lPB("[fabao]-----fabao handbooks----end--");
		return true;
	}

	protected virtual bool _0024ASd(out int _1)
	{
		_1 = 0;
		_0024lPB("[fabao]-----fabao carry----begin--");
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_compFaBaoBase._0024ynD();
		if (configDataFaBaoCarry != null)
		{
			foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
			{
				bool flag = m_compFaBaoBase._0024NnD(carrySlot.SlotId);
				int num = m_compFaBaoBase._0024onD(carrySlot.SlotId);
				_0024lPB("[fabao] carry slotId:{0} isUnlock:{1} fabaoId:{2}", carrySlot.SlotId, flag, num);
			}
		}
		_0024lPB("[fabao]-----fabao carry----end--");
		return true;
	}

	protected virtual bool _0024GQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024hQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		IFaBaoActor faBaoActor = m_compFaBaoBase._0024GnD(num);
		if (faBaoActor == null)
		{
			return true;
		}
		faBaoActor._0024xKd();
		return true;
	}

	protected bool _0024aVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFaBaoBase._0024YnD(num, num2);
		return true;
	}

	protected bool _0024AVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		if (num2 < 1)
		{
			num2 = 1;
		}
		m_compFaBaoBase._0024znD(num, num2);
		return true;
	}

	protected virtual bool _0024HQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		m_compFaBaoBase._0024snD(num);
		return true;
	}

	protected virtual bool _0024iQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFaBaoBase._0024SnD(num, num2);
		return true;
	}

	protected virtual bool _0024IQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		m_compFaBaoBase._0024tnD(num);
		return true;
	}

	protected virtual bool _0024jQD(out int _1)
	{
		_1 = 0;
		m_compFaBaoBase._0024TnD();
		return true;
	}

	protected virtual bool _0024JQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFaBaoBase._0024unD(num, num2);
		return true;
	}

	protected virtual bool _0024kQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFaBaoBase._0024UnD(num, num2);
		return true;
	}

	protected virtual bool _0024KQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		int num3 = _0024hwB(2);
		m_compFaBaoBase._0024vnD(num, num2, num3);
		return true;
	}

	protected virtual bool _0024lQD(out int _1)
	{
		_1 = 0;
		_0024lPB("[fabao]-----fabao enchants----begin--");
		foreach (KeyValuePair<int, IFaBaoActor> item in m_compFaBaoBase._0024nnD())
		{
			_0024lPB("[fabao] enchant characterId:{0} fabaoId:{1}", item.Key, item.Value._0024vjC());
		}
		_0024lPB("[fabao]-----fabao enchants----end--");
		return true;
	}

	protected virtual bool _0024LQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		int num3 = _0024hwB(2);
		m_compFaBaoBase._0024VnD(num, num2, num3);
		return true;
	}

	protected virtual bool _0024mQD(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFaBaoBase._0024eRd(num, num2);
		return true;
	}

	protected virtual bool _0024MQD(out int _1)
	{
		_1 = 0;
		return false;
	}

	protected bool _0024bVB(out int _1)
	{
		_1 = 0;
		m_compFaBaoBase._0024wnD();
		return true;
	}

	private bool _0024BVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024xKe(num, num2, out _1);
	}

	private bool _0024cVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024XKe(num, num2, out _1);
	}

	private bool _0024CVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024yKe(num, num2, out _1);
	}

	private bool _0024dVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024YKe(num, num2, out _1);
	}

	private bool _0024DVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024zKe(num, num2, out _1);
	}

	private bool _0024eVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024ZKe(num, num2, out _1);
	}

	private bool _0024EVB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		int num3 = _0024hwB(2);
		if (!m_compYunShanBase._0024wKe(num, num2, out _1))
		{
			return false;
		}
		m_compYunShanBase._0024WKe(num, num2, num3);
		return true;
	}

	private bool _0024fVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compYunShanBase._0024ale(num, num2, out _1);
	}

	private bool _0024FVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compYunShanBase._0024Ale(num, out _1);
	}

	protected virtual bool _0024nQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024NQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024oQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024bSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024OQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024pQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024PQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024qQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024QQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024rQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024RQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024sQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024SQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024tQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024TQD(out int _1)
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
		m_compSelfBuildSectBase._0024Qfe(result);
		return true;
	}

	protected bool _0024gVB(out int _1)
	{
		_1 = 0;
		m_compSelfBuildSectBase._0024rfe();
		return true;
	}

	private bool _0024GVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		m_compSelfBuildSectBase._0024Ofe(num);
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
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compSelfBuildSectBase._0024pfe(num, num2, out _1);
	}

	private bool _0024HVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		num = configDataConfigableConstInt - num;
		if (num >= configDataConfigableConstInt)
		{
			_1 = 4002;
			return false;
		}
		return m_compSelfBuildSectBase._0024Pfe(num, out _1);
	}

	protected virtual bool _0024BSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024iVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		SBSectOrganSurgeryState sBSectOrganSurgeryState = (SBSectOrganSurgeryState)_0024hwB(1);
		m_compSelfBuildSectBase._0024Wfe(num, sBSectOrganSurgeryState);
		_1 = 0;
		return true;
	}

	protected bool _0024IVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compSelfBuildSectBase._0024xfe(num, num2);
		_1 = 0;
		return true;
	}

	protected bool _0024jVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		m_compSelfBuildSectBase._0024Rfe(num);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024cSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024JVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024Hhe(num, out _1);
	}

	protected bool _0024kVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		bool flag = _0024hwB(1) == 1;
		return m_compSouShenBase._0024ihe(num, flag, out _1);
	}

	protected bool _0024KVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024Ihe(num, out _1);
	}

	protected bool _0024lVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024jhe(num, out _1);
	}

	protected bool _0024LVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		if (num2 == 0 || num < 0 || (num == 0 && num2 <= 0))
		{
			_1 = 4002;
			return false;
		}
		return m_compSouShenBase._0024Jhe(num, num2, out _1);
	}

	protected virtual bool _0024CSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024mVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024khe(num, out _1);
	}

	protected bool _0024MVB(out int _1)
	{
		_1 = 0;
		m_compSouShenBase._0024Khe();
		return true;
	}

	protected bool _0024nVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024lhe(num, out _1);
	}

	protected bool _0024NVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
		if (configDataSouShenCardInfo == null)
		{
			_1 = 13811;
			return false;
		}
		configDataSouShenCardInfo.IsDisabled = false;
		return true;
	}

	protected bool _0024oVB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return m_compSouShenBase._0024Lhe(num, out _1);
	}

	protected virtual bool _0024uQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024UQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024OVB(out int _1)
	{
		m_compAppointBase._0024YbD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024vQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024VQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024wQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024pVB(out int _1)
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(result);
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
			if (m_compCharacterBase._0024ahD(result) == null)
			{
				_1 = 3200;
				return false;
			}
		}
		if (result2 == 0)
		{
			int num = staticActor._0024seC();
			m_compCharacterBase._0024xHD(result, num);
		}
		else
		{
			if (m_compCharacterBase._0024yHD(result2) == null)
			{
				_1 = 14704;
				return false;
			}
			if (!m_compCharacterBase._0024VHD(result, result2, result3, out _1))
			{
				return false;
			}
			m_compCharacterBase._0024WHD(result, result2, result3);
		}
		_1 = 0;
		return true;
	}

	protected bool _0024PVB(out int _1)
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
		if (!m_compAbyssReappearBase._0024hAD(result, out _1))
		{
			return false;
		}
		m_compAbyssReappearBase._0024HAD(result);
		return true;
	}

	protected bool _0024qVB(out int _1)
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
		m_compAbyssReappearBase._0024iAD(result);
		return true;
	}

	protected virtual bool _0024WQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024QVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		return _0024djb._0024rde(num, out _1);
	}

	private bool _0024rVB(out int _1)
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
		_0024ejb._0024oae(dateTime);
		_1 = 0;
		return true;
	}

	private bool _0024RVB(out int _1)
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
		m_compRiftReviewBase._0024NEe(result);
		_1 = 0;
		return true;
	}

	private bool _0024sVB(out int _1)
	{
		m_compEightDiagramBase._0024aLD();
		_1 = 0;
		return true;
	}

	private bool _0024SVB(out int _1)
	{
		m_compFengShenBase._0024aoD();
		_1 = 0;
		return true;
	}

	private bool _0024tVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num <= 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024AoD(num, out _1);
	}

	private bool _0024TVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (num <= 0)
		{
			_1 = 4002;
			return false;
		}
		return m_compFengShenBase._0024boD(num, out _1);
	}

	private bool _0024uVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return m_compFengShenBase._0024BoD(num, num2, out _1);
	}

	private bool _0024UVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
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
		return m_compFengShenBase._0024coD((FengShenTrainingPropertyType)num, num2, out _1);
	}

	private bool _0024vVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		m_compFengShenBase._0024CoD(num);
		_1 = 0;
		return true;
	}

	private bool _0024VVB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hwB(0) == 1;
		int num = _0024hwB(1);
		int num2 = _0024hwB(2);
		m_compFengShenBase._0024doD(flag, num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024wVB(out int _1)
	{
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hwB(0) == 1;
		int num = _0024hwB(1);
		int num2 = _0024hwB(2);
		m_compFengShenBase._0024DoD(flag, num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024WVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		bool flag = _0024hwB(0) == 1;
		int num = _0024hwB(1);
		m_compFengShenBase._0024eoD(flag, num);
		_1 = 0;
		return true;
	}

	private bool _0024xVB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		m_compFengShenBase._0024EoD(num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024XVB(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		if (ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(num) == null)
		{
			_1 = 14830;
			return false;
		}
		m_compCloudGalleryBase._0024bkD(num);
		_1 = 0;
		return true;
	}

	private bool _0024yVB(out int _1)
	{
		_0024djb._0024Rde();
		_1 = 0;
		return true;
	}

	private bool _0024YVB(out int _1)
	{
		m_compCrosswordBase._0024NkD();
		_1 = 0;
		return true;
	}

	protected virtual bool _0024xQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024XQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024zVB(out int _1)
	{
		_1 = 0;
		_0024cjb._0024Aee();
		return true;
	}

	private bool _0024ZVB(out int _1)
	{
		_1 = 0;
		_0024cjb._0024bee();
		return true;
	}

	private bool _0024awB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_0024cjb._0024Bee(num, num2);
		return true;
	}

	private bool _0024AwB(out int _1)
	{
		_1 = 0;
		_0024cjb._0024cee();
		return true;
	}

	private bool _0024bwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 6 && m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		_0024hwB(0);
		if (m_paramList.Count == 6)
		{
			new List<int>
			{
				_0024hwB(1),
				_0024hwB(2),
				_0024hwB(3),
				_0024hwB(4),
				_0024hwB(5)
			};
		}
		else
		{
			new List<int>();
		}
		return true;
	}

	protected virtual bool _0024eSd(out int _1)
	{
		_1 = 4001;
		return false;
	}

	protected virtual bool _0024yQD(out int _1)
	{
		_1 = 4001;
		return false;
	}

	private bool _0024BwB(out int _1)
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
		m_compSixXuanXuBase._0024SYD(result);
		return true;
	}

	private bool _0024cwB(out int _1)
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
		m_compSixXuanXuBase._0024tYD(result, result2);
		return true;
	}

	protected virtual bool _0024YQD(out int _1)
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
		m_compGDTribulationBase._0024WpD(result);
		return true;
	}

	private bool _0024CwB(out int _1)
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
		m_compGDTribulationBase._0024xpD(result, result2);
		return true;
	}

	private bool _0024dwB(out int _1)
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
		m_compGDTribulationBase._0024XpD(result);
		return true;
	}

	private bool _0024DwB(out int _1)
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
		m_compGDTribulationBase._0024ypD(result, result2);
		return true;
	}

	protected bool _0024ewB(out int _1)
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
		m_compRelicBattleBase._0024Mee(result);
		return true;
	}

	protected virtual bool _0024zQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024EwB(out int _1)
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
		m_compJiuRuProBase._0024fAe(result, result2);
		return true;
	}

	protected bool _0024fwB(out int _1)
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
		m_compJiuRuProBase._0024FAe(result);
		return true;
	}

	protected bool _0024FwB(out int _1)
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
		m_compJiuRuProBase._0024gAe(result, result2);
		return true;
	}

	protected bool _0024gwB(out int _1)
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
		m_compCelebrityStoryBase._0024nGD(result, result2, result3);
		return true;
	}

	protected bool _0024GwB(out int _1)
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
		m_compCelebrityStoryBase._0024NGD(result);
		return true;
	}

	protected int _0024hwB(int _1)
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

	protected ulong _0024HwB(int _1)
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

	protected string _0024iwB(int _1)
	{
		if (m_paramList.Count > _1)
		{
			return m_paramList.get_Item(_1).Trim();
		}
		return string.Empty;
	}

	private void _0024IwB(string _1, params object[] _1)
	{
		_1 = $"[GmCmd] {_1}";
		_0024MPB(_1, _1);
	}

	public bool _0024jwB(out int _1)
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
		_0024uIb._0024yBD(result);
		_1 = 0;
		return true;
	}

	public bool _0024JwB(out int _1)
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

	public bool _0024kwB(out int _1)
	{
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		return _0024VIb._0024kbe(out _1);
	}

	public virtual bool _0024ZQD(out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024KwB(out int _1)
	{
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		return _0024uIb._0024zBD(num, num2, out _1);
	}

	public bool _0024lwB(out int _1)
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
		_0024uIb._0024ZBD(-result);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024arD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024ArD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024brD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024BrD(out int _1)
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
		int num = _0024qIb._0024JED() + result;
		if (num < 0)
		{
			num = 0;
		}
		_0024qIb._0024kED(num);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024crD(out int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024LwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024ske();
		return true;
	}

	protected bool _0024mwB(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		if (!m_compXiyouBase._0024Ske(num, num2, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024MwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024tke();
		return true;
	}

	protected bool _0024nwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024Tke();
		return true;
	}

	protected virtual bool _0024dSd(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024NwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024uke();
		return true;
	}

	private bool _0024owB(out int _1)
	{
		int num = _0024hwB(0);
		_1 = 0;
		m_compXiyouBase._0024Uke(num);
		return true;
	}

	private bool _0024OwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024vke();
		return true;
	}

	private bool _0024pwB(out int _1)
	{
		_1 = 0;
		int num = _0024hwB(0);
		m_compXiyouBase._0024Vke(num);
		return true;
	}

	private bool _0024PwB(out int _1)
	{
		_1 = 0;
		int num = _0024hwB(0);
		m_compXiyouBase._0024wke(num);
		return true;
	}

	protected virtual bool _0024CrD(out int _1)
	{
		_1 = 0;
		return true;
	}

	private bool _0024qwB(out int _1)
	{
		int num = _0024hwB(0);
		_1 = 0;
		m_compXiyouBase._0024eke(num);
		return true;
	}

	private bool _0024QwB(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_1 = 0;
		m_compXiyouBase._0024Wke(num, num2);
		return true;
	}

	private bool _0024rwB(out int _1)
	{
		int num = _0024hwB(0);
		_1 = 0;
		m_compXiyouBase._0024xke(num);
		return true;
	}

	private bool _0024RwB(out int _1)
	{
		int num = _0024hwB(0);
		_1 = 0;
		m_compXiyouBase._0024Xke(num);
		return true;
	}

	private bool _0024swB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024yke();
		return true;
	}

	private bool _0024SwB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024Yke();
		return true;
	}

	private bool _0024twB(out int _1)
	{
		_1 = 0;
		m_compXiyouBase._0024zke();
		return true;
	}

	protected virtual bool _0024drD(out int _1)
	{
		int num = _0024hwB(0);
		_1 = 0;
		m_compXiyouBase._0024Zke(num);
		return true;
	}

	protected bool _0024TwB(out int _1)
	{
		_1 = 0;
		m_compCustomizedCharacterBase._0024ukD();
		return true;
	}

	protected bool _0024uwB(out int _1)
	{
		_1 = 0;
		EquipSeparatorType equipSeparatorType = (EquipSeparatorType)_0024hwB(0);
		m_compEquipSeparatorBase._0024wMD(equipSeparatorType);
		return true;
	}

	protected virtual bool _0024DSd(out int _1)
	{
		_1 = 0;
		return true;
	}
}
