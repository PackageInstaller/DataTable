using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDOEEPHPKLJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ FKBKMEFPPLH;

	public Text FGEANDDHBBM;

	public Text FCMKJABEDAA;

	public Transform KNFFJDIGHPM;

	public Transform POHDAALIPAI;

	public Button NFMCFCNNHEJ;

	public Button LAFKKELAGDP;

	public Text CFAPJIEOAIL;

	public Text FABBDANKDNG;

	public Transform DEMAKMFEPDE;

	public Button BOCMNINGBAF;

	public Text JBNALBCLBPP;

	public Button JHMFOGPNHGI;

	public Button BJDPBHMGDGL;

	private Transform KPPPHEIFOFH;

	private void JOLABLNNLPK()
	{
		if (!FKBKMEFPPLH.ONFDAMPJGNA)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		try
		{
			FKBKMEFPPLH.FLKHFKCODLD?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public HDOEEPHPKLJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		FKBKMEFPPLH = (KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ)BLBAOLKJKLI.CEGOMBCLFEM;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		EDOFGALCIGK();
	}

	protected virtual void EDOFGALCIGK()
	{
		MessageBox.MNHIMMPCGOE mBGAGEAOCBB = FKBKMEFPPLH.MBGAGEAOCBB;
		if (LAFKKELAGDP != null)
		{
			LAFKKELAGDP.onClick.AddListener(HOLNGGADBOO);
		}
		if (BOCMNINGBAF != null)
		{
			BOCMNINGBAF.onClick.AddListener(HOLNGGADBOO);
		}
		if (NFMCFCNNHEJ != null)
		{
			NFMCFCNNHEJ.onClick.AddListener(JOLABLNNLPK);
		}
		if (BJDPBHMGDGL != null)
		{
			BJDPBHMGDGL.onClick.AddListener(JOLABLNNLPK);
		}
		if (JHMFOGPNHGI != null)
		{
			JHMFOGPNHGI.onClick.AddListener(JOLABLNNLPK);
		}
		FCMKJABEDAA.text = FKBKMEFPPLH.NGKDJOAJPGD;
		FGEANDDHBBM.text = FKBKMEFPPLH.GOLAOIABNFD;
		if ((mBGAGEAOCBB & MessageBox.MNHIMMPCGOE.eMidBtn) != 0)
		{
			if (LAFKKELAGDP != null && FKBKMEFPPLH.PPNIOCPKHAJ != null)
			{
				FABBDANKDNG.text = FKBKMEFPPLH.PPNIOCPKHAJ;
			}
			if (NFMCFCNNHEJ != null)
			{
				KNFFJDIGHPM.gameObject.SetActive(value: false);
			}
		}
		if ((mBGAGEAOCBB & MessageBox.MNHIMMPCGOE.eGotoBtn) == 0)
		{
			return;
		}
		if (BOCMNINGBAF != null)
		{
			if (FKBKMEFPPLH.PPNIOCPKHAJ != null)
			{
				JBNALBCLBPP.text = FKBKMEFPPLH.PPNIOCPKHAJ;
			}
			DEMAKMFEPDE.gameObject.SetActive(value: true);
		}
		if (LAFKKELAGDP != null)
		{
			POHDAALIPAI.gameObject.SetActive(value: false);
		}
	}

	private void HOLNGGADBOO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		try
		{
			FKBKMEFPPLH.PNBKEKBEALL?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	protected virtual void CCBKNLOIBKB()
	{
		FKBKMEFPPLH = default;
		if (JHMFOGPNHGI != null)
		{
			JHMFOGPNHGI.onClick.RemoveListener(JOLABLNNLPK);
		}
		if (BJDPBHMGDGL != null)
		{
			BJDPBHMGDGL.onClick.RemoveListener(JOLABLNNLPK);
		}
		if (NFMCFCNNHEJ != null)
		{
			NFMCFCNNHEJ.onClick.RemoveListener(JOLABLNNLPK);
		}
		if (BOCMNINGBAF != null)
		{
			BOCMNINGBAF.onClick.RemoveListener(HOLNGGADBOO);
		}
		if (LAFKKELAGDP != null)
		{
			LAFKKELAGDP.onClick.RemoveListener(HOLNGGADBOO);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		HAABBFFJFFG();
		if (BJDPBHMGDGL != null)
		{
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, BJDPBHMGDGL);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCBKNLOIBKB();
	}

	protected virtual void HAABBFFJFFG()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FGEANDDHBBM = componentInChildren.GMBACJEEACH<Text>("mText_Title");
		FCMKJABEDAA = componentInChildren.GMBACJEEACH<Text>("mText_Content");
		NFMCFCNNHEJ = componentInChildren.GMBACJEEACH<Button>("mBtn_Cancel");
		LAFKKELAGDP = componentInChildren.GMBACJEEACH<Button>("mBtn_Ok");
		BOCMNINGBAF = componentInChildren.GMBACJEEACH<Button>("mBtn_Goto");
		JHMFOGPNHGI = componentInChildren.GMBACJEEACH<Button>("mBtn_BgClose");
		BJDPBHMGDGL = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<Transform>("mBtn_GrpClose");
		if (NFMCFCNNHEJ != null)
		{
			KNFFJDIGHPM = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Cancel");
			if (KNFFJDIGHPM == null)
			{
				KNFFJDIGHPM = NFMCFCNNHEJ.transform.parent;
			}
		}
		if (LAFKKELAGDP != null)
		{
			POHDAALIPAI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Ok");
			if (POHDAALIPAI == null)
			{
				POHDAALIPAI = LAFKKELAGDP.transform.parent;
			}
		}
		if (BOCMNINGBAF != null)
		{
			DEMAKMFEPDE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Goto");
			if (DEMAKMFEPDE == null)
			{
				DEMAKMFEPDE = BOCMNINGBAF.transform.parent;
			}
		}
		else
		{
			if (FKBKMEFPPLH.PPNIOCPKHAJ != null)
			{
				if (FABBDANKDNG != null)
				{
					FABBDANKDNG.text = FKBKMEFPPLH.PPNIOCPKHAJ;
				}
				if (BOCMNINGBAF != null)
				{
					JBNALBCLBPP.text = FKBKMEFPPLH.PPNIOCPKHAJ;
				}
			}
			if (FKBKMEFPPLH.GJOAPGIIBCP != null && CFAPJIEOAIL != null)
			{
				CFAPJIEOAIL.text = FKBKMEFPPLH.GJOAPGIIBCP;
			}
			if (BOCMNINGBAF != null)
			{
				DEMAKMFEPDE.gameObject.SetActive(value: false);
			}
			if (LAFKKELAGDP != null)
			{
				POHDAALIPAI.gameObject.SetActive(value: true);
			}
		}
		if (BJDPBHMGDGL != null)
		{
			BJDPBHMGDGL.gameObject.SetActive(FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn);
		}
		if (JHMFOGPNHGI != null)
		{
			JHMFOGPNHGI.interactable = FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn;
		}
		if (KPPPHEIFOFH != null)
		{
			KPPPHEIFOFH.GetComponent<UIContainer>().BAELAHFIHKD().onClick.AddListener(JOLABLNNLPK);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
