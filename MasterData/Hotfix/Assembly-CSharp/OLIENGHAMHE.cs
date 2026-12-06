using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLIENGHAMHE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<PJKHMMLOBGG> IJOJEPKCNEK;

	private Button KNMFGIGAAKF;

	private Button PMPJLAHNIJI;

	private Button ALHCOJNMNHK;

	private ScrollListChild MDDEDLLNOIP;

	private RectTransform FCJMGOGEOCM;

	private ScrollListChild PIANMEBPNCH;

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		IACNOMFJOKP(null);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	private void DACBNPJCPKG()
	{
		FCJMGOGEOCM.GetComponent<Text>().text = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.KDHIDLDLHCC.ToString();
		ELJDKKKMBPP();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IACNOMFJOKP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		for (int i = 0; i < IJOJEPKCNEK.Count; i++)
		{
			IJOJEPKCNEK.get_Item(i).JAMHLAANKKO();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ELJDKKKMBPP();
		EMDMAMOGIJL();
	}

	private void EMDMAMOGIJL()
	{
		OEBNOHPPILG oEBNOHPPILG = Singleton<DKLFMKBIOFE>.Instance.IGBHLKKABBM();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(oEBNOHPPILG.HADLJHNHFNC);
		if (dataById == null || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.ONICPOLHFEP)
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	private void CABFAEFNFJI()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNMFGIGAAKF = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		PMPJLAHNIJI = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnHome");
		ALHCOJNMNHK = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnDescription");
		MDDEDLLNOIP = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLevel");
		FCJMGOGEOCM = componentInChildren.GMBACJEEACH<RectTransform>("mText_ChallengeCnt");
		PIANMEBPNCH = componentInChildren.GMBACJEEACH<ScrollListChild>("mTrans_Level");
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public OLIENGHAMHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0008: Stack underflow*/ == ((double[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0004: ldloc 45 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void AEMNCLFHCMF()
	{
		OEBNOHPPILG oEBNOHPPILG = Singleton<DKLFMKBIOFE>.Instance.IGBHLKKABBM();
		Singleton<DKLFMKBIOFE>.Instance.KLENFFEPJOP(oEBNOHPPILG.BJHIGAPDGBP, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<DKLFMKBIOFE>.Instance.EIBLDGOLFLB();
				DACBNPJCPKG();
			}
		});
	}

	[CompilerGenerated]
	private void NLDLPENHLNG(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<DKLFMKBIOFE>.Instance.EIBLDGOLFLB();
			DACBNPJCPKG();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AEMNCLFHCMF();
		MHCKECCEIAH.DCCGIKDBLPO(KNMFGIGAAKF).onClick = OONPCFFJLGJ;
		if (IJOJEPKCNEK == null)
		{
			IJOJEPKCNEK = new List<PJKHMMLOBGG>();
		}
	}

	protected override void INBCAKGPCNG()
	{
	}

	private void ELJDKKKMBPP()
	{
		if (IJOJEPKCNEK == null)
		{
			return;
		}
		if (IJOJEPKCNEK.Count == 0)
		{
			for (int i = 0; i < 3; i++)
			{
				PJKHMMLOBGG pJKHMMLOBGG = new PJKHMMLOBGG(PIANMEBPNCH.GHHMGPGKEBD());
				IJOJEPKCNEK.Add(pJKHMMLOBGG);
				pJKHMMLOBGG.LPGHBBNLIFA(i);
			}
		}
		else
		{
			for (int j = 0; j < 3; j++)
			{
				IJOJEPKCNEK.get_Item(j).LPGHBBNLIFA(j);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < IJOJEPKCNEK.Count; i++)
		{
			IJOJEPKCNEK.get_Item(i).MHEEICBDOEE();
		}
		IJOJEPKCNEK.Clear();
	}
}
