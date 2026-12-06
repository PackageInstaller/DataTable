using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class AJBHHOJLHEN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, IINCKNOFMPP, HABCBCNJMKH
{
	private Button OMBLGEKENFA;

	private Button LKCDBAIEFKO;

	private Button AGILIBEBKHB;

	private Text EFLOOIBIJJL;

	private ScrollListChild OIFCPKPCIFE;

	private AutoScrollFade HMNBAKFJLHM;

	private ScrollListChild LENIHPGELMD;

	private RectTransform DFNCCELGNOP;

	private Image CPIOJJJIJMD;

	private bool FIKIEOJBCLJ = true;

	private GADAKGDMMGJ GKMJFJBANKB;

	private List<uint> CCIGGCJJPFM;

	private Dictionary<long, HJAKEIBFOIP> KGNNCMHGCLA = new Dictionary<long, HJAKEIBFOIP>();

	private readonly global::HPDPDBICJFG<BFBHOPNFDKO> MJPGHMECBDF = new global::HPDPDBICJFG<BFBHOPNFDKO>();

	private List<HOGMBEAGBGE> LIHJLAEOFLI = new List<HOGMBEAGBGE>();

	private HOGMBEAGBGE OPLELFOLEAP;

	private BFBHOPNFDKO CDHKDBNOAKM;

	public bool GAJPMGIJFEK(int PAKJNBLLJEJ)
	{
		BFBHOPNFDKO bFBHOPNFDKO = GMKFBBCHJIP();
		if (bFBHOPNFDKO == null)
		{
			return false;
		}
		return bFBHOPNFDKO.OMPKIALFHKL == PAKJNBLLJEJ;
	}

	private void BNNADPOCPCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MNCPOHKEBPG(BFBHOPNFDKO CHNJJABLHNK)
	{
		PCKPNNDGPPO();
		FKJGOPICBLL((uint)CHNJJABLHNK.OMPKIALFHKL, CHNJJABLHNK);
	}

	private void DPBJAPJAMIJ(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private bool ACDJBIADIOA(long GLMHFKJLMDP)
	{
		return ACDJBIADIOA((uint)GLMHFKJLMDP);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = componentInChildren.GMBACJEEACH<Button>("mBtn_Back");
		LKCDBAIEFKO = componentInChildren.GMBACJEEACH<Button>("mBtn_Start");
		AGILIBEBKHB = componentInChildren.GMBACJEEACH<Button>("mBtn_PreStep");
		EFLOOIBIJJL = componentInChildren.GMBACJEEACH<Text>("m_BattlePower");
		OIFCPKPCIFE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunContent");
		HMNBAKFJLHM = OIFCPKPCIFE.GetComponent<AutoScrollFade>();
		LENIHPGELMD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_CharChange");
		DFNCCELGNOP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_DragRoot");
		CPIOJJJIJMD = componentInChildren.GMBACJEEACH<Image>("mImg_DragHead");
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = JDPKOKEFKFK;
		MHCKECCEIAH.DCCGIKDBLPO(AGILIBEBKHB).onClick = DPBJAPJAMIJ;
	}

	public void ACKHELIEMDB(KCNALCBOMGF.GCGBHHKAGEM INNMNALACOC, bool DOPNDNCHIAB)
	{
		GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
	}

	private void EOCICAPEMPG(bool IDJOLHPECMD)
	{
		DFNCCELGNOP.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void NLDFMAMMDOK(BFBHOPNFDKO CHNJJABLHNK)
	{
		DCIBNCFLDKB();
		DLODMMBEMDK(NGADOECMJMP: true);
		EOCICAPEMPG(IDJOLHPECMD: false);
		long num = CHNJJABLHNK.OMPKIALFHKL;
		int oFIODIIEEBC = CHNJJABLHNK.JGHOMMNALCB;
		if (!ALPDHLCLEPM(out var GLMHFKJLMDP, out var OMACPAPFABA))
		{
			ACDJBIADIOA(num);
			POPAOOLNPJI((int)num);
			GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
			return;
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(num);
		HOGMBEAGBGE jNOCIEIJIND = CFFOHNHMOKI(OMACPAPFABA);
		if (!KKFMKJNCJFC(pCODPEIDJAH.LLHOLOLDGHL, jNOCIEIJIND))
		{
			PJPLAMJEDAF(pCODPEIDJAH.LLHOLOLDGHL, jNOCIEIJIND);
		}
		else if (GLMHFKJLMDP == 0)
		{
			ACDJBIADIOA(num);
			KGOKNDJHPKK(OMACPAPFABA, (uint)num);
			POPAOOLNPJI((int)num);
			GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
		}
		else
		{
			ACDJBIADIOA(GLMHFKJLMDP);
			ACDJBIADIOA(num);
			KGOKNDJHPKK(OMACPAPFABA, (uint)num);
			KGOKNDJHPKK(oFIODIIEEBC, GLMHFKJLMDP);
			POPAOOLNPJI((int)num);
			GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
		}
	}

	private void ANFPFGCKDAF()
	{
		int num = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
		ACDJBIADIOA(num);
		KGOKNDJHPKK(MJPGHMECBDF.NELHGEPAEHC, (uint)num);
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
	}

	public void OnSelect(int IHCHOJFOAAJ, ulong FJLPDJOIEAI)
	{
		POPAOOLNPJI(IHCHOJFOAAJ);
	}

	public void AIJNCAPLLCJ(KCNALCBOMGF.NFIPBFEBNPG INNMNALACOC)
	{
	}

	private bool ALPDHLCLEPM(out uint GLMHFKJLMDP, out int OMACPAPFABA)
	{
		Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
		for (int i = 0; i < MJPGHMECBDF.COAHHEFIFAA.Count; i++)
		{
			BFBHOPNFDKO bFBHOPNFDKO = MJPGHMECBDF.COAHHEFIFAA.get_Item(i);
			RectTransform component = bFBHOPNFDKO.PJAAFIACCHN().GetComponent<RectTransform>();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			if (component.rect.Contains(localPoint))
			{
				OMACPAPFABA = i;
				GLMHFKJLMDP = (uint)bFBHOPNFDKO.OMPKIALFHKL;
				return true;
			}
		}
		GLMHFKJLMDP = 0u;
		OMACPAPFABA = -1;
		return false;
	}

	public void ACKHELIEMDB(KCNALCBOMGF.NFIPBFEBNPG INNMNALACOC, bool DOPNDNCHIAB)
	{
		GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
	}

	private void HOGEJKMPCFM(EOICOPLMKAL KHPNDKKKENF)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(KHPNDKKKENF.BOHJCMEPBHO);
		Sprite sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		CPIOJJJIJMD.sprite = sprite;
	}

	public void HJLOFIINCIN(KCNALCBOMGF.NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
	{
	}

	public void IAAJBGKGNOI(List<KCNALCBOMGF.GCGBHHKAGEM> MJBCLIGOCKL)
	{
		for (int i = 0; i < MJBCLIGOCKL.Count - 1; i++)
		{
			for (int j = 0; j < MJBCLIGOCKL.Count - i - 1; j++)
			{
				if (!MJBCLIGOCKL.get_Item(j).FNHGFHMBMMB && MJBCLIGOCKL.get_Item(j + 1).FNHGFHMBMMB)
				{
					int index = j;
					int index2 = j + 1;
					KCNALCBOMGF.GCGBHHKAGEM gCGBHHKAGEM = MJBCLIGOCKL.get_Item(j + 1);
					KCNALCBOMGF.GCGBHHKAGEM gCGBHHKAGEM2 = MJBCLIGOCKL.get_Item(j);
					KCNALCBOMGF.GCGBHHKAGEM gCGBHHKAGEM3;
					MJBCLIGOCKL.set_Item(index, gCGBHHKAGEM3 = gCGBHHKAGEM);
					MJBCLIGOCKL.set_Item(index2, gCGBHHKAGEM3 = gCGBHHKAGEM2);
				}
			}
		}
	}

	public void GOIDKFCGCHJ(List<KCNALCBOMGF.GCGBHHKAGEM> JNPKKNPHAOK)
	{
		JNPKKNPHAOK.Clear();
		uint num = PBHNNFLPLEH.GMBACJEEACH().NHMKIIBDKMH();
		uint item = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(num)?.PAPJDGEPNMB ?? 0;
		bool flag = KGFFODEAHOF(out var FMAOJIAPFAH);
		foreach (uint item2 in CCIGGCJJPFM)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2);
			uint num2 = dataById.PLGPDIPMBIF;
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(num2);
			if (!flag || FMAOJIAPFAH == pCODPEIDJAH.LLHOLOLDGHL)
			{
				bool nEKLDPPKGEA = PBHNNFLPLEH.GMBACJEEACH().PEFDMCPAIEB(num2)?.MFCEICGKLFP.Contains(item) ?? false;
				JNPKKNPHAOK.Add(GADAKGDMMGJ.LIGGMEKICPK(dataById, nEKLDPPKGEA));
			}
		}
	}

	[CompilerGenerated]
	private void EHCOELHMNJA(int FBALCCPOKGO)
	{
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().PLMBBPKJGBI(LLODOHKONNJ.NHKPCEKHMKG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
		}
	}

	private void KPJAGMKJMCP()
	{
		MJPGHMECBDF.GCOIBHGFMOC();
		OIFCPKPCIFE.PNIJEOPHBEE();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private bool ACDJBIADIOA(uint GLMHFKJLMDP)
	{
		foreach (BFBHOPNFDKO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.OMPKIALFHKL == GLMHFKJLMDP)
			{
				item.NIJCKENBIHJ();
				item.OOBMAFNFHCM();
				item.AKPGFBCHOBE();
				ODEILJEOKHG();
				JBKPMPDAEEH();
				return true;
			}
		}
		return false;
	}

	public AJBHHOJLHEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void PJPLAMJEDAF(int OJIELGMDBIA, HOGMBEAGBGE JNOCIEIJIND)
	{
		PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381157), ODCOIAKIDED.LMPOEEDIBPD(FCDDPBEFIND(JNOCIEIJIND))));
	}

	private void ALOEJNLBGAE()
	{
		CCIGGCJJPFM = PBHNNFLPLEH.GMBACJEEACH().EMABNPMMPHD();
		KGNNCMHGCLA.Clear();
		foreach (uint item in CCIGGCJJPFM)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item);
			uint num = dataById.PLGPDIPMBIF;
			KGNNCMHGCLA.Add(num, new HJAKEIBFOIP(num, dataById.MFEDIPDEJIO, item));
		}
		RectTransform rectTransform = LENIHPGELMD.AGKMMNILDEP();
		GKMJFJBANKB = new GADAKGDMMGJ(this, rectTransform.gameObject);
		GKMJFJBANKB.AAACHPDBNJO(ECACABAAFDJ: true);
		GKMJFJBANKB.LAMKPACNNBJ(() =>
		{
			GKMJFJBANKB.DGAFFKNNKAC.EJIFEKBPJOB();
			int gLMHFKJLMDP = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
			POPAOOLNPJI(gLMHFKJLMDP);
		});
		GKMJFJBANKB.FAPDLODGGLL();
		GKMJFJBANKB.DGIFPODKJDI.text = HOMJKCMHFCE.OEFJKLGKDEC(270154);
		GKMJFJBANKB.NMCOAEOMIOA.OFGHPEHAJFA(HLKGDCCKJPM);
		GKMJFJBANKB.LHOBHINFLFO.OFGHPEHAJFA(ANFPFGCKDAF);
		GKMJFJBANKB.CELCJNLKPAD.OFGHPEHAJFA(DMKIJLEGJCA);
		GKMJFJBANKB.PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC(270261);
		GKMJFJBANKB.FPCKHFEHENJ.text = HOMJKCMHFCE.OEFJKLGKDEC(270262);
	}

	private void JBKPMPDAEEH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ALAHLLLEEJL(BFBHOPNFDKO CHNJJABLHNK)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	private void FIGPGOKFIBG()
	{
		uint num = PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE;
		DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(num);
		int count = dataById.KHJJKAPDNHA.Count;
		for (int i = 0; i < count; i++)
		{
			HOGMBEAGBGE item = (HOGMBEAGBGE)dataById.KHJJKAPDNHA[i];
			LIHJLAEOFLI.Add(item);
			BFBHOPNFDKO bFBHOPNFDKO = new BFBHOPNFDKO(OIFCPKPCIFE.JBJILGPFMHJ().GetComponent<RectTransform>());
			MJPGHMECBDF.EFODBKIKGHK(bFBHOPNFDKO);
			bFBHOPNFDKO.CLGLOJDHKHN(GGOPFIMEDAI, MNCPOHKEBPG, NLDFMAMMDOK, ALAHLLLEEJL);
		}
		List<HJAKEIBFOIP> list = PBHNNFLPLEH.GMBACJEEACH().NFEOLLKPOPG();
		for (int j = 0; j < list.Count; j++)
		{
			uint mGHHIKEPMBM = list.get_Item(j).MGHHIKEPMBM;
			MJPGHMECBDF.CLFKLDPMKCE(j).LINKLEHOKJE(mGHHIKEPMBM);
		}
		MJPGHMECBDF.LFGFNNMLBCC(IKHOGJECMOI);
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void POPAOOLNPJI(int GLMHFKJLMDP)
	{
		int num = MJPGHMECBDF.NELHGEPAEHC;
		if (num == -1 || GLMHFKJLMDP <= 0)
		{
			GKMJFJBANKB.KOLGLOJIOLF();
			return;
		}
		BFBHOPNFDKO bFBHOPNFDKO = MOHCBBFJAPM(num);
		if (bFBHOPNFDKO == null)
		{
			GKMJFJBANKB.IFHJOAAHADM();
		}
		else if (bFBHOPNFDKO.OMPKIALFHKL <= 0)
		{
			GKMJFJBANKB.IFHJOAAHADM();
		}
		else if (bFBHOPNFDKO.OMPKIALFHKL == GLMHFKJLMDP)
		{
			GKMJFJBANKB.MHGNDKJJNGL();
		}
		else
		{
			GKMJFJBANKB.MJPACGPPOOI();
		}
	}

	private BFBHOPNFDKO MOHCBBFJAPM(int PIJLKKBLNLD)
	{
		return MJPGHMECBDF.CLFKLDPMKCE(PIJLKKBLNLD);
	}

	public void HJLOFIINCIN(KCNALCBOMGF.GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
	{
		PCKPNNDGPPO();
		FKJGOPICBLL((uint)INNMNALACOC.GLMHFKJLMDP);
	}

	private bool KKFKPHMJOGO(uint GLMHFKJLMDP, out BFBHOPNFDKO LIIAEDJDEMG)
	{
		int num = MJPGHMECBDF.PLOJGEPEHHL;
		for (int i = 0; i < num; i++)
		{
			LIIAEDJDEMG = MJPGHMECBDF.CLFKLDPMKCE(i);
			if (LIIAEDJDEMG.OMPKIALFHKL == GLMHFKJLMDP)
			{
				return true;
			}
		}
		LIIAEDJDEMG = null;
		return false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		FIGPGOKFIBG();
		ALOEJNLBGAE();
	}

	[CompilerGenerated]
	private void EFDPKLEBAAP()
	{
		GKMJFJBANKB.DGAFFKNNKAC.EJIFEKBPJOB();
		int gLMHFKJLMDP = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
		POPAOOLNPJI(gLMHFKJLMDP);
	}

	protected override void CGECMKLPJAO()
	{
		MJPGHMECBDF.CPJBEGADIPP();
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, LHDBHFGNLEJ == BJKMCPFBHCH.StartShow);
		LMHIKCGEDDI();
	}

	private void DMKIJLEGJCA()
	{
		BFBHOPNFDKO bFBHOPNFDKO = MJPGHMECBDF.HKHDIBEKMFH;
		if (bFBHOPNFDKO == null)
		{
			return;
		}
		int num = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
		ACDJBIADIOA(num);
		KGOKNDJHPKK(bFBHOPNFDKO.JGHOMMNALCB, (uint)num);
		POPAOOLNPJI(num);
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
		for (int i = 0; i < MJPGHMECBDF.COAHHEFIFAA.Count; i++)
		{
			if (MJPGHMECBDF.COAHHEFIFAA.get_Item(i).OMPKIALFHKL == 0L)
			{
				MJPGHMECBDF.MLOGMAKDOEA(i);
				break;
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void LMHIKCGEDDI()
	{
		int num = 0;
		foreach (BFBHOPNFDKO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			num += item.KMNBMCKCJCN();
		}
		EFLOOIBIJJL.text = num.ToString();
	}

	private HOGMBEAGBGE CFFOHNHMOKI(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > LIHJLAEOFLI.Count)
		{
			return HOGMBEAGBGE.Anything;
		}
		return LIHJLAEOFLI.get_Item(JFDBEBMJNEE);
	}

	public void AIJNCAPLLCJ(KCNALCBOMGF.GCGBHHKAGEM INNMNALACOC)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		EOCICAPEMPG(IDJOLHPECMD: false);
	}

	protected override void FALCDMCOLAO()
	{
		KPJAGMKJMCP();
		GKMJFJBANKB?.GCOIBHGFMOC();
		MJPGHMECBDF.GCOIBHGFMOC();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		base.FALCDMCOLAO();
	}

	private void KGOKNDJHPKK(int OFIODIIEEBC, uint GLMHFKJLMDP)
	{
		BFBHOPNFDKO bFBHOPNFDKO = MOHCBBFJAPM(OFIODIIEEBC);
		if (bFBHOPNFDKO != null)
		{
			if (!KGNNCMHGCLA.TryGetValue(GLMHFKJLMDP, out var value))
			{
				ICGIBJMKKJL.HCACLDKOOCC("not find gundata, id:{0}", GLMHFKJLMDP);
				return;
			}
			bFBHOPNFDKO.LINKLEHOKJE(value.MGHHIKEPMBM);
			bFBHOPNFDKO.OOBMAFNFHCM();
			bFBHOPNFDKO.CCCEDIBMMAM();
			ODEILJEOKHG();
			BNNADPOCPCJ();
		}
	}

	private int FCDDPBEFIND(HOGMBEAGBGE JNOCIEIJIND)
	{
		return JNOCIEIJIND switch
		{
			HOGMBEAGBGE.SR => 4, 
			HOGMBEAGBGE.SSR => 5, 
			_ => -1, 
		};
	}

	private void HLKGDCCKJPM()
	{
		int num = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
		ACDJBIADIOA(num);
		POPAOOLNPJI(num);
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
	}

	private bool EFOEJMHCCOD()
	{
		bool flag = true;
		foreach (BFBHOPNFDKO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			flag = item.OMPKIALFHKL != 0;
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	private bool KGFFODEAHOF(out int FMAOJIAPFAH)
	{
		FMAOJIAPFAH = 0;
		if (OPLELFOLEAP == HOGMBEAGBGE.Anything)
		{
			return false;
		}
		if (OPLELFOLEAP == HOGMBEAGBGE.SR)
		{
			FMAOJIAPFAH = 4;
		}
		else if (OPLELFOLEAP == HOGMBEAGBGE.SSR)
		{
			FMAOJIAPFAH = 5;
		}
		return true;
	}

	public HABCBCNJMKH IBJOGEJDIEO()
	{
		return this;
	}

	private void GGOPFIMEDAI(BFBHOPNFDKO CHNJJABLHNK)
	{
		uint num = CHNJJABLHNK.MGHHIKEPMBM;
		if (num != 0)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			EOCICAPEMPG(IDJOLHPECMD: true);
			EOICOPLMKAL kHPNDKKKENF = EOICOPLMKAL.PGNLCLGAJCO(num);
			HOGEJKMPCFM(kHPNDKKKENF);
			PCKPNNDGPPO();
		}
	}

	private bool KNNMIFGJDHH(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		foreach (BFBHOPNFDKO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.OMPKIALFHKL == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	private bool KKFMKJNCJFC(int OJIELGMDBIA, HOGMBEAGBGE JNOCIEIJIND)
	{
		switch (JNOCIEIJIND)
		{
		case HOGMBEAGBGE.Anything:
			return true;
		case HOGMBEAGBGE.SR:
			if (OJIELGMDBIA == 4)
			{
				return true;
			}
			break;
		}
		if (JNOCIEIJIND == HOGMBEAGBGE.SSR && OJIELGMDBIA == 5)
		{
			return true;
		}
		return false;
	}

	protected override void HEIOIBOCHLK()
	{
		MDIIGAPNLHH(0);
		int iHCHOJFOAAJ = KJGMFGLGKBK();
		GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(iHCHOJFOAAJ, 0uL);
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	public bool HBAEEHBHGPA(KCNALCBOMGF.NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private int KJGMFGLGKBK()
	{
		List<KCNALCBOMGF.GCGBHHKAGEM> list = GKMJFJBANKB.AJABAGOCGFE();
		if (list == null)
		{
			return -1;
		}
		foreach (KCNALCBOMGF.GCGBHHKAGEM item in list)
		{
			if (!item.FNHGFHMBMMB && !KNNMIFGJDHH(item.IHCHOJFOAAJ))
			{
				return item.IHCHOJFOAAJ;
			}
		}
		return -1;
	}

	private void FKJGOPICBLL(uint PAKJNBLLJEJ, BFBHOPNFDKO CHNJJABLHNK = null)
	{
		if (!ALPDHLCLEPM(out var _, out var OMACPAPFABA))
		{
			CDHKDBNOAKM?.FPJAMOLLBHO(DOGCAADHEGM: false);
			CDHKDBNOAKM = null;
			return;
		}
		BFBHOPNFDKO bFBHOPNFDKO = MOHCBBFJAPM(OMACPAPFABA);
		if (bFBHOPNFDKO != CHNJJABLHNK)
		{
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(PAKJNBLLJEJ);
			if (!KKFMKJNCJFC(pCODPEIDJAH.LLHOLOLDGHL, CFFOHNHMOKI(OMACPAPFABA)))
			{
				CDHKDBNOAKM?.FPJAMOLLBHO(DOGCAADHEGM: false);
				CDHKDBNOAKM = null;
			}
			else if (bFBHOPNFDKO != CDHKDBNOAKM)
			{
				CDHKDBNOAKM?.FPJAMOLLBHO(DOGCAADHEGM: false);
				CDHKDBNOAKM = bFBHOPNFDKO;
				CDHKDBNOAKM?.FPJAMOLLBHO(DOGCAADHEGM: true);
			}
		}
	}

	private async void JDPKOKEFKFK(GameObject PJIBLJBPEAO)
	{
		if (!EFOEJMHCCOD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(381104));
			return;
		}
		List<HJAKEIBFOIP> list = new List<HJAKEIBFOIP>();
		foreach (BFBHOPNFDKO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			long num = item.OMPKIALFHKL;
			if (!KGNNCMHGCLA.TryGetValue(num, out var value))
			{
				ICGIBJMKKJL.HCACLDKOOCC("Get GunPreset Error!!!!, gunId:{0}", num);
			}
			else
			{
				list.Add(value);
			}
		}
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		PBHNNFLPLEH.CGIOLGMOCDI(list, (int FBALCCPOKGO) =>
		{
			BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().PLMBBPKJGBI(LLODOHKONNJ.NHKPCEKHMKG);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
			}
		});
	}

	public void EOGHFFGOFGL(KCNALCBOMGF.GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
	{
		DCIBNCFLDKB();
		DLODMMBEMDK(NGADOECMJMP: true);
		EOCICAPEMPG(IDJOLHPECMD: false);
		int gLMHFKJLMDP = INNMNALACOC.GLMHFKJLMDP;
		if (!ALPDHLCLEPM(out var GLMHFKJLMDP, out var OMACPAPFABA) || gLMHFKJLMDP == GLMHFKJLMDP)
		{
			return;
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(gLMHFKJLMDP);
		HOGMBEAGBGE jNOCIEIJIND = CFFOHNHMOKI(OMACPAPFABA);
		if (!KKFMKJNCJFC(pCODPEIDJAH.LLHOLOLDGHL, jNOCIEIJIND))
		{
			PJPLAMJEDAF(pCODPEIDJAH.LLHOLOLDGHL, jNOCIEIJIND);
			return;
		}
		if (GLMHFKJLMDP == 0)
		{
			ACDJBIADIOA(gLMHFKJLMDP);
			KGOKNDJHPKK(OMACPAPFABA, (uint)gLMHFKJLMDP);
			POPAOOLNPJI(gLMHFKJLMDP);
			GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
			return;
		}
		bool flag = KKFKPHMJOGO((uint)gLMHFKJLMDP, out var LIIAEDJDEMG);
		ACDJBIADIOA(GLMHFKJLMDP);
		ACDJBIADIOA(gLMHFKJLMDP);
		KGOKNDJHPKK(OMACPAPFABA, (uint)gLMHFKJLMDP);
		if (flag)
		{
			KGOKNDJHPKK(LIIAEDJDEMG.JGHOMMNALCB, GLMHFKJLMDP);
		}
		POPAOOLNPJI(gLMHFKJLMDP);
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true, DOONCNOGFAM: false);
	}

	protected override void CBNHIAGIGNK()
	{
		GKMJFJBANKB?.BNMIMODLHDJ();
		base.CBNHIAGIGNK();
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public bool HBAEEHBHGPA(KCNALCBOMGF.GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
	{
		long num = INNMNALACOC.PAKJNBLLJEJ;
		if (!KGNNCMHGCLA.TryGetValue(num, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有查找到对应预设数据, gunId:{0}", num);
			return false;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		EOCICAPEMPG(IDJOLHPECMD: true);
		EOICOPLMKAL kHPNDKKKENF = EOICOPLMKAL.PGNLCLGAJCO(value.MGHHIKEPMBM);
		HOGEJKMPCFM(kHPNDKKKENF);
		PCKPNNDGPPO();
		return true;
	}

	private void MDIIGAPNLHH(int JFDBEBMJNEE)
	{
		MJPGHMECBDF.MLOGMAKDOEA(JFDBEBMJNEE);
	}

	private void PCKPNNDGPPO()
	{
		Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DFNCCELGNOP.parent.GetComponent<RectTransform>(), vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
		DFNCCELGNOP.localPosition = localPoint;
	}

	protected override void ALOHINJCNFG()
	{
		if (FIKIEOJBCLJ)
		{
			FIKIEOJBCLJ = false;
			HMNBAKFJLHM.JIIOAIEHLDE();
			GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK: true);
		}
		base.ALOHINJCNFG();
	}

	private BFBHOPNFDKO GMKFBBCHJIP()
	{
		int pIJLKKBLNLD = MJPGHMECBDF.NELHGEPAEHC;
		return MOHCBBFJAPM(pIJLKKBLNLD);
	}

	private bool KNNMIFGJDHH(long GLMHFKJLMDP)
	{
		return KNNMIFGJDHH((uint)GLMHFKJLMDP);
	}

	private void DCIBNCFLDKB()
	{
		CDHKDBNOAKM?.FPJAMOLLBHO(DOGCAADHEGM: false);
		CDHKDBNOAKM = null;
	}

	private void IKHOGJECMOI(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		HOGMBEAGBGE hOGMBEAGBGE = CFFOHNHMOKI(NLAPLMOGJLC);
		HOGMBEAGBGE hOGMBEAGBGE2 = CFFOHNHMOKI(MBJFDNPFFDM);
		if (hOGMBEAGBGE != hOGMBEAGBGE2)
		{
			OPLELFOLEAP = hOGMBEAGBGE2;
			GKMJFJBANKB.BICAGFDJPOD();
			ODEILJEOKHG(FPLGJCPHIKK: true, DOONCNOGFAM: true);
		}
		BFBHOPNFDKO bFBHOPNFDKO = MJPGHMECBDF.HKHDIBEKMFH;
		if (bFBHOPNFDKO == null)
		{
			POPAOOLNPJI(0);
		}
		else if (bFBHOPNFDKO.OMPKIALFHKL == 0L)
		{
			int num = GKMJFJBANKB.DGAFFKNNKAC.DOCHGPKIEIH;
			if (KNNMIFGJDHH(num))
			{
				int num2 = KJGMFGLGKBK();
				GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(num2, 0uL);
				POPAOOLNPJI(num2);
			}
			else
			{
				GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(num, 0uL);
				POPAOOLNPJI(num);
			}
		}
		else
		{
			int num3 = (int)bFBHOPNFDKO.OMPKIALFHKL;
			GKMJFJBANKB.DGAFFKNNKAC.NHDMAFCHFIK(num3, 0uL);
			POPAOOLNPJI(num3);
		}
	}

	public void EOGHFFGOFGL(KCNALCBOMGF.NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
	{
	}

	private void ODEILJEOKHG(bool FPLGJCPHIKK = true, bool DOONCNOGFAM = false)
	{
		List<KCNALCBOMGF.GCGBHHKAGEM> list = GKMJFJBANKB.NAAAPOHFHMB;
		if (list == null)
		{
			return;
		}
		foreach (KCNALCBOMGF.GCGBHHKAGEM item in list)
		{
			item.FNHGFHMBMMB = KNNMIFGJDHH(item.IHCHOJFOAAJ);
		}
		GKMJFJBANKB.PAEFGKNMGNH(FPLGJCPHIKK, DOONCNOGFAM);
	}
}
