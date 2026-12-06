using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class FHNJCOBOLJJ : BBKCGFGOOMH, NFLHPALDMKL
{
	private COFKOADEIAK IBPJOFEFHLC;

	private EEOOCJKKFLF HMPGLIOPIKE;

	private INNEPKDCCGK FDEGJDMPMEF;

	private DIAOJFJKICD JANAPAILMDH;

	private HashSet<object> GLKDJAICGHJ = new HashSet<object>();

	[CompilerGenerated]
	private long JNINBFHMPBJ__BackingField = -1L;

	public long KNKCELILFHF
	{
		[CompilerGenerated]
		get
		{
			return JNINBFHMPBJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JNINBFHMPBJ__BackingField = value;
		}
	}

	public void NALMLFBHNBK(IList JPFCMHEDDEJ)
	{
		BCBFIPBDBGO(JPFCMHEDDEJ);
	}

	public void GCOIBHGFMOC()
	{
		JANAPAILMDH.NIJCKENBIHJ();
		JANAPAILMDH = null;
		HMPGLIOPIKE.NIJCKENBIHJ();
		HMPGLIOPIKE = null;
		GLKDJAICGHJ.Clear();
	}

	public TD KPDIFGAPCPB<TD, K, V>(OGLGGHCHOLG ICHKEFEMKFB, Func<string, TD> NJNNEHDPCGC, string FJOHFBDLKDH) where TD : IDictionary<K, V>
	{
		return HMPGLIOPIKE.KPDIFGAPCPB<TD, K, V>(ICHKEFEMKFB);
	}

	public void NALMLFBHNBK(ADBLGNPIBCJ BPNAMLNEDMJ)
	{
		BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public void IIBNBKDHLMF()
	{
		foreach (object item in GLKDJAICGHJ)
		{
			if (item == null)
			{
				continue;
			}
			if (!(item is IDictionary dictionary))
			{
				if (!(item is IList list))
				{
					if (item is ADBLGNPIBCJ aDBLGNPIBCJ)
					{
						ADBLGNPIBCJ bPNAMLNEDMJ = aDBLGNPIBCJ;
						JANAPAILMDH.OHBIFCKAMBO(bPNAMLNEDMJ);
					}
				}
				else
				{
					IList jPFCMHEDDEJ = list;
					JANAPAILMDH.CNCPCIANMPM(jPFCMHEDDEJ);
				}
			}
			else
			{
				IDictionary lFDMOFIHHII = dictionary;
				JANAPAILMDH.POKFADCPIHE(lFDMOFIHHII);
			}
		}
		GLKDJAICGHJ.Clear();
	}

	public void NALMLFBHNBK(IDictionary CFFDCACHDKM)
	{
		BCBFIPBDBGO(CFFDCACHDKM);
	}

	public T[] CDEJIAMDCKB<T>(OGLGGHCHOLG ICHKEFEMKFB)
	{
		return HMPGLIOPIKE.CDEJIAMDCKB<T>(ICHKEFEMKFB);
	}

	public EEOOCJKKFLF FKHBLCLDKDL()
	{
		return HMPGLIOPIKE;
	}

	public T DIIELFEDCEA<T>(OGLGGHCHOLG ICHKEFEMKFB)
	{
		return HMPGLIOPIKE.DIIELFEDCEA<T>(ICHKEFEMKFB);
	}

	private void BCBFIPBDBGO(object BPNAMLNEDMJ)
	{
		if (!GLKDJAICGHJ.Contains(BPNAMLNEDMJ))
		{
			GLKDJAICGHJ.Add(BPNAMLNEDMJ);
		}
	}

	public TL HMAHCAJJIFG<TL, V>(OGLGGHCHOLG ICHKEFEMKFB, Func<string, TL> NJNNEHDPCGC, string FJOHFBDLKDH) where TL : IList<V>
	{
		return HMPGLIOPIKE.HMAHCAJJIFG<TL, V>(ICHKEFEMKFB);
	}

	public FHNJCOBOLJJ(INNEPKDCCGK LBAGFFMFJLC)
	{
		IBPJOFEFHLC = LBAGFFMFJLC.LEADNIFHFPD as COFKOADEIAK;
		JANAPAILMDH = new FDDNKAKLHJP();
		HMPGLIOPIKE = new GLDLCAPCLJN(JANAPAILMDH);
		FDEGJDMPMEF = LBAGFFMFJLC;
	}

	public void MOOFHFEBEMI()
	{
		IBPJOFEFHLC.AKKOFPMMLNN.AMNJKNLINBP(HMPGLIOPIKE);
	}
}
