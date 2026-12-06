using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class LKCFAGKIFLK
{
	private const string AHKIKHCBNIF = "_ObstacleRoot";

	private const float IBAJOEACOIO = 0.011f;

	private int PLLDFKEDINB;

	private Dictionary<int, JAINFMOJEAI> GMFNKANBHMM = new Dictionary<int, JAINFMOJEAI>();

	private Dictionary<int, JAINFMOJEAI> CPLHDLFLLIN = new Dictionary<int, JAINFMOJEAI>();

	private HashSet<int> JCCPDDDBMEM = new HashSet<int>();

	public LKCFAGKIFLK(int PLLDFKEDINB)
	{
		this.PLLDFKEDINB = PLLDFKEDINB;
	}

	public void POPFAGIGNKP(int JDIHPACIEEP)
	{
		JCCPDDDBMEM.Add(JDIHPACIEEP);
	}

	public void AFPFFJBFNPA(GameObject PEGPLBMCIFG)
	{
		GameObject gameObject = PEGPLBMCIFG.transform.Find("_ObstacleRoot").gameObject;
		if (gameObject == null)
		{
			return;
		}
		CoverObjectCtrl[] componentsInChildren = gameObject.GetComponentsInChildren<CoverObjectCtrl>(includeInactive: true);
		if (componentsInChildren == null)
		{
			return;
		}
		foreach (CoverObjectCtrl coverObjectCtrl in componentsInChildren)
		{
			if (coverObjectCtrl.LogicArtConnectID == 0)
			{
				ICGIBJMKKJL.JDBICMFCDPD("CoverObjectCtrl.LogicArtConnectID Is Zero !!");
				continue;
			}
			Vector3 position = coverObjectCtrl.transform.position;
			int num = (int)OEOECJDKKGM.IDBAFFJDILL(fix64.MEKONCAOKFG(position.x - 0.011f), fix64.MEKONCAOKFG(position.z));
			int num2 = (int)OEOECJDKKGM.IDBAFFJDILL(fix64.MEKONCAOKFG(position.x + 0.011f), fix64.MEKONCAOKFG(position.z));
			int num3 = (int)OEOECJDKKGM.IDBAFFJDILL(fix64.MEKONCAOKFG(position.x), fix64.MEKONCAOKFG(position.z + 0.011f));
			int num4 = (int)OEOECJDKKGM.IDBAFFJDILL(fix64.MEKONCAOKFG(position.x), fix64.MEKONCAOKFG(position.z - 0.011f));
			if (num == num2 && num3 == num4)
			{
				LGCMGJCHCBI(num, coverObjectCtrl);
			}
			else if (num != num2)
			{
				LGCMGJCHCBI(num, coverObjectCtrl);
				LGCMGJCHCBI(num2, coverObjectCtrl);
			}
			else if (num3 != num4)
			{
				LGCMGJCHCBI(num3, coverObjectCtrl);
				LGCMGJCHCBI(num4, coverObjectCtrl);
			}
		}
	}

	private uint FLIHGMAKPJG(uint FODFCDFMHCG)
	{
		FODFCDFMHCG %= 1000;
		return FODFCDFMHCG + (uint)(PLLDFKEDINB * 1000);
	}

	public void HCJPPENHAEK(ref List<LadderArtCtrl> CHMFBNKLHPE)
	{
		if (CHMFBNKLHPE == null)
		{
			CHMFBNKLHPE = new List<LadderArtCtrl>();
		}
		else
		{
			CHMFBNKLHPE.Clear();
		}
	}

	public void HCJPPENHAEK(ref List<CoverArtCtrl> CHMFBNKLHPE)
	{
		if (CHMFBNKLHPE == null)
		{
			CHMFBNKLHPE = new List<CoverArtCtrl>();
		}
		else
		{
			CHMFBNKLHPE.Clear();
		}
		foreach (KeyValuePair<int, JAINFMOJEAI> item in CPLHDLFLLIN)
		{
			if (item.Value != null)
			{
				CoverArtCtrl coverArtCtrl = item.Value.NBHJGHCBMAG;
				if (!(null == coverArtCtrl))
				{
					CHMFBNKLHPE.Add(coverArtCtrl);
				}
			}
		}
	}

	public void OALEFBOGIDP(ref List<CoverObjectCtrl> CHMFBNKLHPE)
	{
		if (CHMFBNKLHPE == null)
		{
			CHMFBNKLHPE = new List<CoverObjectCtrl>();
		}
		else
		{
			CHMFBNKLHPE.Clear();
		}
		foreach (KeyValuePair<int, JAINFMOJEAI> item in CPLHDLFLLIN)
		{
			if (item.Value != null)
			{
				CoverObjectCtrl coverObjectCtrl = item.Value.INJNDJNFGHN;
				if (!(null == coverObjectCtrl))
				{
					CHMFBNKLHPE.Add(coverObjectCtrl);
				}
			}
		}
	}

	public void DBIHNGHNJPE(int FGCNAAFEHPA)
	{
		BJMODDBAKLN(FGCNAAFEHPA).DKJHOHFBDMA();
	}

	public void NIJCKENBIHJ()
	{
		GMFNKANBHMM?.Clear();
		CPLHDLFLLIN?.Clear();
	}

	private JAINFMOJEAI BJMODDBAKLN(int JEGJKODFDBB)
	{
		JAINFMOJEAI value = null;
		if (!CPLHDLFLLIN.TryGetValue(JEGJKODFDBB, out value))
		{
			value = new JAINFMOJEAI();
			CPLHDLFLLIN.Add(JEGJKODFDBB, value);
		}
		return value;
	}

	public bool HFGANNAJIOJ(int DFPDKBMDPAK)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void LGCMGJCHCBI(int ADGAEJOCILH, CoverObjectCtrl JJOIMMLEJEN)
	{
		if (!GMFNKANBHMM.ContainsKey(ADGAEJOCILH))
		{
			JJOIMMLEJEN.guid = FLIHGMAKPJG(JJOIMMLEJEN.guid);
			JAINFMOJEAI jAINFMOJEAI = BJMODDBAKLN(JJOIMMLEJEN.LogicArtConnectID);
			jAINFMOJEAI.HFAHGAILAEI(JJOIMMLEJEN);
			GMFNKANBHMM.Add(ADGAEJOCILH, jAINFMOJEAI);
		}
	}

	private void IDIDOFCOCFI(int FGCNAAFEHPA)
	{
		BJMODDBAKLN(FGCNAAFEHPA).IDIDOFCOCFI();
	}

	public void EPNKBJPLJNO()
	{
		foreach (KeyValuePair<int, JAINFMOJEAI> item in CPLHDLFLLIN)
		{
			JAINFMOJEAI value = item.Value;
			if (value != null && !(null == value.INJNDJNFGHN))
			{
				IDIDOFCOCFI(value.OCAFLKDHIBM);
			}
		}
		JCCPDDDBMEM.Clear();
	}

	public void BEAEMMBAHLF(CoverArtCtrl OGIELHGLLGN)
	{
		if (!(null == OGIELHGLLGN))
		{
			BJMODDBAKLN(OGIELHGLLGN.LogicArtConnectID).KFCDBHDEIIP(OGIELHGLLGN);
		}
	}
}
