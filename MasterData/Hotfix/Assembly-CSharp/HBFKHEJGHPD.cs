using System.Collections.Generic;
using UnityEngine;

public class HBFKHEJGHPD : PENCEDNKCJF
{
	private const int JKHMLMIAGKA = 21;

	private const int JDNJGHFGFNK = 40;

	private List<KHGAFIOKINN> NEMPLHONMDF = new List<KHGAFIOKINN>();

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void NIFGGDADFDP(int IHCHOJFOAAJ)
	{
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(IHCHOJFOAAJ);
		if (dataById == null || dataById.EECLMFDFDOC == null || dataById.EECLMFDFDOC.Count <= 0)
		{
			return;
		}
		NEMPLHONMDF.Clear();
		foreach (uint item2 in dataById.EECLMFDFDOC)
		{
			KBJFCBCHFOD dataById2 = LKPKEOCIFAI.OEHNCFAGEFN.GetDataById(item2, ignoreEmpty: true);
			if (dataById2 == null)
			{
				continue;
			}
			IJMALJNDOLO dataById3 = LKPKEOCIFAI.CEHDOFKDMMH.GetDataById(item2, ignoreEmpty: true);
			if (dataById3 == null)
			{
				continue;
			}
			IFPCCNPLCMG dataById4 = LKPKEOCIFAI.GLIGGOJOOMK.GetDataById(dataById3.FABOHEPPGNP);
			if (dataById4 != null)
			{
				if (dataById4.NLCEOGLCJCH != 21 && dataById4.NLCEOGLCJCH != 40)
				{
					DMAIBPDOCDD.IDGNLGOPFCO.EJMLGJGJEKE(dataById4.FAFGFMEBAIL, OLOEHHMJKBF.PoolStrategy_TimeRelease);
					continue;
				}
				KHGAFIOKINN item = new KHGAFIOKINN
				{
					LLKOLAIIBDB = Quaternion.Euler(new Vector3(0f, dataById2.MBBACMGANGM, 0f)),
					OPADFCOKLIM = JGPJCNIDCEF.OEJCFPNAIGH(dataById2.BMPKMJAHGJB),
					LOFOELMBDBM = $"deco_{item2}",
					BEDLNMOFOIA = dataById4.MKOAPFHOOAG,
					DFADCJIPDON = JGPJCNIDCEF.GFFNDMBPHFM(dataById4.NICAIOGDEIH),
					LEHHNMHJKJO = Vector3.one,
					OFDOEOHMLMF = (1 == dataById4.MFIKPKIGAHJ)
				};
				NEMPLHONMDF.Add(item);
			}
		}
		if (NEMPLHONMDF != null)
		{
			_ = NEMPLHONMDF.Count;
			_ = 0;
		}
	}

	public List<KHGAFIOKINN> EFBPHBPNPMH()
	{
		return NEMPLHONMDF;
	}

	public void PPCDKHGPKEP(int IHCHOJFOAAJ)
	{
		NIFGGDADFDP(IHCHOJFOAAJ);
	}
}
