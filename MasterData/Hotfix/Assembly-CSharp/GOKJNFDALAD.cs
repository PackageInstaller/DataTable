using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOKJNFDALAD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EDOIJCAKCLD
	{
		public GOKJNFDALAD _003C_003E4__this;

		public int after;

		public int before;

		public Action<object> _003C_003E9__2;

		internal void LCKOOIGPJKJ(object obj1)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object obj2) =>
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(_003C_003E4__this.HAANNOJADMH))
				{
					_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
				}
			});
			if (after > before && !HNPDKPBBNJF.HKAJBNMPFNJ(_003C_003E4__this.HPFJHMHBFHJ))
			{
				_003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
		}

		public EDOIJCAKCLD()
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

		internal void KOHEGLBKOPG(object obj2)
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(_003C_003E4__this.HAANNOJADMH))
			{
				_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			}
		}
	}

	private int NGCPGDBBLPG;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private Animator IIELBLPBLKC;

	private Animator HAANNOJADMH;

	private Animator HPFJHMHBFHJ;

	private Text HAFFPODKJFA;

	private Text NLCLIDBCLAM;

	private Text ACGNCFKMIPG;

	private Text KAMJLOEJBPM;

	private RectTransform EKHGFOGEGNF;

	private RectTransform PHDACEAIJLH;

	protected override void FAGHHFMMNLH()
	{
		EDOIJCAKCLD CS_0024_003C_003E8__locals13 = new EDOIJCAKCLD();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		Singleton<AFAFONNFOPA>.Instance.FKDCICCNLKE = false;
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassLevelUpDialogV3);
		});
		GAPBBEOBNKF.text = string.Concat(Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(192092);
		ACGNCFKMIPG.text = string.Concat(NGCPGDBBLPG % 10);
		HAFFPODKJFA.text = string.Concat(NGCPGDBBLPG % 10);
		CS_0024_003C_003E8__locals13.before = (int)Mathf.Floor(NGCPGDBBLPG / 10);
		CS_0024_003C_003E8__locals13.after = (int)Mathf.Floor(Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB / 10);
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			CS_0024_003C_003E8__locals13.after = 0;
		}
		HAANNOJADMH.Rebind();
		HPFJHMHBFHJ.Rebind();
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals13.before);
		NLCLIDBCLAM.text = string.Concat(CS_0024_003C_003E8__locals13.before);
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			ACGNCFKMIPG.text = string.Concat(0);
			KAMJLOEJBPM.text = string.Concat(0);
			NLCLIDBCLAM.text = string.Concat(0);
			HAFFPODKJFA.text = string.Concat(0);
			PHDACEAIJLH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			return;
		}
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals13.after);
		ACGNCFKMIPG.text = string.Concat(Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB % 10);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.7f, (object obj1) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object obj2) =>
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(CS_0024_003C_003E8__locals13._003C_003E4__this.HAANNOJADMH))
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
				}
			});
			if (CS_0024_003C_003E8__locals13.after > CS_0024_003C_003E8__locals13.before && !HNPDKPBBNJF.HKAJBNMPFNJ(CS_0024_003C_003E8__locals13._003C_003E4__this.HPFJHMHBFHJ))
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		HAANNOJADMH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimText_1");
		HPFJHMHBFHJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimText_2");
		HAFFPODKJFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeLv_1");
		NLCLIDBCLAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeLv_2");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		KAMJLOEJBPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_2");
		EKHGFOGEGNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpFx");
		PHDACEAIJLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text3");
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<AFAFONNFOPA>.Instance.LLFCBMABAKH = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DAJCDMAMFBD?.OFCHJEBIIKP();
		Singleton<AFAFONNFOPA>.Instance.JFPCICMFNOC = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB;
		Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public GOKJNFDALAD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGCPGDBBLPG = ((BLBAOLKJKLI.CEGOMBCLFEM == null) ? Singleton<AFAFONNFOPA>.Instance.LLFCBMABAKH : ((int)BLBAOLKJKLI.CEGOMBCLFEM));
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		DAJCDMAMFBD?.OFCHJEBIIKP();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassLevelUpDialogV3);
	}
}
