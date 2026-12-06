using System;
using System.Collections.Generic;
using System.Globalization;

public sealed class DPAADGFMMAK
{
	private struct LMCOHKLKDDO
	{
		public uint NKADKGAMLLJ;

		public NOIBENINIII EGPOKHLBGIN;

		public string GAOCGIAIMNH;
	}

	private const uint IDBAHPOJLIN = 1u;

	private const uint BFMHGKNJCID = 2u;

	private readonly GMFPCIJEOHH FODOONFEEJM;

	private readonly List<LMCOHKLKDDO> NKEGHGCDDLM = new List<LMCOHKLKDDO>(4);

	private bool LCECPIAMKOL;

	private bool OJNLLIDKJNH;

	public DPAADGFMMAK()
	{
		FODOONFEEJM = EFAKAIMMFHI;
	}

	public void KIBNJNEKEJB()
	{
		if (NKEGHGCDDLM.Count == 0)
		{
			return;
		}
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		for (int i = 0; i < NKEGHGCDDLM.Count; i++)
		{
			LMCOHKLKDDO lMCOHKLKDDO = NKEGHGCDDLM.get_Item(i);
			if (iNDCODIBHHM == null || !iNDCODIBHHM.GBLEOLOKFKF(lMCOHKLKDDO.NKADKGAMLLJ))
			{
				if (!IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide))
				{
				}
			}
			else
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
				MKAPPIHKIMP(lMCOHKLKDDO.NKADKGAMLLJ, lMCOHKLKDDO.EGPOKHLBGIN, lMCOHKLKDDO.GAOCGIAIMNH);
			}
		}
		NKEGHGCDDLM.Clear();
	}

	private static bool MGDMLAGADBO(uint NBLKKEKGAGC, NOIBENINIII DKCCIKDMMLJ, string HIJCLIPIHLO)
	{
		NCDCANOJEDJ dataById = LKPKEOCIFAI.HMOMKKCJIGI.GetDataById(NBLKKEKGAGC, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.NLCEOGLCJCH == 2)
		{
			return GOHEGFMCCOM(NBLKKEKGAGC, dataById.DDFILLABJKL, HIJCLIPIHLO);
		}
		if (dataById.NLCEOGLCJCH != 1)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			return false;
		}
		return GPIJIHNFMFL.JFIMLFHJNPJ(dataById.MBGEKKGKKLD, DKCCIKDMMLJ, "es_trigger id=" + NBLKKEKGAGC, HIJCLIPIHLO);
	}

	public void FGANEEPGKCJ(bool JGOKJJCEKEH)
	{
		OJNLLIDKJNH = JGOKJJCEKEH;
		if (!JGOKJJCEKEH)
		{
			NKEGHGCDDLM.Clear();
		}
	}

	private void EFAKAIMMFHI(in CFAJBBPKGDM KIEJJIILIIG)
	{
		if (KIEJJIILIIG.APDEAGJFCDI == HLLKLCIIBHM.Enter)
		{
			if (!OJNLLIDKJNH)
			{
				PJPHKOFAMML(KIEJJIILIIG.NKADKGAMLLJ, KIEJJIILIIG.EGPOKHLBGIN);
			}
			else
			{
				MKAPPIHKIMP(KIEJJIILIIG.NKADKGAMLLJ, KIEJJIILIIG.EGPOKHLBGIN);
			}
		}
	}

	internal bool MKAPPIHKIMP(uint NBLKKEKGAGC, NOIBENINIII DKCCIKDMMLJ)
	{
		return MKAPPIHKIMP(NBLKKEKGAGC, DKCCIKDMMLJ, JCFBEKBMEJI.DALEECININJ?.BEGEIBGHMGH(NBLKKEKGAGC));
	}

	public void CIEOCHGBBEO()
	{
		if (LCECPIAMKOL)
		{
			LCECPIAMKOL = false;
			NKEGHGCDDLM.Clear();
			INDCODIBHHM.CPBCCELOMJJ?.MODICEEOPPK(FODOONFEEJM);
		}
	}

	private void PJPHKOFAMML(uint NBLKKEKGAGC, NOIBENINIII DKCCIKDMMLJ)
	{
		for (int i = 0; i < NKEGHGCDDLM.Count; i++)
		{
			if (NKEGHGCDDLM.get_Item(i).NKADKGAMLLJ == NBLKKEKGAGC)
			{
				return;
			}
		}
		NKEGHGCDDLM.Add(new LMCOHKLKDDO
		{
			NKADKGAMLLJ = NBLKKEKGAGC,
			EGPOKHLBGIN = DKCCIKDMMLJ,
			GAOCGIAIMNH = JCFBEKBMEJI.DALEECININJ?.BEGEIBGHMGH(NBLKKEKGAGC)
		});
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
	}

	public void FLNDFHEAMNC()
	{
		if (!LCECPIAMKOL)
		{
			INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
			if (iNDCODIBHHM != null)
			{
				LCECPIAMKOL = iNDCODIBHHM.BKLNOBHICGJ(FODOONFEEJM);
			}
		}
	}

	internal bool MKAPPIHKIMP(uint NBLKKEKGAGC, NOIBENINIII DKCCIKDMMLJ, string HIJCLIPIHLO)
	{
		if (NBLKKEKGAGC == 0)
		{
			return false;
		}
		try
		{
			return MGDMLAGADBO(NBLKKEKGAGC, DKCCIKDMMLJ, HIJCLIPIHLO);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} trigger route failed id={1} err={2}", "[DarKovGuide]", NBLKKEKGAGC, arg));
			return false;
		}
	}

	private static bool GOHEGFMCCOM(uint NBLKKEKGAGC, string BLBAOLKJKLI, string HIJCLIPIHLO)
	{
		if (!uint.TryParse(BLBAOLKJKLI?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} trigger AVG param invalid id={1} param={2}", "[DarKovGuide]", NBLKKEKGAGC, BLBAOLKJKLI) + "(param 需填写单个非零 uint AVG ID)");
			return false;
		}
		FPMDKMGFNJP fPMDKMGFNJP = PMOPOAMOAHO.KKEFBKJAOGA<FPMDKMGFNJP>();
		if (fPMDKMGFNJP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} trigger AVG system unavailable id={1} param={2}", "[DarKovGuide]", NBLKKEKGAGC, BLBAOLKJKLI));
			return false;
		}
		fPMDKMGFNJP.NFKAKDEFIBM(result, HIJCLIPIHLO);
		return true;
	}
}
