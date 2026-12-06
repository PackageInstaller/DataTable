using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBLPFAPPIEE
{
	private uint HNPMAKOFEGO;

	private uint BBADBPKMNDA;

	private List<uint> ENGLDJLAEEG = new List<uint>();

	private List<JEPANPMDMCK> AMFONDPKKJB = new List<JEPANPMDMCK>();

	private Dictionary<uint, bool> HMACCGJFGOK = new Dictionary<uint, bool>();

	private Action OEJGMACPIOE;

	private Action<List<uint>> OHGNMLCHPAA;

	private List<EOICOPLMKAL> DJLFGDPMBPO = new List<EOICOPLMKAL>();

	private List<OCPPHIPFHDH> FKKDFJHJHOL = new List<OCPPHIPFHDH>();

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Button BPJLKLNNENP;

	private ScrollListChild GDMMGACJHNK;

	private Button HLBCLDBCECP;

	private Button JJANDLPLIGB;

	private SuperGridScrollerController CMKMNMPAKDE;

	public LBLPFAPPIEE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CEAOGPBKIMD(Action ONGLEOAAJGK)
	{
		OEJGMACPIOE = ONGLEOAAJGK;
	}

	private void KFCMFJDMEJO(GameObject PJIBLJBPEAO)
	{
		PKCLGPIMBFH();
		JAMNCFNCEBB();
		if (OHGNMLCHPAA != null)
		{
			OHGNMLCHPAA(ENGLDJLAEEG);
		}
	}

	private void LMCHADAANCG()
	{
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO).MLJPPGGOMCA)
		{
			OCPPHIPFHDH oCPPHIPFHDH = new OCPPHIPFHDH(FAALMOIFKAC.GHHMGPGKEBD());
			oCPPHIPFHDH.PKBKGFGNFBL(item.Key, item.Value);
			FKKDFJHJHOL.Add(oCPPHIPFHDH);
		}
	}

	public void MOKJNFAAKFB(Action<List<uint>> GDIHAAFMBEL)
	{
		OHGNMLCHPAA = GDIHAAFMBEL;
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		JEPANPMDMCK iMBDBDFDNLH = new JEPANPMDMCK(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(JJANDLPLIGB).onClick = KFCMFJDMEJO;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = KPEEPFJDGAN;
	}

	private void MDEOHDGLICJ()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	public void MHEEICBDOEE()
	{
		PKCLGPIMBFH();
		JAMNCFNCEBB();
	}

	public void PKBKGFGNFBL(uint BBADBPKMNDA, uint HNPMAKOFEGO, AJDICLBNJGB JCEIECIHNLE)
	{
		this.HNPMAKOFEGO = HNPMAKOFEGO;
		this.BBADBPKMNDA = BBADBPKMNDA;
		OJEBPCEDGBL();
		LMCHADAANCG();
		GNNCNCANEBE(JCEIECIHNLE);
		MDEOHDGLICJ();
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private int GJHJMJMJCLI(EOICOPLMKAL ACCGGGPIHAM, EOICOPLMKAL FMDHHEJLPML)
	{
		int num = Singleton<EJIIEGCBHND>.Instance.GJGOLBJHEBA(BBADBPKMNDA, ACCGGGPIHAM.GOPBIHCCKAD.IHCHOJFOAAJ);
		int num2 = Singleton<EJIIEGCBHND>.Instance.GJGOLBJHEBA(BBADBPKMNDA, FMDHHEJLPML.GOPBIHCCKAD.IHCHOJFOAAJ);
		if (num == num2)
		{
			int num3 = Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(HNPMAKOFEGO, ACCGGGPIHAM.GOPBIHCCKAD.IHCHOJFOAAJ);
			int num4 = Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(HNPMAKOFEGO, FMDHHEJLPML.GOPBIHCCKAD.IHCHOJFOAAJ);
			if (num3 == num4)
			{
				return -ACCGGGPIHAM.GOPBIHCCKAD.LLHOLOLDGHL.CompareTo(FMDHHEJLPML.GOPBIHCCKAD.LLHOLOLDGHL);
			}
			return -num3.CompareTo(num4);
		}
		return num.CompareTo(num2);
	}

	private void PKCLGPIMBFH()
	{
		for (int i = 0; i < FKKDFJHJHOL.Count; i++)
		{
			FKKDFJHJHOL.get_Item(i).MHEEICBDOEE();
		}
		FKKDFJHJHOL.Clear();
	}

	private void GNNCNCANEBE(AJDICLBNJGB JCEIECIHNLE)
	{
		HMACCGJFGOK.Clear();
		ENGLDJLAEEG.Clear();
		AMFONDPKKJB.Clear();
		for (int i = 0; i < JCEIECIHNLE.CBACMAKAJEF().Count; i++)
		{
			HMACCGJFGOK.Add(JCEIECIHNLE.CBACMAKAJEF().get_Item(i), value: true);
			ENGLDJLAEEG.Add(JCEIECIHNLE.CBACMAKAJEF().get_Item(i));
		}
		DJLFGDPMBPO.Clear();
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		for (int j = 0; j < list.Count; j++)
		{
			DJLFGDPMBPO.Add(list.get_Item(j));
		}
		DJLFGDPMBPO.Sort(GJHJMJMJCLI);
		CMKMNMPAKDE.NDHGHLJMJKB = DJLFGDPMBPO.Count;
		Singleton<MessageSystemEx>.Instance.SendMessage(1854u, this, ENGLDJLAEEG);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JAMNCFNCEBB()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem MHKAFCPGLBK)
	{
		EOICOPLMKAL eOICOPLMKAL = DJLFGDPMBPO.get_Item(JFDBEBMJNEE);
		JEPANPMDMCK jEPANPMDMCK = (JEPANPMDMCK)MHKAFCPGLBK.DMLAAAJAFLL;
		jEPANPMDMCK.PKBKGFGNFBL(eOICOPLMKAL);
		jEPANPMDMCK.GAMHCHLKMLK(IDJOLHPECMD: false);
		jEPANPMDMCK.COGMGLANOMN(IDJOLHPECMD: false);
		jEPANPMDMCK.BIAOPJMJOEO(HELCBHNOENN);
		bool flag = false;
		for (int i = 0; i < ENGLDJLAEEG.Count; i++)
		{
			if (ENGLDJLAEEG.get_Item(i) == eOICOPLMKAL.IHCHOJFOAAJ)
			{
				flag = true;
				break;
			}
		}
		jEPANPMDMCK.OCJHPGDFPFE(flag);
		if (flag)
		{
			AMFONDPKKJB.Add(jEPANPMDMCK);
		}
		jEPANPMDMCK.HKLJHEHMBNB(Singleton<EJIIEGCBHND>.Instance.GJGOLBJHEBA(BBADBPKMNDA, eOICOPLMKAL.GOPBIHCCKAD.IHCHOJFOAAJ) < 0);
		jEPANPMDMCK.HGPHDADPPGC(Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(HNPMAKOFEGO, eOICOPLMKAL.GOPBIHCCKAD.IHCHOJFOAAJ) > 0);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BPJLKLNNENP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpTitle");
		GDMMGACJHNK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentRight");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void KPEEPFJDGAN(GameObject PJIBLJBPEAO)
	{
		PKCLGPIMBFH();
		JAMNCFNCEBB();
		if (OEJGMACPIOE != null)
		{
			OEJGMACPIOE();
		}
	}

	private void HELCBHNOENN(uint GLMHFKJLMDP, JEPANPMDMCK OIAPNLFMIFI)
	{
		if (Singleton<EJIIEGCBHND>.Instance.GJGOLBJHEBA(BBADBPKMNDA, GLMHFKJLMDP) > 0)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260208));
			return;
		}
		bool flag = false;
		for (int i = 0; i < ENGLDJLAEEG.Count; i++)
		{
			if (ENGLDJLAEEG.get_Item(i) == GLMHFKJLMDP)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			OIAPNLFMIFI.OCJHPGDFPFE(AEGBDPPNNHC: false);
			ENGLDJLAEEG.Remove(GLMHFKJLMDP);
			AMFONDPKKJB.Remove(OIAPNLFMIFI);
		}
		else
		{
			OIAPNLFMIFI.OCJHPGDFPFE(AEGBDPPNNHC: true);
			ENGLDJLAEEG.Add(GLMHFKJLMDP);
			AMFONDPKKJB.Add(OIAPNLFMIFI);
		}
		if (ENGLDJLAEEG.Count > 2)
		{
			uint num = ENGLDJLAEEG.get_Item(0);
			for (int num2 = AMFONDPKKJB.Count - 1; num2 >= 0; num2--)
			{
				if (AMFONDPKKJB.get_Item(num2).LDIAODDCMCN() == num)
				{
					AMFONDPKKJB.get_Item(num2).OCJHPGDFPFE(AEGBDPPNNHC: false);
					AMFONDPKKJB.RemoveAt(num2);
				}
			}
			ENGLDJLAEEG.RemoveAt(0);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1854u, this, ENGLDJLAEEG);
	}
}
