using System.Collections.Generic;

public class OJOGENFEFEL : global::HLJOECNIPII<DCPDJODGIJD>
{
	public DCPDJODGIJD BAAKIMNKHCD(LNMKMFBBFIP OFBMALJJADC, GJIINNKMKIG JLPCINDJKMG)
	{
		DCPDJODGIJD dCPDJODGIJD = NOKCIPGLBOA.KIOMHMGBHLJ();
		dCPDJODGIJD.CICKLNEGFNH = new OLJEENOKEFD
		{
			PCFGNGICKMM = OFBMALJJADC,
			LBPJFICJPJO = JJEJBKMAGPH.None,
			ILPBKBJOJJO = (int)JLPCINDJKMG.IHCHOJFOAAJ,
			CBLHHMLLKCE = 0u
		};
		string[] array = JLPCINDJKMG.JJJJFNFNCAI.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 5)
		{
			dCPDJODGIJD.PMOOCKOEDPL = uint.Parse(array[0]);
			dCPDJODGIJD.DOJKALABIOL = dCPDJODGIJD.PMOOCKOEDPL;
			dCPDJODGIJD.FJBHLDKGPEO = uint.Parse(array[1]);
			dCPDJODGIJD.JBAADMBMJJE = int.Parse(array[2]);
			dCPDJODGIJD.KMNKMNIONNC = uint.Parse(array[3]);
			dCPDJODGIJD.JKCOINKIILJ = uint.Parse(array[4]);
			if (array.Length >= 6)
			{
				dCPDJODGIJD.KAGAPBMHEEC = bool.Parse(array[5]);
			}
			if (array.Length >= 7)
			{
				dCPDJODGIJD.LHDBHFGNLEJ = (HDDFCIKLGMI)int.Parse(array[6]);
			}
			dCPDJODGIJD.MMMFCHIGGKC = new List<uint>();
			dCPDJODGIJD.HIFDMFAAIOK = new Dictionary<uint, List<uint>>();
			dCPDJODGIJD.GHLIMAJPBNN = new Dictionary<uint, bool>();
			if (array.Length >= 8)
			{
				string[] array2 = array[7].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(FOLNGIKNDAM.LBPMBKDOPID);
					uint num = uint.Parse(array3[0]);
					dCPDJODGIJD.MMMFCHIGGKC.Add(num);
					if (array3.Length > 1)
					{
						string[] array4 = array3[1].Split(FOLNGIKNDAM.GLJPJKMCGDD);
						List<uint> list = new List<uint>();
						dCPDJODGIJD.HIFDMFAAIOK.Add(num, list);
						string[] array5 = array4;
						foreach (string s in array5)
						{
							list.Add(uint.Parse(s));
						}
					}
					if (!dCPDJODGIJD.GHLIMAJPBNN.ContainsKey(num))
					{
						if (array3.Length > 2 && bool.TryParse(array3[2], out var result))
						{
							dCPDJODGIJD.GHLIMAJPBNN.Add(uint.Parse(array3[0]), result);
						}
						else
						{
							dCPDJODGIJD.GHLIMAJPBNN.Add(uint.Parse(array3[0]), value: false);
						}
					}
				}
			}
			if (array.Length >= 9)
			{
				dCPDJODGIJD.GCHCBHBKPML = bool.Parse(array[8]);
			}
			dCPDJODGIJD.JMIADALHLEA = dCPDJODGIJD.KMNKMNIONNC;
			dCPDJODGIJD.CNLDHFJMBID = false;
		}
		dCPDJODGIJD.ILPBKBJOJJO = JLPCINDJKMG.IHCHOJFOAAJ;
		return dCPDJODGIJD;
	}
}
