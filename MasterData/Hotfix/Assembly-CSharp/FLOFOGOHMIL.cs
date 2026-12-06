using System.Collections.Generic;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLOFOGOHMIL : CDENNMLBEGK
{
	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private Dictionary<uint, PBBCFNKALNM> HMOHCACJNME = new Dictionary<uint, PBBCFNKALNM>();

	protected uint IAFJDEFHFJK;

	private PBBCFNKALNM HEFCLFEOEEJ;

	private CACCBKBPOKJ CMLAEGKBDMM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform PBOCFJIKHEF;

	private Text AFEKJLEBMOB;

	private SuperGridScrollerController NFJJMANCHGC;

	private SuperGridScrollerController COMIAMNCIHJ;

	private SuperGridScrollerController CHOIHPFGMBK;

	private SuperGridScrollerController HFBPEMKGIDA;

	private ScrollListChild KOEMFPAPADA;

	private RectTransform OJANFECINNJ;

	private Animator IIELBLPBLKC;

	public PBBCFNKALNM JLKMOMMEIEI => HEFCLFEOEEJ;

	public override uint BNGIJKJJHPO
	{
		get
		{
			if (HEFCLFEOEEJ == null)
			{
				return 0u;
			}
			return HEFCLFEOEEJ.FKCKMFIFDGD;
		}
	}

	public ScrollListChild AAECOBLFBOL()
	{
		return KOEMFPAPADA;
	}

	public override void AFBMDCNKJCO(uint IHCHOJFOAAJ)
	{
		if (HEFCLFEOEEJ != null)
		{
			HEFCLFEOEEJ.BNMIMODLHDJ();
		}
		IAFJDEFHFJK = IHCHOJFOAAJ;
		HEFCLFEOEEJ = MMODBHDIDIG(IHCHOJFOAAJ);
		if (HEFCLFEOEEJ != null)
		{
			HEFCLFEOEEJ.FJCKNDEFDKB();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public SuperGridScrollerController BIEKNBPPFLK()
	{
		return CHOIHPFGMBK;
	}

	private PBBCFNKALNM MMODBHDIDIG(uint IHCHOJFOAAJ)
	{
		if (!HMOHCACJNME.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value = DJAKCAGIHKA(IHCHOJFOAAJ);
			HMOHCACJNME.Add(IHCHOJFOAAJ, value);
		}
		return value;
	}

	private void BHMGLFGDPGC(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA != CMLAEGKBDMM.HFECNFHCGGM)
		{
			IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
		}
		CMLAEGKBDMM.CHHNILKHJAH(KOKKEMABOMA);
	}

	public override void FJCKNDEFDKB()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		HEFCLFEOEEJ?.FJCKNDEFDKB();
	}

	public override void OOBMAFNFHCM()
	{
		HEFCLFEOEEJ?.OOBMAFNFHCM();
	}

	private PBBCFNKALNM DJAKCAGIHKA(uint IHCHOJFOAAJ)
	{
		LGKMAACCKOO lGKMAACCKOO = (LGKMAACCKOO)LKPKEOCIFAI.JNFGLGOINLH.GetDataById(IHCHOJFOAAJ).GFJBMGCOCDC[0];
		PBBCFNKALNM pBBCFNKALNM = null;
		switch (lGKMAACCKOO)
		{
		case LGKMAACCKOO.PlayerAvatar:
			pBBCFNKALNM = new FMAKLGJJICM();
			break;
		case LGKMAACCKOO.PlayerFrame:
			pBBCFNKALNM = new LPGDJILDBNK();
			break;
		case LGKMAACCKOO.Title:
			pBBCFNKALNM = new BCNLKBGNLIG();
			break;
		case LGKMAACCKOO.PlayerCard:
			pBBCFNKALNM = new ELMOGJOPJKK();
			break;
		case LGKMAACCKOO.WeaponModSkin:
			pBBCFNKALNM = new CHPABGIEOPC();
			break;
		}
		if (pBBCFNKALNM != null)
		{
			pBBCFNKALNM.JKGNAIHEHCG(this);
			pBBCFNKALNM.LPGHBBNLIFA();
			pBBCFNKALNM.OANHBILFNNH(BHMGLFGDPGC);
		}
		return pBBCFNKALNM;
	}

	public override void EMOKGFCIBIH(uint HNDJFLMBJMI)
	{
		if (HEFCLFEOEEJ != null)
		{
			HEFCLFEOEEJ.PPHAKHOOIOD(HNDJFLMBJMI);
		}
	}

	public FLOFOGOHMIL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NFJJMANCHGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		COMIAMNCIHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		CHOIHPFGMBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		HFBPEMKGIDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		CMLAEGKBDMM = new CACCBKBPOKJ(OJANFECINNJ);
	}

	public SuperGridScrollerController JHJNJDJIJBH()
	{
		return COMIAMNCIHJ;
	}

	public void IAFAKCGDJNO(int INBEPFFJIJG)
	{
		AFEKJLEBMOB.text = HOMJKCMHFCE.OEFJKLGKDEC(590001, INBEPFFJIJG);
	}

	public void CNKLBGJDCPN(bool JCKLKPMBLED)
	{
		PBOCFJIKHEF.KJKHOEOBEPE(JCKLKPMBLED);
	}

	public override void BNMIMODLHDJ()
	{
		HEFCLFEOEEJ?.BNMIMODLHDJ();
		HEFCLFEOEEJ = null;
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public SuperGridScrollerController AODKOJBJGEC()
	{
		return NFJJMANCHGC;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PBOCFJIKHEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ListNone");
		AFEKJLEBMOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnlockNum");
		NFJJMANCHGC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_SmallIconList");
		COMIAMNCIHJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_IdCardTitleList");
		CHOIHPFGMBK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_PlayerCardList");
		HFBPEMKGIDA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_WeaponSkinList");
		KOEMFPAPADA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Screen");
		OJANFECINNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemDetail");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public override void GCOIBHGFMOC()
	{
		if (HEFCLFEOEEJ != null)
		{
			HEFCLFEOEEJ.BNMIMODLHDJ();
			HEFCLFEOEEJ = null;
		}
		foreach (KeyValuePair<uint, PBBCFNKALNM> item in HMOHCACJNME)
		{
			item.Value?.GCOIBHGFMOC();
		}
		HMOHCACJNME.Clear();
		CMLAEGKBDMM.MHEEICBDOEE();
		CMLAEGKBDMM = null;
	}

	public SuperGridScrollerController HGILCMFLJDC()
	{
		return HFBPEMKGIDA;
	}
}
