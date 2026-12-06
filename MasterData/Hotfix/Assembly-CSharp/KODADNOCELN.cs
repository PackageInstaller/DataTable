using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class KODADNOCELN : IHHBMCADHEK
{
	public uint FCPGFIFHLFO;

	public uint FGGOFDJBDKM;

	public KLDJMLMACHB KKLDDNLAGHN;

	[CompilerGenerated]
	private KOALNCOOKKG NCFIOBAEEAD__BackingField;

	[CompilerGenerated]
	private LEHLFIHMDPK JKIPBFAOCAF__BackingField;

	[CompilerGenerated]
	private KIFAHDCJPML OEDCOPMPGLF__BackingField;

	private List<AGHCPJJAOJM> MHLOLLOIFLI;

	[CompilerGenerated]
	private JJMMCMGCCEC BOEFAKJOAFH__BackingField;

	public KOALNCOOKKG JKFOMDOOEEJ
	{
		[CompilerGenerated]
		get
		{
			return NCFIOBAEEAD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCFIOBAEEAD__BackingField = value;
		}
	}

	public LEHLFIHMDPK OEGPPIBHOMI
	{
		[CompilerGenerated]
		get
		{
			return JKIPBFAOCAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKIPBFAOCAF__BackingField = value;
		}
	}

	public KIFAHDCJPML JNDFOMBONDE
	{
		[CompilerGenerated]
		get
		{
			return OEDCOPMPGLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEDCOPMPGLF__BackingField = value;
		}
	}

	public List<AGHCPJJAOJM> JDCNJBCDKIP
	{
		get
		{
			if (MHLOLLOIFLI == null)
			{
				MHLOLLOIFLI = new List<AGHCPJJAOJM>();
				RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
				for (int i = 0; i < repeatedField.Count; i++)
				{
					AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(repeatedField[i]);
					if (dataById != null)
					{
						MHLOLLOIFLI.Add(dataById);
					}
				}
			}
			return MHLOLLOIFLI;
		}
	}

	public JJMMCMGCCEC JECHOECDELM
	{
		[CompilerGenerated]
		get
		{
			return BOEFAKJOAFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOEFAKJOAFH__BackingField = value;
		}
	}

	public virtual List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		bool flag = ONGAHJIBFLI();
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		if (!flag)
		{
			if (JNDFOMBONDE == null)
			{
				return list;
			}
			RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
			List<uint> list2 = new List<uint>();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (DDJOICBAOMO(repeatedField[i]))
				{
					list2.Add(repeatedField[i]);
				}
			}
			if (list2.Count <= 0)
			{
				return new List<JJMMCMGCCEC>();
			}
			if (!string.IsNullOrEmpty(JECHOECDELM.JCKKEMPFJOB))
			{
				list.Add(JECHOECDELM);
			}
		}
		return list;
	}

	public KODADNOCELN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool BGEKJGFPAPK()
	{
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		GameObject gameObject = GCOOLHFBGDC();
		if (gameObject == null)
		{
			return false;
		}
		if (Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(JNDFOMBONDE.ENJFAHGNLKK) != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.JPGGJIDOMLD(gameObject.transform, JNDFOMBONDE, out MEEPBPJJGMN);
	}

	public virtual void AJDJGIBPJBJ()
	{
	}

	public GameObject GCOOLHFBGDC()
	{
		return JKFOMDOOEEJ.GBNCDMBLKMC();
	}

	public bool ONGAHJIBFLI()
	{
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.HHJLMCJMOFD(JNDFOMBONDE.ENJFAHGNLKK);
		if (bIEKJCNGBCH != null)
		{
			return true;
		}
		List<PNHHNAFLGMA> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OLMIDOJAIAJ();
		if (JNDFOMBONDE.DIGGGGNCLMD != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPHCPCENCHE.GetDataById(JNDFOMBONDE.DIGGGGNCLMD)?.IEFEGJGGKMH;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					if (Singleton<FHBNACNALEO>.Instance.HHJLMCJMOFD(repeatedField[i]) != null)
					{
						return true;
					}
					for (int j = 0; j < list.Count; j++)
					{
						if (list.get_Item(j).IJGFCLHOGPL() == repeatedField[i])
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public virtual void OONPKLNIDAK()
	{
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Update()
	{
	}

	public uint ECPJNEDJIEA()
	{
		return FCPGFIFHLFO;
	}

	public virtual void PJGMCHGLMAD()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (!(null == gameObject) && !ONGAHJIBFLI())
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHDENMAEPDJ(this);
		}
	}

	public virtual void DMHKKDLPIBK()
	{
	}

	private void MPCNKJNKGOL()
	{
		uint num = 0u;
		RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
		if (JNDFOMBONDE != null)
		{
			if (JNDFOMBONDE.NEFOGMJNOGK == 1 && repeatedField.IndexOf(101u) > -1)
			{
				num = 101u;
			}
			else if (JNDFOMBONDE.NEFOGMJNOGK == 2 && repeatedField.IndexOf(102u) > -1)
			{
				num = 102u;
			}
			else if (JNDFOMBONDE.NEFOGMJNOGK == 4 && repeatedField.IndexOf(103u) > -1)
			{
				num = 103u;
			}
			if (num != 0)
			{
				JECHOECDELM = new JJMMCMGCCEC(this, PJGMCHGLMAD, num);
			}
		}
	}

	public uint IJGFCLHOGPL()
	{
		if (JNDFOMBONDE == null)
		{
			return 0u;
		}
		return JNDFOMBONDE.ENJFAHGNLKK;
	}

	public virtual bool DLIJLAAOKHN()
	{
		return true;
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
		JNDFOMBONDE = DKAFGABDJLJ;
		MPCNKJNKGOL();
	}

	public virtual bool DDJOICBAOMO()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (!HOMJKCMHFCE.LCKCNCHCODK(repeatedField[i], HOMJKCMHFCE.AMIMOHLAOML.LobbyIntertype))
			{
				return false;
			}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (DDJOICBAOMO(repeatedField[j]))
			{
				return true;
			}
		}
		return false;
	}

	public virtual void ELGNHCHIAOF(PPKBLAEHNAG NIAMFFAOBJJ)
	{
	}

	public virtual void PKBKGFGNFBL(KOALNCOOKKG ELMFNGIGAFA, uint FGGOFDJBDKM, uint FCPGFIFHLFO, LEHLFIHMDPK OEGPPIBHOMI)
	{
		JKFOMDOOEEJ = ELMFNGIGAFA;
		this.FGGOFDJBDKM = FGGOFDJBDKM;
		this.FCPGFIFHLFO = FCPGFIFHLFO;
		this.OEGPPIBHOMI = OEGPPIBHOMI;
		AJDJGIBPJBJ();
	}

	public static bool DDJOICBAOMO(uint JJKLPBJIONI, KIFAHDCJPML JNDFOMBONDE = null)
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(JJKLPBJIONI, HOMJKCMHFCE.AMIMOHLAOML.LobbyIntertype))
		{
			return false;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			return false;
		}
		switch (JJKLPBJIONI)
		{
		case 605u:
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink))
			{
				return false;
			}
			break;
		case 601u:
			if (JNDFOMBONDE != null && BMJJNJKOHMM.DFHBADPIPPG(JNDFOMBONDE).Count <= 0)
			{
				return false;
			}
			break;
		case 616u:
			if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) != 1)
			{
				return false;
			}
			break;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
			if (list != null && list.Count > 0)
			{
				KGMCKCGNLHH kGMCKCGNLHH = list.get_Item(0);
				FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(kGMCKCGNLHH.CNLMPCFIHMD.BPNFFFEEKIF);
				if (dataById != null && dataById.JNBLNFNJDMC.IndexOf(JJKLPBJIONI) < 0)
				{
					return false;
				}
				return true;
			}
			return false;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			if (Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF != 0)
			{
				return LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF).HCGLNJGFCGI.IndexOf(JJKLPBJIONI) > -1;
			}
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Amo3DSpecialPlot)
		{
			return false;
		}
		return true;
	}

	public virtual void BLPDIPMOJAA()
	{
	}
}
