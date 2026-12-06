using System;
using System.Collections.Generic;

internal sealed class CNIDJNAKMND
{
	private readonly Dictionary<BPFHHIAFMNM, DKANABDJGGJ> INIGGHDHLCA = new Dictionary<BPFHHIAFMNM, DKANABDJGGJ>();

	private readonly HashSet<DKANABDJGGJ> OKBAKDOEPEM = new HashSet<DKANABDJGGJ>();

	private readonly DKANABDJGGJ CELLHBFBPGL;

	private readonly AJPHANBFPEK MCMPKBKKOKM;

	private DKANABDJGGJ PPKGGHJKKLJ;

	private bool IOBHEDHELIB;

	public bool JHPFAGAFLAN
	{
		get
		{
			if (!IOBHEDHELIB && PPKGGHJKKLJ != null)
			{
				return PPKGGHJKKLJ.JHPFAGAFLAN;
			}
			return false;
		}
	}

	private bool BKNIMBEMBII(DKANABDJGGJ MPAEEPBKAFK, OLGDMJNMKHL EIPIMJNNHOG)
	{
		if (MPAEEPBKAFK != null && EIPIMJNNHOG.AFFJPPPMDLD)
		{
			return MCMPKBKKOKM.OCPANABIHAP(EIPIMJNNHOG);
		}
		return false;
	}

	public void PCKLMGILHJO(Action HNLPNIFPNNG)
	{
		if (IOBHEDHELIB || PPKGGHJKKLJ == null)
		{
			HNLPNIFPNNG?.Invoke();
		}
		else
		{
			PPKGGHJKKLJ.PCKLMGILHJO(HNLPNIFPNNG);
		}
	}

	public CNIDJNAKMND(AJPHANBFPEK EOLGKACCIOD, IEnumerable<DKANABDJGGJ> LLMGPFJMIIA, DKANABDJGGJ LGBAIKJAIFF)
	{
		MCMPKBKKOKM = EOLGKACCIOD;
		CELLHBFBPGL = LGBAIKJAIFF;
		GGNECMCEKOE(LGBAIKJAIFF);
		if (LLMGPFJMIIA == null)
		{
			return;
		}
		foreach (DKANABDJGGJ LLMGPFJMIIum in LLMGPFJMIIA)
		{
			GGNECMCEKOE(LLMGPFJMIIum);
		}
	}

	public void LPPCEGJDNNF()
	{
		if (!IOBHEDHELIB)
		{
			PPKGGHJKKLJ?.ABJMOLEAPHG();
			PPKGGHJKKLJ = null;
		}
	}

	public void EMFHPNJEACN()
	{
		if (!IOBHEDHELIB)
		{
			PPKGGHJKKLJ?.ABJMOLEAPHG();
			MCMPKBKKOKM?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void GGNECMCEKOE(DKANABDJGGJ MPAEEPBKAFK)
	{
		if (MPAEEPBKAFK == null || !OKBAKDOEPEM.Add(MPAEEPBKAFK) || MPAEEPBKAFK.GNNBCLIKLFI == null)
		{
			return;
		}
		for (int i = 0; i < MPAEEPBKAFK.GNNBCLIKLFI.Count; i++)
		{
			BPFHHIAFMNM bPFHHIAFMNM = MPAEEPBKAFK.GNNBCLIKLFI.get_Item(i);
			if (INIGGHDHLCA.ContainsKey(bPFHHIAFMNM))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[TempBagModeViewRouter] Duplicate view registration for mode {bPFHHIAFMNM}.");
			}
			else
			{
				INIGGHDHLCA.Add(bPFHHIAFMNM, MPAEEPBKAFK);
			}
		}
	}

	public void AILEDGOKOBF(BDIKAMILMMF FKBHFFLLKGE)
	{
		if (!IOBHEDHELIB)
		{
			PPKGGHJKKLJ?.AILEDGOKOBF(FKBHFFLLKGE);
		}
	}

	public bool GPIJEPMACPH(FILBJFEGLHE BLBAOLKJKLI)
	{
		if (IOBHEDHELIB || BLBAOLKJKLI == null || MCMPKBKKOKM == null)
		{
			return false;
		}
		PPKGGHJKKLJ?.ABJMOLEAPHG();
		if (!INIGGHDHLCA.TryGetValue(BLBAOLKJKLI.BFPDEPBEOAK, out var value) || value == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[TempBagModeViewRouter] No view registered for mode {BLBAOLKJKLI.BFPDEPBEOAK}, use fallback.");
			value = CELLHBFBPGL;
		}
		OLGDMJNMKHL eIPIMJNNHOG = value?.GPIJEPMACPH(BLBAOLKJKLI) ?? default(OLGDMJNMKHL);
		if (!BKNIMBEMBII(value, eIPIMJNNHOG))
		{
			if (value != CELLHBFBPGL)
			{
				value?.ABJMOLEAPHG();
				ICGIBJMKKJL.HCACLDKOOCC($"[TempBagModeViewRouter] Invalid render host for mode {BLBAOLKJKLI.BFPDEPBEOAK}, use fallback.");
				value = CELLHBFBPGL;
				eIPIMJNNHOG = value?.GPIJEPMACPH(BLBAOLKJKLI) ?? default(OLGDMJNMKHL);
			}
			if (!BKNIMBEMBII(value, eIPIMJNNHOG))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[TempBagModeViewRouter] Failed to attach fallback render host for mode {BLBAOLKJKLI.BFPDEPBEOAK}.");
				PPKGGHJKKLJ = null;
				return false;
			}
		}
		PPKGGHJKKLJ = value;
		return true;
	}

	public void MNCDGGGKNPH(GKBMFOPHLIM DCNCKLOKFJM)
	{
		if (!IOBHEDHELIB)
		{
			PPKGGHJKKLJ?.MNCDGGGKNPH(DCNCKLOKFJM);
		}
	}

	internal void DHDLEDOGAEG()
	{
		if (IOBHEDHELIB)
		{
			return;
		}
		PPKGGHJKKLJ?.ABJMOLEAPHG();
		PPKGGHJKKLJ = null;
		MCMPKBKKOKM?.HAPMBOGHLGF();
		foreach (DKANABDJGGJ item in OKBAKDOEPEM)
		{
			item?.GCOIBHGFMOC();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (!IOBHEDHELIB)
		{
			DHDLEDOGAEG();
			IOBHEDHELIB = true;
			OKBAKDOEPEM.Clear();
			INIGGHDHLCA.Clear();
		}
	}
}
