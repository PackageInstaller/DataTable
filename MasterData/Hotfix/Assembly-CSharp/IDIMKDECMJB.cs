using System.Collections.Generic;
using LogEngine;

public static class IDIMKDECMJB
{
	private static readonly Dictionary<AOHIDBHLLJC, KLDDCOLKPDO> OJFEMKCAPIL = new Dictionary<AOHIDBHLLJC, KLDDCOLKPDO>();

	private static KLDDCOLKPDO CPHAJOBJLKL(AOHIDBHLLJC FPGBGDIPLOG)
	{
		return FPGBGDIPLOG switch
		{
			AOHIDBHLLJC.None => (KLDDCOLKPDO)new BIJBKIFGADF(), 
			AOHIDBHLLJC.GunLevelUp => new ANELMPJOPFJ(), 
			AOHIDBHLLJC.GunBreakUp => new FIIBHBAFNEC(), 
			AOHIDBHLLJC.WeaponLevelUp => new NFJPPLKDACM(), 
			AOHIDBHLLJC.WeaponBreakUp => new GPDOMLJINOA(), 
			AOHIDBHLLJC.EnterStoryStage => new IDEKBDHOADD(), 
			AOHIDBHLLJC.ClickPlayAvg => new HGBBMONKCAB(), 
			AOHIDBHLLJC.Gacha => new DAPJBJJLLNO(), 
			AOHIDBHLLJC.GetNewbieReward => new GONBHHCHMPL(), 
			AOHIDBHLLJC.WeaponFineTuning => new DLHIMNNFGEC(), 
			AOHIDBHLLJC.WeaponCusTuning => new HHPMONGDCEA(), 
			AOHIDBHLLJC.GunTalent => new ALLELHKMGML(), 
			AOHIDBHLLJC.MakeCarrierCard => new GJOOIAKBKFA(), 
			AOHIDBHLLJC.ClickUi => new OLEKKFPGOJL(), 
			AOHIDBHLLJC.GetDailyReward => new FCIBGFHCFAH(), 
			AOHIDBHLLJC.LobbyBuild => new FKNLCMBKENJ(), 
			AOHIDBHLLJC.LobbyFurnitureOutfitBuy => new MFNMFEGFDNA(), 
			AOHIDBHLLJC.LobbyFurnitureOutfitSet => new NPAHCNCKKCG(), 
			AOHIDBHLLJC.LobbyGunEdit => new MNMBLNMDPOM(), 
			AOHIDBHLLJC.LobbyWeeklyReward => new GNBCOLFNMID(), 
			AOHIDBHLLJC.ClickBlankArea => new AAPLCJPDOLO(), 
			AOHIDBHLLJC.CloseUi => new AIEKCDHDOCI(), 
			AOHIDBHLLJC.LobbyBuildSp => new EDMCAAPEBHM(), 
			AOHIDBHLLJC.EsItemGet => new BOPIHLIELML(), 
			AOHIDBHLLJC.EsQuestComplete => new ICMOFDGFKAO(), 
			_ => null, 
		};
	}

	public static KLDDCOLKPDO GMBACJEEACH(AOHIDBHLLJC FPGBGDIPLOG)
	{
		if (OJFEMKCAPIL.TryGetValue(FPGBGDIPLOG, out var value))
		{
			return value;
		}
		value = CPHAJOBJLKL(FPGBGDIPLOG);
		if (value != null)
		{
			OJFEMKCAPIL.Add(FPGBGDIPLOG, value);
		}
		else
		{
			LoggerHelper.Error($"[Tutorial] 存在未定义的枚举类型!  SystemClickActionType: {FPGBGDIPLOG}");
		}
		return value;
	}
}
