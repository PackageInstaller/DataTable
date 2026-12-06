using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLKDNHDLCCL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class ACIINMCKJKH
	{
		public LLKDNHDLCCL _003C_003E4__this;

		public int after;

		public int before;

		public Action<object> _003C_003E9__2;

		public ACIINMCKJKH()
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
				_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			});
			if (after > before)
			{
				_003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
		}

		internal void LOLAHEANDMD(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
		}

		internal void KOHEGLBKOPG(object obj2)
		{
			_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
		}
	}

	private int NGCPGDBBLPG;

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

	protected override void FAGHHFMMNLH()
	{
		ACIINMCKJKH CS_0024_003C_003E8__locals12 = new ACIINMCKJKH();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<CNDEDCDMLAG>.Instance.FKDCICCNLKE = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals12._003C_003E4__this);
		});
		GAPBBEOBNKF.text = string.Concat(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(192092);
		ACGNCFKMIPG.text = string.Concat(NGCPGDBBLPG % 10);
		HAFFPODKJFA.text = string.Concat(NGCPGDBBLPG % 10);
		CS_0024_003C_003E8__locals12.before = (int)Mathf.Floor(NGCPGDBBLPG / 10);
		CS_0024_003C_003E8__locals12.after = (int)Mathf.Floor(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB / 10);
		if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB == Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			CS_0024_003C_003E8__locals12.after = 0;
		}
		HAANNOJADMH.Rebind();
		HPFJHMHBFHJ.Rebind();
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals12.before);
		NLCLIDBCLAM.text = string.Concat(CS_0024_003C_003E8__locals12.before);
		if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB == Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC && Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC >= 100)
		{
			ACGNCFKMIPG.text = string.Concat(0);
			KAMJLOEJBPM.text = string.Concat(0);
			NLCLIDBCLAM.text = string.Concat(0);
			HAFFPODKJFA.text = string.Concat(0);
			PHDACEAIJLH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			return;
		}
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals12.after);
		ACGNCFKMIPG.text = string.Concat(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB % 10);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.7f, (object obj1) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object obj2) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			});
			if (CS_0024_003C_003E8__locals12.after > CS_0024_003C_003E8__locals12.before)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
		});
	}

	public LLKDNHDLCCL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGCPGDBBLPG = ((BLBAOLKJKLI.CEGOMBCLFEM == null) ? ((int)Singleton<CNDEDCDMLAG>.Instance.LLFCBMABAKH) : ((int)BLBAOLKJKLI.CEGOMBCLFEM));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<CNDEDCDMLAG>.Instance.LLFCBMABAKH = Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}
}
