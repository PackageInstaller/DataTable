using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEGMCEDIIAJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LOBCGEAKJEI
	{
		public PEGMCEDIIAJ _003C_003E4__this;

		public int after;

		public int before;

		public Action<object> _003C_003E9__2;

		internal void KOHEGLBKOPG(object obj2)
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(_003C_003E4__this.HAANNOJADMH))
			{
				_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			}
		}

		public LOBCGEAKJEI()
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public PEGMCEDIIAJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGCPGDBBLPG = ((BLBAOLKJKLI.CEGOMBCLFEM == null) ? Singleton<OPGCIHCJCFK>.Instance.LLFCBMABAKH : ((int)BLBAOLKJKLI.CEGOMBCLFEM));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		LOBCGEAKJEI CS_0024_003C_003E8__locals13 = new LOBCGEAKJEI();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		Singleton<OPGCIHCJCFK>.Instance.FKDCICCNLKE = false;
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcLevelUpDialogV3);
		});
		GAPBBEOBNKF.text = string.Concat(Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(192178);
		ACGNCFKMIPG.text = string.Concat(NGCPGDBBLPG % 10);
		HAFFPODKJFA.text = string.Concat(NGCPGDBBLPG % 10);
		CS_0024_003C_003E8__locals13.before = (int)Mathf.Floor(NGCPGDBBLPG / 10);
		CS_0024_003C_003E8__locals13.after = (int)Mathf.Floor(Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB / 10);
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			CS_0024_003C_003E8__locals13.after = 0;
		}
		HAANNOJADMH.Rebind();
		HPFJHMHBFHJ.Rebind();
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals13.before);
		NLCLIDBCLAM.text = string.Concat(CS_0024_003C_003E8__locals13.before);
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			ACGNCFKMIPG.text = string.Concat(0);
			KAMJLOEJBPM.text = string.Concat(0);
			NLCLIDBCLAM.text = string.Concat(0);
			HAFFPODKJFA.text = string.Concat(0);
			PHDACEAIJLH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			return;
		}
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals13.after);
		ACGNCFKMIPG.text = string.Concat(Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB % 10);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DAJCDMAMFBD?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.SendMessage(41907u, null);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<OPGCIHCJCFK>.Instance.LLFCBMABAKH = Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		DAJCDMAMFBD?.OFCHJEBIIKP();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcLevelUpDialogV3);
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
