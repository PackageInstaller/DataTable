using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCCIEPHBFDK
{
	public int JGHOMMNALCB;

	public EPDEPFDGKEI KAALFCONENL;

	private Action<NCCIEPHBFDK> AKGEKNHBLAG;

	private GlobalTab GDLKJFPIGPK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private RectTransform HBJOIJPCDNH;

	private GFButton BHMBNPHKLKN;

	private Image GBPKIOJKBPO;

	public NCCIEPHBFDK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, EPDEPFDGKEI DMLAAAJAFLL, Action<NCCIEPHBFDK> FAPMMFAGJFE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
		KAALFCONENL = DMLAAAJAFLL;
		GDLKJFPIGPK = IIOABMACGMK.GGIKAPJFCNL<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(DMLAAAJAFLL.JKBFIAPPDKF.JBALMEAODIK);
		AKGEKNHBLAG = FAPMMFAGJFE;
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.JKBFIAPPDKF.PIDDAHAOOMJ))
		{
			APCFNMEIDEM.NAPOIKEJFPP("GashaponPic/" + DMLAAAJAFLL.JKBFIAPPDKF.PIDDAHAOOMJ, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error near IL_002b: Unknown opcode: 0xAB*/;
				}
				if (!float.IsFinite(8))
				{
					throw new ArithmeticException();
				}
				if (8 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error near IL_0011: Not a type handle*/;
				}
				/*Error near IL_0031: Unknown opcode: 0xED*/;
			});
		}
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	[CompilerGenerated]
	private void DCDIEHKEMLI(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			if (!float.IsFinite(8))
			{
				throw new ArithmeticException();
			}
			if (8 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error near IL_0011: Not a type handle*/;
			}
			/*Error near IL_0031: Unknown opcode: 0xED*/;
		}
		/*Error near IL_002b: Unknown opcode: 0xAB*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HBJOIJPCDNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Redpoint");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	[CompilerGenerated]
	private void BIDJOCAIGAO(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			if (!float.IsFinite(8))
			{
				throw new ArithmeticException();
			}
			if (8 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error near IL_0011: Not a type handle*/;
			}
			/*Error near IL_0031: Unknown opcode: 0xED*/;
		}
		/*Error near IL_002b: Unknown opcode: 0xAB*/;
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PAPAKDEMEHH(int JFDBEBMJNEE, EPDEPFDGKEI DMLAAAJAFLL, Action<NCCIEPHBFDK> FAPMMFAGJFE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
		KAALFCONENL = DMLAAAJAFLL;
		GDLKJFPIGPK = IIOABMACGMK.GGIKAPJFCNL<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(DMLAAAJAFLL.JKBFIAPPDKF.JBALMEAODIK);
		AKGEKNHBLAG = FAPMMFAGJFE;
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL.JKBFIAPPDKF.PIDDAHAOOMJ))
		{
			APCFNMEIDEM.NAPOIKEJFPP("SkinGashapon/" + DMLAAAJAFLL.JKBFIAPPDKF.PIDDAHAOOMJ, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error near IL_002b: Unknown opcode: 0xAB*/;
				}
				if (!float.IsFinite(8))
				{
					throw new ArithmeticException();
				}
				if (8 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error near IL_0011: Not a type handle*/;
				}
				/*Error near IL_0031: Unknown opcode: 0xED*/;
			});
		}
		DGGCNFNKLAG dataById = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(DMLAAAJAFLL.CNDOPKAALBE);
		if (dataById != null)
		{
			GBPKIOJKBPO.sprite = Singleton<JIHMNDGPNMF>.Instance.PGBDLJBPFFK("SkinGashapon/" + dataById.BIJJILHGJHN);
		}
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
	}
}
