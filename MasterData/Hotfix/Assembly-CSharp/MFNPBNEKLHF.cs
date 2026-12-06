using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MFNPBNEKLHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public MLOBFBNHHHG NMFNCAJDPAA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private RectTransform FLPKHBEKEOA;

	private Image HDMKDMBPFHB;

	private Image IOOGPBENLHI;

	private Image KPGLKDJMNEL;

	private Image EPKOJGCOCJN;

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

	private void BKLNOBHICGJ()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		JMNKAHAFJKC(1f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.interactable = true;
			FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
		JMNKAHAFJKC(5f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.onClick.Invoke();
		});
	}

	private void BLNADMDHGNK()
	{
		PGNJGOFEKHH.text = $"+{NMFNCAJDPAA.EBKOMKJLDGG}";
		CACFOENHGOB.text = $"<color=#ea6351>-{NMFNCAJDPAA.EBKOMKJLDGG}</color>";
		IOOGPBENLHI.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		EPKOJGCOCJN.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		HDMKDMBPFHB.sprite = APCFNMEIDEM.LACOLGMKKAJ(BPEABJHNNOE.GNGDKNOKNNP(NMFNCAJDPAA.HEDCPPCEKLP));
		KPGLKDJMNEL.sprite = APCFNMEIDEM.LACOLGMKKAJ(BPEABJHNNOE.GNGDKNOKNNP(NMFNCAJDPAA.CJFIHOFKGBI));
	}

	[CompilerGenerated]
	private void JKJBPCKDIHN(GameObject PJIBLJBPEAO)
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
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public MFNPBNEKLHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		FLPKHBEKEOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNext");
		HDMKDMBPFHB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar1");
		IOOGPBENLHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon1");
		KPGLKDJMNEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar2");
		EPKOJGCOCJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon2");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (NMFNCAJDPAA != null && NMFNCAJDPAA.LBMGENDDBAI != null)
		{
			NMFNCAJDPAA.LBMGENDDBAI.OIGDDKFNLFK();
		}
		NMFNCAJDPAA = null;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void KFPDAAHJANC(object BPHHALPPCME)
	{
		GDAFPBPJKPG.onClick.Invoke();
	}

	[CompilerGenerated]
	private void DBGJFANBGJD(object BPHHALPPCME)
	{
		GDAFPBPJKPG.interactable = true;
		FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
