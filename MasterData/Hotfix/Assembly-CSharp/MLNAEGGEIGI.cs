using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class MLNAEGGEIGI : global::IDMLPJNFGGC<MLNAEGGEIGI>
{
	private Dictionary<uint, LJGOEKKPMGJ> ILEKOCGMDLJ = new Dictionary<uint, LJGOEKKPMGJ>(5);

	private const uint NHNKMBPDIMJ = 5u;

	private AJKNCHEJGEA DKMMIGFOINO;

	private AJKNCHEJGEA DAHEKPAEJIC;

	public void KACEHGJNFHL(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			HELKEILIGGJ hELKEILIGGJ = new HELKEILIGGJ();
			hELKEILIGGJ.EGMMPPMFOHG = BBADBPKMNDA;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hELKEILIGGJ, JJKNCOLEFOO);
		}
	}

	[CompilerGenerated]
	private void LHHJANALMIM(object BPHHALPPCME)
	{
		FCJANODCMOJ();
	}

	public override void FCJANODCMOJ()
	{
		DOCBMADKNKH dKMPBDOFJNA = new DOCBMADKNKH();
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

	public void PBJKCNJGDMP(uint BBADBPKMNDA, out bool INGDNGOJBEE, out uint APEJLAGPNBJ)
	{
		INGDNGOJBEE = false;
		APEJLAGPNBJ = 0u;
		if (ILEKOCGMDLJ != null && ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			INGDNGOJBEE = value.INGDNGOJBEE || value.APEJLAGPNBJ >= num;
			APEJLAGPNBJ = value.APEJLAGPNBJ;
		}
	}

	private void OGNLIPCLOEB(GGPOOJKNIPL BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.OJNPFOJLCJL != null)
		{
			ILEKOCGMDLJ.Clear();
			foreach (KeyValuePair<uint, MMIMHKBMJOC> item in BPNAMLNEDMJ.OJNPFOJLCJL)
			{
				LJGOEKKPMGJ value = new LJGOEKKPMGJ(item.Key, item.Value.FGFLJALLNNH, item.Value.GHCENHKAJGF);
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
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById != null && int.Parse(dataById.IPKGNOECFHL) == 3)
		{
			return false;
		}
		if (ILEKOCGMDLJ == null)
		{
			return false;
		}
		if (ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			NPGEAAOLJCC dataById2 = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(BBADBPKMNDA);
			if (dataById2 == null || dataById2.BJHIGAPDGBP == null || dataById2.BJHIGAPDGBP.Count == 0)
			{
				return false;
			}
			return value.APEJLAGPNBJ >= dataById2.BJHIGAPDGBP.Count;
		}
		return false;
	}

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

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GGPOOJKNIPL>(AFKDMDMGOAJ.MsgScGetActivityCheckIn, OGNLIPCLOEB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EGHJBGNKFCF>(AFKDMDMGOAJ.MsgScActivityCheckIn, MLMFMLNNHEN);
	}

	private int GMBHIFCJCIH(uint BBADBPKMNDA)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*// 5)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.772408535255007E-173;
		/*Error near IL_0010: Unknown opcode: 0x24*/;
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
			if (value.APEJLAGPNBJ < num && !value.INGDNGOJBEE)
			{
				return 1u;
			}
			return 0u;
		}
		return 1u;
	}

	private void MLMFMLNNHEN(EGHJBGNKFCF BPNAMLNEDMJ)
	{
		if (!ILEKOCGMDLJ.TryGetValue(BPNAMLNEDMJ.EGMMPPMFOHG, out var value))
		{
			value = new LJGOEKKPMGJ(BPNAMLNEDMJ.EGMMPPMFOHG, MKMGJMEONGM: true, 0u);
		}
		value.INGDNGOJBEE = true;
		value.APEJLAGPNBJ++;
		ILEKOCGMDLJ.set_Item(BPNAMLNEDMJ.EGMMPPMFOHG, value);
		LPMJBJNIIGE();
	}

	[CompilerGenerated]
	private void MPFJPFLINGO(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void PDMONGPIPCG()
	{
	}

	public override void PLHFJANIKPL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void CLONFAFKKBC(uint BBADBPKMNDA, List<IENNOOMMLBM> KIBAJBJAOOC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			return;
		}
		HELKEILIGGJ hELKEILIGGJ = new HELKEILIGGJ();
		hELKEILIGGJ.EGMMPPMFOHG = BBADBPKMNDA;
		if (KIBAJBJAOOC != null)
		{
			for (int i = 0; i < KIBAJBJAOOC.Count; i++)
			{
				IENNOOMMLBM iENNOOMMLBM = KIBAJBJAOOC.get_Item(i);
				if (!hELKEILIGGJ.HALAHCPEEMG.ContainsKey(iENNOOMMLBM.KOKKEMABOMA))
				{
					hELKEILIGGJ.HALAHCPEEMG.Add(iENNOOMMLBM.KOKKEMABOMA, new CMMCAPIFNKF());
				}
				hELKEILIGGJ.HALAHCPEEMG[iENNOOMMLBM.KOKKEMABOMA].LKPKHGMJABC.Add(new KOBCEEDIILF
				{
					MOMJPJODJGC = { (IEnumerable<uint>)iENNOOMMLBM.MNGOCKFLFFC }
				});
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hELKEILIGGJ, JJKNCOLEFOO);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.SignIn;
	}

	public override string JCMFDADMGFG()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		KBGJHDGKDMN dataById = LKPKEOCIFAI.LKPHMDPDHBK.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			Debug.LogError($"Activity {BBADBPKMNDA} Not In event_signin.xlsx");
			return false;
		}
		if (dataById.JJNNAHJCANP == 1 && ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			bool iNGDNGOJBEE = value.INGDNGOJBEE;
			if (value.APEJLAGPNBJ >= num)
			{
				return !iNGDNGOJBEE;
			}
			return false;
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GGPOOJKNIPL>(AFKDMDMGOAJ.MsgScGetActivityCheckIn, OGNLIPCLOEB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EGHJBGNKFCF>(AFKDMDMGOAJ.MsgScActivityCheckIn, MLMFMLNNHEN);
	}
}
