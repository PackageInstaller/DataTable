using System.Collections.Generic;

public class GPGMEJFEHPA : global::HLJOECNIPII<NMOALJLADMG>
{
	private readonly SortedDictionary<uint, int> GPMFKNFGFNF = new SortedDictionary<uint, int>(global::PEONAGIPHCL<uint>.KFEPNBEHGIC);

	public NMOALJLADMG BABIHOCKGNJ(LNMKMFBBFIP OFBMALJJADC, GJIINNKMKIG JLPCINDJKMG)
	{
		NMOALJLADMG nMOALJLADMG = NOKCIPGLBOA.KIOMHMGBHLJ();
		nMOALJLADMG.CICKLNEGFNH = new OLJEENOKEFD
		{
			PCFGNGICKMM = OFBMALJJADC,
			LBPJFICJPJO = JJEJBKMAGPH.None,
			ILPBKBJOJJO = (int)JLPCINDJKMG.IHCHOJFOAAJ,
			CBLHHMLLKCE = 0u
		};
		nMOALJLADMG.AGHNAALGNHN = 1u;
		string[] array = JLPCINDJKMG.JJJJFNFNCAI.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 6)
		{
			nMOALJLADMG.PMOOCKOEDPL = uint.Parse(array[0]);
			nMOALJLADMG.KMNKMNIONNC = uint.Parse(array[1]);
			nMOALJLADMG.LFACCBKELPA = uint.Parse(array[2]);
			nMOALJLADMG.JBAADMBMJJE = int.Parse(array[3]);
			nMOALJLADMG.CDHNAILDNMG = uint.Parse(array[4]);
			nMOALJLADMG.AGHNAALGNHN = 1u;
			nMOALJLADMG.JMIADALHLEA = nMOALJLADMG.KMNKMNIONNC;
			nMOALJLADMG.ILPBKBJOJJO = JLPCINDJKMG.IHCHOJFOAAJ;
			nMOALJLADMG.CNLDHFJMBID = nMOALJLADMG.CDHNAILDNMG == 0;
			GPMFKNFGFNF.Clear();
			string[] array2 = array[5].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array3 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
					uint key = uint.Parse(array3[0]);
					if (!GPMFKNFGFNF.ContainsKey(key))
					{
						GPMFKNFGFNF.Add(key, int.Parse(array3[1]));
					}
				}
			}
			foreach (KeyValuePair<uint, int> item in GPMFKNFGFNF)
			{
				if (item.Value == 1)
				{
					nMOALJLADMG.AGFJNGBDOJH.Add(item.Key);
				}
				else if (item.Value == 2)
				{
					nMOALJLADMG.JGJEOPLGMCP.Add(item.Key);
				}
			}
		}
		return nMOALJLADMG;
	}

	public override void Clear()
	{
		GPMFKNFGFNF.Clear();
		base.Clear();
	}
}
