using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBGNHIAFLJM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IGENFKCKIKE
	{
		public uint KJCIKGFCDEP;

		public Action JJKNCOLEFOO;

		public IGENFKCKIKE()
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

	private Action LCFOKDFLPPJ;

	private IGENFKCKIKE MCKOCMCOHLI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OIEFHCGAAOA;

	private Text EHJJHDDOCPM;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private Image BEPGJNFLCBP;

	private RectTransform FHNOBODPJFH;

	private RectTransform MAPPKGKABIM;

	private RectTransform JPBEHPMNBAJ;

	private Text GPPGILAIIJA;

	private RectTransform DFADEODHLAC;

	private Text BOCHEPBMIAA;

	private Text AAKFIMJPOHC;

	private Text GMPNOJJIPLC;

	private RectTransform KKONOKFEBNM;

	private Text FJEHCEPAHEG;

	private Text HDOFDLAEDAC;

	private Text LMEAHMNDEDN;

	private Button KNOGDBBHCGG;

	private Text MDPHBEDHNFI;

	private Text JHHOLNBHKHN;

	private ScrollListChild GCMFLGOMPEE;

	public NBGNHIAFLJM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HILIPOJKLKE();
	}

	[CompilerGenerated]
	private void ECKEFBMJNFC()
	{
		LCFOKDFLPPJ?.Invoke();
	}

	private void HILIPOJKLKE()
	{
		MCKOCMCOHLI = (IGENFKCKIKE)MMCIMBBDCPD.CEGOMBCLFEM;
		LCFOKDFLPPJ = MCKOCMCOHLI.JJKNCOLEFOO;
		uint kOKKEMABOMA = LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD;
		uint num = LKPKEOCIFAI.FNDKCHDODEH.EBCJFIIJJNK;
		EHJJHDDOCPM.text = 1.ToString();
		EHJJHDDOCPM.transform.parent.KJKHOEOBEPE(EDHAMJHELMD.IMEHFOJFKKB.JEFLHLCFNAG());
		KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(MCKOCMCOHLI.KJCIKGFCDEP);
		GPPGILAIIJA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(597104), (dataById == null) ? "" : JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH));
		BEPGJNFLCBP.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
		OIEFHCGAAOA.text = 1.ToString();
		Dictionary<NDEFOAFPFPE, JEAMCPMBLKL> dictionary = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(MCKOCMCOHLI.KJCIKGFCDEP);
		JEAMCPMBLKL jEAMCPMBLKL = dictionary.get_Item(NDEFOAFPFPE.Egg);
		JEAMCPMBLKL jEAMCPMBLKL2 = dictionary.get_Item(NDEFOAFPFPE.Gold);
		JEAMCPMBLKL jEAMCPMBLKL3 = dictionary.get_Item(NDEFOAFPFPE.Purple);
		JEAMCPMBLKL jEAMCPMBLKL4 = dictionary.get_Item(NDEFOAFPFPE.Blue);
		uint num2 = jEAMCPMBLKL.ECFJNJHLJDG - jEAMCPMBLKL.DNKINNAGKKE;
		LMEAHMNDEDN.text = num2.ToString();
		GMPNOJJIPLC.text = (jEAMCPMBLKL2.ECFJNJHLJDG - jEAMCPMBLKL2.DNKINNAGKKE).ToString();
		AAKFIMJPOHC.text = (jEAMCPMBLKL3.ECFJNJHLJDG - jEAMCPMBLKL3.DNKINNAGKKE).ToString();
		BOCHEPBMIAA.text = (jEAMCPMBLKL4.ECFJNJHLJDG - jEAMCPMBLKL4.DNKINNAGKKE).ToString();
		KKONOKFEBNM.KJKHOEOBEPE(EDHAMJHELMD.IMEHFOJFKKB.HMBKKDDLGNK() && num2 != 0);
		GMPNOJJIPLC.transform.parent.KJKHOEOBEPE(jEAMCPMBLKL2.ECFJNJHLJDG - jEAMCPMBLKL2.DNKINNAGKKE != 0);
		AAKFIMJPOHC.transform.parent.KJKHOEOBEPE(jEAMCPMBLKL3.ECFJNJHLJDG - jEAMCPMBLKL3.DNKINNAGKKE != 0);
		BOCHEPBMIAA.transform.parent.KJKHOEOBEPE(jEAMCPMBLKL4.ECFJNJHLJDG - jEAMCPMBLKL4.DNKINNAGKKE != 0);
		GDAFPBPJKPG.ABKMCKCGHPF(OBBAHOMKLNP);
		EFNGIBDCLCK.ABKMCKCGHPF(OBBAHOMKLNP);
		MDOKDHOMPNJ.ABKMCKCGHPF(OBBAHOMKLNP);
		JHHOLNBHKHN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(597107), num);
		KNOGDBBHCGG.ABKMCKCGHPF(() =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		});
		AHPKDCHMMLK.ABKMCKCGHPF(() =>
		{
			LCFOKDFLPPJ?.Invoke();
		});
		DBEPGMHPNHH(kOKKEMABOMA);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		BEPGJNFLCBP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_CostItem");
		FHNOBODPJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostItem");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		JPBEHPMNBAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RaidTip");
		GPPGILAIIJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RaidTip");
		DFADEODHLAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyTip");
		BOCHEPBMIAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Box4");
		AAKFIMJPOHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Box3");
		GMPNOJJIPLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Box2");
		KKONOKFEBNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrasn_Box1");
		FJEHCEPAHEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RaidTimeTip");
		HDOFDLAEDAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RaidTime");
		LMEAHMNDEDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Box1");
		KNOGDBBHCGG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_OpenRewardDialog");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JHHOLNBHKHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SweepTimeTip");
		GCMFLGOMPEE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCoin");
	}

	private void DBEPGMHPNHH(uint KOKKEMABOMA)
	{
		if (GCMFLGOMPEE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("mScrollListChild_GrpCoin is null");
			return;
		}
		Transform transform = GCMFLGOMPEE.JBJILGPFMHJ();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImage_ResourceIcon");
		Text aAKDAINNPBB2 = component.GMBACJEEACH<Text>("mText_Num");
		aAKDAINNPBB.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		component.GMBACJEEACH<Button>("mBtn_Plus").gameObject.SetActive(value: false);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		aAKDAINNPBB2.IADCEMBKBHK(Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L).ToString());
	}
}
