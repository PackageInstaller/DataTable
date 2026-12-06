using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

public abstract class NDEKIOLBBKN
{
	[CompilerGenerated]
	private sealed class HOGJBJGKKGN
	{
		public string tagName;

		public string tagArg;

		public NDEKIOLBBKN _003C_003E4__this;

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

		public HOGJBJGKKGN()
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
	}

	protected List<IMLEDMPLOGD> MLGPJLKEGJN = new List<IMLEDMPLOGD>();

	protected List<PACBDICKOCM> HLOPGNEBMJB = new List<PACBDICKOCM>();

	private List<PACBDICKOCM> NOPGINICJME = new List<PACBDICKOCM>();

	protected string BOCLDIAIIEM;

	protected string FPIBHFGEOPM;

	protected string BIMJADHIIME;

	protected IMLEDMPLOGD.JGOOHKNAECO NAMJDAMCMAD = new IMLEDMPLOGD.JGOOHKNAECO();

	internal virtual List<IMLEDMPLOGD> KJDCCJNMJML => MLGPJLKEGJN;

	public virtual List<PACBDICKOCM> MCGPDBEJBCJ => HLOPGNEBMJB;

	private List<PACBDICKOCM> GEDJFFOGANO => NOPGINICJME;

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

	public NDEKIOLBBKN(string EFAOABPGIJN)
	{
		FPIBHFGEOPM = EFAOABPGIJN;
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

	protected virtual void ILFBHBCDKCJ(IMLEDMPLOGD DMLAAAJAFLL)
	{
		KJDCCJNMJML.Add(DMLAAAJAFLL);
		GEDJFFOGANO.Add(DMLAAAJAFLL);
		NAMJDAMCMAD.LCLPPJCMHGG();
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

	protected virtual void IKGBFHCONJJ(char EPCMFJADIGC)
	{
		IMLEDMPLOGD dMLAAAJAFLL = new IMLEDMPLOGD(EPCMFJADIGC, NAMJDAMCMAD);
		ILFBHBCDKCJ(dMLAAAJAFLL);
	}

	protected virtual void NDEGAHEIJOL()
	{
		IMLEDMPLOGD iMLEDMPLOGD = new IMLEDMPLOGD('\n', NAMJDAMCMAD);
		iMLEDMPLOGD.CJLJCNEAJNB.GHLLMNPHGLI = true;
		ILFBHBCDKCJ(iMLEDMPLOGD);
	}

	protected virtual void JLECPCFCDNE(string EFAOABPGIJN)
	{
		for (int i = 0; i < EFAOABPGIJN.Length; i++)
		{
			char ePCMFJADIGC = EFAOABPGIJN.get_Chars(i);
			IKGBFHCONJJ(ePCMFJADIGC);
		}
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
					HOGJBJGKKGN CS_0024_003C_003E8__locals8 = new HOGJBJGKKGN();
					CS_0024_003C_003E8__locals8._003C_003E4__this = this;
					CS_0024_003C_003E8__locals8.tagName = "";
					CS_0024_003C_003E8__locals8.tagArg = "";
					int num2 = LFELJMBGHAL.NFLFLHHJKBI(DPNNMBAJPLN, num, (string name, string arg) =>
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

	protected abstract bool NFLFLHHJKBI(string LOFOELMBDBM, string CHLOOJCBMLD);

	protected virtual CPIICIPOFJC BKPGDANIPON(string NHNGOMHFGID, string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		return new CPIICIPOFJC(NHNGOMHFGID, LOFOELMBDBM, CHLOOJCBMLD);
	}

	public static string PKBJDDMKOOD(string EFAOABPGIJN, string LCHEENAAGGA, string CHLOOJCBMLD)
	{
		return string.Format("<{1}={2}>{0}</{1}>", EFAOABPGIJN, LCHEENAAGGA, CHLOOJCBMLD);
	}
}
