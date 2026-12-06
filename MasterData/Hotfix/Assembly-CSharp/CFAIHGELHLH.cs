using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFAIHGELHLH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JKHJANAKHBA
	{
		public bool IGOKDMINHEG;

		public bool IBBFCAAOENK;

		public bool PBAOLKMKCCB;

		public bool IFEHGFHAKEA;

		public uint AKHADBCJLLF;

		public int IKMMJOALFLE;

		public int BEGGJMADLDC;

		public HOOKCBGHHLC DDNBHKNHDBN;

		public EOICOPLMKAL GOIGHHDIENL;

		public ALFOOBAFOFO IGEBAODHBFN;

		public uint CABMHIFLLGP;

		public JKHJANAKHBA()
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
	private sealed class DCAGMIAOKAG
	{
		public BGEEAGJOFJG nextConf;

		public DCAGMIAOKAG()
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

		internal int KHOGJKECAGB(uint a, uint b)
		{
			return (int)(nextConf.AGMJEMCAGOH[b] - (int)nextConf.AGMJEMCAGOH[a]);
		}
	}

	[CompilerGenerated]
	private sealed class ADFKAPKKEIM
	{
		public int index;

		public CFAIHGELHLH _003C_003E4__this;

		public ADFKAPKKEIM()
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

		internal void POCNCINIALC()
		{
			_003C_003E4__this.CKJPEBPKJBO(index);
		}
	}

	private bool BGJAJBAPMIH;

	private bool AILHBAIEOCI;

	private bool IJICIMCDKFC;

	private bool OHLNAKFCNJK;

	private uint OHCGPOMGLIN;

	private int KJDFNHKDFNN;

	private int OJBCJMNPKNL;

	private int AKIAOKHAPHL;

	private HOOKCBGHHLC MHCDEOOJCCM;

	private GCBPHKHPKBE ANKBHKNMIEC;

	private EOICOPLMKAL BHADJBBLBDL;

	private int MMFIHMDDCED;

	private JPFEECDJDJL EEIIGLMIPPJ;

	private List<JPFEECDJDJL> NAOKEOKOPHO = new List<JPFEECDJDJL>();

	private List<KFKBOACPECI> LBIOKCMLGPH = new List<KFKBOACPECI>();

	private List<JKBFIBAECJO> IOFLFNCHICG = new List<JKBFIBAECJO>();

	private List<GridLayout> KAADNDCOMPM = new List<GridLayout>();

	private ALFOOBAFOFO KMLONEAPAGO;

	private uint NPEPAMPGPKF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button KOAFIKLDLFD;

	private Button OIGMNCDGCGA;

	private Button AKDIOGMBLPA;

	private Image IIFOGNJODMD;

	private Text MOEDAPCIJMG;

	private Text MNIFMBHOEEF;

	private RectTransform FPJIIHBDOHI;

	private UIRichText BBCOIGJDEBN;

	private RectTransform BBJBJCKAMIL;

	private ScrollListChild JONNFALONAJ;

	private RectTransform OMINNOHBMKC;

	private Text POLLHGLNHMB;

	private Text KKNLAEDAFIF;

	private ScrollListChild BMKHNKCDHLI;

	private Text CGNJJKAHPPO;

	private RectTransform MPMAHPLIGFB;

	private Image PMEOOJGIODJ;

	private Text GPFLCHEKGLB;

	private Text KNBBLODJKKO;

	private Text DKCJBIPPIBM;

	private ScrollRect GNGIBFJAFDK;

	private RectTransform ELFEFIOPCAD;

	private Text EFOJHGKKOLG;

	private RectTransform PDEEGJAJKCF;

	private RectTransform JJPAFJHJDAI;

	private RectTransform ICHAIDNDOAB;

	private ScrollListChild HEGCGFIABAP;

	private RectTransform AIPPAEANILF;

	private Text JHMPOPANFCH;

	private Text CJOCEMNIEEA;

	private UIRichText POPNEEJNMIL;

	private Text FGDMEBEGNNG;

	private void HLJCLDEDFDK()
	{
		for (int i = 1; i < FPJIIHBDOHI.childCount; i++)
		{
			GameObject gameObject = FPJIIHBDOHI.GetChild(i).gameObject;
			if (!gameObject)
			{
				continue;
			}
			Text text = gameObject.transform.Find("Text_Num")?.GetComponent<Text>();
			if ((bool)text)
			{
				uint num = 0u;
				switch (i)
				{
				case 1:
					num = MHCDEOOJCCM.FNCNCBJOBGL;
					break;
				case 3:
					num = MHCDEOOJCCM.OIANFKMHNNL;
					break;
				case 4:
					num = (BKNGDPLPPCJ.DGNEDLAGLHB((uint)(BHADJBBLBDL?.CMJCEJMNODO ?? 0)) ? ((uint)MHCDEOOJCCM.JNLKMGFJKDD) : 0u);
					break;
				}
				text.text = num.ToString();
				gameObject.KJKHOEOBEPE(num != 0);
			}
		}
	}

	[CompilerGenerated]
	private void JDECAFBFPCE(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[CompilerGenerated]
	private void PIEMEHGHMJM(GameObject BPHHALPPCME)
	{
		DPPLMCHMJPC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EHDBAIBHFJF();
		KCBDIEIGCKL();
	}

	private void KCBDIEIGCKL()
	{
		for (int i = 1; i <= 2; i++)
		{
			ADFKAPKKEIM CS_0024_003C_003E8__locals4 = new ADFKAPKKEIM();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			JPFEECDJDJL jPFEECDJDJL = ((i >= NAOKEOKOPHO.Count) ? new JPFEECDJDJL(BMKHNKCDHLI.GHHMGPGKEBD()) : NAOKEOKOPHO.get_Item(i));
			CS_0024_003C_003E8__locals4.index = i;
			jPFEECDJDJL.BIAOPJMJOEO(() =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.CKJPEBPKJBO(CS_0024_003C_003E8__locals4.index);
			});
			NAOKEOKOPHO.Add(jPFEECDJDJL);
			if (OHCGPOMGLIN == i || i == 1)
			{
				CKJPEBPKJBO(i);
			}
		}
		NAOKEOKOPHO.get_Item(0).BGNJBNKOFKF(HOMJKCMHFCE.OEFJKLGKDEC(102066));
		NAOKEOKOPHO.get_Item(1).BGNJBNKOFKF(HOMJKCMHFCE.OEFJKLGKDEC(102248));
		NAOKEOKOPHO.get_Item(1).CENEDPOFGON(!IJICIMCDKFC && !OHLNAKFCNJK);
	}

	[CompilerGenerated]
	private void BCBHKPBMNGG(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void DPPLMCHMJPC()
	{
		PJOKPBJCEIJ.CBFJGBPAGKE(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrSkillInfoDialog);
	}

	private void PFPCGNOKJIN()
	{
		if (BHADJBBLBDL == null)
		{
			GPFLCHEKGLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		string text = FKMFKJHEBJL.KBGHPMDONAK(MHCDEOOJCCM, (uint)BHADJBBLBDL.CMJCEJMNODO);
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			GPFLCHEKGLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		GPFLCHEKGLB.KJKHOEOBEPE(JLDANEKNAAH: true);
		GPFLCHEKGLB.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text;
	}

	private void LNLPCPKOOEA()
	{
		CGNJJKAHPPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GPFLCHEKGLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICHAIDNDOAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (KMLONEAPAGO != null)
		{
			HEGCGFIABAP.KJKHOEOBEPE(JLDANEKNAAH: true);
			BGEEAGJOFJG bGEEAGJOFJG = KMLONEAPAGO.OIFPOFOGNOK(NPEPAMPGPKF);
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(bGEEAGJOFJG.JNPDINAFDHC).BJHIGAPDGBP;
			if (IOFLFNCHICG.Count < repeatedField.Count - 1)
			{
				for (int i = IOFLFNCHICG.Count; i < repeatedField.Count - 1; i++)
				{
					IOFLFNCHICG.Add(new JKBFIBAECJO(HEGCGFIABAP.GHHMGPGKEBD()));
				}
			}
			foreach (uint item in repeatedField)
			{
				BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
				if (dataById.GMKDHNNCNDB > 1)
				{
					IOFLFNCHICG.get_Item((int)(dataById.GMKDHNNCNDB - 2)).PKBKGFGNFBL(dataById, dataById.GMKDHNNCNDB <= bGEEAGJOFJG.GMKDHNNCNDB, KMLONEAPAGO);
				}
			}
		}
		if (BHADJBBLBDL != null)
		{
			JONNFALONAJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			List<uint> list = BHADJBBLBDL.FFLLGJCCHOO(MHCDEOOJCCM.IHCHOJFOAAJ);
			uint jNBGDIEACLI = ((MHCDEOOJCCM.JJDBINEHHEK == 0) ? 1u : MHCDEOOJCCM.JJDBINEHHEK);
			foreach (KFKBOACPECI item2 in LBIOKCMLGPH)
			{
				item2.PKBKGFGNFBL(null, 0);
			}
			if (BHADJBBLBDL.FEJOJPBJBDC(MHCDEOOJCCM.IHCHOJFOAAJ) && MHCDEOOJCCM.JJDBINEHHEK == 1)
			{
				BBCOIGJDEBN.text = HOMJKCMHFCE.OEFJKLGKDEC(102249);
			}
			else
			{
				EEEDIEHKNPC hEPFGNFKAMD = BHADJBBLBDL.HHIIIPLDFID(KJDFNHKDFNN);
				string text = BHADJBBLBDL.AGIJELEGHFM(MHCDEOOJCCM.IHCHOJFOAAJ, ANKBHKNMIEC.JPINLMMEIFF.EFBNCCHMFCE, hEPFGNFKAMD);
				BBCOIGJDEBN.text = text;
			}
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			for (int j = 0; j < list.Count; j++)
			{
				KFKBOACPECI kFKBOACPECI;
				if (j < LBIOKCMLGPH.Count)
				{
					kFKBOACPECI = LBIOKCMLGPH.get_Item(j);
				}
				else
				{
					kFKBOACPECI = new KFKBOACPECI(JONNFALONAJ.GHHMGPGKEBD());
					kFKBOACPECI.BNMIMODLHDJ();
					LBIOKCMLGPH.Add(kFKBOACPECI);
				}
				uint num = list.get_Item(j);
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
				if (!dictionary.ContainsKey(num) && dataById2.JJDBINEHHEK != 1)
				{
					kFKBOACPECI.NHICBKADMAO(BHADJBBLBDL);
					kFKBOACPECI.PKBKGFGNFBL(dataById2, (int)jNBGDIEACLI, HLLDBBJBIHN: false, AILHBAIEOCI);
					dictionary.set_Item(list.get_Item(j), dataById2.JJDBINEHHEK);
				}
			}
		}
		KEBAHPCAOML(1);
	}

	private void CEMEALPIOHN()
	{
		CGNJJKAHPPO.KJKHOEOBEPE(JLDANEKNAAH: true);
		JONNFALONAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GPFLCHEKGLB.KJKHOEOBEPE(JLDANEKNAAH: true);
		AIPPAEANILF.KJKHOEOBEPE(JLDANEKNAAH: false);
		HEGCGFIABAP.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIFOGNJODMD.sprite = APCFNMEIDEM.CJBCCEIKJMB(MHCDEOOJCCM.HJANMMINPGN, 0u);
		uint num = ((MHCDEOOJCCM.JJDBINEHHEK == 0) ? 1u : MHCDEOOJCCM.JJDBINEHHEK);
		MNIFMBHOEEF.text = num.ToString();
		if (IJICIMCDKFC)
		{
			MOEDAPCIJMG.text = MHCDEOOJCCM.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160040), MHCDEOOJCCM.LOFOELMBDBM.EFBNCCHMFCE, num);
			MOEDAPCIJMG.text = text;
		}
		if (KMLONEAPAGO != null)
		{
			BBCOIGJDEBN.text = EOICOPLMKAL.JGDNDCLHBNO(MHCDEOOJCCM.IHCHOJFOAAJ);
		}
		else
		{
			EEEDIEHKNPC hEPFGNFKAMD = BHADJBBLBDL.HHIIIPLDFID(KJDFNHKDFNN);
			string text2 = BHADJBBLBDL.AGIJELEGHFM(MHCDEOOJCCM.IHCHOJFOAAJ, null, hEPFGNFKAMD) + "\n";
			BBCOIGJDEBN.text = text2;
		}
		CGNJJKAHPPO.text = ANKBHKNMIEC.DEANFICNIPE.EFBNCCHMFCE;
		HLJCLDEDFDK();
		AJGBDHKNDPM.BGLLNPAGHMF(KAADNDCOMPM.ToArray(), 1u, MHCDEOOJCCM, EFDIEAOEGJM: true);
		OMINNOHBMKC.KJKHOEOBEPE(JLDANEKNAAH: true);
		JJPAFJHJDAI.KJKHOEOBEPE(KMLONEAPAGO != null);
		ICHAIDNDOAB.KJKHOEOBEPE(KMLONEAPAGO != null);
		AIPPAEANILF.EJIOKCJNFOL(KMLONEAPAGO != null);
		if (KMLONEAPAGO != null)
		{
			AKDIOGMBLPA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			MPMAHPLIGFB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BGEEAGJOFJG bGEEAGJOFJG = KMLONEAPAGO.OIFPOFOGNOK(NPEPAMPGPKF);
			FGDMEBEGNNG.text = bGEEAGJOFJG.ELOLJIECEDE.ToString();
			CJOCEMNIEEA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820047), Mathf.Max(bGEEAGJOFJG.BFENDGJAFAD, 0));
			POPNEEJNMIL.text = bGEEAGJOFJG.GFNBDLFJNED.EFBNCCHMFCE;
			BBJBJCKAMIL.EJIOKCJNFOL(bGEEAGJOFJG.CJMNMOHHHIM());
			AIPPAEANILF.EJIOKCJNFOL(!bGEEAGJOFJG.CJMNMOHHHIM());
			if (!bGEEAGJOFJG.CJMNMOHHHIM())
			{
				DCAGMIAOKAG CS_0024_003C_003E8__locals7 = new DCAGMIAOKAG();
				CS_0024_003C_003E8__locals7.nextConf = bGEEAGJOFJG.GIDFPLEKFMA();
				if (CS_0024_003C_003E8__locals7.nextConf == null)
				{
					LoggerHelper.Error(bGEEAGJOFJG.IHCHOJFOAAJ + "支援技能等级缺失" + bGEEAGJOFJG.GMKDHNNCNDB);
					return;
				}
				string text3 = "";
				IGPFNNLGMIN.GLKMFILFADO.Clear();
				foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals7.nextConf.AGMJEMCAGOH)
				{
					if (item.Value != 0)
					{
						IGPFNNLGMIN.GLKMFILFADO.Add(item.Key);
					}
				}
				IGPFNNLGMIN.GLKMFILFADO.Sort((uint a, uint b) => (int)(CS_0024_003C_003E8__locals7.nextConf.AGMJEMCAGOH[b] - (int)CS_0024_003C_003E8__locals7.nextConf.AGMJEMCAGOH[a]));
				for (uint num2 = 0u; num2 < IGPFNNLGMIN.GLKMFILFADO.Count; num2++)
				{
					uint num3 = IGPFNNLGMIN.GLKMFILFADO.get_Item((int)num2);
					if (KMLONEAPAGO.JMJGDAGECHD(num3) < CS_0024_003C_003E8__locals7.nextConf.AGMJEMCAGOH[num3])
					{
						LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(num3);
						text3 += string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820048), dataById.LOFOELMBDBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals7.nextConf.AGMJEMCAGOH[num3]);
					}
					text3 += " ";
				}
				text3 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820049), text3);
				JHMPOPANFCH.text = text3;
			}
		}
		else if (!IJICIMCDKFC)
		{
			bool flag = BHADJBBLBDL.FEJOJPBJBDC(MHCDEOOJCCM.IHCHOJFOAAJ);
			if (!AILHBAIEOCI)
			{
				AKDIOGMBLPA.EJIOKCJNFOL(JMIBAFKJDJF: false);
				BBJBJCKAMIL.EJIOKCJNFOL(JMIBAFKJDJF: false);
				MPMAHPLIGFB.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			else
			{
				AKDIOGMBLPA.EJIOKCJNFOL(!BGJAJBAPMIH && !flag && BHADJBBLBDL != null);
				BBJBJCKAMIL.EJIOKCJNFOL(!BGJAJBAPMIH & flag);
				MPMAHPLIGFB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}
		else
		{
			AKDIOGMBLPA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BBJBJCKAMIL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MPMAHPLIGFB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		KEBAHPCAOML(0);
		int num4 = FKMFKJHEBJL.ADBFNHKMKGG(MHCDEOOJCCM.IHCHOJFOAAJ);
		if (num4 < 0)
		{
			num4 = FKMFKJHEBJL.BJPBIOPKPNI(MHCDEOOJCCM.IHCHOJFOAAJ);
		}
		if (num4 > 0)
		{
			MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num4);
			PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
			EFOJHGKKOLG.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		MMFIHMDDCED = num4;
		IHPPKJGGOON();
		PMEOOJGIODJ.KJKHOEOBEPE(num4 > 0);
		EFOJHGKKOLG.KJKHOEOBEPE(num4 > 0);
		PDEEGJAJKCF.KJKHOEOBEPE(num4 > 0);
		POLLHGLNHMB.text = ANKBHKNMIEC.OJPNNKDDJNG.EFBNCCHMFCE;
		PFPCGNOKJIN();
		FKMFKJHEBJL.HAPICFANANA(KNBBLODJKKO, DKCJBIPPIBM, MHCDEOOJCCM, 0, (int)((BHADJBBLBDL != null) ? BHADJBBLBDL.MFEDIPDEJIO : 0));
	}

	private void EHDBAIBHFJF()
	{
		IHDACAJDNIK();
		KAADNDCOMPM.Add(HNPDKPBBNJF.HFMEFJCGCLA(MLLNNPOCEDM.transform, "Root/GrpDialog/GrpCenter/GrpSkillDescription/GrpRight/GrpSkillDiagram/Img_SkillDiagram_9x9", typeof(GridLayout)) as GridLayout);
		KAADNDCOMPM.Add(HNPDKPBBNJF.HFMEFJCGCLA(MLLNNPOCEDM.transform, "Root/GrpDialog/GrpCenter/GrpSkillDescription/GrpRight/GrpSkillDiagram/Img_SkillDiagram_17x17", typeof(GridLayout)) as GridLayout);
		KAADNDCOMPM.Add(HNPDKPBBNJF.HFMEFJCGCLA(MLLNNPOCEDM.transform, "Root/GrpDialog/GrpCenter/GrpSkillDescription/GrpRight/GrpSkillDiagram/Img_SkillDiagram_21x21", typeof(GridLayout)) as GridLayout);
		HNPDKPBBNJF.EJIOKCJNFOL(KOAFIKLDLFD, OJBCJMNPKNL > 0);
		HNPDKPBBNJF.EJIOKCJNFOL(OIGMNCDGCGA, OJBCJMNPKNL > 0);
		ButtonEventTriggerListener.GMBACJEEACH(AKDIOGMBLPA).onClick = (GameObject BPHHALPPCME) =>
		{
			DPPLMCHMJPC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(KOAFIKLDLFD).onClick = (GameObject BPHHALPPCME) =>
		{
			JOMCADBINMA(-1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(OIGMNCDGCGA).onClick = (GameObject BPHHALPPCME) =>
		{
			JOMCADBINMA(1);
		};
	}

	private void FJAFDKMPBPE()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrSkillInfoDialog);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KOAFIKLDLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeft");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		AKDIOGMBLPA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoTo");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		MNIFMBHOEEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillLevel");
		FPJIIHBDOHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkillAttribute");
		BBCOIGJDEBN = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mTextFit_Describe");
		BBJBJCKAMIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnLocked");
		JONNFALONAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LevelList");
		OMINNOHBMKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttackType");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		KKNLAEDAFIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Range");
		BMKHNKCDHLI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_InfoSelBtn");
		CGNJJKAHPPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Talking");
		MPMAHPLIGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Preview");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
		GPFLCHEKGLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Steay");
		KNBBLODJKKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Range2");
		DKCJBIPPIBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RangeWide");
		GNGIBFJAFDK = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_SkillDescription");
		ELFEFIOPCAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Element");
		EFOJHGKKOLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Element");
		PDEEGJAJKCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Element1");
		JJPAFJHJDAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTextSupportRange");
		ICHAIDNDOAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEnergy");
		HEGCGFIABAP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSupportLevelList");
		AIPPAEANILF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNextSupportLv");
		JHMPOPANFCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportLevelUpText");
		CJOCEMNIEEA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Energy");
		POPNEEJNMIL = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_EnergyDescribe");
		FGDMEBEGNNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportRangeNum");
	}

	private void CKJPEBPKJBO(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 1:
			CEMEALPIOHN();
			break;
		case 2:
			if (!IJICIMCDKFC)
			{
				LNLPCPKOOEA();
			}
			break;
		}
		GNGIBFJAFDK.verticalNormalizedPosition = 1f;
		AKIAOKHAPHL = JFDBEBMJNEE;
	}

	private void IHDACAJDNIK()
	{
		FPJIIHBDOHI.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void KEBAHPCAOML(int JFDBEBMJNEE)
	{
		EEIIGLMIPPJ?.MEAOEOJLCGL(JGOFOKFGDKI: false);
		EEIIGLMIPPJ = NAOKEOKOPHO.get_Item(JFDBEBMJNEE);
		EEIIGLMIPPJ.MEAOEOJLCGL(JGOFOKFGDKI: true);
	}

	[CompilerGenerated]
	private void NJIGIENOHPE(GameObject BPHHALPPCME)
	{
		JOMCADBINMA(-1);
	}

	public CFAIHGELHLH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JKHJANAKHBA jKHJANAKHBA)
		{
			MHCDEOOJCCM = jKHJANAKHBA.DDNBHKNHDBN;
			BHADJBBLBDL = jKHJANAKHBA.GOIGHHDIENL;
			BGJAJBAPMIH = jKHJANAKHBA.IGOKDMINHEG;
			OJBCJMNPKNL = jKHJANAKHBA.BEGGJMADLDC;
			AILHBAIEOCI = jKHJANAKHBA.IBBFCAAOENK;
			OHCGPOMGLIN = jKHJANAKHBA.AKHADBCJLLF;
			IJICIMCDKFC = jKHJANAKHBA.PBAOLKMKCCB;
			OHLNAKFCNJK = jKHJANAKHBA.IFEHGFHAKEA;
			if (jKHJANAKHBA.IKMMJOALFLE > 0)
			{
				KJDFNHKDFNN = jKHJANAKHBA.IKMMJOALFLE;
			}
			else
			{
				KJDFNHKDFNN = BHADJBBLBDL?.LLAAIHEOMDD ?? 0;
			}
			KMLONEAPAGO = jKHJANAKHBA.IGEBAODHBFN;
			NPEPAMPGPKF = jKHJANAKHBA.CABMHIFLLGP;
			if (KMLONEAPAGO != null)
			{
				BGEEAGJOFJG bGEEAGJOFJG = KMLONEAPAGO.OIFPOFOGNOK(NPEPAMPGPKF);
				MHCDEOOJCCM = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(bGEEAGJOFJG.KLIKBGJAFLB);
			}
			ANKBHKNMIEC = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(MHCDEOOJCCM.IHCHOJFOAAJ);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (JPFEECDJDJL item in NAOKEOKOPHO)
		{
			item.MHEEICBDOEE();
		}
		NAOKEOKOPHO.Clear();
		foreach (KFKBOACPECI item2 in LBIOKCMLGPH)
		{
			item2.MHEEICBDOEE();
		}
		LBIOKCMLGPH.Clear();
	}

	[CompilerGenerated]
	private void GNOJMBGOHCL(GameObject BPHHALPPCME)
	{
		JOMCADBINMA(1);
	}

	private void IHPPKJGGOON()
	{
		if (BHADJBBLBDL != null)
		{
			PDEEGJAJKCF.SetSiblingIndex(0);
			RectTransform eLFEFIOPCAD = ELFEFIOPCAD;
			long num = BHADJBBLBDL.HBOMEDFIFIM;
			if (eLFEFIOPCAD.childCount < 2)
			{
				Object.Instantiate(eLFEFIOPCAD.GetChild(0).gameObject, eLFEFIOPCAD);
			}
			List<GameObject> list = HCMNLKAONJG.PDPMBCPLGLF((int)num, (int)MHCDEOOJCCM.IHCHOJFOAAJ, eLFEFIOPCAD, JDBNPOCDIAA: false, 1);
			PDEEGJAJKCF.SetSiblingIndex(eLFEFIOPCAD.childCount - 1);
			eLFEFIOPCAD.KJKHOEOBEPE((list?.Count ?? 0) > 0 || MMFIHMDDCED > 0);
		}
	}

	private void JOMCADBINMA(int HIBJHKBGELE)
	{
		OJBCJMNPKNL += HIBJHKBGELE;
		if (OJBCJMNPKNL < 1)
		{
			OJBCJMNPKNL = 5;
		}
		else if (OJBCJMNPKNL > 5)
		{
			OJBCJMNPKNL = 1;
		}
		MHCDEOOJCCM = PJOKPBJCEIJ.IPFEPJABNBB.get_Item(OJBCJMNPKNL - 1).KFJFOAFFLML;
		ANKBHKNMIEC = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(MHCDEOOJCCM.BJHIGAPDGBP);
		CEMEALPIOHN();
		CKJPEBPKJBO(AKIAOKHAPHL);
	}
}
