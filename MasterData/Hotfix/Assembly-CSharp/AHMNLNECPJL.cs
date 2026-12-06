using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AHMNLNECPJL : AMLJHEGFDKH
{
	private ScrollListChild AHBGFGEFAPN;

	private RepeatedField<JIBNNNKHFIB> NDODBCAJBMH;

	private List<CKCFMAAMCKC> LMONCBPPNJA = new List<CKCFMAAMCKC>();

	public override void POHPJCMBLBN()
	{
		foreach (CKCFMAAMCKC item in LMONCBPPNJA)
		{
			item.POHPJCMBLBN();
		}
	}

	private void LMAKFHAJGFC(int INBEPFFJIJG)
	{
		if (LMONCBPPNJA.Count < INBEPFFJIJG)
		{
			for (int i = LMONCBPPNJA.Count; i < INBEPFFJIJG; i++)
			{
				LMONCBPPNJA.Add(new CKCFMAAMCKC(AHBGFGEFAPN.GHHMGPGKEBD(), MLDKGCMNLKA: true));
			}
		}
		for (int j = 0; j < INBEPFFJIJG; j++)
		{
			LMONCBPPNJA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int k = INBEPFFJIJG; k < LMONCBPPNJA.Count; k++)
		{
			LMONCBPPNJA.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public override void LKOLLIOIEBI()
	{
		foreach (CKCFMAAMCKC item in LMONCBPPNJA)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf && item.IIOABMACGMK.GetComponent<CanvasGroup>().alpha > 0f)
			{
				item.LKOLLIOIEBI();
			}
		}
		if (BMPCFFFHKGM.CIOKNKKFCLI >= 0 && LLHOJABNPAH == HJIDLMLOJGF.Season)
		{
			int cIOKNKKFCLI = BMPCFFFHKGM.CIOKNKKFCLI;
			ScrollRect componentInParent = AHBGFGEFAPN.GetComponentInParent<ScrollRect>();
			int num = cIOKNKKFCLI / 5;
			int num2 = Mathf.Max(1, (LMONCBPPNJA.Count - 1) / 5);
			if (componentInParent != null)
			{
				componentInParent.verticalNormalizedPosition = 1f - (float)num / (float)num2;
			}
			BMPCFFFHKGM.CIOKNKKFCLI = -1;
		}
	}

	public override void PKBKGFGNFBL(HJIDLMLOJGF KMGKMBGJOCK, uint CDIPFANGEPI = 0u)
	{
		LLHOJABNPAH = KMGKMBGJOCK;
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Bag:
		{
			NDODBCAJBMH = Singleton<MHJIIPMGNOD>.Instance.DBHFPEFLLHG;
			LMAKFHAJGFC(NDODBCAJBMH.Count);
			for (int l = 0; l < Singleton<MHJIIPMGNOD>.Instance.DBHFPEFLLHG.Count; l++)
			{
				LMONCBPPNJA.get_Item(l).PKBKGFGNFBL(NDODBCAJBMH[l], l, LLHOJABNPAH);
			}
			break;
		}
		case HJIDLMLOJGF.Equip:
		{
			RepeatedField<NJEDNGHNLKB> cDLJNFDMLKC = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC;
			LMAKFHAJGFC(cDLJNFDMLKC.Count);
			for (int j = 0; j < cDLJNFDMLKC.Count; j++)
			{
				LMONCBPPNJA.get_Item(j).PKBKGFGNFBL(cDLJNFDMLKC[j], j, LLHOJABNPAH);
			}
			break;
		}
		case HJIDLMLOJGF.Safe:
		{
			NDODBCAJBMH = Singleton<MHJIIPMGNOD>.Instance.BIJLBGOACGE;
			LMAKFHAJGFC(NDODBCAJBMH.Count);
			for (int k = 0; k < NDODBCAJBMH.Count; k++)
			{
				LMONCBPPNJA.get_Item(k).PKBKGFGNFBL(NDODBCAJBMH[k], k, LLHOJABNPAH);
			}
			break;
		}
		case HJIDLMLOJGF.Fast:
		{
			RepeatedField<uint> fPGCLNKFNBB = Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB;
			LMAKFHAJGFC(fPGCLNKFNBB.Count);
			for (int i = 0; i < fPGCLNKFNBB.Count; i++)
			{
				uint num = fPGCLNKFNBB[i];
				NJEDNGHNLKB oIAPNLFMIFI = null;
				if (num != 0)
				{
					oIAPNLFMIFI = new NJEDNGHNLKB
					{
						LPPNHNIELOA = num,
						PLOJGEPEHHL = Singleton<MHJIIPMGNOD>.Instance.ICKOGBCPFMG(num)
					};
				}
				LMONCBPPNJA.get_Item(i).PKBKGFGNFBL(oIAPNLFMIFI, i, LLHOJABNPAH);
			}
			break;
		}
		case HJIDLMLOJGF.Season:
			HKDFMBIALHO();
			break;
		}
	}

	public void HKDFMBIALHO()
	{
		if (LLHOJABNPAH == HJIDLMLOJGF.Season)
		{
			int num = Convert.ToInt32(LKPKEOCIFAI.DMBIJIJNKBF.GetDataById(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.FAICCHNDOPN).CFMMMKMPPAE);
			LMAKFHAJGFC(num);
			for (int i = 0; i < num; i++)
			{
				LMONCBPPNJA.get_Item(i).BLPFLDGCELC(i);
			}
		}
	}

	public Transform BBEDBALGEFD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= LMONCBPPNJA.Count)
		{
			return null;
		}
		return LMONCBPPNJA.get_Item(JFDBEBMJNEE).IIOABMACGMK;
	}

	public AHMNLNECPJL(ScrollListChild JPFCMHEDDEJ, RectTransform MJDFIEPHDDJ)
	{
		AHBGFGEFAPN = JPFCMHEDDEJ;
		EEAOMFOBOPO = new JOHBJLDBAFE(MJDFIEPHDDJ);
	}
}
