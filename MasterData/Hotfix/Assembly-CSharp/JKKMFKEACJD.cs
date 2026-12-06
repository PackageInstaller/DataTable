using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKKMFKEACJD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class GOBJIPIBJBD
	{
		public uint HOHEFNPLCLH;

		public uint MLDOOLDLOHK;

		public int KGCNJCBHGNB = -1;
	}

	private readonly struct BBAINEBGCOD(int KNEJDHGPNOO, int KJINGCOFNIN)
	{
		public readonly int HIDNBOFJAAO = KNEJDHGPNOO;

		public readonly int JNMBCMFDCOD = KJINGCOFNIN;
	}

	private static readonly int ENNKOAAKLAC = Animator.StringToHash("Full");

	private uint KIKJMPMHBMG;

	private uint DNAHHGHACCO;

	private int OONKDAGGHKP = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Text PNDCIAEAIHM;

	private RectTransform CDJGOMODJAB;

	private Image GBMAALEICNG;

	private Image GOOPFNCOPEM;

	private Image DFPALKFMADL;

	private Text AMFPGGLMNAH;

	private Text KFILOGLMBMI;

	private Text BGOBNMKPMBA;

	private ScrollListChild KPIGINCPALA;

	private Animator KNLOEPNJDIK;

	private void BLNADMDHGNK()
	{
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(KIKJMPMHBMG, ignoreEmpty: true);
		BBAINEBGCOD dEFOAMHMDLH = HKNEKODJEDL(dataById);
		uint num = IKBCMCJGLMB(dataById, dEFOAMHMDLH);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true);
		Sprite iFECOKPIPNB = APCFNMEIDEM.NKNPPPJIJLH(num);
		bool flag = dEFOAMHMDLH.JNMBCMFDCOD > 0 && dEFOAMHMDLH.HIDNBOFJAAO >= dEFOAMHMDLH.JNMBCMFDCOD;
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(flag ? 2021038 : 500001);
		DCLHIBHKHKB.text = ((dataById2 != null) ? dataById2.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		JLANDIPLNBF.text = ((dataById2 != null) ? JPKBLHJDOAI.MEKONCAOKFG(dataById2.HPIFBBHAPHL) : string.Empty);
		GBMAALEICNG.NOKAKOLECDM(iFECOKPIPNB);
		GOOPFNCOPEM.NOKAKOLECDM(iFECOKPIPNB);
		_ = string.Empty;
		if (dataById != null && dataById.OMPKIALFHKL != 0)
		{
			PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.OMPKIALFHKL, ignoreEmpty: true);
			if (dataById3 == null)
			{
				_ = string.Empty;
			}
			else
			{
				_ = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
		PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(2021039);
		CDJGOMODJAB.KJKHOEOBEPE(flag);
		IENHJLMKDOE(dEFOAMHMDLH);
		if (flag)
		{
			KNLOEPNJDIK.SetTrigger(ENNKOAAKLAC);
		}
	}

	public JKKMFKEACJD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GOBJIPIBJBD gOBJIPIBJBD)
		{
			KIKJMPMHBMG = gOBJIPIBJBD.HOHEFNPLCLH;
			DNAHHGHACCO = gOBJIPIBJBD.MLDOOLDLOHK;
			OONKDAGGHKP = gOBJIPIBJBD.KGCNJCBHGNB;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		GBMAALEICNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shard");
		GOOPFNCOPEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressShard");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		KFILOGLMBMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressTitle");
		BGOBNMKPMBA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CloseTip");
		KPIGINCPALA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ProgressDots");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void IENHJLMKDOE(BBAINEBGCOD DEFOAMHMDLH)
	{
		KPIGINCPALA.PNIJEOPHBEE();
		for (int i = 0; i < DEFOAMHMDLH.JNMBCMFDCOD; i++)
		{
			new PJNGHIHCCHD(KPIGINCPALA.JBJILGPFMHJ()).GPOAKEGCINL(i < DEFOAMHMDLH.HIDNBOFJAAO, i < DEFOAMHMDLH.HIDNBOFJAAO - 1);
		}
		DFPALKFMADL.fillAmount = ((DEFOAMHMDLH.JNMBCMFDCOD > 0) ? ((float)DEFOAMHMDLH.HIDNBOFJAAO / (float)DEFOAMHMDLH.JNMBCMFDCOD) : 0f);
		AMFPGGLMNAH.text = $"{DEFOAMHMDLH.HIDNBOFJAAO}/{DEFOAMHMDLH.JNMBCMFDCOD}";
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject NAPOICNDPCB)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject NAPOICNDPCB) =>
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
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, OBBAHOMKLNP);
		KPIGINCPALA.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Setting);
		IFDFPIGHBAG.LBNEBCGOFEG<ELLHPIILHHL>()?.FEFCMDCNIAL(MBOLCFGEGGH.DarkovTimeFreezeOpenExclusiveWeaponPanel).KACFPBGMEPG();
	}

	protected override void FALCDMCOLAO()
	{
		KPIGINCPALA.GCOIBHGFMOC();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Setting);
		IFDFPIGHBAG.LBNEBCGOFEG<AFPBLJCMKPN>()?.FEFCMDCNIAL(MBOLCFGEGGH.DarkovTimeFreezeOpenExclusiveWeaponPanel).KACFPBGMEPG();
		base.FALCDMCOLAO();
	}

	private uint IKBCMCJGLMB(CKDBDGAELKE NPMDMIIBOCJ, BBAINEBGCOD DEFOAMHMDLH)
	{
		RepeatedField<uint> repeatedField = NPMDMIIBOCJ?.EFFEMOKMGEH;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return DNAHHGHACCO;
		}
		if (OONKDAGGHKP >= 0 && DEFOAMHMDLH.HIDNBOFJAAO > 0)
		{
			return repeatedField[Mathf.Min(DEFOAMHMDLH.HIDNBOFJAAO - 1, repeatedField.Count - 1)];
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i] == DNAHHGHACCO)
			{
				return DNAHHGHACCO;
			}
		}
		int index = Mathf.Clamp(DEFOAMHMDLH.HIDNBOFJAAO - 1, 0, repeatedField.Count - 1);
		return repeatedField[index];
	}

	private BBAINEBGCOD HKNEKODJEDL(CKDBDGAELKE NPMDMIIBOCJ)
	{
		RepeatedField<uint> repeatedField = NPMDMIIBOCJ?.EFFEMOKMGEH;
		int num = repeatedField?.Count ?? 0;
		if (OONKDAGGHKP >= 0)
		{
			return new BBAINEBGCOD(Mathf.Clamp(OONKDAGGHKP, 0, num), num);
		}
		IJDPKFLPOED iJDPKFLPOED = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<IJDPKFLPOED>();
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (iJDPKFLPOED != null && iJDPKFLPOED.IJBDHFHCNMG(repeatedField[i]))
			{
				num2++;
			}
		}
		return new BBAINEBGCOD(num2, num);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BLNADMDHGNK();
	}
}
