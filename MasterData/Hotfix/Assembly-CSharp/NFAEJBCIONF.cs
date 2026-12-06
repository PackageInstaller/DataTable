using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NFAEJBCIONF : EHKDLBMHLFP
{
	private ECPNNEMNJAM FJOHFBDLKDH;

	private JAPBEJJGPOK EMHPBBIJHKE;

	private JAPBEJJGPOK JLJNMDODHLN;

	private JAPBEJJGPOK GOBAPAMEOIE;

	private JAPBEJJGPOK[] MGGAMAAKFEI = new JAPBEJJGPOK[3];

	private Dictionary<int, bool> DBMPMEEOOED = new Dictionary<int, bool>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private UICountdown MDJHMONOKAJ;

	private Button CLGCPGOHAND;

	private Text PDAHDKFFOAA;

	private ScrollListChild DCILBLCMKHL;

	private ScrollListChild LGLGGDIFPJJ;

	private ScrollListChild GJDHNMCBIHE;

	private GFButton GGMOOAPGDEF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private RectTransform GNKBEFFADIE;

	private RectTransform NIMDBGMMDAG;

	private RectTransform GDBADMBODGN;

	private RectTransform JHCAJOEGEAF;

	private GFButton OGBAEAOLHKP;

	private void MEGBENKDIPG()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FJOHFBDLKDH.HADLJHNHFNC);
		HFNPHAELKID.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		MDJHMONOKAJ.GMBABDPHHIL(FJOHFBDLKDH.ONICPOLHFEP);
		int num = Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(FJOHFBDLKDH.HADLJHNHFNC);
		string arg = "<color=#F26C1C> " + num + " </color>";
		PDAHDKFFOAA.text = HOMJKCMHFCE.OEFJKLGKDEC(260185) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260189), arg);
	}

	private void MOHPLJMFFCL(bool GBDIEGOIIHH = true)
	{
		GNKBEFFADIE.gameObject.SetActive(value: true);
		NIMDBGMMDAG.gameObject.SetActive(value: false);
		GDBADMBODGN.gameObject.SetActive(value: true);
		JHCAJOEGEAF.gameObject.SetActive(value: false);
		if (GBDIEGOIIHH)
		{
			MNBMKPCGGPL();
		}
		else
		{
			CNNBMPILCFE();
		}
	}

	private void CNNBMPILCFE()
	{
		EMHPBBIJHKE?.JFDGPGHLCKL();
		JLJNMDODHLN?.JFDGPGHLCKL();
		GOBAPAMEOIE?.JFDGPGHLCKL();
	}

	private void HMJLHDIJDNK()
	{
		Transform iIHMKDNGOAA = DCILBLCMKHL.GHHMGPGKEBD();
		EMHPBBIJHKE = new JAPBEJJGPOK(iIHMKDNGOAA);
		EMHPBBIJHKE.IKFEKJOELCN(1);
		Transform iIHMKDNGOAA2 = LGLGGDIFPJJ.GHHMGPGKEBD();
		JLJNMDODHLN = new JAPBEJJGPOK(iIHMKDNGOAA2);
		JLJNMDODHLN.IKFEKJOELCN(2);
		Transform iIHMKDNGOAA3 = GJDHNMCBIHE.GHHMGPGKEBD();
		GOBAPAMEOIE = new JAPBEJJGPOK(iIHMKDNGOAA3);
		GOBAPAMEOIE.IKFEKJOELCN(3);
		MGGAMAAKFEI[0] = EMHPBBIJHKE;
		MGGAMAAKFEI[1] = JLJNMDODHLN;
		MGGAMAAKFEI[2] = GOBAPAMEOIE;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == -1000001)
		{
			PPLLHILLAJP();
		}
	}

	private void CFGCMHLILLK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchMainPanel);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1850u, FCPGEMOKGNF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1851u, KFKGJKDJKHP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1852u, LDKBPEJGPEH);
	}

	private void IDFFFJAIBBE()
	{
		bool flag = Singleton<EJIIEGCBHND>.Instance.IDIHIHDEHBI(FJOHFBDLKDH.HADLJHNHFNC);
		GGMOOAPGDEF.gameObject.SetActive(!flag);
		OGBAEAOLHKP.gameObject.SetActive(flag);
	}

	private void GEDELEIGCHC(GameObject PJIBLJBPEAO)
	{
		CHFEIMJKBNL cHFEIMJKBNL = new CHFEIMJKBNL
		{
			HADLJHNHFNC = FJOHFBDLKDH.HADLJHNHFNC,
			ONICPOLHFEP = FJOHFBDLKDH.ONICPOLHFEP
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDispatchRewardDialog, cHFEIMJKBNL);
	}

	public NFAEJBCIONF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			FJOHFBDLKDH = (ECPNNEMNJAM)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void JENFLAEFFGL()
	{
		if (Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(FJOHFBDLKDH.HADLJHNHFNC) <= 0 && !Singleton<EJIIEGCBHND>.Instance.MDMPIKODAEI(FJOHFBDLKDH.HADLJHNHFNC))
		{
			EMHPBBIJHKE?.GPJAABGACEG();
			JLJNMDODHLN?.GPJAABGACEG();
			GOBAPAMEOIE?.GPJAABGACEG();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KFKGJKDJKHP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDispatchNewMissionDialog, num);
	}

	private void PPLLHILLAJP()
	{
		if (Singleton<EJIIEGCBHND>.Instance.ABDDEHAOMMC(FJOHFBDLKDH.HADLJHNHFNC))
		{
			MOHPLJMFFCL();
			MEGBENKDIPG();
			return;
		}
		if (Singleton<EJIIEGCBHND>.Instance.IHLIAHAAOMJ(FJOHFBDLKDH.HADLJHNHFNC))
		{
			NDEHGADGEBH();
			MEGBENKDIPG();
			return;
		}
		AIJHMEHAMCD();
		MEGBENKDIPG();
		HMJLHDIJDNK();
		ADDCKHDEKML(HGMOECODLKA: true);
		BKLNOBHICGJ();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1850u, FCPGEMOKGNF);
		Singleton<MessageSystemEx>.Instance.AddListener(1851u, KFKGJKDJKHP);
		Singleton<MessageSystemEx>.Instance.AddListener(1852u, LDKBPEJGPEH);
		Singleton<MessageSystemEx>.Instance.AddListener(1853u, EBFFJHNBHOD);
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = GEDELEIGCHC;
		MHCKECCEIAH.DCCGIKDBLPO(OGBAEAOLHKP).onClick = GEDELEIGCHC;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = CFGCMHLILLK;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
		IDFFFJAIBBE();
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(260219));
	}

	protected override long DMOHGDOLALP()
	{
		return FJOHFBDLKDH.ONICPOLHFEP;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_LastTime");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		PDAHDKFFOAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Limite");
		DCILBLCMKHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDispatchPoint1");
		LGLGGDIFPJJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDispatchPoint2");
		GJDHNMCBIHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDispatchPoint3");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		NIMDBGMMDAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daliy");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		JHCAJOEGEAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeftNum");
		OGBAEAOLHKP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Recevie");
	}

	private void EBFFJHNBHOD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NMCLELOJNBE nMCLELOJNBE = (NMCLELOJNBE)DKMPBDOFJNA.NGKDJOAJPGD;
		if (nMCLELOJNBE.FJCKNDEFDKB)
		{
			JAPBEJJGPOK jAPBEJJGPOK = FIDHMFBNEDN(nMCLELOJNBE.BMPKMJAHGJB);
			jAPBEJJGPOK?.EKPALGJNNIE();
			jAPBEJJGPOK?.MKHOMKGKKHK(IDJOLHPECMD: true);
		}
		else
		{
			FIDHMFBNEDN(nMCLELOJNBE.BMPKMJAHGJB)?.JFDGPGHLCKL();
			Canvas.ForceUpdateCanvases();
		}
	}

	private void LDKBPEJGPEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDispatchTipsDialog);
	}

	private void MNBMKPCGGPL()
	{
		EMHPBBIJHKE?.MHEEICBDOEE();
		JLJNMDODHLN?.MHEEICBDOEE();
		GOBAPAMEOIE?.MHEEICBDOEE();
		EMHPBBIJHKE = null;
		JLJNMDODHLN = null;
		GOBAPAMEOIE = null;
		MGGAMAAKFEI = new JAPBEJJGPOK[3];
	}

	private JAPBEJJGPOK FIDHMFBNEDN(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			1 => EMHPBBIJHKE, 
			2 => JLJNMDODHLN, 
			3 => GOBAPAMEOIE, 
			_ => null, 
		};
	}

	private void FCPGEMOKGNF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<EJIIEGCBHND>.Instance.ABDDEHAOMMC(FJOHFBDLKDH.HADLJHNHFNC))
		{
			MOHPLJMFFCL(GBDIEGOIIHH: false);
			MEGBENKDIPG();
		}
		else if (Singleton<EJIIEGCBHND>.Instance.IHLIAHAAOMJ(FJOHFBDLKDH.HADLJHNHFNC))
		{
			NDEHGADGEBH(GBDIEGOIIHH: false);
			MEGBENKDIPG();
		}
		else
		{
			MEGBENKDIPG();
			ADDCKHDEKML();
			JENFLAEFFGL();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MNBMKPCGGPL();
		MODICEEOPPK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ADDCKHDEKML(bool HGMOECODLKA = false)
	{
		RepeatedField<OMJOLDLEBEG> repeatedField = Singleton<EJIIEGCBHND>.Instance.IOGPFPMPLGC(FJOHFBDLKDH.HADLJHNHFNC);
		int num = Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(FJOHFBDLKDH.HADLJHNHFNC);
		DBMPMEEOOED.Clear();
		if (repeatedField != null)
		{
			bool flag = false;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i].BFNMHCFDELN == KFPABHOKLIB.Doing)
				{
					flag = true;
					break;
				}
			}
			for (int j = 0; j < repeatedField.Count; j++)
			{
				OMJOLDLEBEG oMJOLDLEBEG = repeatedField[j];
				JAPBEJJGPOK jAPBEJJGPOK = FIDHMFBNEDN(oMJOLDLEBEG.JGHOMMNALCB);
				uint hNPMAKOFEGO = oMJOLDLEBEG.NCJEBBJBGDG;
				bool flag2 = oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.Doing || oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.Done;
				if (HGMOECODLKA && num <= 0 && !flag2 && !flag)
				{
					hNPMAKOFEGO = 0u;
				}
				jAPBEJJGPOK?.PKBKGFGNFBL(FJOHFBDLKDH.HADLJHNHFNC, hNPMAKOFEGO, FJOHFBDLKDH.ONICPOLHFEP);
				DBMPMEEOOED.Add(oMJOLDLEBEG.JGHOMMNALCB, value: true);
			}
		}
		for (int k = 1; k <= 3; k++)
		{
			if (!DBMPMEEOOED.ContainsKey(k) || !DBMPMEEOOED.get_Item(k))
			{
				FIDHMFBNEDN(k)?.PKBKGFGNFBL(FJOHFBDLKDH.HADLJHNHFNC, 0u, FJOHFBDLKDH.ONICPOLHFEP);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OJEBPCEDGBL();
		Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				PPLLHILLAJP();
			}
		});
	}

	private void AIJHMEHAMCD()
	{
		GNKBEFFADIE.gameObject.SetActive(value: true);
		NIMDBGMMDAG.gameObject.SetActive(value: false);
		GDBADMBODGN.gameObject.SetActive(value: false);
		JHCAJOEGEAF.gameObject.SetActive(value: true);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IDFFFJAIBBE();
	}

	private void NDEHGADGEBH(bool GBDIEGOIIHH = true)
	{
		GNKBEFFADIE.gameObject.SetActive(value: true);
		NIMDBGMMDAG.gameObject.SetActive(value: true);
		GDBADMBODGN.gameObject.SetActive(value: false);
		JHCAJOEGEAF.gameObject.SetActive(value: true);
		if (GBDIEGOIIHH)
		{
			MNBMKPCGGPL();
		}
		else
		{
			CNNBMPILCFE();
		}
	}
}
