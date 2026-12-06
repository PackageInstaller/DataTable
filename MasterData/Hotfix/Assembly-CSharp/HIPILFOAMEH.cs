using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public static class HIPILFOAMEH
{
	public static void NHIIMOEFONC(uint OAENJCJJELG, uint AMBEGJFIDFJ, uint ALILHFIFOGH, uint LMMNCHHHPBB)
	{
		uint kCIPJFKDOHH = 0u;
		EKABPNKABPJ dataById = LKPKEOCIFAI.FKENOILPBEE.GetDataById(LMMNCHHHPBB);
		if (dataById != null)
		{
			kCIPJFKDOHH = dataById.NLNIODAMACF;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GuildWarInformationLog, null, new MHJDNHNHNLL
		{
			DJGPNFNMKKD = OAENJCJJELG,
			MMFBODLGBOG = AMBEGJFIDFJ,
			PBBGCPMEAKA = Singleton<AccountNetCmdHandler>.Instance.GetLevel(),
			IBJBPIFMLHL = Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL(),
			JMEIJPLGJKA = ALILHFIFOGH,
			KOHJAJMHFAO = LMMNCHHHPBB,
			KCIPJFKDOHH = kCIPJFKDOHH
		});
	}

	public static void ALCCDFFDAEF(uint OAENJCJJELG, uint AMBEGJFIDFJ, uint ALILHFIFOGH, uint IPOPMAMCKGL)
	{
		List<uint> list = new List<uint>();
		bool flag = true;
		uint eCEBHMECOGM = 0u;
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById != null)
		{
			eCEBHMECOGM = dataById.PAPJDGEPNMB;
			foreach (uint item in dataById.NBLHJDLOIOB)
			{
				if (Singleton<DJPFBGFCPHG>.Instance.FOFHINNBJCC(item))
				{
					if (Singleton<DJPFBGFCPHG>.Instance.IOCNINNDEBH(item))
					{
						list.Add(item);
					}
					else
					{
						flag = false;
					}
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GuildWarStoryLog, null, new OGKPJPPKDEI
		{
			DJGPNFNMKKD = OAENJCJJELG,
			MMFBODLGBOG = AMBEGJFIDFJ,
			PBBGCPMEAKA = Singleton<AccountNetCmdHandler>.Instance.GetLevel(),
			IBJBPIFMLHL = Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL(),
			JMEIJPLGJKA = ALILHFIFOGH,
			ECEBHMECOGM = eCEBHMECOGM,
			HKPKIHEIFDO = IPOPMAMCKGL,
			BJCCIIPEEGL = string.Join(",", list),
			MHJEHFCMBLK = (flag ? 1u : 0u)
		});
	}
}
