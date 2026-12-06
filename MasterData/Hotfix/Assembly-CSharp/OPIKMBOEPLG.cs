using System.Collections.Generic;
using UnityEngine;

public class OPIKMBOEPLG : PFBMJGNNMAN
{
	private class LNPELILMCJH
	{
		public uint BJHIGAPDGBP;

		public uint KHFEBILNCLD;

		public uint KNJIMLBEBCB;

		public List<NCNLJOAEJGK> LPKNPCOLKDJ = new List<NCNLJOAEJGK>(4);

		public bool GPLFFFCJLOP;

		public BDMBBEEBBJP FOGGPDJOKBP;

		public BDMBBEEBBJP KKGEHCPMFDC;

		private int OGJDMFOCMON;

		public void LICBMEGBGLP(uint OPKGGMEDAML, BDMBBEEBBJP LHNLBNABPBD)
		{
			if (OPKGGMEDAML == KHFEBILNCLD)
			{
				FOGGPDJOKBP = LHNLBNABPBD;
			}
			else if (OPKGGMEDAML == KNJIMLBEBCB)
			{
				KKGEHCPMFDC = LHNLBNABPBD;
			}
			if (FOGGPDJOKBP != null && KKGEHCPMFDC != null)
			{
				GPLFFFCJLOP = true;
			}
		}

		public bool FPFOAEMLBBI()
		{
			if (FOGGPDJOKBP == null || KKGEHCPMFDC == null)
			{
				return false;
			}
			return true;
		}

		public void FJCKNDEFDKB(bool IDJOLHPECMD)
		{
			if (IDJOLHPECMD)
			{
				if (OGJDMFOCMON == 0)
				{
					OGJDMFOCMON = DMAIBPDOCDD.HHDCINFCBBF.FPEFBOPOHJM(LPKNPCOLKDJ);
				}
			}
			else if (OGJDMFOCMON > 0)
			{
				DMAIBPDOCDD.HHDCINFCBBF.KDKFGNNBKAB(OGJDMFOCMON);
				OGJDMFOCMON = 0;
			}
		}
	}

	private class FOAEHEMIGAH
	{
		public int BJHIGAPDGBP;

		public NCNLJOAEJGK GKAJGGPDEPI;

		public NCNLJOAEJGK CIHOBLAFLGL;

		public HashSet<NCNLJOAEJGK> LNJFGMOKEAJ = new HashSet<NCNLJOAEJGK>();

		public FOAEHEMIGAH(NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB)
		{
			GKAJGGPDEPI = CONEILLICCH;
			CIHOBLAFLGL = JCECOLIPJCB;
			Vector2Int vector2Int = GKAJGGPDEPI.CJPDBBDPCNI();
			Vector2Int vector2Int2 = CIHOBLAFLGL.CJPDBBDPCNI() - vector2Int;
			int num = (int)vector2Int2.magnitude;
			for (int i = 0; i < num; i++)
			{
				Vector2Int vector2Int3 = vector2Int + vector2Int2 / num * i;
				LNJFGMOKEAJ.Add(DKJAJHIHMBN.CHOCBICLEMN(vector2Int3.x, vector2Int3.y));
			}
			BJHIGAPDGBP = DMAIBPDOCDD.HHDCINFCBBF.FPEFBOPOHJM(new List<NCNLJOAEJGK> { GKAJGGPDEPI, CIHOBLAFLGL });
		}
	}

	private HashSet<LNPELILMCJH> PEHHBBELALE = new HashSet<LNPELILMCJH>();

	private Dictionary<uint, HashSet<LNPELILMCJH>> ALDMKDBBMKI = new Dictionary<uint, HashSet<LNPELILMCJH>>();

	private HashSet<LNPELILMCJH> BMPEEOGNBIB = new HashSet<LNPELILMCJH>();

	private Dictionary<uint, uint> CIAEDOICNKE = new Dictionary<uint, uint>();

	private bool HHKJCHKPKIE;

	private bool LNPNHIBDOIO;

	private Dictionary<uint, HashSet<FOAEHEMIGAH>> JEALKJFJMMP = new Dictionary<uint, HashSet<FOAEHEMIGAH>>();

	private Dictionary<uint, HashSet<FOAEHEMIGAH>> CBIAOLCNPMP = new Dictionary<uint, HashSet<FOAEHEMIGAH>>();

	public override void FLEEKHBILKG()
	{
		MEIGKFFGNAO.FNMEPCGCPDE.BKLNOBHICGJ(MGFGOIPOKGN);
		MEIGKFFGNAO.FOGGPEIOMPL.BKLNOBHICGJ(POLNJAKCOFA);
	}

	public void JAHBCNGJPJO(uint IHCHOJFOAAJ)
	{
		GPCAEGICENP dataById = LKPKEOCIFAI.NKMCALOFOKL.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			LNPELILMCJH lNPELILMCJH = new LNPELILMCJH();
			lNPELILMCJH.BJHIGAPDGBP = IHCHOJFOAAJ;
			lNPELILMCJH.KHFEBILNCLD = dataById.GHBIBDOIHAO;
			PBFFPLLFAHH(lNPELILMCJH.KHFEBILNCLD, lNPELILMCJH);
			lNPELILMCJH.KNJIMLBEBCB = dataById.ENALMNJEDGJ;
			PBFFPLLFAHH(lNPELILMCJH.KNJIMLBEBCB, lNPELILMCJH);
			string[] array = dataById.EACKLAHCMFG.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 mJKKFAGFKPA = JNIDOOODLNM.MIMKBJLCCNP(array[i]);
				NCNLJOAEJGK item = DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH.HENIFNGPLIL(mJKKFAGFKPA);
				lNPELILMCJH.LPKNPCOLKDJ.Add(item);
			}
			lNPELILMCJH.FJCKNDEFDKB(IDJOLHPECMD: true);
			PEHHBBELALE.Add(lNPELILMCJH);
		}
	}

	private void JCPOHINGMPC(LNPELILMCJH HDJGHIGNODI)
	{
		List<NCNLJOAEJGK> lPKNPCOLKDJ = HDJGHIGNODI.LPKNPCOLKDJ;
		if (lPKNPCOLKDJ.Count < 2)
		{
			return;
		}
		for (int i = 1; i < lPKNPCOLKDJ.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = lPKNPCOLKDJ.get_Item(i - 1);
			NCNLJOAEJGK nCNLJOAEJGK2 = lPKNPCOLKDJ.get_Item(i);
			if (nCNLJOAEJGK.HMAFMFPMMAA == nCNLJOAEJGK2.HMAFMFPMMAA)
			{
				ALDFDBIHHHG(ref CBIAOLCNPMP, nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK, nCNLJOAEJGK2);
			}
			else if (nCNLJOAEJGK.PDJKLHDPGMC == nCNLJOAEJGK2.PDJKLHDPGMC)
			{
				ALDFDBIHHHG(ref JEALKJFJMMP, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK, nCNLJOAEJGK2);
			}
		}
	}

	public override void GHPCAEGMIMN()
	{
		uint num = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.IPJBPONNCHK();
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(num);
		if (dataById == null || dataById.FEEOBGDGIIM == null)
		{
			return;
		}
		foreach (uint item in dataById.FEEOBGDGIIM)
		{
			JAHBCNGJPJO(item);
		}
	}

	private void HPJDONGEHCI(List<NCNLJOAEJGK> FFPBBJJNDEM)
	{
		if (FFPBBJJNDEM.Count < 2)
		{
			return;
		}
		for (int i = 1; i < FFPBBJJNDEM.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = FFPBBJJNDEM.get_Item(i - 1);
			NCNLJOAEJGK nCNLJOAEJGK2 = FFPBBJJNDEM.get_Item(i);
			if (nCNLJOAEJGK.HMAFMFPMMAA == nCNLJOAEJGK2.HMAFMFPMMAA)
			{
				DJNOFMOLOGN(ref CBIAOLCNPMP, nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK, nCNLJOAEJGK2);
			}
			else if (nCNLJOAEJGK.PDJKLHDPGMC == nCNLJOAEJGK2.PDJKLHDPGMC)
			{
				DJNOFMOLOGN(ref JEALKJFJMMP, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK, nCNLJOAEJGK2);
			}
		}
	}

	private void PBFFPLLFAHH(uint OPKGGMEDAML, LNPELILMCJH HDJGHIGNODI)
	{
		if (!ALDMKDBBMKI.TryGetValue(OPKGGMEDAML, out var value))
		{
			value = new HashSet<LNPELILMCJH>();
			ALDMKDBBMKI.Add(OPKGGMEDAML, value);
		}
		value.Add(HDJGHIGNODI);
		BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.LJDOEGJAKGD.PNGAIIIJGDL(HJIGLKJHKBG.ICLOCKPAGAP.Interact, OPKGGMEDAML);
		if (bDMBBEEBBJP != null)
		{
			HDJGHIGNODI.LICBMEGBGLP(OPKGGMEDAML, bDMBBEEBBJP);
		}
	}

	private void DJNOFMOLOGN(ref Dictionary<uint, HashSet<FOAEHEMIGAH>> CMEGDKFJNDL, uint JFDBEBMJNEE, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB)
	{
		if (!CMEGDKFJNDL.TryGetValue(JFDBEBMJNEE, out var value))
		{
			return;
		}
		FOAEHEMIGAH fOAEHEMIGAH = null;
		foreach (FOAEHEMIGAH item in value)
		{
			if (item.GKAJGGPDEPI.GPNEDNDNELJ == CONEILLICCH.GPNEDNDNELJ && item.CIHOBLAFLGL.GPNEDNDNELJ == JCECOLIPJCB.GPNEDNDNELJ)
			{
				fOAEHEMIGAH = item;
				break;
			}
		}
		if (fOAEHEMIGAH == null)
		{
			return;
		}
		foreach (NCNLJOAEJGK item2 in fOAEHEMIGAH.LNJFGMOKEAJ)
		{
			if (!CIAEDOICNKE.ContainsKey(item2.GPNEDNDNELJ))
			{
				CIAEDOICNKE.set_Item(item2.GPNEDNDNELJ, 0u);
			}
			CIAEDOICNKE.get_Item(item2.GPNEDNDNELJ)++;
		}
		value.Remove(fOAEHEMIGAH);
		DMAIBPDOCDD.HHDCINFCBBF.KDKFGNNBKAB(fOAEHEMIGAH.BJHIGAPDGBP);
	}

	private void MGFGOIPOKGN(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.JOHAFKBDFPB.GDMIFPMBKHP != GDMIFPMBKHP.InteractiveObject)
		{
			return;
		}
		uint num = LHNLBNABPBD.JOHAFKBDFPB.GMBACJEEACH<KMEBJJCDDAN>().CAPFJNDIMAF;
		if (!ALDMKDBBMKI.TryGetValue(num, out var value))
		{
			return;
		}
		foreach (LNPELILMCJH item in value)
		{
			item.LICBMEGBGLP(num, LHNLBNABPBD);
		}
	}

	private void ALDFDBIHHHG(ref Dictionary<uint, HashSet<FOAEHEMIGAH>> CMEGDKFJNDL, uint JFDBEBMJNEE, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB)
	{
		if (!CMEGDKFJNDL.TryGetValue(JFDBEBMJNEE, out var value))
		{
			value = new HashSet<FOAEHEMIGAH>();
			CMEGDKFJNDL.Add(JFDBEBMJNEE, value);
		}
		foreach (FOAEHEMIGAH item in value)
		{
			if (item.GKAJGGPDEPI.GPNEDNDNELJ == CONEILLICCH.GPNEDNDNELJ && item.CIHOBLAFLGL.GPNEDNDNELJ == JCECOLIPJCB.GPNEDNDNELJ)
			{
				return;
			}
		}
		FOAEHEMIGAH fOAEHEMIGAH = new FOAEHEMIGAH(CONEILLICCH, JCECOLIPJCB);
		foreach (NCNLJOAEJGK item2 in fOAEHEMIGAH.LNJFGMOKEAJ)
		{
			if (!CIAEDOICNKE.ContainsKey(item2.GPNEDNDNELJ))
			{
				CIAEDOICNKE.set_Item(item2.GPNEDNDNELJ, 0u);
			}
			CIAEDOICNKE.get_Item(item2.GPNEDNDNELJ)++;
		}
		value.Add(fOAEHEMIGAH);
	}

	public override void NICOKPIEMHN()
	{
		MEIGKFFGNAO.FNMEPCGCPDE.MODICEEOPPK(MGFGOIPOKGN);
		MEIGKFFGNAO.FOGGPEIOMPL.MODICEEOPPK(POLNJAKCOFA);
		PEHHBBELALE.Clear();
		ALDMKDBBMKI.Clear();
		BMPEEOGNBIB.Clear();
		CIAEDOICNKE.Clear();
		foreach (HashSet<FOAEHEMIGAH> value in JEALKJFJMMP.Values)
		{
			foreach (FOAEHEMIGAH item in value)
			{
				DMAIBPDOCDD.HHDCINFCBBF.KDKFGNNBKAB(item.BJHIGAPDGBP);
			}
		}
		JEALKJFJMMP.Clear();
		foreach (HashSet<FOAEHEMIGAH> value2 in CBIAOLCNPMP.Values)
		{
			foreach (FOAEHEMIGAH item2 in value2)
			{
				DMAIBPDOCDD.HHDCINFCBBF.KDKFGNNBKAB(item2.BJHIGAPDGBP);
			}
		}
		CBIAOLCNPMP.Clear();
	}

	private void POLNJAKCOFA(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.JOHAFKBDFPB.GDMIFPMBKHP != GDMIFPMBKHP.InteractiveObject)
		{
			return;
		}
		uint num = LHNLBNABPBD.JOHAFKBDFPB.GMBACJEEACH<KMEBJJCDDAN>().CAPFJNDIMAF;
		if (!ALDMKDBBMKI.TryGetValue(num, out var value))
		{
			return;
		}
		foreach (LNPELILMCJH item in value)
		{
			item.LICBMEGBGLP(num, null);
		}
	}

	private List<NCNLJOAEJGK> AHIACCLBHCN(NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB)
	{
		Vector2Int vector2Int = CONEILLICCH.CJPDBBDPCNI();
		Vector2Int vector2Int2 = JCECOLIPJCB.CJPDBBDPCNI() - vector2Int;
		int num = (int)vector2Int2.magnitude;
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		for (int i = 0; i < num; i++)
		{
			Vector2Int vector2Int3 = vector2Int + vector2Int2 / num * i;
			list.Add(DKJAJHIHMBN.CHOCBICLEMN(vector2Int3.x, vector2Int3.y));
		}
		return list;
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (PEHHBBELALE.Count <= 0)
		{
			return;
		}
		foreach (LNPELILMCJH item in PEHHBBELALE)
		{
			if (item.GPLFFFCJLOP)
			{
				item.FJCKNDEFDKB(item.FPFOAEMLBBI());
			}
		}
	}
}
