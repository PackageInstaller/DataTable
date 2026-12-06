using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

public abstract class FIGCMCFOLMA
{
	[CompilerGenerated]
	private sealed class HKGLFLBJMDM
	{
		public string tagName;

		public string tagArg;

		public FIGCMCFOLMA _003C_003E4__this;

		public HKGLFLBJMDM()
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

		internal bool GMLOPHKKCND(string name, string arg)
		{
			bool flag = _003C_003E4__this.NFLFLHHJKBI(name, arg);
			if (flag)
			{
				tagName = name;
				tagArg = arg;
			}
			return flag;
		}
	}

	protected List<JEKGHNMCPCC> MLGPJLKEGJN = new List<JEKGHNMCPCC>();

	protected List<PCGIHAKOCMK> HLOPGNEBMJB = new List<PCGIHAKOCMK>();

	private List<PCGIHAKOCMK> NOPGINICJME = new List<PCGIHAKOCMK>();

	protected string BOCLDIAIIEM;

	protected string FPIBHFGEOPM;

	protected string BIMJADHIIME;

	protected JEKGHNMCPCC.HPLDOKNDNPA NAMJDAMCMAD = new JEKGHNMCPCC.HPLDOKNDNPA();

	internal virtual List<JEKGHNMCPCC> KJDCCJNMJML => MLGPJLKEGJN;

	public virtual List<PCGIHAKOCMK> MCGPDBEJBCJ => HLOPGNEBMJB;

	private List<PCGIHAKOCMK> GEDJFFOGANO => NOPGINICJME;

	public virtual string GNDKNKEGABP => BOCLDIAIIEM;

	public virtual int LFBGOBBCKDE => KJDCCJNMJML.Count;

	public virtual string DPNNMBAJPLN => FPIBHFGEOPM;

	public virtual string FGPCNPPDKJA
	{
		get
		{
			JKILIPNDEPI();
			return BIMJADHIIME;
		}
	}

	protected virtual void IKGBFHCONJJ(char EPCMFJADIGC)
	{
		JEKGHNMCPCC dMLAAAJAFLL = new JEKGHNMCPCC(EPCMFJADIGC, NAMJDAMCMAD);
		ILFBHBCDKCJ(dMLAAAJAFLL);
	}

	protected virtual bool EKKAOLLDJEC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE + 1 >= DPNNMBAJPLN.Length)
		{
			return false;
		}
		char c = DPNNMBAJPLN.get_Chars(JFDBEBMJNEE);
		char c2 = DPNNMBAJPLN.get_Chars(JFDBEBMJNEE + 1);
		if (c == '\\' && c2 == 'n')
		{
			NDEGAHEIJOL();
			return true;
		}
		if (c == '\r' && c2 == '\n')
		{
			NDEGAHEIJOL();
			return true;
		}
		return false;
	}

	protected abstract bool NFLFLHHJKBI(string LOFOELMBDBM, string CHLOOJCBMLD);

	protected virtual void JKILIPNDEPI()
	{
		if (string.IsNullOrEmpty(BIMJADHIIME))
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < KJDCCJNMJML.Count; i++)
			{
				stringBuilder.Append(KJDCCJNMJML.get_Item(i).PMOEFCHJCHB);
			}
			BIMJADHIIME = stringBuilder.ToString();
		}
	}

	protected virtual void ILFBHBCDKCJ(JEKGHNMCPCC DMLAAAJAFLL)
	{
		KJDCCJNMJML.Add(DMLAAAJAFLL);
		GEDJFFOGANO.Add(DMLAAAJAFLL);
		NAMJDAMCMAD.LCLPPJCMHGG();
	}

	protected virtual void MCJIKJFDIIN()
	{
		try
		{
			int length = DPNNMBAJPLN.Length;
			int num = 0;
			while (num < length)
			{
				if (EKKAOLLDJEC(num))
				{
					num += 2;
				}
				else
				{
					HKGLFLBJMDM CS_0024_003C_003E8__locals8 = new HKGLFLBJMDM();
					CS_0024_003C_003E8__locals8._003C_003E4__this = this;
					CS_0024_003C_003E8__locals8.tagName = "";
					CS_0024_003C_003E8__locals8.tagArg = "";
					int num2 = GCIDMEOLELD.NFLFLHHJKBI(DPNNMBAJPLN, num, (string name, string arg) =>
					{
						bool flag = CS_0024_003C_003E8__locals8._003C_003E4__this.NFLFLHHJKBI(name, arg);
						if (flag)
						{
							CS_0024_003C_003E8__locals8.tagName = name;
							CS_0024_003C_003E8__locals8.tagArg = arg;
						}
						return flag;
					});
					if (num == num2)
					{
						IKGBFHCONJJ(DPNNMBAJPLN.get_Chars(num));
						num++;
					}
					else
					{
						string nHNGOMHFGID = DPNNMBAJPLN.Substring(num, num2 - num + 1);
						GEDJFFOGANO.Insert(0, BKPGDANIPON(nHNGOMHFGID, CS_0024_003C_003E8__locals8.tagName, CS_0024_003C_003E8__locals8.tagArg));
						num = num2 + 1;
					}
				}
				MCGPDBEJBCJ.AddRange(GEDJFFOGANO);
				GEDJFFOGANO.Clear();
			}
			GEDJFFOGANO.Clear();
		}
		catch (Exception ex)
		{
			NGBIHEHDDGM(ex.Message + ex.StackTrace);
		}
	}

	protected virtual void NDEGAHEIJOL()
	{
		JEKGHNMCPCC jEKGHNMCPCC = new JEKGHNMCPCC('\n', NAMJDAMCMAD);
		jEKGHNMCPCC.CJLJCNEAJNB.GHLLMNPHGLI = true;
		ILFBHBCDKCJ(jEKGHNMCPCC);
	}

	protected virtual BCOPAOMCBGN BKPGDANIPON(string NHNGOMHFGID, string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		return new BCOPAOMCBGN(NHNGOMHFGID, LOFOELMBDBM, CHLOOJCBMLD);
	}

	public static string PKBJDDMKOOD(string EFAOABPGIJN, string LCHEENAAGGA, string CHLOOJCBMLD)
	{
		return string.Format("<{1}={2}>{0}</{1}>", EFAOABPGIJN, LCHEENAAGGA, CHLOOJCBMLD);
	}

	protected virtual void JLECPCFCDNE(string EFAOABPGIJN)
	{
		for (int i = 0; i < EFAOABPGIJN.Length; i++)
		{
			char ePCMFJADIGC = EFAOABPGIJN.get_Chars(i);
			IKGBFHCONJJ(ePCMFJADIGC);
		}
	}

	public FIGCMCFOLMA(string EFAOABPGIJN)
	{
		FPIBHFGEOPM = EFAOABPGIJN;
	}

	protected virtual void NGBIHEHDDGM(string IHIJNGMLPPK)
	{
		if (string.IsNullOrEmpty(BOCLDIAIIEM))
		{
			BOCLDIAIIEM = "";
		}
		else
		{
			BOCLDIAIIEM += "\n";
		}
		BOCLDIAIIEM += IHIJNGMLPPK;
	}
}
