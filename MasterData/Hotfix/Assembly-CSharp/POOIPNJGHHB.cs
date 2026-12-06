using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POOIPNJGHHB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int IHNMOJLBPED;

	private int KFLPFKMMBDF;

	private List<BIEKJCNGBCH> FOLAPMJLJJM = new List<BIEKJCNGBCH>();

	private List<MMGFMPFIBOA> BHICFJHDIHK = new List<MMGFMPFIBOA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button KNLDCCFGPJA;

	private GFButton GGMOOAPGDEF;

	private ScrollListChild MJGFCDKHEFI;

	private Button ACMEHDJELIO;

	private Button EKLHLCICAGO;

	private Button DDEOABANBJP;

	private Text NDHDMGMHDEH;

	private Text GFDGICNIDEC;

	private RectTransform FGOHAOJCNDG;

	private ScrollListChild OHENJAKNHGL;

	public POOIPNJGHHB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrEditPanelV2);
	}

	private void NLJOEDINEED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = Convert.ToUInt32(DKMPBDOFJNA.NGKDJOAJPGD);
		for (int i = 0; i < FOLAPMJLJJM.Count; i++)
		{
			if (FOLAPMJLJJM.get_Item(i) != null && FOLAPMJLJJM.get_Item(i).ODIOMGCMBHK.OMPKIALFHKL == num)
			{
				BHICFJHDIHK.get_Item(i).PKBKGFGNFBL(i, FOLAPMJLJJM.get_Item(i));
				break;
			}
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
	}

	private int JHOOAJNMDDB()
	{
		int num = 0;
		for (int i = 0; i < Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.Count; i++)
		{
			if (i < FHBNACNALEO.HMLAALELLIB && Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(i) != null)
			{
				num++;
			}
		}
		return num;
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		if (Singleton<IPBMGBAOIHH>.Instance.PLLJNHJJFBK())
		{
			Singleton<IPBMGBAOIHH>.Instance.CGCEKMMBHFB(JGKIPHDDLHL);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800807));
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnChrSelDialogClose, ECPOOJEABMC);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnChangeWantRoom, NLJOEDINEED);
		UIRedPointWatcher.FNHOIPPPNIL(FGOHAOJCNDG, "Main/Lobby/LoveUp", (string FHDPDMJOAGI, int CCFNJIAIHMB) =>
		{
			if (CCFNJIAIHMB > 0)
			{
				FGOHAOJCNDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				FGOHAOJCNDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		});
	}

	private void PCJOLFLBCNN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMapPanel);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KNLDCCFGPJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Des");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		MJGFCDKHEFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ChrSkin");
		ACMEHDJELIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Placement");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Change");
		NDHDMGMHDEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrNum");
		GFDGICNIDEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed");
		FGOHAOJCNDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_RewardRedPoint");
		OHENJAKNHGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_VowChrSkin");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void ECPOOJEABMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FOLAPMJLJJM = Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF;
		CPALHCNIEBB(CPFCNFKCNOA: true);
		FLCDOIEJHIL();
		Singleton<FHBNACNALEO>.Instance.AMPAKKPPEIK();
	}

	private void ICJJMKJDJOB(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810159));
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		bool flag = false;
		List<uint> list = Singleton<FHBNACNALEO>.Instance.MPEMAFCMOKO(ECELNMCINFH.Favorability);
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.IndexOf(list.get_Item(i)) < 0)
			{
				flag = true;
			}
			dictionary.Add(i, list.get_Item(i));
		}
		if (flag)
		{
			Singleton<FHBNACNALEO>.Instance.EDELAIGKCBE(dictionary);
		}
		ECPOOJEABMC(null);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(810142));
	}

	private void FLCDOIEJHIL()
	{
		string arg = $"<color=#F26C1C>{JHOOAJNMDDB()}</color>";
		NDHDMGMHDEH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800803), arg, FHBNACNALEO.HMLAALELLIB);
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		CJLKJKECION dataById2 = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
		string arg2 = "6e3f32";
		switch (Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM)
		{
		case 1u:
			arg2 = "6e3f32";
			break;
		case 2u:
			arg2 = "535353";
			break;
		case 3u:
			arg2 = "46a8a9";
			break;
		case 4u:
			arg2 = "a5921f";
			break;
		}
		if (dataById == null)
		{
			GFDGICNIDEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805042), 0, dataById2.FKGFNGJKOON, arg2);
		}
		else
		{
			GFDGICNIDEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805042), dataById.KEBPCGHDCNO + dataById2.FKGFNGJKOON, dataById2.FKGFNGJKOON, arg2);
		}
	}

	private void ADGFIIAACJD()
	{
		for (int i = 0; i < FHBNACNALEO.HMLAALELLIB; i++)
		{
			MMGFMPFIBOA mMGFMPFIBOA = new MMGFMPFIBOA(OHENJAKNHGL.GHHMGPGKEBD());
			mMGFMPFIBOA.PPCLPDHBEPJ(HOALNEHJLIB);
			mMGFMPFIBOA.DGKLEKIMOHP(IDJOLHPECMD: true);
			mMGFMPFIBOA.JIPEOGLNGFO(JFBJLBAELKL: true);
			BHICFJHDIHK.Add(mMGFMPFIBOA);
		}
		for (int j = 0; j < IHNMOJLBPED - FHBNACNALEO.HMLAALELLIB; j++)
		{
			MMGFMPFIBOA mMGFMPFIBOA2 = new MMGFMPFIBOA(MJGFCDKHEFI.GHHMGPGKEBD());
			mMGFMPFIBOA2.PPCLPDHBEPJ(HOALNEHJLIB);
			mMGFMPFIBOA2.DGKLEKIMOHP(IDJOLHPECMD: false);
			mMGFMPFIBOA2.JIPEOGLNGFO(JFBJLBAELKL: false);
			BHICFJHDIHK.Add(mMGFMPFIBOA2);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnChrSelDialogClose, ECPOOJEABMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnChangeWantRoom, NLJOEDINEED);
	}

	private void EGAGOBBBEHA()
	{
		if (Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC)
		{
			Singleton<FHBNACNALEO>.Instance.IJMPKCOGDNG();
			List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MIPIGJNHMBK();
			for (int i = 0; i < list.Count; i++)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(list.get_Item(i));
			}
			Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ChangeGunLobbySkinOrPart, null, null);
		}
		Singleton<FHBNACNALEO>.Instance.BGJJFCOHLPG();
		string text = string.Format(BNBIEELLEML.OLPHGHFLCMI, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
		Dictionary<uint, uint> dictionary = BNBIEELLEML.JMIIOBNMBLC(PlayerPrefs.GetString(text, ""));
		List<uint> list2 = new List<uint>();
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item.Key);
			if (dataById == null)
			{
				list2.Add(item.Key);
			}
			if (Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.IndexOf(dataById.AHIMLLJCLLP) < 0)
			{
				list2.Add(item.Key);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			dictionary.Remove(list2.get_Item(j));
		}
		BNBIEELLEML.LMGCMGJHMHP(text, dictionary);
	}

	private void OBAHLFNGEPA(GameObject PJIBLJBPEAO)
	{
		uint num = 0u;
		for (int i = 0; i < FOLAPMJLJJM.Count; i++)
		{
			if (FOLAPMJLJJM.get_Item(i) != null)
			{
				num = FOLAPMJLJJM.get_Item(i).EOICOPLMKAL.OMPKIALFHKL;
				break;
			}
		}
		if (num == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810150));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrDetailsDialog, num);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = false;
		CABFAEFNFJI();
		MPCNKJNKGOL();
		PEKFHBPKKHO();
		BKLNOBHICGJ();
		LobbyHelper.NMCLGDJLOOG()?.KFLIDJDIOIC(JLDANEKNAAH: false);
	}

	private void CPALHCNIEBB(bool CPFCNFKCNOA = false)
	{
		for (int i = 0; i < BHICFJHDIHK.Count; i++)
		{
			if (i < FOLAPMJLJJM.Count)
			{
				BHICFJHDIHK.get_Item(i).PKBKGFGNFBL(i, FOLAPMJLJJM.get_Item(i), MDGMOALONOI: false, CPFCNFKCNOA);
			}
			else if (i < KFLPFKMMBDF)
			{
				BHICFJHDIHK.get_Item(i).PKBKGFGNFBL(i, null);
			}
			else
			{
				BHICFJHDIHK.get_Item(i).PKBKGFGNFBL(i, null, MDGMOALONOI: true);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		EGAGOBBBEHA();
		LobbyHelper.NMCLGDJLOOG()?.KFLIDJDIOIC(JLDANEKNAAH: true);
	}

	private void PEKFHBPKKHO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(ACMEHDJELIO).onClick = ICJJMKJDJOB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = OBAHLFNGEPA;
		MHCKECCEIAH.DCCGIKDBLPO(DDEOABANBJP).onClick = PCJOLFLBCNN;
		ADGFIIAACJD();
		CPALHCNIEBB();
	}

	private void HOALNEHJLIB(int JFDBEBMJNEE, MMGFMPFIBOA OIAPNLFMIFI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrSelDialog);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JGKIPHDDLHL(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			LPFJDGEEENO.CAAGJNDBMKD cAAGJNDBMKD = new LPFJDGEEENO.CAAGJNDBMKD();
			cAAGJNDBMKD.NGJCEMGOABF = Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyVowGainPanel, cAAGJNDBMKD);
		}
	}

	[CompilerGenerated]
	private void KJJBKNGBIPG(string FHDPDMJOAGI, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB > 0)
		{
			FGOHAOJCNDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			FGOHAOJCNDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		CPALHCNIEBB();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void MPCNKJNKGOL()
	{
		IHNMOJLBPED = (int)LKPKEOCIFAI.IHMIGPPBMCB.IKCHGCICBAD;
		KFLPFKMMBDF = (int)Singleton<FHBNACNALEO>.Instance.OBHENBLCGHL();
		FOLAPMJLJJM = Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF;
		FLCDOIEJHIL();
	}
}
