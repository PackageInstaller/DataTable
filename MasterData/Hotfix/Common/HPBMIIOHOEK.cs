using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;
using GF2.FixedMath;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal sealed class HPBMIIOHOEK : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	internal class CKADCHIKOJO : AGJJAJMOEEO, ADBLGNPIBCJ
	{
		public Unique NJKOCBDBFND;

		public Unique AJBPNDKPANL;

		public int DNKINNAGKKE;

		protected void KDDHKNKGMEJ(in KLILMCMMMCB GDCNEPADBJD, EEOOCJKKFLF MLJAAIOBKGA)
		{
			NJKOCBDBFND = GDCNEPADBJD.NJKOCBDBFND;
			AJBPNDKPANL = GDCNEPADBJD.AJBPNDKPANL;
			DNKINNAGKKE = GDCNEPADBJD.DNKINNAGKKE;
		}

		public CKADCHIKOJO()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
		{
			OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
			if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
			{
				MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
				MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MNDCFGJJNOG(MLJAAIOBKGA));
				MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
			}
		}

		public KLILMCMMMCB MNDCFGJJNOG(EEOOCJKKFLF MLJAAIOBKGA)
		{
			return new KLILMCMMMCB
			{
				NJKOCBDBFND = NJKOCBDBFND,
				AJBPNDKPANL = AJBPNDKPANL,
				DNKINNAGKKE = DNKINNAGKKE
			};
		}

		public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
		{
			NJKOCBDBFND = default;
			AJBPNDKPANL = default;
			DNKINNAGKKE = 0;
		}

		public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<KLILMCMMMCB>(ICHKEFEMKFB), MLJAAIOBKGA);
		}
	}

	public struct KLILMCMMMCB
	{
		public Unique NJKOCBDBFND;

		public Unique AJBPNDKPANL;

		public int DNKINNAGKKE;
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public Dictionary<PFFAKNLBFMI, List<CKADCHIKOJO>> CGAHMOFOIIJ = new Dictionary<PFFAKNLBFMI, List<CKADCHIKOJO>>();

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public MDFDCGPNENJ DCKBEBGACJN;

	private Dictionary<uint, (int, int)> ODKFKOIMHFP = new Dictionary<uint, (int, int)>();

	[CompilerGenerated]
	private Dictionary<uint, int> NNHLMGAIPAC__BackingField = new Dictionary<uint, int>();

	[CompilerGenerated]
	private int CPHPJMLAPDI__BackingField;

	public IReadOnlyDictionary<uint, (int, int)> FAONGKIPFAM => ODKFKOIMHFP;

	public Dictionary<uint, int> MACBJBKJFAG
	{
		[CompilerGenerated]
		get
		{
			return NNHLMGAIPAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNHLMGAIPAC__BackingField = value;
		}
	}

	public int DJDIPFNHGFK
	{
		[CompilerGenerated]
		get
		{
			return CPHPJMLAPDI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPHPJMLAPDI__BackingField = value;
		}
	}

	public void NAPGPGMGGFK(uint JDIOPLGDMBD)
	{
		MACBJBKJFAG.Remove(JDIOPLGDMBD);
		OMEGHCDMNFH();
	}

	public override void GCOIBHGFMOC()
	{
		if (CGAHMOFOIIJ != null)
		{
			CGAHMOFOIIJ.Clear();
			CGAHMOFOIIJ = null;
		}
		base.GCOIBHGFMOC();
	}

	public void JENNDNGJJOJ(uint JDIOPLGDMBD, int OINIDFODMEF, int JGHFMFGANDP)
	{
		ODKFKOIMHFP.set_Item(JDIOPLGDMBD, (OINIDFODMEF, JGHFMFGANDP));
	}

	private void OMEGHCDMNFH()
	{
		DJDIPFNHGFK = 0;
		foreach (KeyValuePair<uint, int> item in MACBJBKJFAG)
		{
			DJDIPFNHGFK |= item.Value;
		}
	}

	public new void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, FCFCOHBMOJA(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public EFCKOJDJHJK FCFCOHBMOJA(EEOOCJKKFLF MLJAAIOBKGA)
	{
		EFCKOJDJHJK result = new EFCKOJDJHJK
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			CGAHMOFOIIJ = MLJAAIOBKGA.LCFLIKEAFNJ(CGAHMOFOIIJ)
		};
		if (CGAHMOFOIIJ != null)
		{
			foreach (KeyValuePair<PFFAKNLBFMI, List<CKADCHIKOJO>> item in CGAHMOFOIIJ)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		result.DCKBEBGACJN = MLJAAIOBKGA.DCNPFJFDNCK(DCKBEBGACJN);
		result.ODKFKOIMHFP = MLJAAIOBKGA.LCFLIKEAFNJ(ODKFKOIMHFP);
		result.MACBJBKJFAG = MLJAAIOBKGA.LCFLIKEAFNJ(MACBJBKJFAG);
		result.DJDIPFNHGFK = DJDIPFNHGFK;
		return result;
	}

	public void CFAGEAGKLIM(PFFAKNLBFMI PAOHFLALJNF, int IMBDBDFDNLH, Unique JNCIMFFNFFI, Unique BMIODOCHPJF)
	{
		if (!CGAHMOFOIIJ.TryGetValue(PAOHFLALJNF, out var value))
		{
			value = new List<CKADCHIKOJO>();
			CGAHMOFOIIJ.Add(PAOHFLALJNF, value);
		}
		for (int i = 0; i < value.Count; i++)
		{
			CKADCHIKOJO cKADCHIKOJO = value.get_Item(i);
			if (Unique.DPCKPIFHMEG(cKADCHIKOJO.NJKOCBDBFND, JNCIMFFNFFI) && Unique.DPCKPIFHMEG(cKADCHIKOJO.AJBPNDKPANL, BMIODOCHPJF))
			{
				cKADCHIKOJO.DNKINNAGKKE = IMBDBDFDNLH;
				value.RemoveAt(i);
				value.Add(cKADCHIKOJO);
				return;
			}
		}
		value.Add(new CKADCHIKOJO
		{
			NJKOCBDBFND = JNCIMFFNFFI,
			AJBPNDKPANL = BMIODOCHPJF,
			DNKINNAGKKE = IMBDBDFDNLH
		});
	}

	public bool IOGBNIOEJCE(int OINIDFODMEF, out int IMBDBDFDNLH)
	{
		foreach (KeyValuePair<uint, (int, int)> item in ODKFKOIMHFP)
		{
			if (item.Value.Item1 == OINIDFODMEF)
			{
				IMBDBDFDNLH = item.Value.Item2;
				return true;
			}
		}
		IMBDBDFDNLH = 0;
		return false;
	}

	public void JELJBHAADAA(Unique JNCIMFFNFFI, Unique BMIODOCHPJF, fix64 IMBDBDFDNLH, int FEEFMPNHIOM)
	{
		if (DCKBEBGACJN == null)
		{
			DCKBEBGACJN = new MDFDCGPNENJ
			{
				NJKOCBDBFND = JNCIMFFNFFI,
				AJBPNDKPANL = BMIODOCHPJF
			};
		}
		DCKBEBGACJN.CFAGEAGKLIM(IMBDBDFDNLH, FEEFMPNHIOM);
	}

	protected void KDDHKNKGMEJ(in EFCKOJDJHJK HGGGLNMNCIA, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in HGGGLNMNCIA.NDLNINNCHLP, MLJAAIOBKGA);
		Dictionary<PFFAKNLBFMI, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<PFFAKNLBFMI, OGLGGHCHOLG>, PFFAKNLBFMI, OGLGGHCHOLG>(HGGGLNMNCIA.CGAHMOFOIIJ, DNHLBKCLKLM: true);
		Dictionary<PFFAKNLBFMI, List<CKADCHIKOJO>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<PFFAKNLBFMI, List<CKADCHIKOJO>>();
			foreach (KeyValuePair<PFFAKNLBFMI, OGLGGHCHOLG> item in dictionary)
			{
				List<CKADCHIKOJO> value = MLJAAIOBKGA.HMAHCAJJIFG<List<CKADCHIKOJO>, CKADCHIKOJO>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		CGAHMOFOIIJ = dictionary2;
		DCKBEBGACJN = MLJAAIOBKGA.DIIELFEDCEA<MDFDCGPNENJ>(HGGGLNMNCIA.DCKBEBGACJN);
		Dictionary<uint, (int, int)> oDKFKOIMHFP = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, (int, int)>, uint, (int, int)>(HGGGLNMNCIA.ODKFKOIMHFP);
		ODKFKOIMHFP = oDKFKOIMHFP;
		Dictionary<uint, int> iMBDBDFDNLH = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, int>, uint, int>(HGGGLNMNCIA.MACBJBKJFAG);
		MACBJBKJFAG = iMBDBDFDNLH;
		DJDIPFNHGFK = HGGGLNMNCIA.DJDIPFNHGFK;
	}

	public override void Clear()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public new void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<EFCKOJDJHJK>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void OBADNMNDLLH(uint JDIOPLGDMBD, int KAABCJHOAGA)
	{
		MACBJBKJFAG.set_Item(JDIOPLGDMBD, KAABCJHOAGA);
		OMEGHCDMNFH();
	}

	public void PGALHJEJNEH()
	{
		DCKBEBGACJN?.NIJCKENBIHJ();
	}

	public void GKGCMEKGGCC(uint JDIOPLGDMBD)
	{
		ODKFKOIMHFP.Remove(JDIOPLGDMBD);
	}

	public new void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<PFFAKNLBFMI, List<CKADCHIKOJO>>, PFFAKNLBFMI, List<CKADCHIKOJO>>(CGAHMOFOIIJ);
		CGAHMOFOIIJ = null;
		HNHBCCDGDDP.OHBIFCKAMBO(DCKBEBGACJN);
		DCKBEBGACJN = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, (int, int)>, uint, (int, int)>(ODKFKOIMHFP);
		ODKFKOIMHFP = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, int>, uint, int>(MACBJBKJFAG);
		MACBJBKJFAG = null;
		DJDIPFNHGFK = 0;
	}

	public bool EGMONDFKPPA(PFFAKNLBFMI PAOHFLALJNF, out int IMBDBDFDNLH, Unique JNCIMFFNFFI, Unique BMIODOCHPJF)
	{
		if (CGAHMOFOIIJ.TryGetValue(PAOHFLALJNF, out var value) && value.Count > 0)
		{
			IMBDBDFDNLH = value.get_Item(value.Count - 1).DNKINNAGKKE;
			if (!JNCIMFFNFFI.KHNDLPPBBCE() || !BMIODOCHPJF.KHNDLPPBBCE())
			{
				foreach (CKADCHIKOJO item in value)
				{
					if ((JNCIMFFNFFI.KHNDLPPBBCE() || Unique.DPCKPIFHMEG(item.NJKOCBDBFND, JNCIMFFNFFI)) && (BMIODOCHPJF.KHNDLPPBBCE() || Unique.DPCKPIFHMEG(item.AJBPNDKPANL, BMIODOCHPJF)))
					{
						IMBDBDFDNLH = item.DNKINNAGKKE;
						break;
					}
				}
			}
			return true;
		}
		IMBDBDFDNLH = 0;
		return false;
	}
}
