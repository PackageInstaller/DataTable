using System.Collections.Generic;

internal class BBPACJGPBJP : LDCPPIOFOHC, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private Dictionary<uint, List<uint>> GJKGCBFPHNO = new Dictionary<uint, List<uint>>();

	protected void KDDHKNKGMEJ(in CEEEJFEFFEH GHMOBEDMOEJ, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in GHMOBEDMOEJ.NDLNINNCHLP, MLJAAIOBKGA);
		Dictionary<uint, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, OGLGGHCHOLG>, uint, OGLGGHCHOLG>(GHMOBEDMOEJ.GJKGCBFPHNO, DNHLBKCLKLM: true);
		Dictionary<uint, List<uint>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<uint, List<uint>>();
			foreach (KeyValuePair<uint, OGLGGHCHOLG> item in dictionary)
			{
				List<uint> value = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		GJKGCBFPHNO = dictionary2;
	}

	public override bool AHCLBGEEGIP(uint DONIJOKCEHD)
	{
		return GJKGCBFPHNO.ContainsKey(DONIJOKCEHD);
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, List<uint>>, uint, List<uint>>(GJKGCBFPHNO);
		GJKGCBFPHNO = null;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, ELGKBMJPMCC(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CEEEJFEFFEH>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public CEEEJFEFFEH ELGKBMJPMCC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		CEEEJFEFFEH result = new CEEEJFEFFEH
		{
			NDLNINNCHLP = CKNFAGDBJOP(MLJAAIOBKGA),
			GJKGCBFPHNO = MLJAAIOBKGA.LCFLIKEAFNJ(GJKGCBFPHNO)
		};
		if (GJKGCBFPHNO != null)
		{
			foreach (KeyValuePair<uint, List<uint>> item in GJKGCBFPHNO)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		return result;
	}

	public override int BKOOEELFODE(KPMGCBPIFBH IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && IOJPEFJHEJM.CIDMEPDFGNC(out PBDEFIFFGPG AAKDAINNPBB2) && GJKGCBFPHNO.ContainsKey((uint)AAKDAINNPBB2.NIGNAOPNOIE) && GJKGCBFPHNO.get_Item((uint)AAKDAINNPBB2.NIGNAOPNOIE).Contains(AAKDAINNPBB.LCJGEJKPIFD.BJHIGAPDGBP))
		{
			return 1;
		}
		return 0;
	}

	public override void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC, DFMGILOAGGB DMLAAAJAFLL)
	{
		string[] array = DMLAAAJAFLL.FJOHFBDLKDH.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		string[] array2 = array[0].TrimStart('%').DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array3.Length >= 2)
			{
				uint key = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array3[0].BBIDCLOJABF());
				if (!GJKGCBFPHNO.ContainsKey(key))
				{
					GJKGCBFPHNO.Add(key, new List<uint> { OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array3[1].BBIDCLOJABF()) });
				}
				else
				{
					GJKGCBFPHNO.get_Item(key).Add(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array3[1].BBIDCLOJABF()));
				}
			}
		}
		BPHKPFLKGIE(array);
	}
}
