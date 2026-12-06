using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKONMKJAPLG
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private HPKCAKFPOOG LCHJEOPGGJH;

	private BPDEIIKJMKI OJJGINDBBGO;

	private GIPEPGHDCFB JBPPDNOCLEH;

	private GIPEPGHDCFB BPHLMFPNMBH;

	private List<FFPIGGNICOC> ONJCFCKHAMB = new List<FFPIGGNICOC>(2);

	private List<MJHJCPICCOD> KGDKMBIPKCL = new List<MJHJCPICCOD>(1);

	private Action PDFBJKDILIK;

	private bool KFBHFMMNNBA = true;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform JEBLJJPEMJL;

	private Image EFHBKKGAFDC;

	private Image FMEKPEMHEAF;

	private RectTransform FADLIAOMDFA;

	private Text BGNOCCOFKLE;

	private RectTransform ADDKEJPEAJP;

	private ScrollListChild EJBAFIEOODL;

	private RectTransform NFBHGHHCDFL;

	private Text EABBMBCPHCK;

	private RectTransform HEODOENAGIC;

	private RectTransform KPONALPDKBB;

	private RectTransform BPECAGIDHFI;

	private UIRichText LHMIOGEHLLD;

	private Text OBOHGDNPGMP;

	private ScrollListChild DJLKIECDOML;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void BLNADMDHGNK()
	{
		if (OJJGINDBBGO == null)
		{
			return;
		}
		if (OJJGINDBBGO.LDDHHGFEBBI == DJDMCMGOFON.Precious)
		{
			BBIPLPPPFFN[] array = OJJGINDBBGO.HLDHDAEBLLE();
			if (array == null || array.Length == 0)
			{
				FADLIAOMDFA.gameObject.SetActive(value: false);
				return;
			}
			FADLIAOMDFA.gameObject.SetActive(value: true);
			ECMAIKAJMOI eCMAIKAJMOI = OJJGINDBBGO.DBLDNHLFAPJ();
			if (eCMAIKAJMOI == ECMAIKAJMOI.Received)
			{
				BGNOCCOFKLE.text = HOMJKCMHFCE.OEFJKLGKDEC(382163);
				ADDKEJPEAJP.gameObject.SetActive(value: false);
				return;
			}
			BGNOCCOFKLE.text = HOMJKCMHFCE.OEFJKLGKDEC(382031);
			ADDKEJPEAJP.gameObject.SetActive(value: true);
			EJBAFIEOODL.PNIJEOPHBEE();
			foreach (BBIPLPPPFFN bBIPLPPPFFN in array)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EJBAFIEOODL.JBJILGPFMHJ());
				mJHJCPICCOD.OEFDOBHINHI(bBIPLPPPFFN.CICBJAGANKJ, bBIPLPPPFFN.KPLBBCMGMKJ, 0L);
				mJHJCPICCOD.PPCLPDHBEPJ(FKKHFNPNKLA);
				mJHJCPICCOD.LIECKMJFODD(eCMAIKAJMOI == ECMAIKAJMOI.CanReceive);
				mJHJCPICCOD.OEHACFHOMIH(eCMAIKAJMOI == ECMAIKAJMOI.Received);
			}
		}
		else
		{
			EJBAFIEOODL.PNIJEOPHBEE();
			FADLIAOMDFA.gameObject.SetActive(value: false);
		}
	}

	private void FKKHFNPNKLA(MJHJCPICCOD OIAPNLFMIFI)
	{
		if (!KFBHFMMNNBA)
		{
			return;
		}
		if (OJJGINDBBGO.DBLDNHLFAPJ() == ECMAIKAJMOI.CanReceive)
		{
			LCHJEOPGGJH.GHFBIPNAGJM(NGADOECMJMP: false);
			OKPECGKGFLA.HOILEBOAMHL(IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.AGNNFEFOMAD(), (int CLPIBAHMDDP) =>
			{
				LCHJEOPGGJH.GHFBIPNAGJM(NGADOECMJMP: true);
				PDFBJKDILIK?.Invoke();
			});
		}
		else
		{
			OIAPNLFMIFI.MFHKLOCOCCF();
		}
	}

	private void JBEJHCCNODH()
	{
		foreach (FFPIGGNICOC item in ONJCFCKHAMB)
		{
			item.MHEEICBDOEE();
		}
		ONJCFCKHAMB.Clear();
		DJLKIECDOML.PNIJEOPHBEE();
	}

	[CompilerGenerated]
	private void KGEKNFHJCAA(int CLPIBAHMDDP)
	{
		LCHJEOPGGJH.GHFBIPNAGJM(NGADOECMJMP: true);
		PDFBJKDILIK?.Invoke();
	}

	public void GCOIBHGFMOC()
	{
		OJJGINDBBGO = null;
		JBPPDNOCLEH = null;
		BPHLMFPNMBH = null;
		JBEJHCCNODH();
		foreach (MJHJCPICCOD item in KGDKMBIPKCL)
		{
			item.MHEEICBDOEE();
		}
		KGDKMBIPKCL.Clear();
		EJBAFIEOODL.GCOIBHGFMOC();
	}

	public void GHFBIPNAGJM(bool NGADOECMJMP)
	{
		KFBHFMMNNBA = NGADOECMJMP;
	}

	public DKONMKJAPLG(Transform IIHMKDNGOAA, HPKCAKFPOOG DOOKDDOEPED, Action LDMHEHEFKNL)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		LCHJEOPGGJH = DOOKDDOEPED;
		PDFBJKDILIK = LDMHEHEFKNL;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JEBLJJPEMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemEmpty");
		EFHBKKGAFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemIcon");
		FMEKPEMHEAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemLocked");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		BGNOCCOFKLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardState");
		ADDKEJPEAJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardItem");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		NFBHGHHCDFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemInfo");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		HEODOENAGIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemType");
		KPONALPDKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Type1");
		BPECAGIDHFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Type2");
		LHMIOGEHLLD = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_ItemDes1");
		OBOHGDNPGMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemDes2");
		DJLKIECDOML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BuildPoint");
	}

	public void PKBKGFGNFBL(BPDEIIKJMKI OIAPNLFMIFI)
	{
		OJJGINDBBGO = OIAPNLFMIFI;
		if (OJJGINDBBGO == null)
		{
			JEBLJJPEMJL.gameObject.SetActive(value: true);
			EFHBKKGAFDC.gameObject.SetActive(value: false);
			FMEKPEMHEAF.gameObject.SetActive(value: false);
			NFBHGHHCDFL.gameObject.SetActive(value: false);
			FADLIAOMDFA.gameObject.SetActive(value: false);
			DJLKIECDOML.gameObject.SetActive(value: false);
		}
		else
		{
			JEBLJJPEMJL.gameObject.SetActive(value: false);
			if (OJJGINDBBGO.OCPCPAPOHFG())
			{
				EFHBKKGAFDC.gameObject.SetActive(value: false);
				FMEKPEMHEAF.gameObject.SetActive(value: true);
				FMEKPEMHEAF.sprite = APCFNMEIDEM.GAAKIGODILO(OJJGINDBBGO.MCNONMEEOEB);
			}
			else
			{
				EFHBKKGAFDC.gameObject.SetActive(value: true);
				EFHBKKGAFDC.sprite = APCFNMEIDEM.GAAKIGODILO(OJJGINDBBGO.MCNONMEEOEB);
				FMEKPEMHEAF.gameObject.SetActive(value: false);
			}
			NFBHGHHCDFL.gameObject.SetActive(value: true);
			EABBMBCPHCK.text = OJJGINDBBGO.MOLMKCBPIAH;
			EABBMBCPHCK.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)OJJGINDBBGO.IILPPJKCLIO);
			string text = OJJGINDBBGO.CFFKLEFDHLP();
			LHMIOGEHLLD.text = text;
			LHMIOGEHLLD.gameObject.SetActive(!string.IsNullOrEmpty(text));
			OBOHGDNPGMP.text = OJJGINDBBGO.AOGICOKKCMM();
			if (OJJGINDBBGO.LDDHHGFEBBI == DJDMCMGOFON.Chip)
			{
				HEODOENAGIC.gameObject.SetActive(value: true);
				if (OJJGINDBBGO.IKKFIHEJIJM == null || OJJGINDBBGO.IKKFIHEJIJM.Length == 0)
				{
					KPONALPDKBB.gameObject.SetActive(value: false);
				}
				else
				{
					KPONALPDKBB.gameObject.SetActive(value: true);
					if (JBPPDNOCLEH == null)
					{
						JBPPDNOCLEH = new GIPEPGHDCFB(KPONALPDKBB);
					}
					JBPPDNOCLEH.OBANEGIAPJH(OJJGINDBBGO.IKKFIHEJIJM[0]);
				}
				if (OJJGINDBBGO.OBMPCABEPHF == 0)
				{
					BPECAGIDHFI.gameObject.SetActive(value: false);
				}
				else
				{
					BPECAGIDHFI.gameObject.SetActive(value: true);
					if (BPHLMFPNMBH == null)
					{
						BPHLMFPNMBH = new GIPEPGHDCFB(BPECAGIDHFI);
					}
					BPHLMFPNMBH.EENGBLGJKBB(OJJGINDBBGO.OBMPCABEPHF);
				}
				Dictionary<uint, uint> dictionary = OJJGINDBBGO.ILCKBMDDDNH();
				if (dictionary == null || dictionary.Count == 0)
				{
					DJLKIECDOML.gameObject.SetActive(value: false);
				}
				else
				{
					DJLKIECDOML.gameObject.SetActive(value: true);
					JBEJHCCNODH();
					foreach (uint key in dictionary.Keys)
					{
						if (FFPIGGNICOC.PMEGHDFENGF(DJLKIECDOML, key, dictionary.get_Item(key), out var JBMGLMIFHMB))
						{
							ONJCFCKHAMB.Add(JBMGLMIFHMB);
						}
					}
				}
			}
			else
			{
				HEODOENAGIC.gameObject.SetActive(value: false);
				DJLKIECDOML.PNIJEOPHBEE();
				DJLKIECDOML.gameObject.SetActive(value: false);
			}
		}
		BLNADMDHGNK();
	}
}
