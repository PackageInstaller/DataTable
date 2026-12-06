using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKGFBKGAMBF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PMOJKNFGDMF
	{
		public Action GABHIJJKEOE;

		public PMOJKNFGDMF(Action GABHIJJKEOE = null)
		{
			this.GABHIJJKEOE = GABHIJJKEOE;
		}
	}

	private PMOJKNFGDMF IDFBMBLBLPB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Component EPCMBLPKIEN;

	private Component ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private Component BAAFPGKNIBH;

	private RectTransform NFKIDPLLFGA;

	private Text LDIMAGLOLCN;

	private bool LCCPHNNLKLF(OGLMIDJKPFM GHKHOLDIAFA)
	{
		if (GHKHOLDIAFA == null)
		{
			return false;
		}
		if (GHKHOLDIAFA.MLKNBJGMMPD.Count != GHKHOLDIAFA.FPAMGPBDLEE.Count)
		{
			Debug.LogError($"数据异常,icon数组数量为{GHKHOLDIAFA.MLKNBJGMMPD.Count},des数组数量为{GHKHOLDIAFA.FPAMGPBDLEE.Count}");
			return false;
		}
		return true;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IDFBMBLBLPB.GABHIJJKEOE?.Invoke();
	}

	public DKGFBKGAMBF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181862972870792E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		GAPBBEOBNKF.text = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL.ToString();
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		if (Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL < LKPKEOCIFAI.IHMIGPPBMCB.HIPOMIFDOCG)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800429);
		}
		else
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800430);
		}
		EMDFAECEFCL.PNIJEOPHBEE();
		NFKIDPLLFGA.KJKHOEOBEPE(dataById.MLKNBJGMMPD.Count <= 0);
		if (LCCPHNNLKLF(dataById))
		{
			for (int i = 0; i < dataById.MLKNBJGMMPD.Count; i++)
			{
				Transform transform = EMDFAECEFCL.JBJILGPFMHJ();
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				Image component = transform.Find("ImgIcon").GetComponent<Image>();
				Text component2 = transform.Find("Text_Attribute").GetComponent<Text>();
				string pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(dataById.MLKNBJGMMPD[i]).KGEGBMIBGFD;
				component.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
				component2.text = HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.FPAMGPBDLEE[i]);
			}
		}
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in dataById.NLDIEBOKMDP)
		{
			new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ()).OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		BAAFPGKNIBH = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_GrpAttribute1");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDFBMBLBLPB = MMCIMBBDCPD.CEGOMBCLFEM as PMOJKNFGDMF;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<KCCEOAPFOEH>.Instance.GJOFPCJDLCK();
		Singleton<EEDEOLNDCFF>.Instance.IDIMJIDMOAO(LKPKEOCIFAI.IHMIGPPBMCB.GACFAGOIICM);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41322u, null);
		OBBAHOMKLNP();
	}
}
