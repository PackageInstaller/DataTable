using System.Collections.Generic;
using Google.Protobuf.Collections;

public class NECLDEHMCNH : PFBMJGNNMAN
{
	private Dictionary<int, FBIBNLIJJMG> ELPCHDDGFPI = new Dictionary<int, FBIBNLIJJMG>(100);

	private Dictionary<ulong, (int, uint)> CGADEKHMMPC = new Dictionary<ulong, (int, uint)>();

	private void CNEEFAEFDAN(FOBLDKDDFDH APOCEFEPLFD)
	{
		ulong key = FBIBNLIJJMG.FJBMEHKALKE(APOCEFEPLFD);
		int num = APOCEFEPLFD.MLHNGINNNPC();
		if (!CGADEKHMMPC.ContainsKey(key))
		{
			CGADEKHMMPC.Add(key, (num, APOCEFEPLFD.DOIGOCDGIPI));
		}
		FBIBNLIJJMG value = null;
		if (!ELPCHDDGFPI.TryGetValue(num, out value))
		{
			value = new FBIBNLIJJMG(num);
			ELPCHDDGFPI.Add(num, value);
		}
		value.COLDJCAAFOG(APOCEFEPLFD);
	}

	public override void NICOKPIEMHN()
	{
		ELPCHDDGFPI.Clear();
		CGADEKHMMPC.Clear();
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void FDIGGIPPIEE(FOBLDKDDFDH APOCEFEPLFD)
	{
		CNEEFAEFDAN(APOCEFEPLFD);
	}

	private void HKNCIMEAFFJ(ulong IHCHOJFOAAJ)
	{
		if (CGADEKHMMPC.TryGetValue(IHCHOJFOAAJ, out var value) && ELPCHDDGFPI.TryGetValue(value.Item1, out var value2))
		{
			value2.BPHECINOEEH(IHCHOJFOAAJ, value.Item2);
		}
	}

	public void PLCACGLMFEA(AAOGAKBJMDP PKLKEAKBAFM)
	{
		if (PKLKEAKBAFM == null)
		{
			return;
		}
		MapField<ulong, CCPFEBAFIBB> mapField = PKLKEAKBAFM.ILPHFBAEMLG;
		if (mapField != null)
		{
			foreach (KeyValuePair<ulong, CCPFEBAFIBB> item in mapField)
			{
				CCPFEBAFIBB value = item.Value;
				if (value.ODCFGINCCNG != null)
				{
					CNEEFAEFDAN(new FOBLDKDDFDH(value.ODCFGINCCNG));
				}
			}
		}
		MapField<uint, uint> mapField2 = PKLKEAKBAFM.AINLKIFCIBG;
		if (mapField2 == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item2 in mapField2)
		{
			uint key = item2.Key;
			uint value2 = item2.Value;
			CNEEFAEFDAN(new FOBLDKDDFDH(key, value2));
		}
	}

	public uint CHDFDGDMIHC(int PAPJDGEPNMB, uint KOKKEMABOMA)
	{
		if (!ELPCHDDGFPI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return 0u;
		}
		return value.LNACOANGAAM(KOKKEMABOMA);
	}

	public void OMNELOGIFDJ(AAOGAKBJMDP.BHHMOKJPJHJ.HGHLOGIMDBJ GEODHFDHEPJ)
	{
		for (int i = 0; i < GEODHFDHEPJ.LIHJJMOOKNP.Count; i++)
		{
			switch (GEODHFDHEPJ.LIHJJMOOKNP[i].OCBKOKIHDOB)
			{
			case AAOGAKBJMDP.BHHMOKJPJHJ.CFLJGHODOKH.PFFCIHDEPIO.Entities:
			{
				FOBLDKDDFDH aPOCEFEPLFD2 = new FOBLDKDDFDH(GEODHFDHEPJ.LIHJJMOOKNP[i].ILPHFBAEMLG.ODCFGINCCNG);
				FDIGGIPPIEE(aPOCEFEPLFD2);
				break;
			}
			case AAOGAKBJMDP.BHHMOKJPJHJ.CFLJGHODOKH.PFFCIHDEPIO.Others:
			{
				CKNBAEMJBAB cKNBAEMJBAB = GEODHFDHEPJ.LIHJJMOOKNP[i].AINLKIFCIBG;
				FOBLDKDDFDH aPOCEFEPLFD = new FOBLDKDDFDH(cKNBAEMJBAB.BJHIGAPDGBP, cKNBAEMJBAB.DLNMMODBIIJ);
				FDIGGIPPIEE(aPOCEFEPLFD);
				break;
			}
			case AAOGAKBJMDP.BHHMOKJPJHJ.CFLJGHODOKH.PFFCIHDEPIO.ItemDelete:
				HKNCIMEAFFJ(GEODHFDHEPJ.LIHJJMOOKNP[i].NPIIMFMKJEI);
				break;
			case AAOGAKBJMDP.BHHMOKJPJHJ.CFLJGHODOKH.PFFCIHDEPIO.EntityDelete:
				HKNCIMEAFFJ(GEODHFDHEPJ.LIHJJMOOKNP[i].BDELDDKBMBH);
				break;
			}
		}
	}

	public uint CHDFDGDMIHC(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null)
		{
			if (!ELPCHDDGFPI.TryGetValue(dataById.NLCEOGLCJCH, out var value))
			{
				return 0u;
			}
			return value.LNACOANGAAM(KOKKEMABOMA);
		}
		return 0u;
	}

	public override void FLEEKHBILKG()
	{
	}
}
