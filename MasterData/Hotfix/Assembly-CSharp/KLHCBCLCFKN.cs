using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLHCBCLCFKN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class MGPKMMBNNBM
	{
		public uint HADLJHNHFNC;

		private RectTransform OCJJGAOBAFC;

		private RectTransform ABDALNLHEPI;

		private Text MDPHBEDHNFI;

		private Image FDICMEEPPGO;

		private RectTransform HCCCMKBBEIF;

		private RectTransform DLKGNKNFGEA;

		private UICountdown EADKMIEKIEB;

		public void LPGHBBNLIFA(DALANANJKPD DIFGLDKONEM)
		{
			DLKGNKNFGEA.gameObject.SetActive(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity));
			if (DIFGLDKONEM == null)
			{
				OCJJGAOBAFC.gameObject.SetActive(value: false);
				return;
			}
			OCJJGAOBAFC.gameObject.SetActive(value: true);
			HADLJHNHFNC = DIFGLDKONEM.BJHIGAPDGBP;
			KCGABDGICPG kCGABDGICPG = Singleton<MGAKAMGODCN>.Instance.LLMDBLIPCGK(DIFGLDKONEM.IHCHOJFOAAJ);
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(kCGABDGICPG.JCBIJCJMMHJ);
			MDPHBEDHNFI.text = DIFGLDKONEM.LOFOELMBDBM.EFBNCCHMFCE;
			FDICMEEPPGO.sprite = APCFNMEIDEM.DJPIJMGCPPB("RecentActivitie/" + kCGABDGICPG.IPKGNOECFHL);
			EADKMIEKIEB.GMBABDPHHIL(dataById.ONICPOLHFEP);
		}

		public void OOBMAFNFHCM()
		{
			HCCCMKBBEIF.gameObject.SetActive(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(HADLJHNHFNC, 0u));
		}

		public void LHAAHEHOKFO(LuaBindingNew NFOHEPHCHGM)
		{
			OCJJGAOBAFC = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mRoot");
			MDPHBEDHNFI = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_Title");
			FDICMEEPPGO = NFOHEPHCHGM.GMBACJEEACH<Image>("mImage_Bg");
			HCCCMKBBEIF = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			DLKGNKNFGEA = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_Lock");
			EADKMIEKIEB = NFOHEPHCHGM.GMBACJEEACH<UICountdown>("mCountDown");
		}

		public MGPKMMBNNBM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private MGPKMMBNNBM LMIGNAADMON = new MGPKMMBNNBM();

	private List<AHFCJAFMCAG> PAJIALNJGGD = new List<AHFCJAFMCAG>();

	private bool BGJOIBBKBFF;

	private Text AEAEMNGPIFA;

	private Button FGGHGIMHKCE;

	private Button HCHJMBPAAEC;

	private Button KMLDHHNOIHD;

	private Button GGMOOAPGDEF;

	private Button IKNIADPGELF;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild FCECBIDMNFP;

	private Text KBELFEOFJAA;

	private UICountdown KLMKHNANLMA;

	private RectTransform ABDALNLHEPI;

	private RectTransform ALIMJNPNBAC;

	private RectTransform MOCJPDENBLG;

	private RectTransform DMIKCECDGDC;

	private RectTransform MENLPAHFGHP;

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = component.GMBACJEEACH<Text>("mText_Time");
		FGGHGIMHKCE = component.GMBACJEEACH<Button>("mBtn_Activity");
		HCHJMBPAAEC = component.GMBACJEEACH<Button>("mBtn_Box");
		KMLDHHNOIHD = component.GMBACJEEACH<Button>("mBtn_Combat");
		GGMOOAPGDEF = component.GMBACJEEACH<Button>("mBtn_Reward");
		IKNIADPGELF = component.GMBACJEEACH<Button>("mBtn_Bp");
		OMBLGEKENFA = component.GMBACJEEACH<Button>("mBtn_Back");
		FCECBIDMNFP = component.GMBACJEEACH<ScrollListChild>("mList_Gashapon");
		KBELFEOFJAA = component.GMBACJEEACH<Text>("mText_CombatLeft");
		KLMKHNANLMA = component.GMBACJEEACH<UICountdown>("mCountdown");
		ABDALNLHEPI = component.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ALIMJNPNBAC = component.GMBACJEEACH<RectTransform>("mTrans_ActivityRedPoint");
		MOCJPDENBLG = component.GMBACJEEACH<RectTransform>("mTrans_CombatRedPoint");
		DMIKCECDGDC = component.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		MENLPAHFGHP = component.GMBACJEEACH<RectTransform>("mTrans_BpRedPoint");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PLIBLBFLBBD>(AFKDMDMGOAJ.MsgScActivityBackInfo, FDKCPEAGLEC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1503u, FCHIEDHFKIF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1502u, LEAHDACPGOF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1504u, LEAHDACPGOF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1505u, LEAHDACPGOF);
		foreach (AHFCJAFMCAG item in PAJIALNJGGD)
		{
			item.GCOIBHGFMOC();
		}
		PAJIALNJGGD.Clear();
		FCECBIDMNFP.PNIJEOPHBEE();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		KLMKHNANLMA.GMBABDPHHIL(Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP());
		uint num = Singleton<MKEEOCNKMMM>.Instance.FNLAEGOPHLI(190001u);
		int num2 = Singleton<MKEEOCNKMMM>.Instance.LANLDEDAEKN(190001u);
		if (num2 > 0)
		{
			KBELFEOFJAA.text = $"{num2}/{num}";
		}
		else
		{
			KBELFEOFJAA.text = $"<color=#828c8f>{num2}</color>/{num}";
		}
		LMIGNAADMON.OOBMAFNFHCM();
		ALIMJNPNBAC?.gameObject.SetActive(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(LMIGNAADMON.HADLJHNHFNC, 0u));
		MOCJPDENBLG?.gameObject.SetActive(num2 > 0);
		DMIKCECDGDC?.gameObject.SetActive(Singleton<MKEEOCNKMMM>.Instance.ANFDHAGLIOH() != 0 || Singleton<MKEEOCNKMMM>.Instance.CADDLHBELKO() != 0);
		MENLPAHFGHP?.gameObject.SetActive(Singleton<CNDEDCDMLAG>.Instance.PAADBPIMBJK() + Singleton<CNDEDCDMLAG>.Instance.FJKLJOLMFJL() > 0);
	}

	private void GBCNEFNGDJA(GameObject PJIBLJBPEAO)
	{
		Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(new PMFKKOLKOEO.LEAPIPKKACH(1u, 13u, 117u));
	}

	private void FCHIEDHFKIF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			Singleton<MKEEOCNKMMM>.Instance.NKOKCBLFMGH();
		}
		else
		{
			BGJOIBBKBFF = true;
		}
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FDKCPEAGLEC(PLIBLBFLBBD BPNAMLNEDMJ)
	{
		if (Singleton<MKEEOCNKMMM>.Instance.MOFJEIECGMD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			OBBAHOMKLNP();
		}
		else
		{
			CGECMKLPJAO();
		}
	}

	private void LEAHDACPGOF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		long num = Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();
		Singleton<MKEEOCNKMMM>.Instance.EPGJDCCMJKP(num);
	}

	public KLHCBCLCFKN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	protected override void CADMIGPKNIM()
	{
		if (BGJOIBBKBFF)
		{
			OBBAHOMKLNP();
			return;
		}
		base.CADMIGPKNIM();
		CGECMKLPJAO();
	}

	private unsafe void DPONBBGKGDL(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I
		if ((nint)/*Error near IL_0004: Stack underflow*/ != (nint)5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (Unsafe.Read<object>((void*)(nint)/*Error near IL_0007: Stack underflow*/) == null)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0010: Stack underflow*/)[1529160738] = (IntPtr)/*Error near IL_000e: ldarg 2 (out-of-bounds)*/;
		if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Read out of bounds.*/;
	}

	protected override void HEKGDJBHLCE()
	{
		if (BGJOIBBKBFF)
		{
			OBBAHOMKLNP();
			return;
		}
		base.HEKGDJBHLCE();
		CGECMKLPJAO();
	}

	private void EKNADJLJGAL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressBpPanel);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		if (BGJOIBBKBFF)
		{
			OBBAHOMKLNP();
			return;
		}
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<CNDEDCDMLAG>.Instance.LPGHBBNLIFA();
		Singleton<MKEEOCNKMMM>.Instance.FCJANODCMOJ();
	}

	private void LAPOHBLJEIM(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.BattleDaily, CKNCOAIPHIN: true))
		{
			PICGKEGKANA lCHDHKPOFMB = new PICGKEGKANA
			{
				EANJAPGEDGE = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel, lCHDHKPOFMB);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PLIBLBFLBBD>(AFKDMDMGOAJ.MsgScActivityBackInfo, FDKCPEAGLEC);
		Singleton<MessageSystemEx>.Instance.AddListener(1503u, FCHIEDHFKIF);
		Singleton<MessageSystemEx>.Instance.AddListener(1502u, LEAHDACPGOF);
		Singleton<MessageSystemEx>.Instance.AddListener(1504u, LEAHDACPGOF);
		Singleton<MessageSystemEx>.Instance.AddListener(1505u, LEAHDACPGOF);
		MHCKECCEIAH.DCCGIKDBLPO(FGGHGIMHKCE).onClick = DPONBBGKGDL;
		MHCKECCEIAH.DCCGIKDBLPO(HCHJMBPAAEC).onClick = GBCNEFNGDJA;
		MHCKECCEIAH.DCCGIKDBLPO(KMLDHHNOIHD).onClick = LAPOHBLJEIM;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(IKNIADPGELF).onClick = EKNADJLJGAL;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NNHIIEKMBGE;
		LuaBindingNew component = FGGHGIMHKCE.gameObject.GetComponent<LuaBindingNew>();
		LMIGNAADMON.LHAAHEHOKFO(component);
		DALANANJKPD dALANANJKPD = Singleton<LCHCJLPEHJI>.Instance.OEDPLAPDJAL();
		LMIGNAADMON.LPGHBBNLIFA(dALANANJKPD);
		ABDALNLHEPI.gameObject.SetActive(dALANANJKPD == null);
		List<EPDEPFDGKEI> list = Singleton<HAICIEFCEOB>.Instance.LDIBIJPAEDJ();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			EPDEPFDGKEI ePDEPFDGKEI = list.get_Item(i);
			if (ePDEPFDGKEI.NLCEOGLCJCH == 3)
			{
				Transform iIHMKDNGOAA = FCECBIDMNFP.JBJILGPFMHJ();
				AHFCJAFMCAG aHFCJAFMCAG = new AHFCJAFMCAG();
				aHFCJAFMCAG.GDCNKNLNPAN(iIHMKDNGOAA);
				aHFCJAFMCAG.PKBKGFGNFBL(ePDEPFDGKEI.FJMAKMNILDC, ePDEPFDGKEI.JKBFIAPPDKF.PIDDAHAOOMJ, ePDEPFDGKEI.CNDOPKAALBE);
				PAJIALNJGGD.Add(aHFCJAFMCAG);
			}
		}
	}
}
