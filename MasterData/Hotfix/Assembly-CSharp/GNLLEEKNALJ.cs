using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using UnityEngine;

public class GNLLEEKNALJ
{
	private static readonly int EBCJNBAPGBF = 10;

	private readonly string FGGKDMJPHCI;

	public RepeatedField<uint> AMCFDINFLLL = new RepeatedField<uint>();

	public Transform AHDLPALCBHK;

	private List<APNNAJEBNFO> CGOMMCIPEOO = new List<APNNAJEBNFO>();

	public Transform GGFFAOOEBIO
	{
		get
		{
			if (AHDLPALCBHK == null)
			{
				AHDLPALCBHK = new GameObject("UIDarkZoneTeamModelManager").transform;
				AHDLPALCBHK.transform.position = new Vector3(10000f, 10000f, 10000f);
				AHDLPALCBHK = new GameObject(FGGKDMJPHCI).transform;
				AHDLPALCBHK.transform.position = new Vector3(2.1474836E+09f, 2.1474836E+09f, 2.1474836E+09f);
			}
			return AHDLPALCBHK;
		}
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

	public APNNAJEBNFO JHKPHGIPHAL(uint IHCHOJFOAAJ)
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

	public GNLLEEKNALJ(string FGGKDMJPHCI = "UIDarkZoneTeamModelManager")
	{
		this.FGGKDMJPHCI = FGGKDMJPHCI;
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

	public void NAFFEFNHLIC(APNNAJEBNFO BPNAMLNEDMJ)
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

	public void GPCBOPEEPIM()
	{
		if (CGOMMCIPEOO == null)
		{
			return;
		}
		foreach (APNNAJEBNFO item in CGOMMCIPEOO)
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

	public void CNNDFBJMMFH(EOICOPLMKAL HFFBNOLPGEK, int COACHGFPJNP, bool BFANDOFGJBP = true, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, Action<GameObject> ODODIBLBEKF = null)
	{
		uint iHCHOJFOAAJ = (uint)HFFBNOLPGEK.ABJMLBBDLJF;
		int num = NNOKJELELHD(iHCHOJFOAAJ);
		if (num >= 0)
		{
			APNNAJEBNFO aPNNAJEBNFO = CGOMMCIPEOO.get_Item(num);
			if (aPNNAJEBNFO.HKIAHPPIIPP)
			{
				JJKNCOLEFOO?.Invoke(aPNNAJEBNFO);
				ODODIBLBEKF?.Invoke(aPNNAJEBNFO.LLJMDMEOLKJ);
			}
			else
			{
				aPNNAJEBNFO.JBBIPFANPKH = JJKNCOLEFOO;
				aPNNAJEBNFO.ODODIBLBEKF = ODODIBLBEKF;
			}
		}
		else
		{
			APNNAJEBNFO aPNNAJEBNFO2 = new APNNAJEBNFO();
			aPNNAJEBNFO2.GGFFAOOEBIO = GGFFAOOEBIO;
			aPNNAJEBNFO2.PAPJDGEPNMB = CPEHLOJBOFN.DarkZoneTeamGun;
			aPNNAJEBNFO2.BFANDOFGJBP = BFANDOFGJBP;
			aPNNAJEBNFO2.JBBIPFANPKH = JJKNCOLEFOO;
			aPNNAJEBNFO2.ODODIBLBEKF = ODODIBLBEKF;
			aPNNAJEBNFO2.LIFPHPNPADC(HFFBNOLPGEK, COACHGFPJNP);
			aPNNAJEBNFO2.JGHOMMNALCB = COACHGFPJNP;
			IBGGGPBMOGH(aPNNAJEBNFO2);
			aPNNAJEBNFO2.GHHMGPGKEBD();
			EHGCBIIMPEH();
		}
	}

	public void NFAHIIFNOLK(bool ECACABAAFDJ)
	{
		foreach (APNNAJEBNFO item in CGOMMCIPEOO)
		{
			item.FJCKNDEFDKB(ECACABAAFDJ);
		}
	}

	public void IBGGGPBMOGH(APNNAJEBNFO BPNAMLNEDMJ)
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
}
