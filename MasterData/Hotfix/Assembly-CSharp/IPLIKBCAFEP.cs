using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using Sirenix.Utilities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPLIKBCAFEP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HDNEAKJHHME
	{
		public uint enemy;

		public HDNEAKJHHME()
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

	[CompilerGenerated]
	private sealed class HKLIAJPMOBA
	{
		public int enemyLevel;

		public ELCJBMGILCA stageEnemyData;

		public HDNEAKJHHME CS_0024_003C_003E8__locals1;

		public HKLIAJPMOBA()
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

		internal void DNDPOJBCACP()
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals1.enemy, enemyLevel, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.BlankStage, (int)stageEnemyData.DEGIHLKPONG);
		}
	}

	private MKKFBLBNOOI LDCPNIMIOBP;

	private long DCAPNIDPBNK;

	private uint DGLFPDAECOP;

	private int FMGIFLDLPLJ = -1;

	private int JKJNONCKIBE;

	private uint KDFPEPIHIPC;

	private HPPHKKKPFKF MKIAKIDCMOJ;

	private PFPNIOLHBFH ILDFFJDBDAI;

	private readonly List<NAKICBMOOGJ> KENJPPOGHAN = new List<NAKICBMOOGJ>();

	private readonly List<OBFJLFIHCGJ> HCJFJGFKFHC = new List<OBFJLFIHCGJ>();

	private readonly List<GameObject> DPGGDJIEMDF = new List<GameObject>();

	private JDEBPHNNPBC MFHPJEJDEBH;

	private string MNABJHGAGEA;

	private const uint DIFKBMDIAJO = 4u;

	private const uint OELDCEMENIB = 10u;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ANLJEBGNAMP;

	private Text FLLDIEMNNNK;

	private Text AHIJIJGANHC;

	private Text GAPBBEOBNKF;

	private Text NLEOHFMBJJE;

	private Button DFKHKPJCBEP;

	private GFButton HILCJOFGADC;

	private GFButton KNINCJKMALP;

	private GFButton LKCDBAIEFKO;

	private GFButton NPLHBCPBHEM;

	private GFButton CLGCPGOHAND;

	private Button GDAFPBPJKPG;

	private ScrollListChild DLKPKBIHCOC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild MGNGNHKPHDN;

	private RectTransform OHNGCMJGFDI;

	private RectTransform EHDFMPBGOIG;

	private RectTransform FNALCBCFBAL;

	private RectTransform MIDOKNJFHMF;

	private RectTransform GBOIIAOMNFD;

	private RectTransform KCMNPAAHEEN;

	private RectTransform CNEPKECBNHB;

	private RectTransform LFFFIMKACHJ;

	private Animator IDPOFANMEII;

	private GFButton AOBPNDAIAAO;

	private RectTransform LADIKPKLBBH;

	private ScrollRect ENCKNBNFCGK;

	private Animator KNLOEPNJDIK;

	private Image BLJDKBIHIFA;

	private RectTransform AFAALCNEABC;

	protected override void ALOHINJCNFG()
	{
		if (ILDFFJDBDAI != null)
		{
			ILDFFJDBDAI.CIAEDPEJOJI("Highlighted");
			ILDFFJDBDAI.CIAEDPEJOJI("Idle02");
		}
		else
		{
			Debug.LogError("_chapterItem == null in UIControlFightBattleDialog.OnShowFinish()!");
		}
		base.ALOHINJCNFG();
	}

	private void CCJBBKKOEFF()
	{
		uint dONIJOKCEHD = LDCPNIMIOBP.BJHIGAPDGBP;
		uint kDFPEPIHIPC = KDFPEPIHIPC;
		HJFEJIAOIBL hJFEJIAOIBL = new HJFEJIAOIBL(2, null, dONIJOKCEHD, kDFPEPIHIPC);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(kDFPEPIHIPC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementControlFightDialog, new object[6] { true, dataById, null, null, 0u, hJFEJIAOIBL });
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KOACAKIOMLM()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(3300046), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: true, (int FBALCCPOKGO) =>
			{
				MDOHEDPMKHI();
			});
		});
	}

	protected override void CBNHIAGIGNK()
	{
		if (ILDFFJDBDAI != null)
		{
			ILDFFJDBDAI.CIAEDPEJOJI("FadeOut");
		}
		else
		{
			Debug.LogError("_chapterItem == null in UIControlFightBattleDialog.OnHide()!");
		}
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void HIAPCDGJHJD(GameObject PJIBLJBPEAO)
	{
		POGLKBACFCM();
	}

	private void MDOHEDPMKHI()
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(3300123, LDCPNIMIOBP.MOLMKCBPIAH.EFBNCCHMFCE));
		OOBMAFNFHCM(null);
	}

	[CompilerGenerated]
	private void PMAMDPGCBKJ(GameObject PJIBLJBPEAO)
	{
		CCJBBKKOEFF();
	}

	private void HJNLCPOGNKE()
	{
		Start(DGLFPDAECOP);
	}

	private void JBPKCCPHNCO(NNCBAFBAFMB DJEOOCLFLOK)
	{
		foreach (OBFJLFIHCGJ item in HCJFJGFKFHC)
		{
			item.MHEEICBDOEE();
		}
		HCJFJGFKFHC.Clear();
		foreach (GameObject item2 in DPGGDJIEMDF)
		{
			UnityEngine.Object.Destroy(item2);
		}
		DPGGDJIEMDF.Clear();
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DJEOOCLFLOK.ODMAPFKNDAO);
		HHJMIOFNAOC dataById2 = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.EBIJGBFLIBJ);
		using (IEnumerator<uint> enumerator3 = dataById2.IHBBCFGAKCH.GetEnumerator())
		{
			while (enumerator3.MoveNext())
			{
				HDNEAKJHHME hDNEAKJHHME = new HDNEAKJHHME();
				hDNEAKJHHME.enemy = enumerator3.Current;
				HKLIAJPMOBA CS_0024_003C_003E8__locals11 = new HKLIAJPMOBA();
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = hDNEAKJHHME;
				KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.enemy);
				CS_0024_003C_003E8__locals11.enemyLevel = (int)dataById.DEEHHMGDHMB + kIGIFPPMDJM.OCDBEMKEIPD;
				CS_0024_003C_003E8__locals11.stageEnemyData = HOMJKCMHFCE.NNMFPIDBIOA(CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.enemy, dataById2);
				OBFJLFIHCGJ oBFJLFIHCGJ = new OBFJLFIHCGJ(MGNGNHKPHDN.GHHMGPGKEBD());
				oBFJLFIHCGJ.PKBKGFGNFBL(kIGIFPPMDJM, dataById.DEEHHMGDHMB, () =>
				{
					Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.enemy, CS_0024_003C_003E8__locals11.enemyLevel, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.BlankStage, (int)CS_0024_003C_003E8__locals11.stageEnemyData.DEGIHLKPONG);
				});
				HCJFJGFKFHC.Add(oBFJLFIHCGJ);
				int PHKIHNGFFMD = 0;
				int DKEAKCEHBDF = 0;
				string LGLIMEGBHON = string.Empty;
				DGAGCDIJHME.AOLHCJJKHBA(new DGAGCDIJHME.ONJMADNODMM
				{
					CBLHHMLLKCE = CS_0024_003C_003E8__locals11.enemyLevel,
					MPNPDDJICHI = (int)CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.enemy,
					DEGIHLKPONG = (int)CS_0024_003C_003E8__locals11.stageEnemyData.DEGIHLKPONG
				}, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out LGLIMEGBHON);
				List<int> list3 = DGAGCDIJHME.EOKLMPJCMEM(DKEAKCEHBDF);
				List<int> list4 = FKMFKJHEBJL.IPPGDILDPGC(PHKIHNGFFMD);
				foreach (int item3 in list3)
				{
					list.Add(Convert.ToUInt32(item3));
				}
				foreach (int item4 in list4)
				{
					list2.Add((uint)item4);
				}
			}
		}
		int num = 0;
		foreach (uint item5 in JPCBKJNKKCL(list))
		{
			if (num >= 2)
			{
				break;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(GBOIIAOMNFD.gameObject, KCMNPAAHEEN.transform);
			Image component = gameObject.transform.GetChild(0).GetComponent<Image>();
			MDMJDHJHNHF dataById3 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(item5);
			component.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById3.GPCAEFFCAME + "_Weakpoint");
			gameObject.SetActive(value: true);
			DPGGDJIEMDF.Add(gameObject);
			num++;
		}
		num = 0;
		foreach (uint item6 in JPCBKJNKKCL(list2))
		{
			if (num >= 2)
			{
				break;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(GBOIIAOMNFD.gameObject, KCMNPAAHEEN.transform);
			Image component2 = gameObject2.transform.GetChild(0).GetComponent<Image>();
			GCHJFNAHLGD dataById4 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(item6);
			component2.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById4.GPCAEFFCAME + "_Weakpoint");
			gameObject2.SetActive(value: true);
			DPGGDJIEMDF.Add(gameObject2);
			num++;
		}
	}

	[CompilerGenerated]
	private void PKKJFHPIIIA(int FBALCCPOKGO)
	{
		OOBMAFNFHCM(null);
	}

	private void Start(uint EIFGBEACIOA)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(EIFGBEACIOA);
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(EIFGBEACIOA);
		StageOther stageOther = new StageOther();
		stageOther.ControlFight = new LCDPPDDNNMK();
		stageOther.ControlFight.NIGNAOPNOIE = LDCPNIMIOBP.BJHIGAPDGBP;
		stageOther.ControlFight.AABOHNOOMCM = EIFGBEACIOA;
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dataById, hBPIDIGCCAA, EIFGBEACIOA, GOLHHIBEAII: false, stageOther);
	}

	[CompilerGenerated]
	private void PILKPDJAIDA(object BPNAMLNEDMJ)
	{
		Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: false, (int FBALCCPOKGO) =>
		{
			OOBMAFNFHCM(null);
		});
		NBKOHDJGFFN lCHDHKPOFMB = new NBKOHDJGFFN(LDCPNIMIOBP.MOLMKCBPIAH.EFBNCCHMFCE);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, lCHDHKPOFMB);
	}

	private void JOIDNIPOEAB()
	{
		if (LDCPNIMIOBP.MBHMNIEFNAN == 0 || MKIAKIDCMOJ.LBPJKPPNHCF != 0)
		{
			Start(DGLFPDAECOP);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300032));
		}
	}

	[CompilerGenerated]
	private void HHJLLHBLJCF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MKIAKIDCMOJ = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(LDCPNIMIOBP.BJHIGAPDGBP);
		if (MKIAKIDCMOJ == null)
		{
			Debug.LogError($"_stageData == null for _indexData.Id:{LDCPNIMIOBP.BJHIGAPDGBP} in UIControlFightBattleDialog.Refresh()");
			return;
		}
		RepeatedField<NNCBAFBAFMB> repeatedField = MKIAKIDCMOJ.NAFMLNDGLNP;
		ENCKNBNFCGK.horizontal = (long)repeatedField.Count >= 4L;
		if (ILDFFJDBDAI != null)
		{
			GEBJCEIANIH bLBAOLKJKLI = new GEBJCEIANIH(LDCPNIMIOBP.BJHIGAPDGBP, DCAPNIDPBNK);
			ILDFFJDBDAI.AGBIEHDPONB(bLBAOLKJKLI);
		}
		else
		{
			Debug.LogError("_chapterItem == null in UIControlFightBattleDialog.Refresh()");
		}
		if (MKIAKIDCMOJ.KBOKOCEAPNN != 0)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i].ODMAPFKNDAO == MKIAKIDCMOJ.KBOKOCEAPNN)
				{
					FMGIFLDLPLJ = i;
				}
			}
			if (FMGIFLDLPLJ == -1)
			{
				Debug.LogError("_lastFinishedSubStageIndex == -1 in UIControlFightBattleDialog.Refresh()");
				JKJNONCKIBE = 0;
			}
			else if (FMGIFLDLPLJ == repeatedField.Count - 1)
			{
				JKJNONCKIBE = FMGIFLDLPLJ;
			}
			else
			{
				JKJNONCKIBE = FMGIFLDLPLJ + 1;
			}
			DGLFPDAECOP = repeatedField[JKJNONCKIBE].ODMAPFKNDAO;
		}
		else
		{
			FMGIFLDLPLJ = -1;
			DGLFPDAECOP = repeatedField.First().ODMAPFKNDAO;
			JKJNONCKIBE = 0;
		}
		KDFPEPIHIPC = DGLFPDAECOP;
		if (KENJPPOGHAN.Count == 0)
		{
			for (int j = 0; j < math.max(repeatedField.Count, 4L); j++)
			{
				NAKICBMOOGJ item = new NAKICBMOOGJ(FAALMOIFKAC.GHHMGPGKEBD());
				KENJPPOGHAN.Add(item);
			}
		}
		for (int k = 0; k < repeatedField.Count; k++)
		{
			IOLKPKPJCOJ bLBAOLKJKLI2 = new IOLKPKPJCOJ(repeatedField[k], k == 0, k == JKJNONCKIBE, MDGMOALONOI: false);
			KENJPPOGHAN.get_Item(k).AGBIEHDPONB(bLBAOLKJKLI2);
		}
		for (int l = repeatedField.Count; (long)l < 4L; l++)
		{
			IOLKPKPJCOJ bLBAOLKJKLI3 = new IOLKPKPJCOJ(null, LDIKKALICGJ: false, FJMLGHGOJAE: false, MDGMOALONOI: true);
			KENJPPOGHAN.get_Item(l).AGBIEHDPONB(bLBAOLKJKLI3);
		}
		if (JKJNONCKIBE == 0)
		{
			CNEPKECBNHB.gameObject.SetActive(LDCPNIMIOBP.MBHMNIEFNAN != 0);
			NLEOHFMBJJE.text = MKIAKIDCMOJ.LBPJKPPNHCF + "/" + LDCPNIMIOBP.MBHMNIEFNAN;
			LFFFIMKACHJ.gameObject.SetActive(value: false);
			OHNGCMJGFDI.gameObject.SetActive(value: false);
			FNALCBCFBAL.gameObject.SetActive(value: true);
			EHDFMPBGOIG.gameObject.SetActive(LDCPNIMIOBP.CDNMGOFJLJB);
			MIDOKNJFHMF.gameObject.SetActive(value: false);
			LADIKPKLBBH.gameObject.SetActive(value: false);
		}
		else if (JKJNONCKIBE == repeatedField.Count - 1 && FMGIFLDLPLJ == repeatedField.Count - 1)
		{
			CNEPKECBNHB.gameObject.SetActive(value: false);
			LFFFIMKACHJ.gameObject.SetActive(value: true);
			OHNGCMJGFDI.gameObject.SetActive(value: true);
			FNALCBCFBAL.gameObject.SetActive(value: false);
			EHDFMPBGOIG.gameObject.SetActive(value: false);
			MIDOKNJFHMF.gameObject.SetActive(value: false);
			LADIKPKLBBH.gameObject.SetActive(value: true);
		}
		else
		{
			CNEPKECBNHB.gameObject.SetActive(value: false);
			LFFFIMKACHJ.gameObject.SetActive(value: true);
			OHNGCMJGFDI.gameObject.SetActive(value: true);
			FNALCBCFBAL.gameObject.SetActive(value: false);
			EHDFMPBGOIG.gameObject.SetActive(value: false);
			MIDOKNJFHMF.gameObject.SetActive(value: true);
			LADIKPKLBBH.gameObject.SetActive(value: false);
		}
		if (LDCPNIMIOBP.DDNIBBPBPMK != 0)
		{
			ELIOFGPKNOL dataById = LKPKEOCIFAI.CPNPIFJJGAJ.GetDataById(LDCPNIMIOBP.DDNIBBPBPMK);
			if (dataById != null)
			{
				foreach (uint item2 in dataById.BJHIGAPDGBP)
				{
					JDEBPHNNPBC dataById2 = LKPKEOCIFAI.CJMJBOMGCOC.GetDataById(item2);
					if (MKIAKIDCMOJ.JNMBCMFDCOD >= dataById2.AJHCLIPHIDA)
					{
						MFHPJEJDEBH = dataById2;
					}
					if (MNABJHGAGEA == null)
					{
						MNABJHGAGEA = HOMJKCMHFCE.OEFJKLGKDEC(3300112, dataById2.AJHCLIPHIDA);
					}
				}
			}
		}
		if (MFHPJEJDEBH == null)
		{
			IDPOFANMEII.SetBool("UnLock", value: false);
		}
		else
		{
			IDPOFANMEII.SetBool("UnLock", value: true);
			BLJDKBIHIFA.sprite = APCFNMEIDEM.JPPACFHFJLK(MFHPJEJDEBH.APEDLPOOPNA);
			if (Singleton<AccountNetCmdHandler>.Instance.BAMCABALKDF(LDCPNIMIOBP.BJHIGAPDGBP) < MFHPJEJDEBH.CBLHHMLLKCE)
			{
				PDOCNHDPILG.DLPJCGHFIBL((MFHPJEJDEBH.CBLHHMLLKCE == 1) ? HOMJKCMHFCE.OEFJKLGKDEC(3300052) : HOMJKCMHFCE.OEFJKLGKDEC(3300053, MFHPJEJDEBH.MOLMKCBPIAH.EFBNCCHMFCE));
				Singleton<AccountNetCmdHandler>.Instance.EAJAJALHBLG(LDCPNIMIOBP.BJHIGAPDGBP, MFHPJEJDEBH.CBLHHMLLKCE);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogClickTabItem, this, KDFPEPIHIPC);
		if (Singleton<JMFPODHBGBC>.Instance.LDNPNDMBFOO())
		{
			NBKOHDJGFFN lCHDHKPOFMB = new NBKOHDJGFFN(LDCPNIMIOBP.MOLMKCBPIAH.EFBNCCHMFCE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, lCHDHKPOFMB);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ANLJEBGNAMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeveContent");
		FLLDIEMNNNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumInitialPower");
		AHIJIJGANHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumConsumePower");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NLEOHFMBJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Times");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		KNINCJKMALP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Raid");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DLKPKBIHCOC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpControlFightChapter");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MGNGNHKPHDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEnemy");
		OHNGCMJGFDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReset");
		EHDFMPBGOIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRaid");
		FNALCBCFBAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStart");
		MIDOKNJFHMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContinue");
		GBOIIAOMNFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ElementItem");
		KCMNPAAHEEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpElement");
		CNEPKECBNHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChallengeNum");
		LFFFIMKACHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChallenging");
		IDPOFANMEII = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Raid");
		AOBPNDAIAAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settlement");
		LADIKPKLBBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSettlement");
		ENCKNBNFCGK = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpTabList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BLJDKBIHIFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Raid");
		AFAALCNEABC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpElectric");
	}

	[CompilerGenerated]
	private void EJHLIKALICH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			FJLKKKFKGOO fJLKKKFKGOO = (FJLKKKFKGOO)MMCIMBBDCPD.CEGOMBCLFEM;
			if (fJLKKKFKGOO != null)
			{
				LDCPNIMIOBP = fJLKKKFKGOO.BFBOANGGIMC;
				DCAPNIDPBNK = fJLKKKFKGOO.OLFFCCHBKAN;
			}
			else
			{
				Debug.LogError("param == null in UIControlFightBattleDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIControlFightBattleDialog.OnInit()!");
		}
		DCLHIBHKHKB.text = LDCPNIMIOBP.MOLMKCBPIAH.EFBNCCHMFCE;
		ANLJEBGNAMP.text = LDCPNIMIOBP.CBKAMNBKFLA.EFBNCCHMFCE;
		AFAALCNEABC.gameObject.SetActive(LDCPNIMIOBP.NOEDJOGOIAD != 0 && LDCPNIMIOBP.BHAJPJNBPGD != 0);
		FLLDIEMNNNK.text = LDCPNIMIOBP.NOEDJOGOIAD.ToString();
		AHIJIJGANHC.text = LDCPNIMIOBP.BHAJPJNBPGD.ToString();
		ILDFFJDBDAI = new PFPNIOLHBFH(DLKPKBIHCOC.GHHMGPGKEBD(), CJMLPMLMOKJ: true);
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HILCJOFGADC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KOACAKIOMLM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(LKCDBAIEFKO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JOIDNIPOEAB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(KNINCJKMALP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			POGLKBACFCM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NPLHBCPBHEM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HJNLCPOGNKE();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AOBPNDAIAAO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CABPGOAPKBI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CCJBBKKOEFF();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.BattleDialogClickTabItem, BBKHFCBJKMH);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.BattleDialogRefresh, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogOpen, this, null);
		OOBMAFNFHCM(null);
	}

	[CompilerGenerated]
	private void HCFAJKNBJIM(int FBALCCPOKGO)
	{
		MDOHEDPMKHI();
	}

	private void POGLKBACFCM()
	{
		if (MFHPJEJDEBH == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(MNABJHGAGEA);
			return;
		}
		if (LDCPNIMIOBP.GPEIBKIDEAB && MKIAKIDCMOJ.HFIBKNHBNNB == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300129));
			return;
		}
		JFDKKEDGBAE lCHDHKPOFMB = new JFDKKEDGBAE(LDCPNIMIOBP, LDCPNIMIOBP.GPEIBKIDEAB ? MKIAKIDCMOJ.HFIBKNHBNNB : 10u, MKIAKIDCMOJ.JNMBCMFDCOD);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightRaidDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void LICJKEHIMFN(GameObject PJIBLJBPEAO)
	{
		JOIDNIPOEAB();
	}

	private void BBKHFCBJKMH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			KDFPEPIHIPC = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KDFPEPIHIPC);
			GAPBBEOBNKF.text = ((dataById.EOKOKEOPBGK == 0) ? "" : HOMJKCMHFCE.OEFJKLGKDEC(3300120, dataById.EOKOKEOPBGK.ToString()));
			NNCBAFBAFMB nNCBAFBAFMB = Singleton<JMFPODHBGBC>.Instance.FJCAOMIMENH(LDCPNIMIOBP.IHCHOJFOAAJ, KDFPEPIHIPC);
			if (nNCBAFBAFMB != null)
			{
				JBPKCCPHNCO(nNCBAFBAFMB);
			}
			else
			{
				Debug.LogError("subStageData == null in UIControlFightBattleDialog.ListenTabClick()!");
			}
		}
		else
		{
			Debug.LogError("message.Content == null in UIControlFightBattleDialog.ListenTabClick()!");
		}
	}

	[CompilerGenerated]
	private void AFOGNKGNAJI(GameObject PJIBLJBPEAO)
	{
		KOACAKIOMLM();
	}

	[CompilerGenerated]
	private void MPCEOIIIEBF(GameObject PJIBLJBPEAO)
	{
		CABPGOAPKBI();
	}

	[CompilerGenerated]
	private void IONDKGOIALG(object BPNAMLNEDMJ)
	{
		Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: true, (int FBALCCPOKGO) =>
		{
			MDOHEDPMKHI();
		});
	}

	private List<uint> CDPPEFHLNPN(int LJIIFBFGGDJ)
	{
		List<uint> list = new List<uint>();
		uint[] array = new uint[6] { 32u, 16u, 8u, 4u, 2u, 1u };
		foreach (uint num in array)
		{
			if (LJIIFBFGGDJ >= num)
			{
				list.Add(num);
				LJIIFBFGGDJ -= (int)num;
			}
		}
		return list;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (NAKICBMOOGJ item in KENJPPOGHAN)
		{
			item.MHEEICBDOEE();
		}
		KENJPPOGHAN.Clear();
		if (ILDFFJDBDAI != null)
		{
			ILDFFJDBDAI.MHEEICBDOEE();
			ILDFFJDBDAI = null;
		}
		else
		{
			Debug.LogError("_chapterItem == null in UIControlFightBattleDialog.OnClose()!");
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.BattleDialogClickTabItem, BBKHFCBJKMH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.BattleDialogRefresh, OOBMAFNFHCM);
		if (Singleton<JMFPODHBGBC>.Instance != null)
		{
			Singleton<JMFPODHBGBC>.Instance.LDNPNDMBFOO();
		}
	}

	[CompilerGenerated]
	private void KHHGDCEPLPD(GameObject PJIBLJBPEAO)
	{
		HJNLCPOGNKE();
	}

	private List<uint> JPCBKJNKKCL(List<uint> NAEGAPEOPEP)
	{
		global::BNCEPBILNNN<uint, uint> bNCEPBILNNN = new global::BNCEPBILNNN<uint, uint>();
		foreach (uint item in NAEGAPEOPEP)
		{
			if (bNCEPBILNNN.ContainsKey(item))
			{
				bNCEPBILNNN.get_Item(item)++;
			}
			else
			{
				bNCEPBILNNN.set_Item(item, 1u);
			}
		}
		bNCEPBILNNN.Sort((KeyValuePair<uint, uint> a, KeyValuePair<uint, uint> b) => b.Value.CompareTo(a.Value));
		return bNCEPBILNNN.FIEDCPEEAPO.ToList();
	}

	public IPLIKBCAFEP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABPGOAPKBI()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3300128), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(LDCPNIMIOBP.BJHIGAPDGBP, NHFFPEKEGLN: false, (int FBALCCPOKGO) =>
			{
				OOBMAFNFHCM(null);
			});
			NBKOHDJGFFN lCHDHKPOFMB = new NBKOHDJGFFN(LDCPNIMIOBP.MOLMKCBPIAH.EFBNCCHMFCE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, lCHDHKPOFMB);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}
}
