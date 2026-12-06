using System.Collections.Generic;
using CommonFrameWork;

public class NCKLJKNEGLD : Singleton<NCKLJKNEGLD>
{
	public enum NDMMJPJEKOO
	{
		QuestGuide = 100026,
		Notice = 100027,
		Banner = 100028,
		Activity = 100029,
		CDKey = 100030,
		CustomerCenter = 100031,
		RichMan = 100035,
		Friend = 23000,
		Guild = 50000,
		UniteRotate = 14502,
		DarkzoneEthnic = 100052,
		LobbyParty = 100066,
		GunTransform = 100077,
		SupportTeam = 100079,
		GoogleAchievement = 100099
	}

	public void DMBAOHKJFFF()
	{
		LKPKEOCIFAI.NDIFJAMGAPA.ForcePreLoadAll();
		List<BBAPBOIAFCH> list = LKPKEOCIFAI.NDIFJAMGAPA.GetList();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (BBAPBOIAFCH item in list)
		{
			if (item == null || item.NHOAKENJFEN == null || item.IJGFEIPLPLK == 1)
			{
				continue;
			}
			foreach (uint item2 in item.NHOAKENJFEN)
			{
				hashSet.Add(item2);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.LFMHPNIOJLC(hashSet);
	}

	public int DLDODDIOEEN(int HOPNIEACGGL)
	{
		return ((int?)LKPKEOCIFAI.NDIFJAMGAPA.GetDataById(HOPNIEACGGL)?.PGGIPMNNIKI) ?? (-1);
	}

	public int DLDODDIOEEN(NDMMJPJEKOO HOPNIEACGGL)
	{
		return DLDODDIOEEN((int)HOPNIEACGGL);
	}
}
