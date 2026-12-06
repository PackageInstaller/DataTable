using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class EAKKKCLKLJF : global::IDMLPJNFGGC<EAKKKCLKLJF>
{
	private Dictionary<uint, HNHFGHCHKNF> CJINCADIHMO = new Dictionary<uint, HNHFGHCHKNF>();

	public int IPIBBOLEBGJ(uint JDOAEINPJFL)
	{
		EFNLPDMJCPL dataById = LKPKEOCIFAI.AAFMGOCPGIA.GetDataById(JDOAEINPJFL);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			IPEDLMPGEDD dataById2 = LKPKEOCIFAI.GPHOLPGBMGA.GetDataById(num);
			if (dataById2 != null)
			{
				int num2 = (int)(dataById2.EBBAPBKCNFJ - 1);
				if (NADPCMKHJPB(JDOAEINPJFL, num2) || GMMADIMAFIJ(JDOAEINPJFL, num2))
				{
					return num2;
				}
			}
		}
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
		{
			uint num5 = dataById.BJHIGAPDGBP[j];
			IPEDLMPGEDD dataById3 = LKPKEOCIFAI.GPHOLPGBMGA.GetDataById(num5);
			if (dataById3 != null)
			{
				int num6 = (int)(dataById3.EBBAPBKCNFJ - 1);
				if (EPNELCEDCNO(JDOAEINPJFL, num6))
				{
					num3 = ((num6 > num3) ? num6 : num3);
				}
				if (GNJCCBAJKAM(JDOAEINPJFL, num6))
				{
					num4 = ((num6 > num4) ? num6 : num4);
				}
			}
		}
		if (num3 >= dataById.BJHIGAPDGBP.Count - 1)
		{
			num3 = 0;
		}
		if (num4 >= dataById.BJHIGAPDGBP.Count - 1)
		{
			num4 = 0;
		}
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return 0;
		}
		if (!hNHFGHCHKNF.IGEOKNILOCF)
		{
			return num3 + 1;
		}
		return num4 + 1;
	}

	public void HIOOGNGIHBB(MCJBKAMEHHP IHIJNGMLPPK)
	{
		if (CJINCADIHMO.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC) && CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC) != null)
		{
			CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC).IGEOKNILOCF = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(42100u);
			LPMJBJNIIGE();
		}
	}

	public void JNPLCDAEAFJ(AKIPBCFGPLF IHIJNGMLPPK)
	{
		if (!CJINCADIHMO.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC) || CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC) == null || IHIJNGMLPPK.DLEKOMJHMGP >= 1000)
		{
			return;
		}
		HNHFGHCHKNF hNHFGHCHKNF = CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC);
		if (IHIJNGMLPPK.LIHJJMOOKNP)
		{
			for (int i = 0; i < hNHFGHCHKNF.CDLGLPAMBLK.Count; i++)
			{
				hNHFGHCHKNF.CDLGLPAMBLK[i] = ((!hNHFGHCHKNF.IGEOKNILOCF) ? 1u : 3u);
			}
			return;
		}
		for (int j = hNHFGHCHKNF.CDLGLPAMBLK.Count; j < IHIJNGMLPPK.DLEKOMJHMGP + 1; j++)
		{
			hNHFGHCHKNF.CDLGLPAMBLK.Add(0u);
		}
		int index = (int)IHIJNGMLPPK.DLEKOMJHMGP;
		if (IHIJNGMLPPK.IDHNKHMOEHN)
		{
			hNHFGHCHKNF.CDLGLPAMBLK[index] |= 2u;
		}
		else
		{
			hNHFGHCHKNF.CDLGLPAMBLK[index] |= 1u;
		}
	}

	public bool IDIAMAHENBP(uint BBADBPKMNDA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(BBADBPKMNDA);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		for (int i = 0; i < hNHFGHCHKNF.CDLGLPAMBLK.Count; i++)
		{
			if (!EPNELCEDCNO(BBADBPKMNDA, i) || (hNHFGHCHKNF.IGEOKNILOCF && !GNJCCBAJKAM(BBADBPKMNDA, i)))
			{
				return true;
			}
		}
		return false;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool GMMADIMAFIJ(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		if (GNJCCBAJKAM(JDOAEINPJFL, OGDJMLEPNMA))
		{
			return false;
		}
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (OGDJMLEPNMA < 0 || !hNHFGHCHKNF.IGEOKNILOCF || OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count)
		{
			return false;
		}
		return true;
	}

	public void PDNFAPJEKON(CLDKDBFIAHH IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.JPCGODALGEI != null)
		{
			if (CJINCADIHMO.ContainsKey(IHIJNGMLPPK.JPCGODALGEI.KPHCPDGPJBC))
			{
				CJINCADIHMO.set_Item(IHIJNGMLPPK.JPCGODALGEI.KPHCPDGPJBC, IHIJNGMLPPK.JPCGODALGEI);
			}
			else
			{
				CJINCADIHMO.Add(IHIJNGMLPPK.JPCGODALGEI.KPHCPDGPJBC, IHIJNGMLPPK.JPCGODALGEI);
			}
		}
	}

	public static uint PADLAGCCMCD(uint JDOAEINPJFL)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDOAEINPJFL);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = uint.Parse(dataById.CIJCPACCDMD);
		return (uint)(int)dataById.ONICPOLHFEP - num * 24 * 3600;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(BBADBPKMNDA);
		if (hNHFGHCHKNF == null || hNHFGHCHKNF.IGEOKNILOCF)
		{
			return false;
		}
		uint num = PADLAGCCMCD(BBADBPKMNDA);
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(BBADBPKMNDA);
		if (hNHFGHCHKNF == null || !hNHFGHCHKNF.IGEOKNILOCF)
		{
			return false;
		}
		EFNLPDMJCPL dataById = LKPKEOCIFAI.AAFMGOCPGIA.GetDataById(BBADBPKMNDA);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			IPEDLMPGEDD dataById2 = LKPKEOCIFAI.GPHOLPGBMGA.GetDataById(num);
			if (dataById2 == null)
			{
				return false;
			}
			int num2 = (int)(dataById2.EBBAPBKCNFJ - 1);
			if (num2 >= hNHFGHCHKNF.CDLGLPAMBLK.Count)
			{
				return false;
			}
			if ((hNHFGHCHKNF.CDLGLPAMBLK[num2] & 3) != 3)
			{
				return false;
			}
		}
		return true;
	}

	public bool HKCFAAPJNOP(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (hNHFGHCHKNF.IGEOKNILOCF && OGDJMLEPNMA >= 0)
		{
			return OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count;
		}
		return true;
	}

	public HNHFGHCHKNF GHMPEKMPECH(uint JDOAEINPJFL)
	{
		if (!CJINCADIHMO.ContainsKey(JDOAEINPJFL))
		{
			return null;
		}
		return CJINCADIHMO.get_Item(JDOAEINPJFL);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/SignInBp";
	}

	public bool IGEOKNILOCF(uint JDOAEINPJFL)
	{
		return GHMPEKMPECH(JDOAEINPJFL)?.IGEOKNILOCF ?? false;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLDKDBFIAHH>(AFKDMDMGOAJ.MsgScEventGetEventSigninBpInfo, PDNFAPJEKON);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AKIPBCFGPLF>(AFKDMDMGOAJ.MsgScEventSigninBpGetReward, JNPLCDAEAFJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MCJBKAMEHHP>(AFKDMDMGOAJ.MsgScEventSigninBpUnlock, HIOOGNGIHBB);
	}

	public static IPEDLMPGEDD KJKAGNIHMAC(uint JDOAEINPJFL, uint NPFIMMGKEMM)
	{
		EFNLPDMJCPL dataById = LKPKEOCIFAI.AAFMGOCPGIA.GetDataById(JDOAEINPJFL);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			IPEDLMPGEDD dataById2 = LKPKEOCIFAI.GPHOLPGBMGA.GetDataById(item);
			if (dataById2 != null && dataById2.EBBAPBKCNFJ == NPFIMMGKEMM)
			{
				return dataById2;
			}
		}
		return null;
	}

	public bool GNJCCBAJKAM(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (OGDJMLEPNMA < 0 || OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count)
		{
			return false;
		}
		return (hNHFGHCHKNF.CDLGLPAMBLK[OGDJMLEPNMA] & 2) != 0;
	}

	public override void PDMONGPIPCG()
	{
	}

	public override void HIEEPMPIBJD()
	{
		CJINCADIHMO.Clear();
	}

	public void JFADLPAKJEF(uint JDOAEINPJFL, uint OGDJMLEPNMA, bool AKJFLNJEBCF, bool DHKPPLNLKMK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KKKBKAHCADN dKMPBDOFJNA = new KKKBKAHCADN
		{
			KPHCPDGPJBC = JDOAEINPJFL,
			DLEKOMJHMGP = OGDJMLEPNMA,
			IDHNKHMOEHN = AKJFLNJEBCF,
			LIHJJMOOKNP = DHKPPLNLKMK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		LPMJBJNIIGE();
	}

	public bool EPNELCEDCNO(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (OGDJMLEPNMA < 0 || OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count)
		{
			return false;
		}
		return (hNHFGHCHKNF.CDLGLPAMBLK[OGDJMLEPNMA] & 1) != 0;
	}

	public bool FENIJOEDBMN(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (OGDJMLEPNMA >= 0)
		{
			return OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count;
		}
		return true;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!IDIAMAHENBP(BBADBPKMNDA))
		{
			return 0u;
		}
		return 1u;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLDKDBFIAHH>(AFKDMDMGOAJ.MsgScEventGetEventSigninBpInfo, PDNFAPJEKON);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AKIPBCFGPLF>(AFKDMDMGOAJ.MsgScEventSigninBpGetReward, JNPLCDAEAFJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MCJBKAMEHHP>(AFKDMDMGOAJ.MsgScEventSigninBpUnlock, HIOOGNGIHBB);
	}

	public bool NADPCMKHJPB(uint JDOAEINPJFL, int OGDJMLEPNMA)
	{
		if (EPNELCEDCNO(JDOAEINPJFL, OGDJMLEPNMA))
		{
			return false;
		}
		HNHFGHCHKNF hNHFGHCHKNF = GHMPEKMPECH(JDOAEINPJFL);
		if (hNHFGHCHKNF == null)
		{
			return false;
		}
		if (OGDJMLEPNMA < 0 || OGDJMLEPNMA >= hNHFGHCHKNF.CDLGLPAMBLK.Count)
		{
			return false;
		}
		return true;
	}

	public override void COOBIHKCEOJ(uint JDOAEINPJFL)
	{
		ICEPCIGFKIA iCEPCIGFKIA = new ICEPCIGFKIA();
		iCEPCIGFKIA.KPHCPDGPJBC = JDOAEINPJFL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iCEPCIGFKIA);
	}

	public override void FCJANODCMOJ()
	{
	}
}
