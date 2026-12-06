using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class EBNLCPEGKCN : Singleton<EBNLCPEGKCN>
{
	private List<GBCMAJFDKEH.DOMPOBKPHAB> GEACDNOGEDO;

	private MapField<int, List<GBCMAJFDKEH.DOMPOBKPHAB>> HPCNMKKJJPJ;

	public void HBBIPCBONKD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JNIGLKFDDHL dKMPBDOFJNA = new JNIGLKFDDHL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int CHDFDGDMIHC(uint KOKKEMABOMA)
	{
		foreach (GBCMAJFDKEH.DOMPOBKPHAB item in GEACDNOGEDO)
		{
			if (item.HFECNFHCGGM == KOKKEMABOMA)
			{
				return (int)item.LOIEMIPEFPI;
			}
		}
		return 0;
	}

	private void NHKLHLAGKNF(CBODFOLEIPG FJIJPJEHALB)
	{
		GEACDNOGEDO.Clear();
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.HJPKPEDKABM.AINLKIFCIBG)
		{
			GBCMAJFDKEH.DOMPOBKPHAB dOMPOBKPHAB = new GBCMAJFDKEH.DOMPOBKPHAB(item.Key, item.Value);
			GEACDNOGEDO.Add(dOMPOBKPHAB);
			if (HPCNMKKJJPJ.TryGetValue(dOMPOBKPHAB.HLBEMDFFEFE.NLCEOGLCJCH, out var value))
			{
				for (int num = value.Count - 1; num >= 0; num--)
				{
					if (value.get_Item(num).HFECNFHCGGM == item.Key)
					{
						value.Remove(value.get_Item(num));
						break;
					}
				}
				value.Add(dOMPOBKPHAB);
			}
			else
			{
				value = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
				value.Add(dOMPOBKPHAB);
				HPCNMKKJJPJ.Add(dOMPOBKPHAB.HLBEMDFFEFE.NLCEOGLCJCH, value);
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in FJIJPJEHALB.HOHEIBLEKPC.AINLKIFCIBG)
		{
			GBCMAJFDKEH.DOMPOBKPHAB dOMPOBKPHAB2 = new GBCMAJFDKEH.DOMPOBKPHAB(item2.Key, item2.Value);
			GEACDNOGEDO.Add(dOMPOBKPHAB2);
			if (HPCNMKKJJPJ.TryGetValue(dOMPOBKPHAB2.HLBEMDFFEFE.NLCEOGLCJCH, out var value2))
			{
				if (FJIJPJEHALB.HJPKPEDKABM.AINLKIFCIBG.Count > 0)
				{
					bool flag = false;
					for (int num2 = value2.Count - 1; num2 >= 0; num2--)
					{
						if (value2.get_Item(num2).HFECNFHCGGM == item2.Key)
						{
							flag = true;
							value2.get_Item(num2).LOIEMIPEFPI = value2.get_Item(num2).LOIEMIPEFPI + item2.Value;
							break;
						}
					}
					if (!flag)
					{
						value2.Add(dOMPOBKPHAB2);
					}
					continue;
				}
				for (int num3 = value2.Count - 1; num3 >= 0; num3--)
				{
					if (value2.get_Item(num3).HFECNFHCGGM == item2.Key)
					{
						value2.Remove(value2.get_Item(num3));
						break;
					}
				}
				value2.Add(dOMPOBKPHAB2);
			}
			else
			{
				value2 = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
				value2.Add(dOMPOBKPHAB2);
				HPCNMKKJJPJ.Add(dOMPOBKPHAB2.HLBEMDFFEFE.NLCEOGLCJCH, value2);
			}
		}
		Singleton<KOOODOBOGBA>.Instance.CMEKMJCLAOD();
	}

	private void DHCONKCLEPJ(JJEHJCCKDGE FJIJPJEHALB)
	{
		GBCMAJFDKEH.DOMPOBKPHAB dOMPOBKPHAB = new GBCMAJFDKEH.DOMPOBKPHAB(FJIJPJEHALB.BJHIGAPDGBP, FJIJPJEHALB.DLNMMODBIIJ);
		for (int num = GEACDNOGEDO.Count - 1; num >= 0; num--)
		{
			if (GEACDNOGEDO.get_Item(num).HFECNFHCGGM == FJIJPJEHALB.BJHIGAPDGBP)
			{
				GEACDNOGEDO.Remove(GEACDNOGEDO.get_Item(num));
				break;
			}
		}
		GEACDNOGEDO.Add(dOMPOBKPHAB);
		if (HPCNMKKJJPJ.TryGetValue(dOMPOBKPHAB.HLBEMDFFEFE.NLCEOGLCJCH, out var value))
		{
			for (int num2 = value.Count - 1; num2 >= 0; num2--)
			{
				if (value.get_Item(num2).HFECNFHCGGM == FJIJPJEHALB.BJHIGAPDGBP)
				{
					value.Remove(value.get_Item(num2));
					break;
				}
			}
			value.Add(dOMPOBKPHAB);
		}
		else
		{
			value = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
			value.Add(dOMPOBKPHAB);
			HPCNMKKJJPJ.Add(dOMPOBKPHAB.HLBEMDFFEFE.NLCEOGLCJCH, value);
		}
		Singleton<KOOODOBOGBA>.Instance.CMEKMJCLAOD();
	}

	public void LPGHBBNLIFA()
	{
		GEACDNOGEDO = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
		HPCNMKKJJPJ = new MapField<int, List<GBCMAJFDKEH.DOMPOBKPHAB>>();
		DNMBGNEOJPI();
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CBODFOLEIPG>(AFKDMDMGOAJ.MsgScDarkZoneStorage, NHKLHLAGKNF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JJEHJCCKDGE>(AFKDMDMGOAJ.MsgScDarkZoneUpdateOther, DHCONKCLEPJ);
	}

	public void HIEEPMPIBJD()
	{
		GEACDNOGEDO.Clear();
		HPCNMKKJJPJ.Clear();
	}

	public List<GBCMAJFDKEH.DOMPOBKPHAB> NPNGIBLKEKE(int PAPJDGEPNMB)
	{
		HPCNMKKJJPJ.TryGetValue(PAPJDGEPNMB, out var value);
		if (value == null)
		{
			return new List<GBCMAJFDKEH.DOMPOBKPHAB>();
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).LOIEMIPEFPI == 0)
			{
				value.Remove(value.get_Item(num));
			}
		}
		return value;
	}
}
