using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFMKAIDCCEB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AGOFPLGPKPD> FPMAMMPFBMA;

	private AGOFPLGPKPD AFCKJJDCLMN;

	private int AKIAOKHAPHL;

	private LBBAOMDHLJA JCMOKLHBGEH;

	private int BDJOLBHKDJN;

	private List<DOJMNCEFIOO> OCGAEIILJKI;

	private List<LBBAOMDHLJA> DGIMIHCPIMP;

	private List<JKOHMKFLPDG> NLPJLCIDNHF;

	private List<LBBAOMDHLJA> IFFOJAOJKKD;

	private int AIGEFHAJCHN;

	private int AGABAINNCEO;

	private ADBKBKOMBDG OCGDJKHNEEP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button OMBLGEKENFA;

	private Button ENIHGNMFCMH;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController JFAKBFNPLDF;

	private RectTransform HFGHFMJGDEH;

	private GFButton BMJIEFINFDM;

	private RectTransform BNMPJJOHGOG;

	private SuperGridScrollerController EPNDEOBFELE;

	private AutoScrollFade DGCBHFJCAIB;

	[CompilerGenerated]
	private void PCFKHIAOFNH(GameObject PJIBLJBPEAO)
	{
		AGABAINNCEO = Mathf.Min(AIGEFHAJCHN - 1, AGABAINNCEO + 1);
		OACPJGEMGHA(AGABAINNCEO);
	}

	private void LIFLJIOIMNM()
	{
		DGIMIHCPIMP = new List<LBBAOMDHLJA>();
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < OCGAEIILJKI.Count; i++)
		{
			Transform iIHMKDNGOAA = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			LBBAOMDHLJA lBBAOMDHLJA = new LBBAOMDHLJA(iIHMKDNGOAA, BNMPJJOHGOG.gameObject);
			lBBAOMDHLJA.BENMEDLNAMJ(LMPIGMDDNJA);
			DGIMIHCPIMP.Add(lBBAOMDHLJA);
		}
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		ADBKBKOMBDG iMBDBDFDNLH = new ADBKBKOMBDG(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JFAKBFNPLDF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Template");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		BMJIEFINFDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dropdown");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		EPNDEOBFELE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_DropdownList");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
	}

	public FFMKAIDCCEB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			BDJOLBHKDJN = (int)BLBAOLKJKLI.CEGOMBCLFEM;
		}
		else
		{
			BDJOLBHKDJN = 0;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(BMJIEFINFDM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EPNDEOBFELE.KJKHOEOBEPE(!EPNDEOBFELE.gameObject.activeSelf);
			if (EPNDEOBFELE.gameObject.activeSelf)
			{
				EPNDEOBFELE.OOBMAFNFHCM();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AGABAINNCEO = Mathf.Max(0, AGABAINNCEO - 1);
			OACPJGEMGHA(AGABAINNCEO);
		};
		ButtonEventTriggerListener.GMBACJEEACH(ENIHGNMFCMH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AGABAINNCEO = Mathf.Min(AIGEFHAJCHN - 1, AGABAINNCEO + 1);
			OACPJGEMGHA(AGABAINNCEO);
		};
	}

	private void PGHKDDFPCPB()
	{
		IFFOJAOJKKD = new List<LBBAOMDHLJA>();
		for (int i = 0; i < NLPJLCIDNHF.Count; i++)
		{
			Transform iIHMKDNGOAA = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			LBBAOMDHLJA lBBAOMDHLJA = new LBBAOMDHLJA(iIHMKDNGOAA, BNMPJJOHGOG.gameObject);
			lBBAOMDHLJA.BENMEDLNAMJ(LMPIGMDDNJA);
			IFFOJAOJKKD.Add(lBBAOMDHLJA);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		DFCLAJHAKPH();
		BBHDMNPLFMA();
		PCPPIAALODP();
		GICLCAGJPHP();
	}

	private void OACPJGEMGHA(int JFDBEBMJNEE)
	{
		EPNDEOBFELE.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGABAINNCEO = JFDBEBMJNEE;
		switch (AKIAOKHAPHL)
		{
		case 0:
			KHMPPFEKFOG((uint)(AGABAINNCEO + 1));
			break;
		case 1:
			HJINOBKFOBN((uint)(AGABAINNCEO + 1));
			break;
		}
		EMIDGKKCKEG();
	}

	public void DFCLAJHAKPH()
	{
		List<uint> list = new List<uint> { 400064u, 400065u };
		FPMAMMPFBMA = new List<AGOFPLGPKPD>();
		for (int i = 0; i < 2; i++)
		{
			uint iPHIGCPAMGO = list.get_Item(i);
			Transform transform = ACFMFOBCFFI.transform;
			Transform iIHMKDNGOAA = ((transform.childCount <= i) ? ACFMFOBCFFI.GHHMGPGKEBD() : transform.GetChild(i));
			FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN();
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO);
			fADFLBJMJCN.BPNKIHNBAED = JANJCJEIHJC;
			fADFLBJMJCN.JGHOMMNALCB = i;
			AGOFPLGPKPD item = new AGOFPLGPKPD(iIHMKDNGOAA, fADFLBJMJCN);
			FPMAMMPFBMA.Add(item);
		}
	}

	private void HJINOBKFOBN(uint JJDBINEHHEK)
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK);
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < NLPJLCIDNHF.Count; i++)
		{
			LBBAOMDHLJA lBBAOMDHLJA = DGIMIHCPIMP.get_Item(i);
			JKOHMKFLPDG jKOHMKFLPDG = NLPJLCIDNHF.get_Item(i);
			lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: true);
			bool flag = true;
			string iMBDBDFDNLH = "";
			switch (jKOHMKFLPDG.PAPJDGEPNMB)
			{
			case 1u:
				iMBDBDFDNLH = "+" + (dataById.MCPDEKIHDHG * 100.0).ToString("F2") + "%";
				break;
			case 2u:
				iMBDBDFDNLH = "+" + dataById.BJBKKCKJEGE;
				break;
			case 3u:
			{
				JJMJDLIJMJC dataById2 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				iMBDBDFDNLH = "+" + Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById2, JJDBINEHHEK);
				flag = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById2, JJDBINEHHEK) != 0;
				break;
			}
			case 4u:
			{
				JJMJDLIJMJC dataById2 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				iMBDBDFDNLH = "+" + Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById2, JJDBINEHHEK);
				flag = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById2, JJDBINEHHEK) != 0;
				break;
			}
			case 5u:
				if (dataById.BPGLKMJMMJL.Count > 0)
				{
					iMBDBDFDNLH = "+" + dataById.BPGLKMJMMJL.Values.First();
				}
				else
				{
					flag = false;
				}
				break;
			case 6u:
				if (dataById.KOGMLIGIJCJ.Count > 0)
				{
					iMBDBDFDNLH = "+" + dataById.KOGMLIGIJCJ.Values.First();
				}
				else
				{
					flag = false;
				}
				break;
			}
			Sprite iFECOKPIPNB = APCFNMEIDEM.LJKFCBPIPDA(jKOHMKFLPDG.HJANMMINPGN);
			if (flag)
			{
				lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: true);
				lBBAOMDHLJA.PKBKGFGNFBL(iFECOKPIPNB, jKOHMKFLPDG.LOFOELMBDBM.EFBNCCHMFCE, iMBDBDFDNLH, jKOHMKFLPDG.HGJEHAGCKCE.EFBNCCHMFCE);
			}
			else
			{
				lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC((dataById.CBLHHMLLKCE == Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE) ? 400076 : 400055, dataById.CBLHHMLLKCE);
		OMBLGEKENFA.interactable = AGABAINNCEO > 0;
		ENIHGNMFCMH.interactable = AGABAINNCEO < AIGEFHAJCHN - 1;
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

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		ADBKBKOMBDG aDBKBKOMBDG = FJBGLHBOJJI.DMLAAAJAFLL as ADBKBKOMBDG;
		aDBKBKOMBDG.PKBKGFGNFBL(LMOJOLOLOCJ, OACPJGEMGHA);
		aDBKBKOMBDG.GHFBIPNAGJM(AGABAINNCEO != LMOJOLOLOCJ);
		if (AGABAINNCEO == LMOJOLOLOCJ)
		{
			OCGDJKHNEEP = aDBKBKOMBDG;
		}
	}

	[CompilerGenerated]
	private void OHPCPIMAAEL(GameObject PJIBLJBPEAO)
	{
		AGABAINNCEO = Mathf.Max(0, AGABAINNCEO - 1);
		OACPJGEMGHA(AGABAINNCEO);
	}

	private void GICLCAGJPHP()
	{
		NLPJLCIDNHF = new List<JKOHMKFLPDG>();
		for (int i = 0; i < LKPKEOCIFAI.DPGDEIKJCLB.Count; i++)
		{
			JKOHMKFLPDG item = LKPKEOCIFAI.DPGDEIKJCLB[i];
			NLPJLCIDNHF.Add(item);
		}
		NLPJLCIDNHF = NLPJLCIDNHF.OrderBy((JKOHMKFLPDG o) => o.CJNEODFGAGP).ToList();
		PGHKDDFPCPB();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JANJCJEIHJC(BDJOLBHKDJN);
	}

	private void LMPIGMDDNJA(LBBAOMDHLJA OIAPNLFMIFI)
	{
		if (JCMOKLHBGEH != OIAPNLFMIFI)
		{
			JCMOKLHBGEH?.FALCDMCOLAO();
			JCMOKLHBGEH = OIAPNLFMIFI;
		}
	}

	private void KHMPPFEKFOG(uint JJDBINEHHEK)
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK);
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < DGIMIHCPIMP.Count; i++)
		{
			LBBAOMDHLJA lBBAOMDHLJA = DGIMIHCPIMP.get_Item(i);
			int iMBDBDFDNLH = DHCBOKOAOOE.ILBMMLIJCGI(dataById.EFKLPICPEEE, OCGAEIILJKI.get_Item(i).MGAHHAMNLIM);
			lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: true);
			lBBAOMDHLJA.EDLBKDIJAIJ(OCGAEIILJKI.get_Item(i), iMBDBDFDNLH);
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC((dataById.CBLHHMLLKCE == Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE) ? 400076 : 400055, dataById.CBLHHMLLKCE);
		OMBLGEKENFA.interactable = AGABAINNCEO > 0;
		ENIHGNMFCMH.interactable = AGABAINNCEO < AIGEFHAJCHN - 1;
	}

	private void OACPJGEMGHA(int JFDBEBMJNEE, ADBKBKOMBDG HAFIIBEOPNO)
	{
		OCGDJKHNEEP?.GHFBIPNAGJM(LIGNLLAANKI: true);
		OCGDJKHNEEP = HAFIIBEOPNO;
		OCGDJKHNEEP?.GHFBIPNAGJM(LIGNLLAANKI: false);
		OACPJGEMGHA(JFDBEBMJNEE);
	}

	private void BBHDMNPLFMA()
	{
		AIGEFHAJCHN = (int)LKPKEOCIFAI.MLHEFHLGCJD.Count;
		AGABAINNCEO = (int)(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE - 1);
		EPNDEOBFELE.NDHGHLJMJKB = AIGEFHAJCHN;
		EPNDEOBFELE.FNDPOPNPFMI = IMEGMNLEKDE;
		EPNDEOBFELE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FALCDMCOLAO()
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		OCGDJKHNEEP?.GHFBIPNAGJM(LIGNLLAANKI: true);
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: true);
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PCPPIAALODP()
	{
		OCGAEIILJKI = new List<DOJMNCEFIOO>();
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = LKPKEOCIFAI.GFJAIFMDLKN[i];
			if (dOJMNCEFIOO.HCNDCOHGKAL != 0)
			{
				OCGAEIILJKI.Add(dOJMNCEFIOO);
			}
		}
		OCGAEIILJKI = OCGAEIILJKI.OrderBy((DOJMNCEFIOO o) => o.HCNDCOHGKAL).ToList();
		LIFLJIOIMNM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OOHPCPNFMCP(GameObject PJIBLJBPEAO)
	{
		EPNDEOBFELE.KJKHOEOBEPE(!EPNDEOBFELE.gameObject.activeSelf);
		if (EPNDEOBFELE.gameObject.activeSelf)
		{
			EPNDEOBFELE.OOBMAFNFHCM();
		}
	}

	private void EMIDGKKCKEG()
	{
		if (DGCBHFJCAIB.gameObject.activeInHierarchy)
		{
			DGCBHFJCAIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			DGCBHFJCAIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		EPNDEOBFELE.KJKHOEOBEPE(JLDANEKNAAH: false);
		AKIAOKHAPHL = OFIODIIEEBC;
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: true);
		AFCKJJDCLMN = FPMAMMPFBMA.get_Item(OFIODIIEEBC);
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: false);
		switch (OFIODIIEEBC)
		{
		case 0:
			KHMPPFEKFOG((uint)(AGABAINNCEO + 1));
			break;
		case 1:
			HJINOBKFOBN((uint)(AGABAINNCEO + 1));
			break;
		}
		EMIDGKKCKEG();
	}
}
