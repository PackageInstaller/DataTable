using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.UI;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JAAFFNDOCMN : global::ONKMKGKDLOA<ECKPDENBBGO>
{
	[CompilerGenerated]
	private uint DIGEDPHCFAK__BackingField;

	private List<uint> PINLMPPKELI;

	private MKIHAIJBCMN FMHLFLJDGJP;

	private Dictionary<uint, MKIHAIJBCMN> HLOCKIBHKCK = new Dictionary<uint, MKIHAIJBCMN>();

	private uint AHAPIGFEBME;

	private HNJIOCHGLFH JABNPAIGCGC;

	private GFDKEMKLHIO FMKLIFIKEOO;

	private LNAEADIFHKO PCAEJDPPFBI;

	private ECKPDENBBGO NENGOOHEDMN;

	private List<BBIPLPPPFFN> JCPCIDBBCPH = new List<BBIPLPPPFFN>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Text ALECGJNLLNK;

	private RectTransform EKAHKLJGJJD;

	private RectTransform JBDKODENGBH;

	private RectTransform PMHJJPOIMJG;

	private AutoScrollFade APFKKCIFIAE;

	private Text CELEOBIMJCP;

	private Text MDPHBEDHNFI;

	private SuperChatScrollerController INEIBJCNMMH;

	private SuperGridScrollerController LCBGLCBFFKE;

	private ScrollListChild LAMJAOGEIKG;

	private RectTransform ECJJMIACKLD;

	private RectTransform HOBOFMAOBED;

	private RectTransform DLKGNKNFGEA;

	private RectTransform EPKGJKOCCHB;

	private RectTransform KLLKFNFDPAL;

	private RectTransform MJNMOABIPNP;

	private RectTransform GHPFPPDGMOF;

	private GFButton FICLGDNOJNP;

	private RectTransform LLACJJKIENL;

	public uint DHFCGBJBGPO
	{
		[CompilerGenerated]
		get
		{
			return DIGEDPHCFAK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIGEDPHCFAK__BackingField = value;
		}
	}

	public void MDIBIGNDGLB(string CMPHGCHDMGC)
	{
		CELEOBIMJCP.text = CMPHGCHDMGC;
	}

	private void LPGHBBNLIFA()
	{
		long count = LKPKEOCIFAI.NKKBHFIHHPH.Count;
		PINLMPPKELI = new List<uint>((int)count);
		for (int i = 0; i < count; i++)
		{
			KJGJNJCAAPF dataByIndex = LKPKEOCIFAI.NKKBHFIHHPH.GetDataByIndex(i);
			if (HOMJKCMHFCE.LCKCNCHCODK(dataByIndex.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.RepositoryCategory))
			{
				PINLMPPKELI.Add(dataByIndex.IHCHOJFOAAJ);
			}
		}
		PINLMPPKELI.Sort((uint l, uint r) =>
		{
			/*Error: starg 252 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xF5*/;
		});
		DHFCGBJBGPO = PINLMPPKELI.get_Item(0);
		JABNPAIGCGC = HNJIOCHGLFH.CPHAJOBJLKL(LCBGLCBFFKE);
		FMKLIFIKEOO = GFDKEMKLHIO.CPHAJOBJLKL(INEIBJCNMMH);
		PCAEJDPPFBI = new LNAEADIFHKO(LAMJAOGEIKG.JBJILGPFMHJ());
		PCAEJDPPFBI.MDIBIGNDGLB(HOMJKCMHFCE.OEFJKLGKDEC(620023));
	}

	public void BJJLEPJGOPA(bool ECACABAAFDJ)
	{
		LCBGLCBFFKE.KJKHOEOBEPE(ECACABAAFDJ);
		INEIBJCNMMH.KJKHOEOBEPE(!ECACABAAFDJ);
	}

	public void KBGGNFGDKCJ(Action<int, MJHJCPICCOD> LLHKFFILLFN)
	{
		JABNPAIGCGC.CAPEJFELBFA(LLHKFFILLFN);
	}

	public void FALEJHDBIMD(int CCFNJIAIHMB, bool MOEHOCDECKG = true)
	{
		BJJLEPJGOPA(ECACABAAFDJ: true);
		JABNPAIGCGC.FHFAPLPACHG(CCFNJIAIHMB, MOEHOCDECKG);
	}

	protected override void FLIIGJBBNIH()
	{
		base.FLIIGJBBNIH();
		BBDCEMEMHDO();
	}

	public void LKBIGOJMJJH(bool ECACABAAFDJ)
	{
		EPKGJKOCCHB.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void CNKLBGJDCPN(bool JCKLKPMBLED)
	{
		CELEOBIMJCP.KJKHOEOBEPE(JCKLKPMBLED);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5016u, FAOHBHKJDIL);
		DHFCGBJBGPO = JPCDKDEOKMG.JGHGDIKNMMP;
		if (!PINLMPPKELI.Contains(DHFCGBJBGPO))
		{
			DHFCGBJBGPO = PINLMPPKELI.get_Item(0);
		}
		JPCDKDEOKMG.FBPFEKEECCC();
		JPCDKDEOKMG.FAGCHIEFAGH(GKKMEBEBOOK);
		BBDCEMEMHDO();
		JPCDKDEOKMG.ABFGIJBNAME(DHFCGBJBGPO);
		if (NENGOOHEDMN != null)
		{
			UIElementSwitch.IIPEHNHLNBH(KLLKFNFDPAL.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, NENGOOHEDMN.HBLHNNFHPGA().transform.parent.gameObject);
			UIElementSwitch.IIPEHNHLNBH(MJNMOABIPNP.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, NENGOOHEDMN.MBCBGHCIIBE().transform.parent.gameObject);
			UIElementSwitch.IIPEHNHLNBH(GHPFPPDGMOF.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, NENGOOHEDMN.BKPCCPOCJGE().transform.parent.gameObject);
		}
		return base.ABFGFMNBKDO();
	}

	protected override UniTask HAPIHHEIADM()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(5016u, FAOHBHKJDIL);
		JPCDKDEOKMG.BIEGPIMMNPM(DHFCGBJBGPO);
		JPCDKDEOKMG.FAGCHIEFAGH(null);
		JPCDKDEOKMG.KCHDALJJOCG();
		if (NENGOOHEDMN != null)
		{
			UIElementSwitch.GDGBBEMKABF(KLLKFNFDPAL.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
			UIElementSwitch.GDGBBEMKABF(MJNMOABIPNP.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
			UIElementSwitch.GDGBBEMKABF(GHPFPPDGMOF.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		}
		return base.HAPIHHEIADM();
	}

	public void EKPIHELLMDC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HOBOFMAOBED).onClick = null;
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void OIBBAEKOIHA(ButtonEventTriggerListener.KLCLKGNOJHB FAPMMFAGJFE)
	{
		MHCKECCEIAH.DCCGIKDBLPO(FICLGDNOJNP).onClick = FAPMMFAGJFE;
	}

	public void ILBGKNFCFKP(bool KGLHBNLBMMA)
	{
		LLACJJKIENL.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void HNJLHHJKHHK(bool ECACABAAFDJ)
	{
		LCBGLCBFFKE.KJKHOEOBEPE(!ECACABAAFDJ);
		INEIBJCNMMH.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void JFFLKDHPLHK(ButtonEventTriggerListener.KLCLKGNOJHB FAPMMFAGJFE)
	{
		MHCKECCEIAH.DCCGIKDBLPO(HOBOFMAOBED).onClick = FAPMMFAGJFE;
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void JNJGCDGMFLM(Func<int, NOADNCDGBHJ, int> OKFDLLPMFNP)
	{
		FMKLIFIKEOO.JPOJIOKHCIC(OKFDLLPMFNP);
	}

	private void FAOHBHKJDIL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JCPCIDBBCPH.Clear();
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is List<BBIPLPPPFFN> list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			BBIPLPPPFFN bBIPLPPPFFN = list.get_Item(i);
			if (bBIPLPPPFFN != null)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(bBIPLPPPFFN.CICBJAGANKJ);
				if (dataById != null && dataById.LHDBHFGNLEJ != 0)
				{
					JCPCIDBBCPH.Add(bBIPLPPPFFN);
				}
			}
		}
		if (JCPCIDBBCPH.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComExpirationPopDialog, JCPCIDBBCPH);
		}
	}

	public void KIPOFDBFIPE(int JFDBEBMJNEE)
	{
		JABNPAIGCGC.CHMBEHKCGJE(JFDBEBMJNEE);
	}

	public void IBOGEKPICKM()
	{
		JABNPAIGCGC.OOBMAFNFHCM();
	}

	public void GECLDGFHCHI(Action<int, int, MJHJCPICCOD> LLHKFFILLFN)
	{
		FMKLIFIKEOO.CAPEJFELBFA(LLHKFFILLFN);
	}

	private MKIHAIJBCMN NAFEKOCCLMC(uint HNDJFLMBJMI)
	{
		if (!HLOCKIBHKCK.TryGetValue(HNDJFLMBJMI, out var value))
		{
			value = ONCJECPDHBM(HNDJFLMBJMI);
			value.OIPCKLCEBPL(this);
			HLOCKIBHKCK.Add(HNDJFLMBJMI, value);
		}
		return value;
	}

	public void EHIPDIGOGID(bool KGLHBNLBMMA)
	{
		JBDKODENGBH.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void ANMEMMOFLPD(int CCFNJIAIHMB, int HIDMHKCBMGC = 0)
	{
		if (HIDMHKCBMGC > 0)
		{
			ALECGJNLLNK.text = $"{CCFNJIAIHMB}/{HIDMHKCBMGC}";
		}
		else
		{
			ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
		}
	}

	private void GKKMEBEBOOK(uint IHCHOJFOAAJ)
	{
		DHFCGBJBGPO = IHCHOJFOAAJ;
		FMHLFLJDGJP?.BNMIMODLHDJ();
		FMHLFLJDGJP = NAFEKOCCLMC(IHCHOJFOAAJ);
		if (FMHLFLJDGJP != null)
		{
			FMHLFLJDGJP.DEGCBMAADCG(IHCHOJFOAAJ);
			FMHLFLJDGJP.FJCKNDEFDKB();
		}
	}

	public override void OOBMAFNFHCM()
	{
		FMHLFLJDGJP?.OOBMAFNFHCM();
	}

	public GameObject ADOAMOFNPGJ()
	{
		return EKAHKLJGJJD.gameObject;
	}

	public void DBBCEGIMGNE(bool IDJOLHPECMD)
	{
		ECJJMIACKLD.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void ENPDKAEICHB(string FGEANDDHBBM)
	{
		MDPHBEDHNFI.text = FGEANDDHBBM;
	}

	protected override void IBFLLHDMMKE()
	{
		PCAEJDPPFBI.MHEEICBDOEE();
		FMHLFLJDGJP?.BNMIMODLHDJ();
		foreach (KeyValuePair<uint, MKIHAIJBCMN> item in HLOCKIBHKCK)
		{
			if (item.Value != null)
			{
				item.Value.GCOIBHGFMOC();
			}
		}
		JABNPAIGCGC.GCOIBHGFMOC();
		FMKLIFIKEOO.GCOIBHGFMOC();
		base.IBFLLHDMMKE();
	}

	public JAAFFNDOCMN(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPGHBBNLIFA();
		NENGOOHEDMN = NMMILDIJDLE as ECKPDENBBGO;
	}

	public void OPDKBOJEANJ(int GAABCPPOCFB, bool MOEHOCDECKG = true)
	{
		HNJLHHJKHHK(ECACABAAFDJ: true);
		FMKLIFIKEOO.FHFAPLPACHG(GAABCPPOCFB, MOEHOCDECKG);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EKAHKLJGJJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreenOther");
		JBDKODENGBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomOther");
		PMHJJPOIMJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OwnNumRoot");
		APFKKCIFIAE = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade");
		CELEOBIMJCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EmptyItem");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		INEIBJCNMMH = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_GroupItem");
		LCBGLCBFFKE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_NormalItem");
		LAMJAOGEIKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_ItemInfo");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		HOBOFMAOBED = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Lock");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		EPKGJKOCCHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("_lockingBtnRedPoint");
		KLLKFNFDPAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHome_PS");
		MJNMOABIPNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDescription_PS");
		GHPFPPDGMOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack_PS");
		FICLGDNOJNP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BatchUse");
		LLACJJKIENL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BatchUse");
	}

	public void HBEEEGLLFAN(int JFDBEBMJNEE)
	{
		FMKLIFIKEOO.CHMBEHKCGJE(JFDBEBMJNEE);
	}

	private void BBDCEMEMHDO()
	{
		JPCDKDEOKMG.FBPFEKEECCC();
		JPCDKDEOKMG.BBLFHHNPDBI(PINLMPPKELI);
		JPCDKDEOKMG.AAEBONIGLBC(DHFCGBJBGPO);
	}

	public void MEEPDDCNLJA()
	{
		JABNPAIGCGC.PPMCEJNKMAK();
		FMKLIFIKEOO.PPMCEJNKMAK();
	}

	public void CKAPEIBOKFN()
	{
		FMKLIFIKEOO.OOBMAFNFHCM();
	}

	public LNAEADIFHKO GFCKKOMNKPG()
	{
		return PCAEJDPPFBI;
	}

	private MKIHAIJBCMN ONCJECPDHBM(uint HNDJFLMBJMI)
	{
		return HNDJFLMBJMI switch
		{
			3u => (MKIHAIJBCMN)new APKNAOPDLMJ(), 
			6u => new AHPDHLELIHC(), 
			8u => new FNGIHHGGOLP(), 
			12u => new FAIKGLNHLCP(), 
			13u => new MHLHNDIKBKD(), 
			14u => new EEPNJDBFIEK(), 
			15u => new CJIGOHEMJEA(), 
			_ => new PLICICKOCEF(), 
		};
	}

	protected override void NIMKNBBCKNB()
	{
		base.NIMKNBBCKNB();
		BBDCEMEMHDO();
	}
}
