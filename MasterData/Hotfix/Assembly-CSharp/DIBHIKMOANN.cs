using System.Collections.Generic;
using System.Linq;

public class DIBHIKMOANN
{
	public uint BJHIGAPDGBP;

	public uint BAKHEJABFIH;

	public uint CLDHHCLOACJ;

	public List<uint> PNOFHCOEBPP = new List<uint>();

	public string MOLMKCBPIAH;

	public uint CBLHHMLLKCE;

	public string OCLJNEHJJDN;

	public string BNOPGDJMHKF;

	public string PMKPIBAPPDK;

	public List<string> FBDIOMIKCJN;

	public uint HODFFJBJHIN;

	public uint GALOLIBPMNF;

	public uint HKKAEOOHDDH;

	public bool CJDBGAAANPA;

	public uint IILPPJKCLIO;

	public bool FGNBELOMJEB;

	public bool IDGJGFOCDPD;

	public DIBHIKMOANN(uint BDNIKEFBNLG, uint JJDBINEHHEK)
	{
		LKPKEOCIFAI.MHFBFDBOKCF.ForcePreLoadAll();
		foreach (FGJFHJBAGHM item in LKPKEOCIFAI.MHFBFDBOKCF.GetList())
		{
			if (item.NPHIFIMDPEA != BDNIKEFBNLG || item.JHFEPMJBNEB != JJDBINEHHEK)
			{
				continue;
			}
			BAKHEJABFIH = item.NPHIFIMDPEA;
			CLDHHCLOACJ = item.JCAOJJIFNPF;
			CBLHHMLLKCE = item.JHFEPMJBNEB;
			HODFFJBJHIN = item.OGCAPAPBEFE;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(item.NMINKOKIIGE);
			OCLJNEHJJDN = item.MGIIGGGIDGL;
			BNOPGDJMHKF = item.PLBODAIFKPH;
			PMKPIBAPPDK = item.GICKKGOEDPC;
			string[] array = item.MCECGOJNAPA.Split(',');
			BJHIGAPDGBP = item.IHCHOJFOAAJ;
			IILPPJKCLIO = item.IGMMJGIAPCA;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (uint.TryParse(array2[i], out var result))
				{
					PNOFHCOEBPP.Add(result);
				}
			}
			FBDIOMIKCJN = item.MBLGFAHCJKB.Split(',').ToList();
			string[] array3 = item.FLJLLILPOHI.Split(':');
			if (array3.Length == 2)
			{
				if (uint.TryParse(array3[0], out var result2))
				{
					GALOLIBPMNF = result2;
				}
				if (uint.TryParse(array3[1], out var result3))
				{
					HKKAEOOHDDH = result3;
				}
			}
			else
			{
				GALOLIBPMNF = 1610000u;
				HKKAEOOHDDH = 100u;
			}
		}
	}
}
