using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIBOBNJGBJM
{
	[CompilerGenerated]
	private sealed class EDHBLOCJFBA
	{
		public CIBOBNJGBJM _003C_003E4__this;

		public Action callback;

		public EDHBLOCJFBA()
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

		internal void JECANNMOEOK()
		{
			if (!_003C_003E4__this.CJDBGAAANPA() || !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)_003C_003E4__this.DDMOBNCIEBJ))
			{
				callback?.Invoke();
			}
		}
	}

	public PIMBOIHDNAI DDMOBNCIEBJ;

	private bool OLNJLCGMCGL;

	private int KFHKDLHKMLC;

	private GlobalTab GDLKJFPIGPK;

	private static readonly int IDHNKHMOEHN = Animator.StringToHash("Unlock");

	private static readonly int MNGAAHPCCEC = Animator.StringToHash("SwitchMask");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton GKHJCFMLNHA;

	private RectTransform HCCCMKBBEIF;

	private RectTransform NOOFIJHINNP;

	private Animator BEJHFIANFOM;

	public void BIPHEMFGAFD(ScrollListChild NMMILDIJDLE, PIMBOIHDNAI DDMOBNCIEBJ, int KFHKDLHKMLC, Transform JNGEDDIBDCA, uint FDALOPCPACA)
	{
		if (JNGEDDIBDCA == null)
		{
			JNGEDDIBDCA = NMMILDIJDLE.GHHMGPGKEBD();
		}
		this.DDMOBNCIEBJ = DDMOBNCIEBJ;
		this.KFHKDLHKMLC = KFHKDLHKMLC;
		CABFAEFNFJI(JNGEDDIBDCA);
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLGDNNCGIMJ(this.KFHKDLHKMLC);
		GDLKJFPIGPK = JNGEDDIBDCA.GGIKAPJFCNL<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(FDALOPCPACA, this.DDMOBNCIEBJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GKHJCFMLNHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrWeaponTopBarItemV4");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NOOFIJHINNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLocked");
		BEJHFIANFOM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrWeaponTopBarItemV4");
	}

	public void MKODDEKHALE()
	{
		if (DDMOBNCIEBJ == PIMBOIHDNAI.None)
		{
			OLNJLCGMCGL = false;
		}
		else
		{
			OLNJLCGMCGL = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DDMOBNCIEBJ);
		}
		KOABEMLGAEJ(!OLNJLCGMCGL);
	}

	public void NBKKGGLJIID(Action JJKNCOLEFOO)
	{
		EDHBLOCJFBA CS_0024_003C_003E8__locals5 = new EDHBLOCJFBA();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		GKHJCFMLNHA.ABKMCKCGHPF(() =>
		{
			if (!CS_0024_003C_003E8__locals5._003C_003E4__this.CJDBGAAANPA() || !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)CS_0024_003C_003E8__locals5._003C_003E4__this.DDMOBNCIEBJ))
			{
				CS_0024_003C_003E8__locals5.callback?.Invoke();
			}
		});
	}

	public void MKOJKNBKGLE(bool NMBFAHLNFFF)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(NMBFAHLNFFF);
		HCCCMKBBEIF.transform.parent.gameObject.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KOABEMLGAEJ(bool HAGLNLAFGNA)
	{
		BEJHFIANFOM.ResetTrigger(IDHNKHMOEHN);
		BEJHFIANFOM.SetBool(IDHNKHMOEHN, HAGLNLAFGNA);
	}

	public void CPAPOBALMFM(bool OKOFJJMGFKA)
	{
		BEJHFIANFOM.SetBool(MNGAAHPCCEC, OKOFJJMGFKA);
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		IIOABMACGMK.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public void APHONHMEMJG(bool GFDABLKFBKG)
	{
		GKHJCFMLNHA.interactable = !GFDABLKFBKG;
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public void DLGDNNCGIMJ(int KFHKDLHKMLC)
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		DCLHIBHKHKB.gameObject.SetActive(value: true);
	}

	public CIBOBNJGBJM()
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

	public void MHEEICBDOEE()
	{
	}

	public bool CJDBGAAANPA()
	{
		return OLNJLCGMCGL;
	}
}
