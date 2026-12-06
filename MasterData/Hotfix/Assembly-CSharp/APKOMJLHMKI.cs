using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class APKOMJLHMKI : AMLJHEGFDKH
{
	private RepeatedField<JIBNNNKHFIB> NDODBCAJBMH;

	private List<int> CFHANJJODJJ = new List<int>();

	private List<int> CCLNCOMMHDG = new List<int>();

	private int BMMDDBFBAOP;

	private List<CKCFMAAMCKC> LMONCBPPNJA = new List<CKCFMAAMCKC>();

	private SuperGridScrollerController EKEIGBEEOMB;

	private uint EMNEDDHKECL;

	private int MOIJPNEIBBB = 1;

	private int BGPPMDLPCBM;

	private int ANCNLLMLHHO = 1;

	public override void POHPJCMBLBN()
	{
		foreach (CKCFMAAMCKC item in LMONCBPPNJA)
		{
			item.POHPJCMBLBN();
		}
	}

	private void AGIEDGFMKPN(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		CKCFMAAMCKC cKCFMAAMCKC = (CKCFMAAMCKC)MHKAFCPGLBK.DMLAAAJAFLL;
		cKCFMAAMCKC.CCEKKHGOBPD = AJHOHMNKFJH;
		if (LLHOJABNPAH == HJIDLMLOJGF.Repo || LLHOJABNPAH == HJIDLMLOJGF.AttachmentRepo)
		{
			int num = CFHANJJODJJ.get_Item(AJHOHMNKFJH);
			JIBNNNKHFIB dMLAAAJAFLL = NDODBCAJBMH[num];
			cKCFMAAMCKC.PKBKGFGNFBL(dMLAAAJAFLL, num, LLHOJABNPAH);
		}
		else if (LLHOJABNPAH == HJIDLMLOJGF.Season)
		{
			cKCFMAAMCKC.BLPFLDGCELC(AJHOHMNKFJH);
		}
	}

	public APKOMJLHMKI(SuperGridScrollerController JPFCMHEDDEJ, RectTransform MJDFIEPHDDJ)
	{
		EKEIGBEEOMB = JPFCMHEDDEJ;
		JPFCMHEDDEJ.FNDPOPNPFMI = JDEDPEEPHFO;
		JPFCMHEDDEJ.PLPAJEHLGFB = AGIEDGFMKPN;
		EEAOMFOBOPO = new JOHBJLDBAFE(MJDFIEPHDDJ);
	}

	public void DCADCAGIIPB(int LHKIBIICEFP)
	{
		if (LLHOJABNPAH == HJIDLMLOJGF.Repo)
		{
			int num = Mathf.Clamp(LHKIBIICEFP, 0, ANCNLLMLHHO - 1);
			if (num != BGPPMDLPCBM)
			{
				BGPPMDLPCBM = num;
				APEJNFNGNMF();
				EKEIGBEEOMB.NDHGHLJMJKB = BMMDDBFBAOP;
				EKEIGBEEOMB.FFBODONHIOJ();
				EKEIGBEEOMB.ACJOBJIEFBO();
			}
		}
	}

	private void APEJNFNGNMF()
	{
		if (LLHOJABNPAH == HJIDLMLOJGF.Repo)
		{
			NDODBCAJBMH = Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD;
			CCLNCOMMHDG.Clear();
			if (EMNEDDHKECL == 0)
			{
				for (int i = 0; i < NDODBCAJBMH.Count; i++)
				{
					CCLNCOMMHDG.Add(i);
				}
			}
			else
			{
				GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(EMNEDDHKECL);
				CCLNCOMMHDG = ((dataById == null) ? new List<int>() : Singleton<MHJIIPMGNOD>.Instance.NGHJOCJGGNM(dataById.CEEACGCKKCI));
			}
			ANCNLLMLHHO = Mathf.Max(1, Mathf.CeilToInt((float)CCLNCOMMHDG.Count / (float)MOIJPNEIBBB));
			BGPPMDLPCBM = Mathf.Clamp(BGPPMDLPCBM, 0, ANCNLLMLHHO - 1);
			int num = BGPPMDLPCBM * MOIJPNEIBBB;
			int num2 = Mathf.Min(num + MOIJPNEIBBB, CCLNCOMMHDG.Count);
			CFHANJJODJJ.Clear();
			for (int j = num; j < num2; j++)
			{
				CFHANJJODJJ.Add(CCLNCOMMHDG.get_Item(j));
			}
			BMMDDBFBAOP = CFHANJJODJJ.Count;
		}
		else if (LLHOJABNPAH == HJIDLMLOJGF.AttachmentRepo)
		{
			NDODBCAJBMH = Singleton<MHJIIPMGNOD>.Instance.BHKAGMELBKC;
			CCLNCOMMHDG.Clear();
			for (int k = 0; k < NDODBCAJBMH.Count; k++)
			{
				CCLNCOMMHDG.Add(k);
			}
			ANCNLLMLHHO = 1;
			BGPPMDLPCBM = 0;
			CFHANJJODJJ.Clear();
			for (int l = 0; l < CCLNCOMMHDG.Count; l++)
			{
				CFHANJJODJJ.Add(CCLNCOMMHDG.get_Item(l));
			}
			BMMDDBFBAOP = CFHANJJODJJ.Count;
		}
		else if (LLHOJABNPAH == HJIDLMLOJGF.Season)
		{
			ODNPKGAOBJL dataById2 = LKPKEOCIFAI.DMBIJIJNKBF.GetDataById(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.FAICCHNDOPN);
			BMMDDBFBAOP = Convert.ToInt32(dataById2.CFMMMKMPPAE);
			ANCNLLMLHHO = 1;
			BGPPMDLPCBM = 0;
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
		if (BMPCFFFHKGM.APLACHMAGIA >= 0 && LLHOJABNPAH == HJIDLMLOJGF.Repo)
		{
			int aPLACHMAGIA = BMPCFFFHKGM.APLACHMAGIA;
			if (!CFHANJJODJJ.Contains(aPLACHMAGIA))
			{
				int num = CCLNCOMMHDG.IndexOf(aPLACHMAGIA);
				if (num < 0)
				{
					BMPCFFFHKGM.APLACHMAGIA = -1;
					return;
				}
				DCADCAGIIPB(num / MOIJPNEIBBB);
			}
			if (EMNEDDHKECL == 0)
			{
				ScrollRect component = EKEIGBEEOMB.GetComponent<ScrollRect>();
				int num2 = CFHANJJODJJ.IndexOf(aPLACHMAGIA) / 5;
				int num3 = Mathf.Max(1, (CFHANJJODJJ.Count - 1) / 5);
				component.verticalNormalizedPosition = 1f - (float)num2 / (float)num3;
			}
			BMPCFFFHKGM.APLACHMAGIA = -1;
		}
		if (BMPCFFFHKGM.CIOKNKKFCLI >= 0 && LLHOJABNPAH == HJIDLMLOJGF.Season)
		{
			int cIOKNKKFCLI = BMPCFFFHKGM.CIOKNKKFCLI;
			ScrollRect component2 = EKEIGBEEOMB.GetComponent<ScrollRect>();
			int num4 = cIOKNKKFCLI / 5;
			int num5 = Mathf.Max(1, (BMMDDBFBAOP - 1) / 5);
			component2.verticalNormalizedPosition = 1f - (float)num4 / (float)num5;
			BMPCFFFHKGM.CIOKNKKFCLI = -1;
		}
	}

	public void FELPMKDFPDL(int FGHNCEICHKC)
	{
		MOIJPNEIBBB = Mathf.Max(1, FGHNCEICHKC);
	}

	public int AAELMJEPBID()
	{
		return ANCNLLMLHHO;
	}

	public void CCCBFPKFLOI()
	{
		EKEIGBEEOMB?.OOBMAFNFHCM();
	}

	public void DDNBMOOBJPP()
	{
		APEJNFNGNMF();
		if (EKEIGBEEOMB.NDHGHLJMJKB != BMMDDBFBAOP)
		{
			EKEIGBEEOMB.NDHGHLJMJKB = BMMDDBFBAOP;
			EKEIGBEEOMB?.OOBMAFNFHCM();
			return;
		}
		foreach (CKCFMAAMCKC item in LMONCBPPNJA)
		{
			int cCEKKHGOBPD = item.CCEKKHGOBPD;
			if (cCEKKHGOBPD < BMMDDBFBAOP)
			{
				if (HJIDLMLOJGF.Repo == LLHOJABNPAH || HJIDLMLOJGF.AttachmentRepo == LLHOJABNPAH)
				{
					int num = CFHANJJODJJ.get_Item(item.CCEKKHGOBPD);
					JIBNNNKHFIB dMLAAAJAFLL = NDODBCAJBMH[num];
					item.PKBKGFGNFBL(dMLAAAJAFLL, num, LLHOJABNPAH);
				}
				if (HJIDLMLOJGF.Season == LLHOJABNPAH)
				{
					item.BLPFLDGCELC(cCEKKHGOBPD);
				}
			}
		}
	}

	public override void PKBKGFGNFBL(HJIDLMLOJGF KMGKMBGJOCK, uint CDIPFANGEPI = 0u)
	{
		LLHOJABNPAH = KMGKMBGJOCK;
		EMNEDDHKECL = CDIPFANGEPI;
		BGPPMDLPCBM = 0;
		APEJNFNGNMF();
		EKEIGBEEOMB.NDHGHLJMJKB = BMMDDBFBAOP;
		EKEIGBEEOMB.FFBODONHIOJ();
	}

	private void JDEDPEEPHFO(LoopGridViewItem BPNAMLNEDMJ)
	{
		CKCFMAAMCKC item = (CKCFMAAMCKC)(BPNAMLNEDMJ.DMLAAAJAFLL = new CKCFMAAMCKC(BPNAMLNEDMJ.HEBBAPGFALO, MLDKGCMNLKA: true));
		LMONCBPPNJA.Add(item);
	}

	public int AEPKHONEOHD()
	{
		return CCLNCOMMHDG.Count;
	}

	public int ELCPKFHEGDH()
	{
		return BGPPMDLPCBM;
	}
}
