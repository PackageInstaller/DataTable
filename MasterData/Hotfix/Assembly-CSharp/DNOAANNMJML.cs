using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DNOAANNMJML
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private HIGDLDHKHIP KEGCAEFHMNH__BackingField;

	private List<ACBGLJFICDH> FLJNDKADJAK = new List<ACBGLJFICDH>();

	private bool DJIEAKNBGKD;

	[CompilerGenerated]
	private List<KIHIMPDBJPB> ICHMHBGEFIP__BackingField = new List<KIHIMPDBJPB>();

	[CompilerGenerated]
	private Dictionary<string, GLHPMIEFPGK> IOKJCGELIHC__BackingField = new Dictionary<string, GLHPMIEFPGK>();

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public HIGDLDHKHIP BGJELCEJJIN
	{
		[CompilerGenerated]
		get
		{
			return KEGCAEFHMNH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KEGCAEFHMNH__BackingField = value;
		}
	}

	public string EFMJABLBOON => BGJELCEJJIN.MOLMKCBPIAH;

	public List<KIHIMPDBJPB> LEEHMIDPFIE
	{
		[CompilerGenerated]
		get
		{
			return ICHMHBGEFIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICHMHBGEFIP__BackingField = value;
		}
	}

	public Dictionary<string, GLHPMIEFPGK> MKMEFNMJIFG
	{
		[CompilerGenerated]
		get
		{
			return IOKJCGELIHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOKJCGELIHC__BackingField = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		DJIEAKNBGKD = false;
		try
		{
			if (FLJNDKADJAK != null && FLJNDKADJAK.Count > 0)
			{
				foreach (ACBGLJFICDH item in FLJNDKADJAK)
				{
					item.GCOIBHGFMOC();
				}
				FLJNDKADJAK.Clear();
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		MKMEFNMJIFG.Clear();
		LEEHMIDPFIE.Clear();
	}

	private void EAPMBBLLBKF(List<ACBGLJFICDH> FLJNDKADJAK)
	{
		LEEHMIDPFIE.Clear();
		FLJNDKADJAK.ForEach((ACBGLJFICDH IPGDKGJKDNO) =>
		{
			string[] array = IPGDKGJKDNO.MCBFNEKNPOA();
			if (array != null)
			{
				string[] array2 = array;
				foreach (string lOIIGBKGCCD in array2)
				{
					LEEHMIDPFIE.Add(new KIHIMPDBJPB(lOIIGBKGCCD, IPGDKGJKDNO.IAKKGMJIPML));
				}
			}
		});
	}

	private void HNAMCDFPLEL(List<ACBGLJFICDH> FLJNDKADJAK)
	{
		if (FLJNDKADJAK.Count <= 0)
		{
			return;
		}
		string text = MOLMKCBPIAH;
		NPKHDOHIKCD nPKHDOHIKCD = null;
		GLHPMIEFPGK gLHPMIEFPGK = null;
		int i = 0;
		while (true)
		{
			int num = i;
			for (; i < FLJNDKADJAK.Count && !(FLJNDKADJAK.get_Item(i) is NPKHDOHIKCD); i++)
			{
			}
			if (!BDPEEEPEIKD(text))
			{
				GLHPMIEFPGK gLHPMIEFPGK2 = new GLHPMIEFPGK(text, nPKHDOHIKCD, FLJNDKADJAK.GetRange(num, i - num));
				if (gLHPMIEFPGK != null)
				{
					gLHPMIEFPGK.MCHDLFOLIFB = gLHPMIEFPGK2;
				}
				gLHPMIEFPGK = gLHPMIEFPGK2;
				MKMEFNMJIFG.Add(text, gLHPMIEFPGK2);
			}
			if (i < FLJNDKADJAK.Count)
			{
				nPKHDOHIKCD = FLJNDKADJAK.get_Item(i) as NPKHDOHIKCD;
				text = nPKHDOHIKCD.MCJDABPMAJE;
				i++;
				continue;
			}
			break;
		}
	}

	public GLHPMIEFPGK CEIKIMHNEAB()
	{
		MKMEFNMJIFG.TryGetValue(MOLMKCBPIAH, out var value);
		return value?.MCHDLFOLIFB;
	}

	public GLHPMIEFPGK HIMKIFNNACK(string GCIJEDLMMLL)
	{
		MKMEFNMJIFG.TryGetValue(GCIJEDLMMLL, out var value);
		return value;
	}

	[CompilerGenerated]
	private void HCIIFBHMGDE(ACBGLJFICDH IPGDKGJKDNO)
	{
		string[] array = IPGDKGJKDNO.MCBFNEKNPOA();
		if (array != null)
		{
			string[] array2 = array;
			foreach (string lOIIGBKGCCD in array2)
			{
				LEEHMIDPFIE.Add(new KIHIMPDBJPB(lOIIGBKGCCD, IPGDKGJKDNO.IAKKGMJIPML));
			}
		}
	}

	public void JGALNFHNBFL(GLLFEBCKJBA LBAGFFMFJLC)
	{
		if (!DJIEAKNBGKD)
		{
			DJIEAKNBGKD = true;
			BGJELCEJJIN.CDKLIBABFIA(LBAGFFMFJLC, ref FLJNDKADJAK);
			NHOOPMHCDCH(LBAGFFMFJLC, FLJNDKADJAK);
			HNAMCDFPLEL(FLJNDKADJAK);
			EAPMBBLLBKF(FLJNDKADJAK);
		}
	}

	public bool BDPEEEPEIKD(string GCIJEDLMMLL)
	{
		return HIMKIFNNACK(GCIJEDLMMLL) != null;
	}

	private void NHOOPMHCDCH(GLLFEBCKJBA LBAGFFMFJLC, List<ACBGLJFICDH> FLJNDKADJAK)
	{
		int num = 0;
		while (num < FLJNDKADJAK.Count)
		{
			ACBGLJFICDH aCBGLJFICDH = FLJNDKADJAK.get_Item(num);
			ACBGLJFICDH gCJPMPHCKAN = ((num + 1 < FLJNDKADJAK.Count) ? FLJNDKADJAK.get_Item(num + 1) : null);
			num++;
			string[] array = aCBGLJFICDH.COIKALDCNKB(gCJPMPHCKAN);
			if (array != null)
			{
				string[] array2 = array;
				foreach (string iHCHOJFOAAJ in array2)
				{
					ACBGLJFICDH item = LBAGFFMFJLC.JGOBFFOHCHL.MOLEILHALND.HGPBMBBLMDP(iHCHOJFOAAJ, aCBGLJFICDH.IAKKGMJIPML);
					FLJNDKADJAK.Insert(num, item);
					num++;
				}
			}
		}
	}

	public DNOAANNMJML(HIGDLDHKHIP JCMPGFFGENB)
	{
		MOLMKCBPIAH = JCMPGFFGENB.GOPLCJDKLKP;
		BGJELCEJJIN = JCMPGFFGENB;
	}
}
