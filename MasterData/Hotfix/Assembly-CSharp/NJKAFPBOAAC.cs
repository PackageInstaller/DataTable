using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NJKAFPBOAAC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text DFMOPHELBGF;

	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Image EGMJHKAAIDG;

	private Image OCNNJIPGHLC;

	private Animator KNLOEPNJDIK;

	private RectTransform JDDGJBACJCP;

	private RectTransform BEHNKMHICGE;

	private Image BHCGJCOJCNP;

	private Image BNAPMPGEOEJ;

	private Image NKODNFKDMNJ;

	[CompilerGenerated]
	private void FKFAHJMFBFN(GameObject PJIBLJBPEAO)
	{
		MKMGODGMFOA();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFMOPHELBGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankChange");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
		OCNNJIPGHLC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StarNum");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JDDGJBACJCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextMailTips");
		BEHNKMHICGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNextTips");
		BHCGJCOJCNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconOld");
		BNAPMPGEOEJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBgOld");
		NKODNFKDMNJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StarNumOld");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AKBJJOPGJOK.NOJGGJJOCLK = true;
		string format = HOMJKCMHFCE.OEFJKLGKDEC(120017);
		string format2 = HOMJKCMHFCE.OEFJKLGKDEC(120018);
		uint aKKIFFODMBJ = Singleton<IPEDFCLPJCD>.Instance.AKKIFFODMBJ;
		uint num = Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK;
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(aKKIFFODMBJ, BHCGJCOJCNP, BNAPMPGEOEJ);
		Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(aKKIFFODMBJ, NKODNFKDMNJ);
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(num, GCLAMIDCKEG, EGMJHKAAIDG);
		Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(num, OCNNJIPGHLC);
		string arg = Singleton<IPEDFCLPJCD>.Instance.ELDHIKJAECJ(num);
		if (aKKIFFODMBJ < num)
		{
			KNLOEPNJDIK.SetInteger("Level", 0);
			DFMOPHELBGF.text = string.Format(format, arg);
		}
		else
		{
			KNLOEPNJDIK.SetInteger("Level", 1);
			DFMOPHELBGF.text = string.Format(format2, arg);
		}
		float num2 = CPCHHGOFGPK.CPEEOCNICLP(KNLOEPNJDIK, "Level");
		_ = 0f;
		bool aCFIAIDICPP = Singleton<IPEDFCLPJCD>.Instance.ACFIAIDICPP;
		HNPDKPBBNJF.BOCNBCKMHOI(JDDGJBACJCP, aCFIAIDICPP);
		HNPDKPBBNJF.BOCNBCKMHOI(BEHNKMHICGE, !aCFIAIDICPP);
		Singleton<IPEDFCLPJCD>.Instance.ACFIAIDICPP = false;
		Singleton<IPEDFCLPJCD>.Instance.MDPOJFGFPAI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, (int ret) =>
		{
			if (ret == -1000001)
			{
				Debug.Log("PVP level set successfully: " + Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK);
			}
			else
			{
				Debug.Log("Failed to set PVP level: " + Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK);
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MKMGODGMFOA();
		};
	}

	private void MKMGODGMFOA()
	{
		if (CPCHHGOFGPK.HGGCDPHMFDH(KNLOEPNJDIK))
		{
			AKBJJOPGJOK.NOJGGJJOCLK = false;
			Singleton<IPEDFCLPJCD>.Instance.IIFCEJIKOHG = false;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPVPRankChangeDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(1143u, null);
			Singleton<IPEDFCLPJCD>.Instance.MAALDGHFNNG(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK);
		}
	}

	public NJKAFPBOAAC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}
}
