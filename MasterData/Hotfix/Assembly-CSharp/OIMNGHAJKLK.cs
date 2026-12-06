using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIMNGHAJKLK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KFABBBNPIMD
	{
		public string teamName;

		public OIMNGHAJKLK _003C_003E4__this;

		public KFABBBNPIMD()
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

		internal void CNOKJJGIJDM(int code)
		{
			if (code == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(620071), teamName));
				_003C_003E4__this.JALGGDFEBDO();
			}
		}
	}

	private bool FIKIEOJBCLJ = true;

	private List<IMJPHOFKAKI> NJABNKCJAIB = new List<IMJPHOFKAKI>();

	private AutoScrollFade NOLLFNKPJDF;

	private KLBCPHEONHC NKICBDHEOKE;

	private NDHMMAOAIGH JFGONIGNBPO;

	private static bool GGMCMPOKMME;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild JOGFINBFFAM;

	private RectTransform HNEPKDHCIPD;

	private GFButton AFLCIAHIMLG;

	private ScrollListChild FNBPAHPKPHE;

	private void LJGGLKKDKPB()
	{
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (NKICBDHEOKE == null)
		{
			NKICBDHEOKE = new KLBCPHEONHC(FNBPAHPKPHE.GHHMGPGKEBD());
		}
		NKICBDHEOKE.PKBKGFGNFBL(0, 390427, OEPKELEFEKL);
	}

	private void OEPKELEFEKL(int JFDBEBMJNEE)
	{
	}

	private void BPNAGEKMBLG(GameObject PJIBLJBPEAO)
	{
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NOLLFNKPJDF = JOGFINBFFAM.GetComponent<AutoScrollFade>();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(AFLCIAHIMLG).onClick = BPNAGEKMBLG;
		IENLBKILBNC();
		OOBMAFNFHCM();
		LJGGLKKDKPB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		JOGFINBFFAM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_TeamRoot");
		HNEPKDHCIPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatShare");
		AFLCIAHIMLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseChatShare");
		FNBPAHPKPHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ChatShare");
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < NJABNKCJAIB.Count; i++)
		{
			NJABNKCJAIB.get_Item(i).ENGADFKMDHK();
		}
		NJABNKCJAIB.Clear();
		JOGFINBFFAM.PNIJEOPHBEE();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		base.FALCDMCOLAO();
		NKICBDHEOKE?.MHEEICBDOEE();
		NKICBDHEOKE = null;
	}

	private void BAOBEKKCDJE(int JGGKGOKJCNL, List<uint> FENDNNEPMOB)
	{
		KFABBBNPIMD CS_0024_003C_003E8__locals4 = new KFABBBNPIMD();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(JGGKGOKJCNL, out var GBBGJIHLGHK);
		CS_0024_003C_003E8__locals4.teamName = GBBGJIHLGHK.NHPNKOLHADO();
		DMAIBPDOCDD.PLFEPCEOJHB.JGDNGPLKHJC(GBBGJIHLGHK.BJHIGAPDGBP, FENDNNEPMOB, (int code) =>
		{
			if (code == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(620071), CS_0024_003C_003E8__locals4.teamName));
				CS_0024_003C_003E8__locals4._003C_003E4__this.JALGGDFEBDO();
			}
		});
	}

	private static void BBGLPMGMIPL()
	{
		GGMCMPOKMME = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LKPKEOCIFAI.EKBDJOKEDPG.NKIIHGBLCLK, (object obj) =>
		{
			/*Error near IL_0001: Unknown opcode: 0xB2*/;
		});
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public OIMNGHAJKLK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OOBMAFNFHCM();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		OOBMAFNFHCM();
	}

	private void JALGGDFEBDO()
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			OOBMAFNFHCM();
		}
	}

	private void PDLEKMIHANG(GameObject PJIBLJBPEAO)
	{
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OOBMAFNFHCM();
		FIKIEOJBCLJ = true;
	}

	private void NKCAJOKNIOJ(NDHMMAOAIGH DPPMHOHGPKP)
	{
		FNCDBEGICKL.GJFLKEGDGGO lCHDHKPOFMB = FNCDBEGICKL.GJFLKEGDGGO.HOAJIECPOHJ(DPPMHOHGPKP.JGHOMMNALCB, BAOBEKKCDJE);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationDetailsDialog, lCHDHKPOFMB);
	}

	static OIMNGHAJKLK()
	{
		/*Error near IL_0001: Unknown opcode: 0xB2*/;
	}

	protected override void ALOHINJCNFG()
	{
		if (FIKIEOJBCLJ)
		{
			FIKIEOJBCLJ = false;
			NOLLFNKPJDF.KJKHOEOBEPE(JLDANEKNAAH: false);
			NOLLFNKPJDF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		base.ALOHINJCNFG();
	}

	private void DONDMIELMFP(RectTransform KBBHECBFGLG, RectTransform JKAOPFNCCNJ, RectTransform ILOGLCENEOB)
	{
		if (KBBHECBFGLG == null || JKAOPFNCCNJ == null || ILOGLCENEOB == null)
		{
			Debug.LogError("One or more required RectTransforms are not set.");
			return;
		}
		KBBHECBFGLG.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		Vector3[] array = new Vector3[4];
		Vector3[] array2 = new Vector3[4];
		Vector3[] array3 = new Vector3[4];
		JKAOPFNCCNJ.GetWorldCorners(array);
		KBBHECBFGLG.GetWorldCorners(array2);
		ILOGLCENEOB.GetWorldCorners(array3);
		float y = array[1].y - array2[1].y;
		KBBHECBFGLG.position += new Vector3(0f, y, 0f);
		KBBHECBFGLG.GetWorldCorners(array2);
		if (array2[0].y < array3[0].y)
		{
			float y2 = array3[0].y - array2[0].y;
			KBBHECBFGLG.position += new Vector3(0f, y2, 0f);
		}
		KBBHECBFGLG.GetWorldCorners(array2);
		if (array2[1].y > array3[1].y)
		{
			float y3 = array2[1].y - array3[1].y;
			KBBHECBFGLG.position -= new Vector3(0f, y3, 0f);
		}
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
	}

	private void POJHBHGAFKO(GameObject PJIBLJBPEAO, NDHMMAOAIGH GBBGJIHLGHK)
	{
		JFGONIGNBPO = GBBGJIHLGHK;
		DFLOMKNPCPD.OPNKANBOONI(KEOFKJALCNO.EMMGKHPFCFB.Formation, JFGONIGNBPO.BJHIGAPDGBP);
	}

	public new void OOBMAFNFHCM()
	{
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		for (int i = 0; i < NJABNKCJAIB.Count; i++)
		{
			NDHMMAOAIGH mCMOABFFIMA = eKLJLHLAIFM.BFDCKDFPLCC(i);
			IMJPHOFKAKI iMJPHOFKAKI = NJABNKCJAIB.get_Item(i);
			iMJPHOFKAKI.PKBKGFGNFBL(mCMOABFFIMA);
			iMJPHOFKAKI.OOBMAFNFHCM();
		}
	}

	private void IENLBKILBNC()
	{
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		if (eKLJLHLAIFM != null)
		{
			int num = eKLJLHLAIFM.LNCEEEKAGBJ();
			for (int i = 0; i < num; i++)
			{
				NDHMMAOAIGH mCMOABFFIMA = eKLJLHLAIFM.BFDCKDFPLCC(i);
				IMJPHOFKAKI iMJPHOFKAKI = new IMJPHOFKAKI(JOGFINBFFAM.JBJILGPFMHJ());
				iMJPHOFKAKI.PKBKGFGNFBL(mCMOABFFIMA);
				iMJPHOFKAKI.EICCCHNHBBD(POJHBHGAFKO);
				iMJPHOFKAKI.IHHMOKODDGM(NKCAJOKNIOJ);
				NJABNKCJAIB.Add(iMJPHOFKAKI);
			}
		}
	}
}
