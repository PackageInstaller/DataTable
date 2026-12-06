using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DDIJNCKBFLC
{
	private static int FEEGCLHFBEB = 5;

	private List<GPNOFNNEHKP> MNCLMIOOMFO = new List<GPNOFNNEHKP>();

	private List<IOICAMMBJGL> LMIBPHFIBDL = new List<IOICAMMBJGL>();

	private Dictionary<int, JFLCKADAGFO> FHIJMGJCFLB = new Dictionary<int, JFLCKADAGFO>();

	private Dictionary<uint, int> DDBMCNPPGOD = new Dictionary<uint, int>();

	private int LHNOEHMLIPE;

	private int HDHBCHJNKPH;

	private int FOKNAIPHDLH;

	private int HLJJIFIJLHI;

	private Action<int> PCMDPLJPPMF;

	private Action LCIGKMELKOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton DBBKKHGINEH;

	private GFButton DCKPLANBEOG;

	private RectTransform NCFBAAICPIM;

	private RectTransform HMFOLNAPABC;

	private ScrollListChild OLHNMPOKDEB;

	private Button EKLHLCICAGO;

	private ScrollListChild KNOKKHHJMEF;

	private AutoScrollFade DCEAEJOAKIH;

	private ScrollRect HLHLFMHGHIF;

	public void LGIJPOIEKKG(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		if (HLJJIFIJLHI < 0 || HLJJIFIJLHI >= HDHBCHJNKPH)
		{
			return;
		}
		if (JACONMNICNN == 0)
		{
			GLMHFKJLMDP = 0u;
		}
		if (DDBMCNPPGOD.TryGetValue(JACONMNICNN, out var value))
		{
			if (value == HLJJIFIJLHI)
			{
				DOPFEIHOLLI(HLJJIFIJLHI, 0u, 0u);
			}
			else
			{
				DOPFEIHOLLI(value, 0u, 0u);
				DOPFEIHOLLI(HLJJIFIJLHI, GLMHFKJLMDP, JACONMNICNN);
			}
		}
		else
		{
			DOPFEIHOLLI(HLJJIFIJLHI, GLMHFKJLMDP, JACONMNICNN);
		}
		OOBMAFNFHCM();
	}

	private void NBBHFAKIJAH(GameObject DCCDFAPMDGF)
	{
		int num = LHNOEHMLIPE * FEEGCLHFBEB;
		for (int i = 0; i < MNCLMIOOMFO.Count; i++)
		{
			if (MNCLMIOOMFO.get_Item(i).IIOABMACGMK == DCCDFAPMDGF.transform)
			{
				int num2 = num + i;
				if (num2 < HDHBCHJNKPH)
				{
					JOMFJKKODJE(num2);
				}
				break;
			}
		}
	}

	private bool FABCFHLKOHM(int MFKPKHGPOCK, uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		if (Singleton<JEPOOGBMJDN>.Instance.NEHBNOFABCG(MFKPKHGPOCK, out var DMLAAAJAFLL) && DMLAAAJAFLL?.FJFJHNBDGDA != null)
		{
			if (DMLAAAJAFLL.FJFJHNBDGDA.BJHIGAPDGBP == GLMHFKJLMDP)
			{
				return DMLAAAJAFLL.FJFJHNBDGDA.OKKOOLHAJIJ == JACONMNICNN;
			}
			return false;
		}
		if (GLMHFKJLMDP == 0)
		{
			return JACONMNICNN == 0;
		}
		return false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DBBKKHGINEH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftArrow");
		DCKPLANBEOG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RightArrow");
		NCFBAAICPIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftArrow");
		HMFOLNAPABC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightArrow");
		OLHNMPOKDEB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Slot");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		KNOKKHHJMEF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Dot");
		DCEAEJOAKIH = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoFade_Slot");
		HLHLFMHGHIF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Slot");
	}

	public bool MKBACBHADCP()
	{
		return FHIJMGJCFLB.Count > 0;
	}

	public void OOBMAFNFHCM(bool DNMDNEDFGAM = false)
	{
		int num = LHNOEHMLIPE * FEEGCLHFBEB;
		bool flag = DNMDNEDFGAM;
		for (int i = 0; i < FEEGCLHFBEB; i++)
		{
			int num2 = num + i;
			GPNOFNNEHKP gPNOFNNEHKP = MNCLMIOOMFO.get_Item(i);
			if (num2 < HDHBCHJNKPH)
			{
				gPNOFNNEHKP.BODIFNDGEAL(IDJOLHPECMD: true);
				if (!flag)
				{
					JOMFJKKODJE(num2);
				}
			}
			else
			{
				gPNOFNNEHKP.BODIFNDGEAL(IDJOLHPECMD: false);
			}
		}
		if (DNMDNEDFGAM)
		{
			DCEAEJOAKIH.BBFLEOJBKDK();
		}
		NCFBAAICPIM.KJKHOEOBEPE(LHNOEHMLIPE > 0);
		HMFOLNAPABC.KJKHOEOBEPE(LHNOEHMLIPE < FOKNAIPHDLH - 1);
		HPLIEFFMIKK();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DBBKKHGINEH).onClick = CCPAPKGJGFM;
		MHCKECCEIAH.DCCGIKDBLPO(DCKPLANBEOG).onClick = CNHAJLFHDOG;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		DragEvent.PPBAKLHFIGG(HLHLFMHGHIF, DIHJNMIPNJM);
		Singleton<MessageSystemEx>.Instance.AddListener(42405u, OGCHCPHDNLP);
		DCEAEJOAKIH.BCDBPFOLNFO(NBBHFAKIJAH);
	}

	public void FJEHLIACMAF(Action<int> JJKNCOLEFOO)
	{
		PCMDPLJPPMF = JJKNCOLEFOO;
	}

	private void JOMFJKKODJE(int MFKPKHGPOCK)
	{
		GPNOFNNEHKP gPNOFNNEHKP = MNCLMIOOMFO.get_Item(MFKPKHGPOCK - LHNOEHMLIPE * FEEGCLHFBEB);
		GANMEJNIFLK aFMGAJCPLGL = null;
		GANMEJNIFLK DMLAAAJAFLL;
		if (FHIJMGJCFLB.TryGetValue(MFKPKHGPOCK, out var value))
		{
			if (value.GLMHFKJLMDP != 0)
			{
				GBFPBLJIDCP iMBDBDFDNLH = new GBFPBLJIDCP
				{
					BJHIGAPDGBP = value.GLMHFKJLMDP,
					OKKOOLHAJIJ = value.JACONMNICNN
				};
				aFMGAJCPLGL = new GANMEJNIFLK
				{
					FJFJHNBDGDA = iMBDBDFDNLH
				};
			}
		}
		else if (Singleton<JEPOOGBMJDN>.Instance.NEHBNOFABCG(MFKPKHGPOCK, out DMLAAAJAFLL))
		{
			aFMGAJCPLGL = DMLAAAJAFLL;
		}
		gPNOFNNEHKP.PKBKGFGNFBL(MFKPKHGPOCK, aFMGAJCPLGL);
		gPNOFNNEHKP.OCJHPGDFPFE(MFKPKHGPOCK == HLJJIFIJLHI);
	}

	private void PHAMECCNNJF(int LHKIBIICEFP)
	{
		LHKIBIICEFP = Mathf.Clamp(LHKIBIICEFP, 0, FOKNAIPHDLH - 1);
		if (LHNOEHMLIPE != LHKIBIICEFP)
		{
			LHNOEHMLIPE = LHKIBIICEFP;
			OOBMAFNFHCM(DNMDNEDFGAM: true);
		}
	}

	public void AMMBEHOPNDO(int MFKPKHGPOCK)
	{
		LHNOEHMLIPE = MFKPKHGPOCK / FEEGCLHFBEB;
		BHJDPPFLDPM(MFKPKHGPOCK);
	}

	public JFLCKADAGFO NBKJPCHAJMC(int MFKPKHGPOCK)
	{
		if (FHIJMGJCFLB.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return value;
		}
		value = default;
		if (Singleton<JEPOOGBMJDN>.Instance.NEHBNOFABCG(HLJJIFIJLHI, out var DMLAAAJAFLL))
		{
			value.GLMHFKJLMDP = DMLAAAJAFLL.FJFJHNBDGDA.BJHIGAPDGBP;
			value.JACONMNICNN = DMLAAAJAFLL.FJFJHNBDGDA.OKKOOLHAJIJ;
		}
		return value;
	}

	public void BJEDPKKNFKP(Action JJKNCOLEFOO)
	{
		LCIGKMELKOO = JJKNCOLEFOO;
	}

	private void CCPAPKGJGFM(GameObject ILBHDFODPJI)
	{
		PHAMECCNNJF(LHNOEHMLIPE - 1);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DBBKKHGINEH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCKPLANBEOG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		DragEvent.AHNCOIIHDKB(HLHLFMHGHIF, DIHJNMIPNJM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42405u, OGCHCPHDNLP);
		DCEAEJOAKIH.JOKLCEBLFAL(NBBHFAKIJAH);
	}

	private uint EDAFPNBPCLE(int MFKPKHGPOCK)
	{
		return NBKJPCHAJMC(MFKPKHGPOCK).JACONMNICNN;
	}

	private void DOPFEIHOLLI(int MFKPKHGPOCK, uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		uint key = EDAFPNBPCLE(MFKPKHGPOCK);
		DDBMCNPPGOD.Remove(key);
		if (FABCFHLKOHM(MFKPKHGPOCK, GLMHFKJLMDP, JACONMNICNN))
		{
			FHIJMGJCFLB.Remove(MFKPKHGPOCK);
		}
		else
		{
			FHIJMGJCFLB.set_Item(MFKPKHGPOCK, new JFLCKADAGFO
			{
				GLMHFKJLMDP = GLMHFKJLMDP,
				JACONMNICNN = JACONMNICNN
			});
		}
		if (JACONMNICNN != 0)
		{
			DDBMCNPPGOD.set_Item(JACONMNICNN, MFKPKHGPOCK);
		}
	}

	public DDIJNCKBFLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
		HDHBCHJNKPH = Singleton<JEPOOGBMJDN>.Instance.DFFFADPDGBE();
		FOKNAIPHDLH = Mathf.CeilToInt((float)HDHBCHJNKPH / (float)FEEGCLHFBEB);
		BMCIIMEBMJE();
		for (int i = 0; i < FEEGCLHFBEB; i++)
		{
			GPNOFNNEHKP gPNOFNNEHKP = new GPNOFNNEHKP(OLHNMPOKDEB.JBJILGPFMHJ());
			gPNOFNNEHKP.OFGHPEHAJFA(BHJDPPFLDPM);
			MNCLMIOOMFO.Add(gPNOFNNEHKP);
		}
		for (int j = 0; j < FOKNAIPHDLH; j++)
		{
			IOICAMMBJGL item = new IOICAMMBJGL(KNOKKHHJMEF.JBJILGPFMHJ());
			LMIBPHFIBDL.Add(item);
		}
		OOBMAFNFHCM();
	}

	private void CNHAJLFHDOG(GameObject ILBHDFODPJI)
	{
		PHAMECCNNJF(LHNOEHMLIPE + 1);
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		LCIGKMELKOO?.Invoke();
	}

	private void BMCIIMEBMJE()
	{
		for (int i = 0; i < HDHBCHJNKPH; i++)
		{
			if (Singleton<JEPOOGBMJDN>.Instance.NEHBNOFABCG(i, out var DMLAAAJAFLL))
			{
				DDBMCNPPGOD.set_Item(DMLAAAJAFLL.FJFJHNBDGDA.OKKOOLHAJIJ, i);
			}
		}
		FHIJMGJCFLB.Clear();
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
		PCMDPLJPPMF = null;
		LCIGKMELKOO = null;
		foreach (GPNOFNNEHKP item in MNCLMIOOMFO)
		{
			item.GCOIBHGFMOC();
		}
		MNCLMIOOMFO.Clear();
		OLHNMPOKDEB.PNIJEOPHBEE();
		KNOKKHHJMEF.PNIJEOPHBEE();
	}

	private void HPLIEFFMIKK()
	{
		for (int i = 0; i < FOKNAIPHDLH; i++)
		{
			LMIBPHFIBDL.get_Item(i).MEFAHDKAHJM(i == LHNOEHMLIPE);
		}
	}

	public void APMPDIFOPKP()
	{
		if (!MKBACBHADCP())
		{
			return;
		}
		List<JFLCKADAGFO> list = new List<JFLCKADAGFO>(HDHBCHJNKPH);
		for (int i = 0; i < HDHBCHJNKPH; i++)
		{
			GANMEJNIFLK DMLAAAJAFLL;
			if (FHIJMGJCFLB.TryGetValue(i, out var value))
			{
				list.Add(value);
			}
			else if (Singleton<JEPOOGBMJDN>.Instance.NEHBNOFABCG(i, out DMLAAAJAFLL) && DMLAAAJAFLL?.FJFJHNBDGDA != null)
			{
				list.Add(new JFLCKADAGFO
				{
					GLMHFKJLMDP = DMLAAAJAFLL.FJFJHNBDGDA.BJHIGAPDGBP,
					JACONMNICNN = DMLAAAJAFLL.FJFJHNBDGDA.OKKOOLHAJIJ
				});
			}
			else
			{
				list.Add(new JFLCKADAGFO
				{
					GLMHFKJLMDP = 0u,
					JACONMNICNN = 0u
				});
			}
		}
		Singleton<JEPOOGBMJDN>.Instance.OADKCNKMIHP(list);
	}

	private void BHJDPPFLDPM(int MFKPKHGPOCK)
	{
		HLJJIFIJLHI = MFKPKHGPOCK;
		OOBMAFNFHCM();
		PCMDPLJPPMF?.Invoke(MFKPKHGPOCK);
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL)
	{
		if (HLHLFMHGHIF.normalizedPosition.x <= 0f)
		{
			PHAMECCNNJF(LHNOEHMLIPE - 1);
		}
		else if (HLHLFMHGHIF.normalizedPosition.x >= 1f)
		{
			PHAMECCNNJF(LHNOEHMLIPE + 1);
		}
	}

	private void OGCHCPHDNLP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BMCIIMEBMJE();
		OOBMAFNFHCM();
	}

	public bool IJFMMGKNELN(uint JACONMNICNN)
	{
		return DDBMCNPPGOD.ContainsKey(JACONMNICNN);
	}
}
