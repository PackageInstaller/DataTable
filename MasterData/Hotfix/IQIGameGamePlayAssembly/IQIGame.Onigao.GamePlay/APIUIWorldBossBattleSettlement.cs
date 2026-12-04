namespace IQIGame.Onigao.GamePlay;

public class APIUIWorldBossBattleSettlement
{
	public static string BossLevelTitle => UIAPI.GetText(1000233);

	public static string Hurt => UIAPI.GetText(1000234);

	public static string BossLevel(int level)
	{
		return string.Format($"Lv.{level}");
	}
}
