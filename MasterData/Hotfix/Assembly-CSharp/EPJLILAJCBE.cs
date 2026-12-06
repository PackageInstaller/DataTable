using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPJLILAJCBE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HDLDEOPGLLF
	{
		public EPJLILAJCBE _003C_003E4__this;

		public int after;

		public int before;

		public Action<object> _003C_003E9__3;

		internal void CGAPBANLOCM(object obj2)
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(_003C_003E4__this.HAANNOJADMH))
			{
				_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			}
		}

		internal void LCKOOIGPJKJ(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
		}

		internal void KOHEGLBKOPG(object obj1)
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

		internal void LOLAHEANDMD(GameObject go)
		{
			_003C_003E4__this.DAJCDMAMFBD?.OFCHJEBIIKP();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
		}

		public HDLDEOPGLLF()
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DAJCDMAMFBD?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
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
		Singleton<MHJIIPMGNOD>.Instance.DNBHMJFBEAG = Singleton<MHJIIPMGNOD>.Instance.NHKEKDGBFDO;
		Singleton<MHJIIPMGNOD>.Instance.JOHAKEGLHIA = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO;
	}

	protected override void FAGHHFMMNLH()
	{
		HDLDEOPGLLF CS_0024_003C_003E8__locals16 = new HDLDEOPGLLF();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.DAJCDMAMFBD?.OFCHJEBIIKP();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals16._003C_003E4__this);
		};
		int num = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO;
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		int num2 = (int)(aMONOMMLEJI?.BNMOFKOHMOO ?? 0);
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals16._003C_003E4__this);
		});
		GAPBBEOBNKF.text = string.Concat(num);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(aMONOMMLEJI.LOFOELMBDBM);
		ACGNCFKMIPG.text = string.Concat(NGCPGDBBLPG % 10);
		HAFFPODKJFA.text = string.Concat(NGCPGDBBLPG % 10);
		CS_0024_003C_003E8__locals16.before = Mathf.FloorToInt((float)NGCPGDBBLPG / 10f);
		CS_0024_003C_003E8__locals16.after = Mathf.FloorToInt((float)num / 10f);
		if (num >= num2 && num2 >= 100)
		{
			CS_0024_003C_003E8__locals16.after = 0;
		}
		HAANNOJADMH.Rebind();
		HPFJHMHBFHJ.Rebind();
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals16.before);
		NLCLIDBCLAM.text = string.Concat(CS_0024_003C_003E8__locals16.before);
		if (num >= num2 && num2 >= 100)
		{
			ACGNCFKMIPG.text = "0";
			KAMJLOEJBPM.text = "0";
			NLCLIDBCLAM.text = "0";
			HAFFPODKJFA.text = "0";
			PHDACEAIJLH.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		KAMJLOEJBPM.text = string.Concat(CS_0024_003C_003E8__locals16.after);
		ACGNCFKMIPG.text = string.Concat(num % 10);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.7f, (object obj1) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object obj2) =>
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(CS_0024_003C_003E8__locals16._003C_003E4__this.HAANNOJADMH))
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
				}
			});
			if (CS_0024_003C_003E8__locals16.after > CS_0024_003C_003E8__locals16.before && !HNPDKPBBNJF.HKAJBNMPFNJ(CS_0024_003C_003E8__locals16._003C_003E4__this.HPFJHMHBFHJ))
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
		});
	}

	public EPJLILAJCBE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGCPGDBBLPG = ((BLBAOLKJKLI.CEGOMBCLFEM is int num) ? num : Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO);
	}
}
