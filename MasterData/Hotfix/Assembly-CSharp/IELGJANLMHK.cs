using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class IELGJANLMHK : global::IDMLPJNFGGC<IELGJANLMHK>
{
	private MapField<uint, CKKCAGBKPMC> CJGBALJOEJP = new MapField<uint, CKKCAGBKPMC>();

	private AJKNCHEJGEA DKMMIGFOINO;

	private long EAEAGODNGCP;

	public uint LMHFIMKPCFA(uint BBADBPKMNDA, uint JFDBEBMJNEE)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		string[] array = dataById.NEFPHCKAMHC.Split(';');
		if (array.Length >= JFDBEBMJNEE)
		{
			return uint.Parse(array[JFDBEBMJNEE - 1].Split(':')[2]);
		}
		return 0u;
	}

	public override void FCJANODCMOJ()
	{
		CPJNPGFKAED();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GOBMODEOELN>(AFKDMDMGOAJ.MsgScGetActivityDailyFood, EDPJPDAONFA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EEDPLHKPGNL>(AFKDMDMGOAJ.MsgScTakeActivityDailyFood, NGFHNHLHIKG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BBACMGDABEG>(AFKDMDMGOAJ.MsgScRefreshActivityDailyFood, MPFPCONDNIO);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (CJGBALJOEJP == null)
		{
			return 0u;
		}
		foreach (KeyValuePair<uint, CKKCAGBKPMC> item in CJGBALJOEJP)
		{
			long num = item.Value.DBOAIMJEDHB;
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > num && !item.Value.BFNMHCFDELN)
			{
				return 1u;
			}
		}
		return 0u;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void PDMONGPIPCG()
	{
	}

	public string KHLOELAKKNE(uint BBADBPKMNDA, uint JFDBEBMJNEE)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return "";
		}
		string[] array = dataById.BIHHIMKLKGC.Split(';');
		if (array.Length >= JFDBEBMJNEE)
		{
			string[] array2 = array[JFDBEBMJNEE - 1].Split(':');
			return $"{array2[1]}:{array2[2]}";
		}
		return "";
	}

	public void CPJNPGFKAED(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KAPDNKIPBEI dKMPBDOFJNA = new KAPDNKIPBEI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void EDPJPDAONFA(GOBMODEOELN FJIJPJEHALB)
	{
		CJGBALJOEJP = FJIJPJEHALB.LPHKJPGBKDK;
		EGMGMDELJJN();
	}

	public bool KNOPNGPJEJN(uint JFDBEBMJNEE)
	{
		if (CJGBALJOEJP != null && CJGBALJOEJP.ContainsKey(JFDBEBMJNEE))
		{
			return CJGBALJOEJP[JFDBEBMJNEE].BFNMHCFDELN;
		}
		return false;
	}

	public void GGIFMHLAMII(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PAJCJCEIPGI pAJCJCEIPGI = new PAJCJCEIPGI();
		pAJCJCEIPGI.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pAJCJCEIPGI, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GOBMODEOELN>(AFKDMDMGOAJ.MsgScGetActivityDailyFood, EDPJPDAONFA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EEDPLHKPGNL>(AFKDMDMGOAJ.MsgScTakeActivityDailyFood, NGFHNHLHIKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BBACMGDABEG>(AFKDMDMGOAJ.MsgScRefreshActivityDailyFood, MPFPCONDNIO);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/ReceiveStamina";
	}

	public override void PLHFJANIKPL()
	{
	}

	private void NGFHNHLHIKG(EEDPLHKPGNL FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, bool> item in FJIJPJEHALB.GOPKBKPINMJ)
		{
			if (CJGBALJOEJP.ContainsKey(item.Key))
			{
				CJGBALJOEJP[item.Key].BFNMHCFDELN = item.Value;
			}
		}
		LPMJBJNIIGE();
	}

	private void EGMGMDELJJN()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		LPMJBJNIIGE();
		EAEAGODNGCP = 0L;
		foreach (KeyValuePair<uint, CKKCAGBKPMC> item in CJGBALJOEJP)
		{
			if (item.Value.DBOAIMJEDHB > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() && (EAEAGODNGCP == 0L || item.Value.DBOAIMJEDHB < EAEAGODNGCP))
			{
				EAEAGODNGCP = item.Value.DBOAIMJEDHB;
			}
		}
		if (EAEAGODNGCP != 0L)
		{
			DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(EAEAGODNGCP + 1 - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
			{
				EGMGMDELJJN();
			});
		}
	}

	public override void HIEEPMPIBJD()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
	}

	[CompilerGenerated]
	private void MJNDFPBAPMO(object BPHHALPPCME)
	{
		EGMGMDELJJN();
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.ReceiveStamina;
	}

	public long JHDIGHNHOFE(uint JFDBEBMJNEE)
	{
		if (CJGBALJOEJP != null && CJGBALJOEJP.ContainsKey(JFDBEBMJNEE))
		{
			return CJGBALJOEJP[JFDBEBMJNEE].DBOAIMJEDHB;
		}
		return 0L;
	}

	private void MPFPCONDNIO(BBACMGDABEG FJIJPJEHALB)
	{
		CJGBALJOEJP = FJIJPJEHALB.LPHKJPGBKDK;
		LPMJBJNIIGE();
	}
}
