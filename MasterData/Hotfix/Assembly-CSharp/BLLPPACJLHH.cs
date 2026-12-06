using System.Collections.Generic;
using DarkSpace;
using GF2.FixedMath;
using UnityEngine;

public class BLLPPACJLHH : ALMIDPEKNDB
{
	private Dictionary<int, Dictionary<int, NMALJOGBDLG>> DHMGPAKPMBJ;

	public NCNLJOAEJGK NDANKCNOFPL;

	private DebugTestBigGrid CABGOIDDEAF;

	private HashSet<(fix64, fix64)> NJGILMBOJJJ;

	private bool GODLIJEHFFA;

	private float MCDAKDBJJPP = 6f;

	public DebugDzGridTools OHOBGIGFMNL;

	protected override void MHEEICBDOEE()
	{
		EFFABKBMHHL();
		CABGOIDDEAF = null;
	}

	private void LOCOHGLNBIM(Transform NMMILDIJDLE)
	{
		foreach (KeyValuePair<int, Dictionary<int, NMALJOGBDLG>> item in DHMGPAKPMBJ)
		{
			foreach (KeyValuePair<int, NMALJOGBDLG> item2 in item.Value)
			{
				item2.Value.GHIJLOBDMGE(this, NMMILDIJDLE);
			}
		}
	}

	public void IOEIALOFLKH()
	{
		NDANKCNOFPL = null;
		BACGNJEFFDB();
	}

	private void EFFABKBMHHL()
	{
		foreach (KeyValuePair<int, Dictionary<int, NMALJOGBDLG>> item in DHMGPAKPMBJ)
		{
			foreach (KeyValuePair<int, NMALJOGBDLG> item2 in item.Value)
			{
				item2.Value.BACGNJEFFDB();
			}
		}
	}

	private void EPHLPEGELFJ()
	{
		foreach (KeyValuePair<int, Dictionary<int, NMALJOGBDLG>> item in DHMGPAKPMBJ)
		{
			foreach (KeyValuePair<int, NMALJOGBDLG> item2 in item.Value)
			{
				item2.Value?.OOBMAFNFHCM();
			}
		}
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		CABGOIDDEAF = LLJMDMEOLKJ.GetComponent<DebugTestBigGrid>();
		LLJMDMEOLKJ.SetActive(value: true);
		LLJMDMEOLKJ.transform.parent = DarkGameRoot.Ins.DebugGridRoot.transform;
		CABGOIDDEAF.ANNJIIBNGBM(NDANKCNOFPL, OHOBGIGFMNL);
		CABGOIDDEAF.GMFAHCGMBKB(GODLIJEHFFA);
		if (CABGOIDDEAF.LMKEAPEJLDB(OHOBGIGFMNL))
		{
			LOCOHGLNBIM(LLJMDMEOLKJ.transform);
		}
		else
		{
			EFFABKBMHHL();
		}
	}

	public BLLPPACJLHH()
	{
		BEDLNMOFOIA = "Assets/ArtsResource/DarkSpace/prefab/DebugAssets/DzTestBigGrid.prefab";
	}

	public void GHIJLOBDMGE(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools OHOBGIGFMNL)
	{
		NDANKCNOFPL = JCMPGFFGENB;
		OEOECJDKKGM.OOMJHFMKNCA(JCMPGFFGENB.HMAFMFPMMAA, JCMPGFFGENB.PDJKLHDPGMC);
		if (NJGILMBOJJJ == null)
		{
			NJGILMBOJJJ = new HashSet<(fix64, fix64)>();
			if (DKJAJHIHMBN.NPNANFOCKBI(JCMPGFFGENB.HMAFMFPMMAA, JCMPGFFGENB.PDJKLHDPGMC, out var DLJDFEKGJJH))
			{
				LKLOCECGHBK[] fPNKNEHAJGN = DLJDFEKGJJH.FPNKNEHAJGN;
				if (fPNKNEHAJGN != null)
				{
					LKLOCECGHBK[] array = fPNKNEHAJGN;
					foreach (LKLOCECGHBK lKLOCECGHBK in array)
					{
						if (lKLOCECGHBK != null)
						{
							NJGILMBOJJJ.Add((fix64.MEKONCAOKFG(lKLOCECGHBK.GPLGLBOIBIG), fix64.MEKONCAOKFG(lKLOCECGHBK.DLLLFLIJCKG)));
						}
					}
				}
			}
		}
		if (DHMGPAKPMBJ == null)
		{
			DHMGPAKPMBJ = new Dictionary<int, Dictionary<int, NMALJOGBDLG>>();
			for (int j = 0; (float)j < MCDAKDBJJPP; j++)
			{
				Dictionary<int, NMALJOGBDLG> value = null;
				if (!DHMGPAKPMBJ.TryGetValue(j, out value))
				{
					value = new Dictionary<int, NMALJOGBDLG>();
					DHMGPAKPMBJ.Add(j, value);
				}
				for (int k = 0; (float)k < MCDAKDBJJPP; k++)
				{
					NMALJOGBDLG nMALJOGBDLG = new NMALJOGBDLG();
					nMALJOGBDLG.ANNJIIBNGBM(j, k);
					value.Add(k, nMALJOGBDLG);
				}
			}
		}
		this.OHOBGIGFMNL = OHOBGIGFMNL;
		GODLIJEHFFA = OHOBGIGFMNL.showGridText;
		CBBBACEDFIK();
	}

	public bool KKENLJEOCND(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		if (NJGILMBOJJJ == null)
		{
			return false;
		}
		return NJGILMBOJJJ.Contains((fix64.MEKONCAOKFG(MDLJCPCEJCM), fix64.MEKONCAOKFG(JNMGEKPDOCF)));
	}

	public void ANNJIIBNGBM()
	{
		if (!(null == CABGOIDDEAF))
		{
			CABGOIDDEAF.ANNJIIBNGBM(NDANKCNOFPL, OHOBGIGFMNL);
			CABGOIDDEAF.GMFAHCGMBKB(GODLIJEHFFA);
			if (CABGOIDDEAF.LMKEAPEJLDB(OHOBGIGFMNL))
			{
				EPHLPEGELFJ();
			}
		}
	}
}
