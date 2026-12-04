using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class LocalLogicServerNetHandler : SNetHandler
{
	public static LocalLogicServerNetHandler Instance { get; } = new LocalLogicServerNetHandler();

	private LocalLogicServerNetHandler()
	{
	}

	public override void Init()
	{
		base.Init();
		Add(Singleton<SLevelLogicModule>.Instance);
		Add(Singleton<SBattleLogicModule>.Instance);
	}
}
