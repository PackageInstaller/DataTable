using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class OENPCAKBCGK : global::IDMLPJNFGGC<OENPCAKBCGK>
{
	private Dictionary<uint, POMHAMKHFJM> ILEKOCGMDLJ = new Dictionary<uint, POMHAMKHFJM>(5);

	private const uint NHNKMBPDIMJ = 5u;

	private AJKNCHEJGEA DKMMIGFOINO;

	private AJKNCHEJGEA DAHEKPAEJIC;

	public override void HIEEPMPIBJD()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
			DAHEKPAEJIC = null;
		}
	}

	public void BJHABBJHAKI(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MLHEENHJKGH mLHEENHJKGH = new MLHEENHJKGH();
		mLHEENHJKGH.EGMMPPMFOHG = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mLHEENHJKGH, JJKNCOLEFOO);
	}

	public void MCDAJBGCPKG(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NBNALDBLJNE nBNALDBLJNE = new NBNALDBLJNE();
		nBNALDBLJNE.EGMMPPMFOHG = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nBNALDBLJNE, JJKNCOLEFOO);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (ILEKOCGMDLJ == null)
		{
			return 0u;
		}
		if (ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			OOJCCPCNFMO dataById = LKPKEOCIFAI.HJPBGFOJJNJ.GetDataById(BBADBPKMNDA);
			if (dataById.KHPLMIGJBFI == 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > dataById.DKOKMOAGMAG && !value.IAIEEMOMKOE)
			{
				return 1u;
			}
			if (value.APEJLAGPNBJ < num && !value.INGDNGOJBEE)
			{
				return 1u;
			}
			return 0u;
		}
		return 1u;
	}

	private int GMBHIFCJCIH(uint BBADBPKMNDA)
	{
		uint num = LKPKEOCIFAI.HJPBGFOJJNJ.GetDataById(BBADBPKMNDA).GIAAOBBMIHI;
		PMEKFDPHGHF dataById = LKPKEOCIFAI.LGLLMDDFEDK.GetDataById(num, ignoreEmpty: true);
		if (dataById != null && dataById.BJHIGAPDGBP != null)
		{
			return dataById.BJHIGAPDGBP.Count;
		}
		return 0;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IDAONFPABNM>(AFKDMDMGOAJ.MsgScGetActivityCheckInAnniversary, OJAFFPDFKJB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LAOJJKPJKON>(AFKDMDMGOAJ.MsgScActivityCheckInAnniversary, MEJJFBAMEDH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NBIEBFCKJHN>(AFKDMDMGOAJ.MsgScActivityCheckInMessageOver, HABODAPPCML);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OJBNHALJKJB>(AFKDMDMGOAJ.MsgScActivityAnniversaryClaimBonus, INFGHKLDOMK);
	}

	public override void PDMONGPIPCG()
	{
	}

	[CompilerGenerated]
	private void JGKDKOBFLPF(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	private void HABODAPPCML(NBIEBFCKJHN BPNAMLNEDMJ)
	{
		if (!ILEKOCGMDLJ.TryGetValue(BPNAMLNEDMJ.EGMMPPMFOHG, out var value))
		{
			value = new POMHAMKHFJM(MKMGJMEONGM: false, 0u, EKNGELJGLAK: false, CABDBLCFJGJ: false);
		}
		value.ICOMLDCGFOP = true;
		ILEKOCGMDLJ.set_Item(BPNAMLNEDMJ.EGMMPPMFOHG, value);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			OOJCCPCNFMO dataById = LKPKEOCIFAI.HJPBGFOJJNJ.GetDataById(BBADBPKMNDA);
			if (dataById == null)
			{
				Debug.LogError($"Activity {BBADBPKMNDA} Not In event_signin_anniversary.xlsx");
				return false;
			}
			if (dataById.BBDEOICEIGG == 0)
			{
				return false;
			}
			PBJKCNJGDMP(BBADBPKMNDA, out var _, out var _, out var _, out var IAIEEMOMKOE);
			if (dataById.KHPLMIGJBFI != 0)
			{
				IAIEEMOMKOE = true;
			}
			if (!IAIEEMOMKOE)
			{
				return false;
			}
			uint num = dataById.GIAAOBBMIHI;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.LGLLMDDFEDK.GetDataById(num).BJHIGAPDGBP;
			return value.APEJLAGPNBJ >= repeatedField.Count;
		}
		return false;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		OOJCCPCNFMO dataById = LKPKEOCIFAI.HJPBGFOJJNJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			Debug.LogError($"Activity {BBADBPKMNDA} Not In event_signin_anniversary.xlsx");
			return false;
		}
		if (dataById.BBDEOICEIGG == 0)
		{
			return false;
		}
		if (dataById.JJNNAHJCANP == 1)
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			PBJKCNJGDMP(BBADBPKMNDA, out var INGDNGOJBEE, out var APEJLAGPNBJ, out var _, out var IAIEEMOMKOE);
			if (dataById.KHPLMIGJBFI != 0)
			{
				IAIEEMOMKOE = true;
			}
			if (IAIEEMOMKOE && APEJLAGPNBJ >= num)
			{
				return !INGDNGOJBEE;
			}
			return false;
		}
		return false;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IDAONFPABNM>(AFKDMDMGOAJ.MsgScGetActivityCheckInAnniversary, OJAFFPDFKJB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LAOJJKPJKON>(AFKDMDMGOAJ.MsgScActivityCheckInAnniversary, MEJJFBAMEDH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NBIEBFCKJHN>(AFKDMDMGOAJ.MsgScActivityCheckInMessageOver, HABODAPPCML);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OJBNHALJKJB>(AFKDMDMGOAJ.MsgScActivityAnniversaryClaimBonus, INFGHKLDOMK);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/SignInSignInAnniversary";
	}

	public void KACEHGJNFHL(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			EBKEIJENLAC eBKEIJENLAC = new EBKEIJENLAC();
			eBKEIJENLAC.EGMMPPMFOHG = BBADBPKMNDA;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eBKEIJENLAC, JJKNCOLEFOO);
		}
	}

	private void OJAFFPDFKJB(IDAONFPABNM BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.OJNPFOJLCJL != null)
		{
			ILEKOCGMDLJ.Clear();
			foreach (KeyValuePair<uint, BPIHNALDMLA> item in BPNAMLNEDMJ.OJNPFOJLCJL)
			{
				POMHAMKHFJM value = new POMHAMKHFJM(item.Value.FGFLJALLNNH, item.Value.GHCENHKAJGF, item.Value.CELLJNLLPIC, item.Value.LKKFBMKOEOC);
				ILEKOCGMDLJ.set_Item(item.Key, value);
			}
			LPMJBJNIIGE();
		}
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
		}
		DAHEKPAEJIC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(3f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		});
	}

	[CompilerGenerated]
	private void IMEGLCPOHGP(object BPHHALPPCME)
	{
		FCJANODCMOJ();
	}

	public override void PLHFJANIKPL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	public override void FCJANODCMOJ()
	{
		GJJDMHIJBOH dKMPBDOFJNA = new GJJDMHIJBOH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	private void EGMGMDELJJN()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = NJLJGIPKOMP.CMICHFAEINJ();
		num2 += 18002;
		if (num <= num2)
		{
			uint num3 = num2 - num;
			DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num3, (object BPHHALPPCME) =>
			{
				FCJANODCMOJ();
			});
		}
	}

	private void MEJJFBAMEDH(LAOJJKPJKON BPNAMLNEDMJ)
	{
		if (!ILEKOCGMDLJ.TryGetValue(BPNAMLNEDMJ.EGMMPPMFOHG, out var value))
		{
			value = new POMHAMKHFJM(MKMGJMEONGM: true, 0u, EKNGELJGLAK: false, CABDBLCFJGJ: false);
		}
		value.INGDNGOJBEE = true;
		value.APEJLAGPNBJ++;
		ILEKOCGMDLJ.set_Item(BPNAMLNEDMJ.EGMMPPMFOHG, value);
		LPMJBJNIIGE();
	}

	public void PBJKCNJGDMP(uint BBADBPKMNDA, out bool INGDNGOJBEE, out uint APEJLAGPNBJ, out bool ICOMLDCGFOP, out bool IAIEEMOMKOE)
	{
		INGDNGOJBEE = false;
		APEJLAGPNBJ = 0u;
		ICOMLDCGFOP = false;
		IAIEEMOMKOE = false;
		if (ILEKOCGMDLJ != null && ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			INGDNGOJBEE = value.INGDNGOJBEE;
			APEJLAGPNBJ = value.APEJLAGPNBJ;
			ICOMLDCGFOP = value.ICOMLDCGFOP;
			IAIEEMOMKOE = value.IAIEEMOMKOE;
		}
	}

	private void INFGHKLDOMK(OJBNHALJKJB BPNAMLNEDMJ)
	{
		if (!ILEKOCGMDLJ.TryGetValue(BPNAMLNEDMJ.EGMMPPMFOHG, out var value))
		{
			value = new POMHAMKHFJM(MKMGJMEONGM: false, 0u, EKNGELJGLAK: false, CABDBLCFJGJ: false);
		}
		value.IAIEEMOMKOE = true;
		ILEKOCGMDLJ.set_Item(BPNAMLNEDMJ.EGMMPPMFOHG, value);
		LPMJBJNIIGE();
	}
}
