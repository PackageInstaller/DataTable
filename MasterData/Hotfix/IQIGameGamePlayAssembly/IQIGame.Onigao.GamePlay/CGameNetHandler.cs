using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class CGameNetHandler : CNetHandler
{
	public static CGameNetHandler Instance { get; } = new CGameNetHandler();

	private CGameNetHandler()
	{
	}

	public override void Init()
	{
		base.Init();
		NetProtocolHelper.Init();
		NetProtocolHelper.beginCallRequest = (int messageId) =>
		{
			Singleton<NetLockModule>.Instance.SetLockState(messageId, 1);
		};
		NetProtocolHelper.endCallRequest = (int messageId, int code) =>
		{
			Singleton<NetLockModule>.Instance.SetLockState(messageId, 0);
			if (messageId != 1007 && messageId != 100104 && messageId != 1000007)
			{
				NoticeModule.ShowErrorNotice(code);
			}
		};
		Add(Singleton<GameServerModule>.Instance);
		Add(Singleton<GameServerTestModule>.Instance);
		Add(Singleton<LogicServerModule>.Instance);
		Add(Singleton<LogicServerTestModule>.Instance);
		Add(Singleton<LoadPlayerModule>.Instance);
		Add(Singleton<PlayerModule>.Instance);
		Add(Singleton<CLevelLogicModule>.Instance);
		Add(Singleton<CBattleLogicModule>.Instance);
		Add(Singleton<RoomModule>.Instance);
		Add(Singleton<GameCmdModule>.Instance);
		Add(Singleton<ItemModule>.Instance);
		Add(Singleton<EquipmentModule>.Instance);
		Add(Singleton<HeroModule>.Instance);
		Add(Singleton<FormationModule>.Instance);
		Add(Singleton<QuestModule>.Instance);
		Add(Singleton<LevelModule>.Instance);
		Add(Singleton<BattleModule>.Instance);
		Add(Singleton<ChatModule>.Instance);
		Add(Singleton<MailModule>.Instance);
		Add(Singleton<MallModule>.Instance);
		Add(Singleton<PetModule>.Instance);
		Add(Singleton<MainCityModule>.Instance);
		Add(Singleton<FriendModule>.Instance);
		Add(Singleton<StoryModule>.Instance);
		Add(Singleton<SoulModule>.Instance);
		Add(Singleton<SkinModule>.Instance);
		Add(Singleton<ChallengeModule>.Instance);
		Add(Singleton<LotteryModule>.Instance);
		Add(Singleton<PuzzleAdvModule>.Instance);
		Add(Singleton<OperationsEventModule>.Instance);
		Add(Singleton<OpEventGachaPoolModule>.Instance);
		Add(Singleton<ActivityModule>.Instance);
		Add(Singleton<TowerModule>.Instance);
		Add(Singleton<PetEggChallengeModule>.Instance);
		Add(Singleton<OpEventWorldBossModule>.Instance);
		Add(Singleton<RankModule>.Instance);
		Add(Singleton<SMSModule>.Instance);
		Add(Singleton<HomeLandModule>.Instance);
	}
}
