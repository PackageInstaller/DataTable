using System.Collections.Generic;
using CommonFrameWork;

public class MNCPMBBNIBD : Singleton<MNCPMBBNIBD>
{
	private readonly Dictionary<uint, bool> HEIHMLBEFOF = new Dictionary<uint, bool>();

	public uint NMAABJDIGLD(uint PAPNJOHELJJ)
	{
		LKPKEOCIFAI.OJHCGNKKCCL.ForcePreLoadAll();
		foreach (JHEPKEMFDEH item in LKPKEOCIFAI.OJHCGNKKCCL.GetList())
		{
			if (item.LOJILHMOOMC == PAPNJOHELJJ)
			{
				return item.GICFPAGICGE;
			}
		}
		return 0u;
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	public void HIEEPMPIBJD()
	{
		HEIHMLBEFOF?.Clear();
	}

	public string MOJEFBLMNEP(uint JOFBACNPEHL)
	{
		return "CombatExTheme" + JOFBACNPEHL;
	}

	public bool EBAEPBGGMFI(INKNCPAOFIM EEAAHFOAPGH)
	{
		bool flag = true;
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(21L);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				CEIALKKAAJD dataById2 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item);
				if (dataById2.LNJFNFJHPJH == EEAAHFOAPGH.BJHIGAPDGBP && dataById2.OLFFCCHBKAN > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE(Singleton<MNCPMBBNIBD>.Instance.MOJEFBLMNEP(EEAAHFOAPGH.BJHIGAPDGBP)) == 0)
		{
			return true;
		}
		if (AJMLPPECDOJ(EEAAHFOAPGH))
		{
			return true;
		}
		if (FLGCEOHEMFD(EEAAHFOAPGH))
		{
			return true;
		}
		return false;
	}

	public bool AJMLPPECDOJ(INKNCPAOFIM EEAAHFOAPGH)
	{
		foreach (uint item in LKPKEOCIFAI.EJPGAMENCMK.GetDataById(EEAAHFOAPGH.EKHBJHLEMNL).GICFPAGICGE)
		{
			if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item).IGAHIEELFOG == 0L)
			{
				return false;
			}
		}
		if (IAGNNPPCJEL(EEAAHFOAPGH.BJHIGAPDGBP))
		{
			return false;
		}
		return true;
	}

	public void KIEAGGMMEJB(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PPIDLCMGHEM pPIDLCMGHEM = new PPIDLCMGHEM();
		pPIDLCMGHEM.FHIJJKLFAHG = LCHBIFICKIB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pPIDLCMGHEM, JJKNCOLEFOO);
	}

	public bool FIHBBJAHPIM()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.ExStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			return false;
		}
		foreach (INKNCPAOFIM item in LKPKEOCIFAI.DKLEAIFBAFF.GetList())
		{
			if (EBAEPBGGMFI(item))
			{
				return true;
			}
		}
		return false;
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KNCDOJLDMKL>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, EMMOKPIGGHC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CKOHAGDMFOA>(AFKDMDMGOAJ.MsgScExPickThemeReward, BOFAFPNLJPN);
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KNCDOJLDMKL>(AFKDMDMGOAJ.MsgScExGetThemesInfo, EMMOKPIGGHC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CKOHAGDMFOA>(AFKDMDMGOAJ.MsgScExPickThemeReward, BOFAFPNLJPN);
	}

	private void EMMOKPIGGHC(KNCDOJLDMKL PKPPAFNNFGF)
	{
		if (PKPPAFNNFGF == null || PKPPAFNNFGF.GNFCOGGNDKE == null || PKPPAFNNFGF.GNFCOGGNDKE.HLMKDOJFEGM == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, AHDIPMKNOAD.BAMMCFFHDPO.MPDEMJGPPLB> item in PKPPAFNNFGF.GNFCOGGNDKE.HLMKDOJFEGM)
		{
			HEIHMLBEFOF.set_Item(item.Value.FHIJJKLFAHG, item.Value.KBGLJBKGIBB);
		}
	}

	public void BJKOOGPBLIA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EAPFEOABBDH dKMPBDOFJNA = new EAPFEOABBDH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool FLGCEOHEMFD(INKNCPAOFIM EEAAHFOAPGH)
	{
		bool flag = true;
		foreach (uint item in LKPKEOCIFAI.EJPGAMENCMK.GetDataById(EEAAHFOAPGH.EKHBJHLEMNL).GICFPAGICGE)
		{
			if (!flag)
			{
				return false;
			}
			if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item).IGAHIEELFOG == 0L)
			{
				flag = false;
				if (PGCDLFJOLEL.OOCOIBFDPPE(CMLIMCMPJGG(item)) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IAGNNPPCJEL(uint LCHBIFICKIB)
	{
		if (HEIHMLBEFOF.ContainsKey(LCHBIFICKIB))
		{
			return HEIHMLBEFOF.get_Item(LCHBIFICKIB);
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		DNMBGNEOJPI();
	}

	public string CMLIMCMPJGG(uint DGEADNHKHBF)
	{
		return "CombatExStage" + DGEADNHKHBF;
	}

	private void BOFAFPNLJPN(CKOHAGDMFOA GOJELFCGMAO)
	{
	}
}
