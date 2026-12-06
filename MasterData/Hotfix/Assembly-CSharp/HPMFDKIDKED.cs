using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPMFDKIDKED : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct FMNJEEKKEGP
	{
		public uint HADLJHNHFNC;
	}

	private GameObject MPMAHOFEGLE;

	private GameObject CKDNLKBCPMO;

	private uint LNELHJPOFHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private Button EKLHLCICAGO;

	private UIReplaceSkin FKKKMOOCLIM;

	private Image BDDEBOEALDF;

	private RectTransform IPNOBIEILOD;

	private Text JNIFLDMOINM;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		BDDEBOEALDF.sprite = HFKAEGCLGKO.NOBPAPHJIFE(LNELHJPOFHG);
		if (CKDNLKBCPMO == null)
		{
			if (MPMAHOFEGLE == null)
			{
				MPMAHOFEGLE = HFKAEGCLGKO.ILEJPFDIACF(LNELHJPOFHG);
			}
			if (MPMAHOFEGLE != null)
			{
				CKDNLKBCPMO = Object.Instantiate(MPMAHOFEGLE, IPNOBIEILOD);
			}
		}
		JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(570136, HFKAEGCLGKO.LLAAGKDHEID(LNELHJPOFHG));
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, FKKKMOOCLIM);
	}

	public HPMFDKIDKED(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		LNELHJPOFHG = ((FMNJEEKKEGP)BLBAOLKJKLI.CEGOMBCLFEM).HADLJHNHFNC;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FKKKMOOCLIM = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossEndDialog");
		BDDEBOEALDF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBoss");
		IPNOBIEILOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBubble");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (CKDNLKBCPMO != null)
		{
			Object.DestroyImmediate(CKDNLKBCPMO);
			CKDNLKBCPMO = null;
		}
		if (MPMAHOFEGLE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MPMAHOFEGLE);
			MPMAHOFEGLE = null;
		}
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
