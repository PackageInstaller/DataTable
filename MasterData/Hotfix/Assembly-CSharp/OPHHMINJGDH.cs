using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPHHMINJGDH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool BCDJGOMPJNM;

	private CLNDGHLOHNP CNKPBIJCLCB;

	private CLNDGHLOHNP DENBOAAOKEG;

	private CLNDGHLOHNP EALIJMPMPPA;

	private MJHJCPICCOD JCFKEMMDOMP;

	private EOODKKILEIK ONJDHHJFOHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text ACGLEOGCEBB;

	private Text MDPHBEDHNFI;

	private Text HKBFFCPCLEB;

	private Text MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	private GFButton GBILFDGAGCJ;

	private Button MDOKDHOMPNJ;

	private Button PPHOJFFLOEO;

	private RectTransform MPJBMEEPGLD;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KOAOKFEEHHA;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text FBDOOKJDOMP;

	private Image GJMJBJBOALH;

	private Animator KNLOEPNJDIK;

	private List<CLNDGHLOHNP> LINNEAIGLPJ => Singleton<OCOKBDONLOK>.Instance.ELAEOJPAJAF;

	private List<CLNDGHLOHNP> LMAAOGAAAED => Singleton<OCOKBDONLOK>.Instance.MEEOCHPFKFL;

	public OPHHMINJGDH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		CEKCHDFLCKG();
		PFJNFEGPIJJ();
	}

	private void PFJNFEGPIJJ()
	{
		Transform transform = KOAOKFEEHHA.transform;
		Transform iIHMKDNGOAA = ((transform.childCount <= 0) ? KOAOKFEEHHA.GHHMGPGKEBD() : transform.GetChild(0));
		JCFKEMMDOMP = new MJHJCPICCOD(iIHMKDNGOAA);
		RectTransform mPJBMEEPGLD = MPJBMEEPGLD;
		ONJDHHJFOHA = new EOODKKILEIK(mPJBMEEPGLD.transform, AJKMMEKKFND, IAGDDHMMIKN);
	}

	[CompilerGenerated]
	private void OHPCPIMAAEL(GameObject PJIBLJBPEAO)
	{
		HHGGEDHEEDM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void HLDHDAEBLLE(RepeatedField<uint> JMPAMAHIFAE)
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<OCOKBDONLOK>.Instance.LHKBAGPNINN(JMPAMAHIFAE, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				if (Singleton<KOOODOBOGBA>.Instance.OPNPKKBKBJG())
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Dialog, () =>
					{
						PKBKGFGNFBL();
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					PKBKGFGNFBL(ENDKBHEGJFI: false);
				}
			}
			DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	private void IAGDDHMMIKN()
	{
		KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		KPCJANEPIPL(1);
	}

	private void EFFCDDFMFGJ(CLNDGHLOHNP ILIEJECHCID)
	{
		if (ILIEJECHCID == null)
		{
			CMKMNMPAKDE.FFBODONHIOJ();
			return;
		}
		int num = LMAAOGAAAED.IndexOf(ILIEJECHCID);
		int jFDBEBMJNEE = num - 1;
		if (num < 0)
		{
			jFDBEBMJNEE = 0;
		}
		CMKMNMPAKDE.CHMBEHKCGJE(jFDBEBMJNEE);
		CMKMNMPAKDE.FFBODONHIOJ();
	}

	private void AJKMMEKKFND()
	{
		KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		KPCJANEPIPL(-1);
	}

	private void KHKDGLCIDMD()
	{
		if (EALIJMPMPPA != null)
		{
			bool cEBFNMDHFAA = Singleton<OCOKBDONLOK>.Instance.KCCMPMGDHHC(EALIJMPMPPA.IHCHOJFOAAJ);
			uint num = EALIJMPMPPA.NLDIEBOKMDP.Keys.First();
			uint iNBEPFFJIJG = EALIJMPMPPA.NLDIEBOKMDP.Values.First();
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			JCFKEMMDOMP.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			JCFKEMMDOMP.OEHACFHOMIH(cEBFNMDHFAA);
			MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			HKBFFCPCLEB.text = dataById.BDMPMGPJDOH.EFBNCCHMFCE;
			MIFDJNKHAEC.text = HOMJKCMHFCE.OEFJKLGKDEC(630032, EALIJMPMPPA.CFPDINLKEEA);
		}
	}

	[CompilerGenerated]
	private void NMLEENJHGEL(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			if (Singleton<KOOODOBOGBA>.Instance.OPNPKKBKBJG())
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Dialog, () =>
				{
					PKBKGFGNFBL();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else
			{
				PKBKGFGNFBL(ENDKBHEGJFI: false);
			}
		}
		DLODMMBEMDK(NGADOECMJMP: true);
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

	private void CFHIPHDPNFF(CPAPMFHIDKI DLAOKFNHIGE)
	{
		HLDHDAEBLLE(new RepeatedField<uint> { DLAOKFNHIGE.JCBIFKPFNNG.IHCHOJFOAAJ });
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CEKCHDFLCKG()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = IMEGMNLEKDE;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		CMKMNMPAKDE.NDHGHLJMJKB = LMAAOGAAAED.Count;
	}

	private void HPOCIJFDHCC()
	{
		CLNDGHLOHNP iLIEJECHCID = Singleton<OCOKBDONLOK>.Instance.MLHBKLMPMGL();
		EFFCDDFMFGJ(iLIEJECHCID);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void GOKKHMCPHLF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GBILFDGAGCJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HPOCIJFDHCC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(PPHOJFFLOEO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HHGGEDHEEDM();
		};
	}

	[CompilerGenerated]
	private void HLKBIJJPDLE()
	{
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void OOHPCPNFMCP(GameObject PJIBLJBPEAO)
	{
		HPOCIJFDHCC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GBILFDGAGCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Location");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		PPHOJFFLOEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GetAll");
		MPJBMEEPGLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		FBDOOKJDOMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpPrefix");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		CPAPMFHIDKI iMBDBDFDNLH = new CPAPMFHIDKI(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void IAPACKJKFAL(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PKBKGFGNFBL(bool ENDKBHEGJFI = true)
	{
		uint num = Singleton<OCOKBDONLOK>.Instance.OOPCDMFNNIE;
		ALECGJNLLNK.text = num.ToString();
		BCDJGOMPJNM = Singleton<OCOKBDONLOK>.Instance.JDFDGIIJIJL == Singleton<OCOKBDONLOK>.Instance.HANEODGLNDF;
		if (BCDJGOMPJNM)
		{
			FBDOOKJDOMP.text = HOMJKCMHFCE.OEFJKLGKDEC(630031);
			GJMJBJBOALH.fillAmount = 1f;
			ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			FBDOOKJDOMP.text = HOMJKCMHFCE.OEFJKLGKDEC(630030);
			CLNDGHLOHNP cLNDGHLOHNP = Singleton<OCOKBDONLOK>.Instance.PCIODLAPLIH();
			CLNDGHLOHNP cLNDGHLOHNP2 = Singleton<OCOKBDONLOK>.Instance.NEIPLPGNIEF(cLNDGHLOHNP, GNNMPHMIFFF: true);
			uint num2 = num - cLNDGHLOHNP.CFPDINLKEEA;
			if (num == 0)
			{
				num2 = 0u;
			}
			uint num3 = cLNDGHLOHNP2.OOPCDMFNNIE - cLNDGHLOHNP.CFPDINLKEEA;
			ACGLEOGCEBB.text = $"{num2}/{num3}";
			GJMJBJBOALH.fillAmount = (float)num2 / (float)num3;
		}
		CNKPBIJCLCB = Singleton<OCOKBDONLOK>.Instance.FPGJLCJDFEK();
		DENBOAAOKEG = Singleton<OCOKBDONLOK>.Instance.PCIODLAPLIH();
		KPCJANEPIPL(0);
		if (ENDKBHEGJFI)
		{
			HPOCIJFDHCC();
		}
		else
		{
			CMKMNMPAKDE.FFBODONHIOJ();
		}
		PPHOJFFLOEO.KJKHOEOBEPE(Singleton<OCOKBDONLOK>.Instance.CEACAKHIHKN);
	}

	private void HHGGEDHEEDM()
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (CLNDGHLOHNP item in LMAAOGAAAED)
		{
			if (Singleton<OCOKBDONLOK>.Instance.JFOHCHJKKKG(item.IHCHOJFOAAJ))
			{
				repeatedField.Add(item.IHCHOJFOAAJ);
			}
		}
		HLDHDAEBLLE(repeatedField);
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		CPAPMFHIDKI cPAPMFHIDKI = FJBGLHBOJJI.DMLAAAJAFLL as CPAPMFHIDKI;
		CLNDGHLOHNP cLNDGHLOHNP = Singleton<OCOKBDONLOK>.Instance.MEEOCHPFKFL.get_Item(LMOJOLOLOCJ);
		if (cPAPMFHIDKI != null && cLNDGHLOHNP != null)
		{
			cPAPMFHIDKI.MPMFKFDPKNM(cLNDGHLOHNP, CFHIPHDPNFF);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	private void KPCJANEPIPL(int CPEJGNIEADA)
	{
		EALIJMPMPPA = ((CPEJGNIEADA == 0) ? CNKPBIJCLCB : Singleton<OCOKBDONLOK>.Instance.PDHODDBNKBN(EALIJMPMPPA, CPEJGNIEADA == 1));
		if (EALIJMPMPPA != null)
		{
			int num = LINNEAIGLPJ.IndexOf(EALIJMPMPPA);
			ONJDHHJFOHA.KMBLDIGLCBL(0, num != 0);
			ONJDHHJFOHA.KMBLDIGLCBL(1, num != LINNEAIGLPJ.Count - 1);
			KHKDGLCIDMD();
		}
	}
}
