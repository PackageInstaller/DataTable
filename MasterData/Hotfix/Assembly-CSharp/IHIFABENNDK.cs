using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHIFABENNDK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GFCPFBGAHLL
	{
		public uint KDGKNNMOIJM;

		public GFCPFBGAHLL()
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

	public class NDCIDMFPLPA
	{
		public IONLBPFBHCB DACDPDIJGNK;

		public long OCFEEOEPOME;

		public long HAKHMKADMOO;

		public uint FFKOCPJABGH;

		public ABODIJCIPCF LLKBPDMLDIB;

		public NDCIDMFPLPA()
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

	private static GFCPFBGAHLL NMJFJCGNOBK;

	private object AJPEPFHABLL;

	private readonly int ADIOACIKMGO = 1;

	private readonly int KFNDDEGEFHK;

	private uint? HOAHBNGNGBF;

	private uint? AMNGCCKAAOJ;

	private uint? JCCIDHKPJLG;

	private int IHAFOPAJDJA;

	private bool JPFEEOMKJCH;

	private Dictionary<int, NMPHFABCFKN> JGGAHJIELNA = new Dictionary<int, NMPHFABCFKN>();

	private bool JIMAEMNGGHP;

	private LAFHHMMEIFI FLIEGHMKLAI;

	private List<NDCIDMFPLPA> FIDDHLONCJH = new List<NDCIDMFPLPA>();

	private int NMJGIKODDBJ;

	private Dictionary<uint, LAFHHMMEIFI> AJOOBIFCMFC = new Dictionary<uint, LAFHHMMEIFI>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EBKJPOHGDOK;

	private Button GDAFPBPJKPG;

	private ScrollListChild BAELEOIGFOD;

	private SuperGridScrollerController NELMMPLDEOE;

	private RectTransform BPHPBDCOEMM;

	private RectTransform AMLBPPMBDJG;

	private GFButton JKFOCFLKIOP;

	private GFButton EKCLAOHNBMO;

	private RectTransform ILOEKHEAKBM;

	private RectTransform AIKONHONMOI;

	private void OPDKCAKOMBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		GPHNFJHIPEF();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		NDCIDMFPLPA nDCIDMFPLPA = FIDDHLONCJH.get_Item(JFDBEBMJNEE);
		NMPHFABCFKN nMPHFABCFKN = (NMPHFABCFKN)FDMMKGKDJHI.DMLAAAJAFLL;
		if (JGGAHJIELNA.ContainsKey(JFDBEBMJNEE))
		{
			JGGAHJIELNA.set_Item(JFDBEBMJNEE, nMPHFABCFKN);
		}
		else
		{
			JGGAHJIELNA.Add(JFDBEBMJNEE, nMPHFABCFKN);
		}
		nMPHFABCFKN.PKBKGFGNFBL(nDCIDMFPLPA.FFKOCPJABGH, JFDBEBMJNEE, JFDBEBMJNEE == NMJGIKODDBJ);
		nMPHFABCFKN.BIAOPJMJOEO(HNPILLMBDAK);
	}

	private void MPCNKJNKGOL()
	{
		FIDDHLONCJH.Clear();
		JIMAEMNGGHP = Singleton<AGGGDPHMFMI>.Instance.LMACIOENOHB(ADIOACIKMGO).Count > 0;
		AMLBPPMBDJG.gameObject.SetActive(JIMAEMNGGHP);
		if (JIMAEMNGGHP)
		{
			AIKONHONMOI.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(KFNDDEGEFHK));
			ILOEKHEAKBM.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(ADIOACIKMGO));
		}
		if (IHAFOPAJDJA < 0)
		{
			IHAFOPAJDJA = KFNDDEGEFHK;
		}
		if (Singleton<AGGGDPHMFMI>.Instance.LMACIOENOHB(KFNDDEGEFHK).Count <= 0)
		{
			AMLBPPMBDJG.gameObject.SetActive(value: false);
			if (!JIMAEMNGGHP)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260044));
				GPHNFJHIPEF();
				return;
			}
			IHAFOPAJDJA = ADIOACIKMGO;
		}
		LJDEEAFGPGN(IHAFOPAJDJA);
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.LMACIOENOHB(IHAFOPAJDJA);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = list.get_Item(i);
			uint num = aBODIJCIPCF.BJHIGAPDGBP;
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num);
			if (dataById.BDOACHPHOKE == 0)
			{
				NDCIDMFPLPA item = new NDCIDMFPLPA
				{
					LLKBPDMLDIB = aBODIJCIPCF,
					FFKOCPJABGH = num,
					HAKHMKADMOO = aBODIJCIPCF.ONICPOLHFEP,
					OCFEEOEPOME = aBODIJCIPCF.INGKKACELNO,
					DACDPDIJGNK = dataById
				};
				FIDDHLONCJH.Add(item);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		PODGKJKIGBO()?.PJAAFIACCHN().SetActive(value: false);
	}

	private void GJFAEGFPMMC()
	{
		NELMMPLDEOE.FHFAPLPACHG(FIDDHLONCJH.Count);
		NELMMPLDEOE.OOBMAFNFHCM();
		if (JPFEEOMKJCH)
		{
			NELMMPLDEOE.HCGEOCMKBIB();
			NELMMPLDEOE.CHMBEHKCGJE(Mathf.Max(NMJGIKODDBJ - 1, 0));
		}
		JPFEEOMKJCH = false;
		NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: true);
	}

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		NMPHFABCFKN iMBDBDFDNLH = new NMPHFABCFKN(FDMMKGKDJHI.transform);
		FDMMKGKDJHI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FMHEPKJLANF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JGGAHJIELNA.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, NMPHFABCFKN> item in JGGAHJIELNA)
		{
			item.Value?.MAIFJPCNBGP();
		}
		if (JIMAEMNGGHP)
		{
			AIKONHONMOI.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(KFNDDEGEFHK));
			ILOEKHEAKBM.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(ADIOACIKMGO));
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HEKGDJBHLCE();
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Unknown opcode: 0xC0*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Unknown opcode: 0xC0*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(JKFOCFLKIOP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HOAHBNGNGBF = JCCIDHKPJLG;
			NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: false);
			LJDEEAFGPGN(ADIOACIKMGO);
			JPFEEOMKJCH = true;
			GBJHHHJMOPF();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKCLAOHNBMO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HOAHBNGNGBF = AMNGCCKAAOJ;
			NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: false);
			LJDEEAFGPGN(KFNDDEGEFHK);
			JPFEEOMKJCH = true;
			GBJHHHJMOPF();
		};
		NELMMPLDEOE.FNDPOPNPFMI = IMEGMNLEKDE;
		NELMMPLDEOE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HOAHBNGNGBF = null;
		IHAFOPAJDJA = -1;
		if (AJPEPFHABLL != null && AJPEPFHABLL is GFCPFBGAHLL gFCPFBGAHLL)
		{
			NMJFJCGNOBK = gFCPFBGAHLL;
			if (gFCPFBGAHLL.KDGKNNMOIJM != 0)
			{
				HOAHBNGNGBF = gFCPFBGAHLL.KDGKNNMOIJM;
				IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(HOAHBNGNGBF.Value);
				IHAFOPAJDJA = (int)dataById.NDDMKBJGGBJ;
			}
		}
		else
		{
			NMJFJCGNOBK = new GFCPFBGAHLL();
			HJGPCDGAALJ(NMJFJCGNOBK);
			if (AJPEPFHABLL != null && AJPEPFHABLL is int[])
			{
				int[] array = AJPEPFHABLL.OEBLPCEKBCC<int[]>();
				if (array.Length >= 1)
				{
					HOAHBNGNGBF = (uint)array[0];
					IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(HOAHBNGNGBF.Value);
					IHAFOPAJDJA = (int)dataById2.NDDMKBJGGBJ;
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1380u, FMHEPKJLANF);
		Singleton<MessageSystemEx>.Instance.AddListener(1401u, OPDKCAKOMBL);
		Singleton<MessageSystemEx>.Instance.AddListener(1416u, IOBFIEHDJFD);
		JPFEEOMKJCH = true;
		BGHDKLHLGAE();
	}

	private void NKKEJDKGIKJ(int JFDBEBMJNEE, bool GFDABLKFBKG)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FIDDHLONCJH.Count)
		{
			return;
		}
		NDCIDMFPLPA nDCIDMFPLPA = FIDDHLONCJH.get_Item(JFDBEBMJNEE);
		if (GFDABLKFBKG)
		{
			NMJFJCGNOBK.KDGKNNMOIJM = nDCIDMFPLPA.FFKOCPJABGH;
			HOAHBNGNGBF = nDCIDMFPLPA.FFKOCPJABGH;
			if (IHAFOPAJDJA == KFNDDEGEFHK)
			{
				AMNGCCKAAOJ = nDCIDMFPLPA.FFKOCPJABGH;
			}
			else
			{
				JCCIDHKPJLG = nDCIDMFPLPA.FFKOCPJABGH;
			}
			foreach (KeyValuePair<int, NMPHFABCFKN> item in JGGAHJIELNA)
			{
				item.Value?.NKKEJDKGIKJ(HOAHBNGNGBF == item.Value.FFKOCPJABGH);
			}
		}
		LAFHHMMEIFI lAFHHMMEIFI = HIMMPAFBPOF(nDCIDMFPLPA);
		if (lAFHHMMEIFI == null)
		{
			return;
		}
		lAFHHMMEIFI.PJAAFIACCHN().SetActive(GFDABLKFBKG);
		if (GFDABLKFBKG)
		{
			if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(nDCIDMFPLPA.FFKOCPJABGH))
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260007));
				GPHNFJHIPEF();
				return;
			}
			if (!Singleton<AGGGDPHMFMI>.Instance.PIKMNEDMNAK(nDCIDMFPLPA.FFKOCPJABGH))
			{
				Singleton<AGGGDPHMFMI>.Instance.FANOEBMMBEK(nDCIDMFPLPA.FFKOCPJABGH);
				if (JIMAEMNGGHP)
				{
					if (IHAFOPAJDJA == KFNDDEGEFHK)
					{
						AIKONHONMOI.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(KFNDDEGEFHK));
					}
					else
					{
						ILOEKHEAKBM.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.PHOPGFDJIBC(ADIOACIKMGO));
					}
				}
			}
			lAFHHMMEIFI.PKBKGFGNFBL(nDCIDMFPLPA.LLKBPDMLDIB);
			FLIEGHMKLAI = lAFHHMMEIFI;
		}
		else
		{
			lAFHHMMEIFI.CBNHIAGIGNK();
			lAFHHMMEIFI.JEOHPOOHDIA();
		}
		if (GFDABLKFBKG)
		{
			PAOGIHIPEPD sender = new PAOGIHIPEPD(2100u, 0u, nDCIDMFPLPA.FFKOCPJABGH, 0u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnTabSwitched, sender, null);
		}
	}

	private LAFHHMMEIFI PODGKJKIGBO()
	{
		if (FIDDHLONCJH.Count <= 0 || NMJGIKODDBJ >= FIDDHLONCJH.Count)
		{
			return null;
		}
		NDCIDMFPLPA nDCIDMFPLPA = FIDDHLONCJH.get_Item(NMJGIKODDBJ);
		if (nDCIDMFPLPA == null)
		{
			return null;
		}
		return HIMMPAFBPOF(nDCIDMFPLPA);
	}

	private void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
			GPHNFJHIPEF();
		}
	}

	[CompilerGenerated]
	private void EMBDMCDFMAB(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JGGAHJIELNA.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1380u, FMHEPKJLANF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1401u, OPDKCAKOMBL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1416u, IOBFIEHDJFD);
		if (AJOOBIFCMFC.Count > 0)
		{
			foreach (KeyValuePair<uint, LAFHHMMEIFI> item in AJOOBIFCMFC)
			{
				item.Value?.PJAAFIACCHN().SetActive(value: false);
				item.Value?.CBNHIAGIGNK();
				item.Value?.FALCDMCOLAO();
				item.Value?.JEOHPOOHDIA();
				item.Value?.GCOIBHGFMOC();
			}
		}
		AJOOBIFCMFC.Clear();
		FIDDHLONCJH.Clear();
	}

	private void HNPILLMBDAK(int JFDBEBMJNEE)
	{
		NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: false);
		NMJGIKODDBJ = JFDBEBMJNEE;
		NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: true);
	}

	[CompilerGenerated]
	private void DJFJMOKPAAI(GameObject PJIBLJBPEAO)
	{
		HOAHBNGNGBF = JCCIDHKPJLG;
		NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: false);
		LJDEEAFGPGN(ADIOACIKMGO);
		JPFEEOMKJCH = true;
		GBJHHHJMOPF();
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!Singleton<AGGGDPHMFMI>.Instance.MPFMAJLCFGE())
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260044));
			GPHNFJHIPEF();
			return;
		}
		GBJHHHJMOPF();
		if (Singleton<AGGGDPHMFMI>.Instance.GGNKKAAMGOG())
		{
			Singleton<AGGGDPHMFMI>.Instance.MLMDHLPOLHD();
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.JHHGHCJJFLB(NMBFAHLNFFF: false);
		}
	}

	private void ODJPPOCJIJM()
	{
		NMJGIKODDBJ = 0;
		if (!HOAHBNGNGBF.HasValue)
		{
			return;
		}
		for (int i = 0; i < FIDDHLONCJH.Count; i++)
		{
			NDCIDMFPLPA nDCIDMFPLPA = FIDDHLONCJH.get_Item(i);
			if (nDCIDMFPLPA != null && nDCIDMFPLPA.FFKOCPJABGH == HOAHBNGNGBF)
			{
				NMJGIKODDBJ = i;
				return;
			}
		}
		PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260044));
		GPHNFJHIPEF();
	}

	[CompilerGenerated]
	private void FJKIHAHJIOA(GameObject PJIBLJBPEAO)
	{
		HOAHBNGNGBF = AMNGCCKAAOJ;
		NKKEJDKGIKJ(NMJGIKODDBJ, GFDABLKFBKG: false);
		LJDEEAFGPGN(KFNDDEGEFHK);
		JPFEEOMKJCH = true;
		GBJHHHJMOPF();
	}

	private void GBJHHHJMOPF()
	{
		MPCNKJNKGOL();
		ODJPPOCJIJM();
		if (HOAHBNGNGBF.HasValue)
		{
			for (int i = 0; i < FIDDHLONCJH.Count; i++)
			{
				NDCIDMFPLPA nDCIDMFPLPA = FIDDHLONCJH.get_Item(i);
				if (nDCIDMFPLPA != null && nDCIDMFPLPA.FFKOCPJABGH == HOAHBNGNGBF)
				{
					NMJGIKODDBJ = i;
					break;
				}
			}
			HOAHBNGNGBF = null;
		}
		GJFAEGFPMMC();
	}

	[CompilerGenerated]
	private void CEILAKIKEGJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	public IHIFABENNDK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			AJPEPFHABLL = BLBAOLKJKLI.CEGOMBCLFEM;
		}
		uint num = Singleton<AGGGDPHMFMI>.Instance.FOMCDLLHKEN();
		if (num != 0)
		{
			Singleton<AGGGDPHMFMI>.Instance.PKLFJJDGHPC(num);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ODJPPOCJIJM();
		PODGKJKIGBO()?.HEKGDJBHLCE();
	}

	private void LJDEEAFGPGN(int LCHEENAAGGA)
	{
		JKFOCFLKIOP.interactable = LCHEENAAGGA == KFNDDEGEFHK;
		EKCLAOHNBMO.interactable = LCHEENAAGGA == ADIOACIKMGO;
		IHAFOPAJDJA = LCHEENAAGGA;
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private LAFHHMMEIFI HIMMPAFBPOF(NDCIDMFPLPA ECNFCOOPEAB)
	{
		uint num = ECNFCOOPEAB.DACDPDIJGNK.NLCEOGLCJCH;
		uint num2 = ECNFCOOPEAB.DACDPDIJGNK.IHCHOJFOAAJ;
		uint key = num * 100000 + num2;
		if (!AJOOBIFCMFC.TryGetValue(key, out var value))
		{
			uint iHCHOJFOAAJ = 0u;
			if (!MFOJJCADFLK.FNGCCMMKDEK(ECNFCOOPEAB.DACDPDIJGNK.IPKGNOECFHL))
			{
				iHCHOJFOAAJ = uint.Parse(ECNFCOOPEAB.DACDPDIJGNK.IPKGNOECFHL);
			}
			value = PFNGENPFJAM.GJDJOBEGNEM(num, BPHPBDCOEMM, iHCHOJFOAAJ, ECNFCOOPEAB);
			if (value != null)
			{
				AJOOBIFCMFC.Add(key, value);
			}
		}
		if (value == null)
		{
			LoggerHelper.Error($"没有在UIActivityItemConfig中找到活动类型：{num}，id：{num2}的配置");
		}
		return value;
	}

	private void GPHNFJHIPEF()
	{
		FLIEGHMKLAI?.GJALCCPPOBL();
		IHAFOPAJDJA = -1;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_BGClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		NELMMPLDEOE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualList_TabList");
		BPHPBDCOEMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InfoRoot");
		AMLBPPMBDJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTab");
		JKFOCFLKIOP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Novice");
		EKCLAOHNBMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Routine");
		ILOEKHEAKBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_Novice");
		AIKONHONMOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_Routine");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FLIEGHMKLAI?.LKOLLIOIEBI();
	}
}
