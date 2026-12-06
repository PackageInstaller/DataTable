using System.Collections.Generic;
using System.Linq;

internal sealed class GMEGEAACIEK : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private Dictionary<uint, List<int>> AEGCBFAIHPE = new Dictionary<uint, List<int>>();

	private Dictionary<uint, List<int>> JOBDOBEMAJJ = new Dictionary<uint, List<int>>();

	public new void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<HGAAJNDIFHA>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public new void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, DGFFEGIGMFB(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected void KDDHKNKGMEJ(in HGAAJNDIFHA NNIBMJNJANG, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in NNIBMJNJANG.NDLNINNCHLP, MLJAAIOBKGA);
		Dictionary<uint, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, OGLGGHCHOLG>, uint, OGLGGHCHOLG>(NNIBMJNJANG.AEGCBFAIHPE, DNHLBKCLKLM: true);
		Dictionary<uint, List<int>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<uint, List<int>>();
			foreach (KeyValuePair<uint, OGLGGHCHOLG> item in dictionary)
			{
				List<int> value = MLJAAIOBKGA.HMAHCAJJIFG<List<int>, int>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		AEGCBFAIHPE = dictionary2;
		Dictionary<uint, OGLGGHCHOLG> dictionary3 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, OGLGGHCHOLG>, uint, OGLGGHCHOLG>(NNIBMJNJANG.JOBDOBEMAJJ, DNHLBKCLKLM: true);
		Dictionary<uint, List<int>> dictionary4 = null;
		if (dictionary3 != null)
		{
			dictionary4 = new Dictionary<uint, List<int>>();
			foreach (KeyValuePair<uint, OGLGGHCHOLG> item2 in dictionary3)
			{
				List<int> value2 = MLJAAIOBKGA.HMAHCAJJIFG<List<int>, int>(item2.Value);
				dictionary4.Add(item2.Key, value2);
			}
		}
		JOBDOBEMAJJ = dictionary4;
	}

	public HGAAJNDIFHA DGFFEGIGMFB(EEOOCJKKFLF MLJAAIOBKGA)
	{
		HGAAJNDIFHA result = new HGAAJNDIFHA
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			AEGCBFAIHPE = MLJAAIOBKGA.LCFLIKEAFNJ(AEGCBFAIHPE)
		};
		if (AEGCBFAIHPE != null)
		{
			foreach (KeyValuePair<uint, List<int>> item in AEGCBFAIHPE)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		result.JOBDOBEMAJJ = MLJAAIOBKGA.LCFLIKEAFNJ(JOBDOBEMAJJ);
		if (JOBDOBEMAJJ != null)
		{
			foreach (KeyValuePair<uint, List<int>> item2 in JOBDOBEMAJJ)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item2.Value);
			}
		}
		return result;
	}

	public override void Clear()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void GBPNHJEBKHP(uint CPGODOAFLFF, LEDJAIELJIE LMGNCGJAKMA)
	{
		if (!AEGCBFAIHPE.ContainsKey(CPGODOAFLFF))
		{
			AEGCBFAIHPE.Add(CPGODOAFLFF, LMGNCGJAKMA.DLKHDPHKFON.ToList());
		}
		if (!JOBDOBEMAJJ.ContainsKey(CPGODOAFLFF))
		{
			JOBDOBEMAJJ.Add(CPGODOAFLFF, LMGNCGJAKMA.IKLBJFDLLON.ToList());
		}
	}

	public override void GCOIBHGFMOC()
	{
		if (AEGCBFAIHPE != null)
		{
			foreach (KeyValuePair<uint, List<int>> item in AEGCBFAIHPE)
			{
				item.Value?.Clear();
			}
			AEGCBFAIHPE.Clear();
		}
		AEGCBFAIHPE = null;
		if (JOBDOBEMAJJ != null)
		{
			foreach (KeyValuePair<uint, List<int>> item2 in JOBDOBEMAJJ)
			{
				item2.Value?.Clear();
			}
			JOBDOBEMAJJ.Clear();
		}
		JOBDOBEMAJJ = null;
		base.GCOIBHGFMOC();
	}

	public new void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, List<int>>, uint, List<int>>(AEGCBFAIHPE);
		AEGCBFAIHPE = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, List<int>>, uint, List<int>>(JOBDOBEMAJJ);
		JOBDOBEMAJJ = null;
	}
}
