using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class MJALMAEFJNM : FODCEHNFLBG
{
	private static readonly List<NJLCPAIDHHI> PIDHEMNFMKN;

	private static readonly Dictionary<uint, NJLCPAIDHHI> APNDFHDJCEG;

	private List<MAKJIIPLNFH> JLPEEMCDHFC = new List<MAKJIIPLNFH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController MJNHCDOACFO;

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void CEAPJJAFNFD()
	{
		JLPEEMCDHFC.Clear();
		Dictionary<uint, string> dictionary = FENIABMCCLJ();
		LKPKEOCIFAI.JNNOMDOJPJK.ForcePreLoadAll();
		List<DGNBLJCCFNF> list = LKPKEOCIFAI.JNNOMDOJPJK.GetList();
		if (list == null)
		{
			return;
		}
		foreach (NJLCPAIDHHI item in PIDHEMNFMKN)
		{
			dictionary.TryGetValue(item.NLCEOGLCJCH, out var value);
			List<MAKJIIPLNFH> list2 = item.AIAHCFENFGM(list, value);
			for (int i = 0; i < list2.Count; i++)
			{
				MAKJIIPLNFH mAKJIIPLNFH = list2.get_Item(i);
				if (item.FFCPKNEIDJI(mAKJIIPLNFH.IHCHOJFOAAJ))
				{
					mAKJIIPLNFH.NIIFDJDJMNP = item.CCBGKAOAONN(mAKJIIPLNFH, out var DHNBGBLLJDH);
					mAKJIIPLNFH.DHNBGBLLJDH = DHNBGBLLJDH;
					JLPEEMCDHFC.Add(mAKJIIPLNFH);
				}
			}
		}
		JLPEEMCDHFC.Sort((MAKJIIPLNFH a, MAKJIIPLNFH b) => b.CJNEODFGAGP.CompareTo(a.CJNEODFGAGP));
		ACICCCDGLIF = JLPEEMCDHFC.Count == 0;
		MJNHCDOACFO.FHFAPLPACHG(JLPEEMCDHFC.Count);
		MJNHCDOACFO.OOBMAFNFHCM();
		MJNHCDOACFO.CHMBEHKCGJE(0);
		MJNHCDOACFO.HCGEOCMKBIB();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	protected override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public bool KMMLDBLNKBN()
	{
		LKPKEOCIFAI.JNNOMDOJPJK.ForcePreLoadAll();
		List<DGNBLJCCFNF> list = LKPKEOCIFAI.JNNOMDOJPJK.GetList();
		if (list == null)
		{
			return false;
		}
		foreach (DGNBLJCCFNF item in list)
		{
			if (APNDFHDJCEG.TryGetValue(item.MMPBBFEFAJN, out var value) && value.FFCPKNEIDJI(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		KKNCFPPBKIL iMBDBDFDNLH = new KKNCFPPBKIL(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public MJALMAEFJNM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		SuperGridScrollerController mJNHCDOACFO = MJNHCDOACFO;
		mJNHCDOACFO.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(mJNHCDOACFO.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController mJNHCDOACFO2 = MJNHCDOACFO;
		mJNHCDOACFO2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(mJNHCDOACFO2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	public override void OHFINPJHGHO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override void HEKGDJBHLCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		SuperGridScrollerController mJNHCDOACFO = MJNHCDOACFO;
		mJNHCDOACFO.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(mJNHCDOACFO.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController mJNHCDOACFO2 = MJNHCDOACFO;
		mJNHCDOACFO2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(mJNHCDOACFO2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
		JLPEEMCDHFC.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MJNHCDOACFO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGrid_list");
	}

	private void EGIGIHFOPCP(uint PAPJDGEPNMB, uint IHCHOJFOAAJ, uint HDJGHIGNODI)
	{
		if (!APNDFHDJCEG.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		if (!value.FFCPKNEIDJI(IHCHOJFOAAJ))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103604));
			CEAPJJAFNFD();
			return;
		}
		if (PAPJDGEPNMB == 1)
		{
			Singleton<MKEEOCNKMMM>.Instance.JGJFBBPPKHD(IHCHOJFOAAJ);
		}
		OIIOOCMHDAO.FKFDJMPHOPJ(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM, 2u, IHCHOJFOAAJ);
		value.LFOBCGNGCPB(HDJGHIGNODI, IHCHOJFOAAJ);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.DMLAAAJAFLL is KKNCFPPBKIL kKNCFPPBKIL)
		{
			kKNCFPPBKIL.PKBKGFGNFBL(JLPEEMCDHFC.get_Item(JFDBEBMJNEE), EGIGIHFOPCP);
			kKNCFPPBKIL.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	static MJALMAEFJNM()
	{
		PIDHEMNFMKN = new List<NJLCPAIDHHI>
		{
			new HDNKLCIDFDE(),
			new BIBBMOBOFGO(),
			new APCODCGLJFC(),
			new FKCCPDHJAKL(),
			new CAAKKFHGFCA()
		};
		APNDFHDJCEG = new Dictionary<uint, NJLCPAIDHHI>();
		foreach (NJLCPAIDHHI item in PIDHEMNFMKN)
		{
			APNDFHDJCEG.set_Item(item.NLCEOGLCJCH, item);
		}
	}

	private static Dictionary<uint, string> FENIABMCCLJ()
	{
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		LKPKEOCIFAI.PNMAKKIHPGE.ForcePreLoadAll();
		List<JFGJJFOPMKM> list = LKPKEOCIFAI.PNMAKKIHPGE.GetList();
		if (list != null)
		{
			foreach (JFGJJFOPMKM item in list)
			{
				dictionary.set_Item(item.MMPBBFEFAJN, JPKBLHJDOAI.MEKONCAOKFG(item.IGHOOGIMNNI));
			}
		}
		return dictionary;
	}
}
