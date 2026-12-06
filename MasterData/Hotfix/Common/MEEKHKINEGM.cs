public class MEEKHKINEGM : global::HLJOECNIPII<BGLAPOIPFIO>
{
	public BGLAPOIPFIO AEOCNEBEJBH(LNMKMFBBFIP OFBMALJJADC, GJIINNKMKIG JLPCINDJKMG)
	{
		BGLAPOIPFIO bGLAPOIPFIO = NOKCIPGLBOA.KIOMHMGBHLJ();
		bGLAPOIPFIO.CICKLNEGFNH = new OLJEENOKEFD
		{
			PCFGNGICKMM = OFBMALJJADC,
			LBPJFICJPJO = JJEJBKMAGPH.None,
			ILPBKBJOJJO = (int)JLPCINDJKMG.IHCHOJFOAAJ,
			CBLHHMLLKCE = 0u
		};
		string[] array = JLPCINDJKMG.FJOHFBDLKDH.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 8)
		{
			bGLAPOIPFIO.PMOOCKOEDPL = uint.Parse(array[0]);
			bGLAPOIPFIO.KMNKMNIONNC = uint.Parse(array[1]);
			bGLAPOIPFIO.FAIJHKGGILC = uint.Parse(array[2]);
			bGLAPOIPFIO.EEBDJABGIKP = uint.Parse(array[3]);
			bGLAPOIPFIO.KIGNHKAAOFE = uint.Parse(array[4]);
			bGLAPOIPFIO.EPMHCKALLEN = uint.Parse(array[5]);
			int.TryParse(array[6], out var result);
			bGLAPOIPFIO.BHCMJGBGEMG = (PMMEGACFICO)result;
			uint.TryParse(array[7], out var result2);
			bGLAPOIPFIO.CNBJIGCNCDL = (HLMAJGIONKJ)result2;
			if (array.Length >= 9)
			{
				if (uint.TryParse(array[8], out var result3))
				{
					bGLAPOIPFIO.HGHNBPAPJCF = (GOIOPNCBFHB)result3;
				}
				else
				{
					string[] array2 = array[8].Split(FOLNGIKNDAM.BMJKGGMKMKC);
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i].Length > 0)
						{
							string[] array3 = array2[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
							if (!bGLAPOIPFIO.AGFJNGBDOJH.Contains(uint.Parse(array3[0])))
							{
								bGLAPOIPFIO.AGFJNGBDOJH.Add(uint.Parse(array3[0]));
							}
						}
					}
					if (array.Length >= 10 && uint.TryParse(array[9], out var result4))
					{
						bGLAPOIPFIO.HGHNBPAPJCF = (GOIOPNCBFHB)result4;
					}
				}
			}
		}
		bGLAPOIPFIO.CNLDHFJMBID = false;
		DFEIFKEFNDM dataById = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(bGLAPOIPFIO.KMNKMNIONNC);
		bGLAPOIPFIO.HMHCOFKFNLO = dataById.HMHCOFKFNLO;
		bGLAPOIPFIO.ILPBKBJOJJO = JLPCINDJKMG.BJHIGAPDGBP;
		return bGLAPOIPFIO;
	}
}
