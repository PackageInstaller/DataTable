using System.Collections.Generic;
using GF2.Battle.Meta;

internal class FINEIAALFJP : LAJBEAPJFHK, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private JHIPCCLDIPC MLIILGAIONG;

	private CGDNCFOLPIG ODHJFALBOFL;

	public override void OKJMCMBCJAJ()
	{
		if (ODHJFALBOFL == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("OTS14Black_SpecificPassive: OriginalAbilityMould is null, cannot execute specific passive logic.");
			return;
		}
		int[] array = ODHJFALBOFL.OHJJNCNJCCN.AJEBCHOEHBH.MNHHCPFKNBN.LGKILPIOPDA;
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		MLIILGAIONG.IDHPIPJFOED.DAMHPINAPCF(list, MLIILGAIONG.APKALADMIMI.PLPMIMIMGCB, ODHJFALBOFL.PNLNNEAOHFK);
		int num = 0;
		if (list.Count == 0)
		{
			num = array[array.Length - 1];
			MLIILGAIONG.AGPDMHOLDNP.DNBJPLEPPKH(ODHJFALBOFL, num);
		}
		else
		{
			(bool, JFCAJFNPLGF?) tuple = FDLEHECFAHM(list);
			if (tuple.Item1)
			{
				num = array[array.Length - 1];
				MLIILGAIONG.AGPDMHOLDNP.DNBJPLEPPKH(ODHJFALBOFL, num);
			}
			else if (tuple.Item2.HasValue)
			{
				num = array[(int)tuple.Item2.Value];
				MLIILGAIONG.AGPDMHOLDNP.DNBJPLEPPKH(ODHJFALBOFL, num);
			}
		}
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
		if (MLIILGAIONG.NGKGFIJBBBO.EDFGEAHLHIH && num > 0)
		{
			MIJJCEHIALP mIJJCEHIALP = MLIILGAIONG.NGKGFIJBBBO.KDNFMLGBEHE<MIJJCEHIALP>();
			mIJJCEHIALP.IEBJBCIMBDM = ODHJFALBOFL.PNLNNEAOHFK;
			mIJJCEHIALP.JBIKOJNGKIP = 4u;
			mIJJCEHIALP.MCGAGLHLLPG = (uint)num;
			MLIILGAIONG.NGKGFIJBBBO.JKDPAJJLLPG(mIJJCEHIALP);
		}
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<DMAEPHLJLBD>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public (bool isTie, JFCAJFNPLGF? element) FDLEHECFAHM(List<KPMGCBPIFBH> KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null || KGNMBIOBCLO.Count == 0)
		{
			return (isTie: false, element: null);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num = KGNMBIOBCLO.Count - 1; num >= 0; num--)
		{
			KPMGCBPIFBH kPMGCBPIFBH = KGNMBIOBCLO.get_Item(num);
			if (kPMGCBPIFBH.OCKGAKBIJOF<JHPMCBGCEDG>() && !Unique.DPCKPIFHMEG(kPMGCBPIFBH.LHDLJFHBFHA, ODHJFALBOFL.PNLNNEAOHFK) && kPMGCBPIFBH.CIDMEPDFGNC(out FHBPEFPEOCN AAKDAINNPBB))
			{
				int key = AAKDAINNPBB.JNIHMKFOJPA.EONOOGNOELK;
				if (dictionary.ContainsKey(key))
				{
					dictionary.get_Item(key)++;
				}
				else
				{
					dictionary.set_Item(key, 1);
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return (isTie: false, element: null);
		}
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > num2)
			{
				num2 = item.Value;
				num3 = item.Key;
			}
		}
		int num4 = 0;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value == num2)
			{
				num4++;
			}
			if (num4 > 1)
			{
				break;
			}
		}
		JFCAJFNPLGF value = (JFCAJFNPLGF)num3;
		if (num4 > 1)
		{
			return (isTie: true, element: value);
		}
		return (isTie: false, element: value);
	}

	public DMAEPHLJLBD BEGOJBDLJOJ(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new DMAEPHLJLBD
		{
			NDLNINNCHLP = KAMOCFMODNP(MLJAAIOBKGA),
			MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG),
			ODHJFALBOFL = MLJAAIOBKGA.DCNPFJFDNCK(ODHJFALBOFL)
		};
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.OHBIFCKAMBO(MLIILGAIONG);
		MLIILGAIONG = null;
		HNHBCCDGDDP.OHBIFCKAMBO(ODHJFALBOFL);
		ODHJFALBOFL = null;
	}

	public void LPGHBBNLIFA(JHIPCCLDIPC MEJAOOLKOLC, CGDNCFOLPIG IJIPEKCFENJ)
	{
		MLIILGAIONG = MEJAOOLKOLC;
		ODHJFALBOFL = IJIPEKCFENJ;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BEGOJBDLJOJ(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected void KDDHKNKGMEJ(in DMAEPHLJLBD AEHKJKGEBHA, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in AEHKJKGEBHA.NDLNINNCHLP, MLJAAIOBKGA);
		MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(AEHKJKGEBHA.MLIILGAIONG);
		ODHJFALBOFL = MLJAAIOBKGA.DIIELFEDCEA<CGDNCFOLPIG>(AEHKJKGEBHA.ODHJFALBOFL);
	}
}
