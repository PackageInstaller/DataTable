using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class MCKKOICHNAD
{
	private static readonly int EBCJNBAPGBF = 10;

	private readonly string FGGKDMJPHCI;

	public RepeatedField<uint> AMCFDINFLLL = new RepeatedField<uint>();

	public Transform AHDLPALCBHK;

	private List<IKHCOCMKLJO> CGOMMCIPEOO = new List<IKHCOCMKLJO>();

	public Transform GGFFAOOEBIO
	{
		get
		{
			if (AHDLPALCBHK == null)
			{
				AHDLPALCBHK = new GameObject(FGGKDMJPHCI).transform;
				AHDLPALCBHK.transform.position = new Vector3(2.1474836E+09f, 2.1474836E+09f, 2.1474836E+09f);
			}
			return AHDLPALCBHK;
		}
	}

	public void NFAHIIFNOLK(bool ECACABAAFDJ)
	{
		foreach (IKHCOCMKLJO item in CGOMMCIPEOO)
		{
			item.FJCKNDEFDKB(ECACABAAFDJ);
		}
	}

	public void CNNDFBJMMFH(DNKJAAMJPIM OCKNBKOCOBI, int COACHGFPJNP, bool BFANDOFGJBP = true, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, Action<GameObject> ODODIBLBEKF = null)
	{
		DLFGKDFEFJE(OCKNBKOCOBI, COACHGFPJNP, BFANDOFGJBP, JJKNCOLEFOO, ODODIBLBEKF);
	}

	public int GINKHNAMKNG(uint IHCHOJFOAAJ)
	{
		if (CGOMMCIPEOO.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < CGOMMCIPEOO.Count; i++)
		{
			if (CGOMMCIPEOO.get_Item(i).GHOANJEJADK == IHCHOJFOAAJ && CGOMMCIPEOO.get_Item(i).HKIAHPPIIPP)
			{
				return i;
			}
		}
		return -1;
	}

	private void DLFGKDFEFJE(DNKJAAMJPIM OCKNBKOCOBI, int COACHGFPJNP, bool BFANDOFGJBP, Action<PAKFDMOIIFN> JJKNCOLEFOO, Action<GameObject> ODODIBLBEKF)
	{
		if (OCKNBKOCOBI == null)
		{
			return;
		}
		bool oLNJLCGMCGL = Singleton<LOFJLNJOJHC>.Instance.ADHJDFPKIGK(OCKNBKOCOBI.OMPKIALFHKL);
		uint iHCHOJFOAAJ = OCKNBKOCOBI.OMPKIALFHKL;
		int num = NNOKJELELHD(iHCHOJFOAAJ);
		if (num >= 0)
		{
			IKHCOCMKLJO iKHCOCMKLJO = CGOMMCIPEOO.get_Item(num);
			if (!iKHCOCMKLJO.PKDGCLHIGJO(OCKNBKOCOBI))
			{
				if (iKHCOCMKLJO.HKIAHPPIIPP)
				{
					iKHCOCMKLJO.BGEOHDGJPOC();
				}
				else
				{
					iKHCOCMKLJO.HBDBPEHOLAP = true;
				}
				NAFFEFNHLIC(iKHCOCMKLJO);
				num = -1;
			}
			else if (iKHCOCMKLJO.HKIAHPPIIPP)
			{
				JJKNCOLEFOO?.Invoke(iKHCOCMKLJO);
				iKHCOCMKLJO.OKDGDDLGOAH(oLNJLCGMCGL);
				ODODIBLBEKF?.Invoke(iKHCOCMKLJO.LLJMDMEOLKJ);
			}
			else
			{
				iKHCOCMKLJO.OKDGDDLGOAH(oLNJLCGMCGL);
				iKHCOCMKLJO.JBBIPFANPKH = JJKNCOLEFOO;
				iKHCOCMKLJO.ODODIBLBEKF = ODODIBLBEKF;
			}
		}
		if (num < 0)
		{
			IKHCOCMKLJO iKHCOCMKLJO2 = new IKHCOCMKLJO();
			iKHCOCMKLJO2.GGFFAOOEBIO = GGFFAOOEBIO;
			iKHCOCMKLJO2.PAPJDGEPNMB = CPEHLOJBOFN.DarkZoneTeamGun;
			iKHCOCMKLJO2.BFANDOFGJBP = BFANDOFGJBP;
			iKHCOCMKLJO2.JBBIPFANPKH = JJKNCOLEFOO;
			iKHCOCMKLJO2.ODODIBLBEKF = ODODIBLBEKF;
			iKHCOCMKLJO2.CONPNEBKIEA(OCKNBKOCOBI, COACHGFPJNP);
			iKHCOCMKLJO2.OKDGDDLGOAH(oLNJLCGMCGL);
			iKHCOCMKLJO2.JGHOMMNALCB = COACHGFPJNP;
			IBGGGPBMOGH(iKHCOCMKLJO2);
			iKHCOCMKLJO2.GHHMGPGKEBD();
			EHGCBIIMPEH();
		}
	}

	public MCKKOICHNAD(string FGGKDMJPHCI)
	{
		this.FGGKDMJPHCI = FGGKDMJPHCI;
	}

	public int NNOKJELELHD(uint IHCHOJFOAAJ)
	{
		if (CGOMMCIPEOO.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < CGOMMCIPEOO.Count; i++)
		{
			if (CGOMMCIPEOO.get_Item(i).GHOANJEJADK == IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return -1;
	}

	public void GCOIBHGFMOC()
	{
		GPCBOPEEPIM();
		if (AHDLPALCBHK != null)
		{
			UnityEngine.Object.Destroy(AHDLPALCBHK.gameObject);
			AHDLPALCBHK = null;
		}
		AMCFDINFLLL?.Clear();
	}

	private void EHGCBIIMPEH()
	{
		if (CGOMMCIPEOO.Count <= EBCJNBAPGBF)
		{
			return;
		}
		for (int i = 0; i < CGOMMCIPEOO.Count - 1; i++)
		{
			if (!AMCFDINFLLL.Contains(CGOMMCIPEOO.get_Item(i).GHOANJEJADK))
			{
				if (CGOMMCIPEOO.get_Item(i).HKIAHPPIIPP)
				{
					CGOMMCIPEOO.get_Item(i).BGEOHDGJPOC();
					NAFFEFNHLIC(CGOMMCIPEOO.get_Item(i));
				}
				else
				{
					CGOMMCIPEOO.get_Item(i).HBDBPEHOLAP = true;
					NAFFEFNHLIC(CGOMMCIPEOO.get_Item(i));
				}
				break;
			}
		}
	}

	public IKHCOCMKLJO JHKPHGIPHAL(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < CGOMMCIPEOO.Count; i++)
		{
			if (CGOMMCIPEOO.get_Item(i).GHOANJEJADK == IHCHOJFOAAJ)
			{
				return CGOMMCIPEOO.get_Item(i);
			}
		}
		return null;
	}

	public bool AGHAMPBJEKP(uint GLMHFKJLMDP)
	{
		IKHCOCMKLJO iKHCOCMKLJO = JHKPHGIPHAL(GLMHFKJLMDP);
		if (iKHCOCMKLJO == null)
		{
			return false;
		}
		CGOMMCIPEOO.Remove(iKHCOCMKLJO);
		if (iKHCOCMKLJO.HKIAHPPIIPP)
		{
			(iKHCOCMKLJO.LLJMDMEOLKJ?.GetComponent<GunEffectSetting>())?.GCOIBHGFMOC();
			iKHCOCMKLJO.BGEOHDGJPOC();
		}
		else
		{
			iKHCOCMKLJO.JBBIPFANPKH = null;
			iKHCOCMKLJO.ODODIBLBEKF = null;
			iKHCOCMKLJO.HBDBPEHOLAP = true;
		}
		return true;
	}

	public void NAFFEFNHLIC(IKHCOCMKLJO BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			uint gHOANJEJADK = BPNAMLNEDMJ.GHOANJEJADK;
			if (NNOKJELELHD(gHOANJEJADK) >= 0)
			{
				CGOMMCIPEOO.Remove(BPNAMLNEDMJ);
			}
		}
	}

	public void IBGGGPBMOGH(IKHCOCMKLJO BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			uint gHOANJEJADK = BPNAMLNEDMJ.GHOANJEJADK;
			int num = NNOKJELELHD(gHOANJEJADK);
			if (num >= 0)
			{
				CGOMMCIPEOO.get_Item(num).HBDBPEHOLAP = true;
				CGOMMCIPEOO.set_Item(num, BPNAMLNEDMJ);
			}
			else
			{
				CGOMMCIPEOO.Add(BPNAMLNEDMJ);
			}
		}
	}

	public void GPCBOPEEPIM()
	{
		if (CGOMMCIPEOO == null)
		{
			return;
		}
		foreach (IKHCOCMKLJO item in CGOMMCIPEOO)
		{
			GunEffectSetting gunEffectSetting = item?.LLJMDMEOLKJ?.GetComponent<GunEffectSetting>();
			if (gunEffectSetting != null)
			{
				gunEffectSetting.GCOIBHGFMOC();
			}
			item?.BGEOHDGJPOC();
		}
		CGOMMCIPEOO.Clear();
	}
}
