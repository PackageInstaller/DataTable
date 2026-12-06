using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPMOEDNENNO
{
	[CompilerGenerated]
	private sealed class KLLDLCDBGDC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OPMOEDNENNO _003C_003E4__this;

		public float targetValue;

		public float duration;

		private float _003CoriginValue_003E5__2;

		private float _003Ctime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0002: ldloc 0 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0002: ldloc 0 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KLLDLCDBGDC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			OPMOEDNENNO oPMOEDNENNO = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CoriginValue_003E5__2 = oPMOEDNENNO.IAOCHLIGOKG.FillAmount;
				_003Ctime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__3 += Time.deltaTime;
				break;
			}
			if (_003Ctime_003E5__3 < duration)
			{
				oPMOEDNENNO.FDBLNNKIHOP(Mathf.Lerp(_003CoriginValue_003E5__2, targetValue, _003Ctime_003E5__3 / duration));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			oPMOEDNENNO.FDBLNNKIHOP(targetValue);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private MIJGPIOECCC JOJJKCOPHBP;

	private Color NBKJLOJDEAA;

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly Color FIHGNGGIIOF = new Color(0.94f, 0.686f, 0.078f, 1f);

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MECHKOLEEEN;

	private SmoothMask IAOCHLIGOKG;

	private RectTransform MGBBCKJMLIP;

	private RectTransform IGEALEDCLKD;

	private RectTransform KPOIGGADEAM;

	private RectTransform FJLBBCLBLGF;

	private Text ODGCOCAMABO;

	private Image MOJAMOKMPEK;

	private TestColor BHMOIEPLGPL;

	private RectTransform NICEOGKFICB;

	private Animation MOPEIKJHCIP;

	private Text CBCFIMLEJBE;

	private Animator JBPMJHOGJIA;

	private Animator BDBADHHECND;

	public void EOLGDPLKNEC()
	{
		JBPMJHOGJIA.SetTrigger(EKPALGJNNIE);
		BDBADHHECND.SetTrigger(EKPALGJNNIE);
	}

	public void HLAKOBLHHIN()
	{
		MECHKOLEEEN.text = JOJJKCOPHBP.JNOOCBHKNPD.ToString();
		if (JOJJKCOPHBP.GBBEGEEJPOA())
		{
			MECHKOLEEEN.color = FIHGNGGIIOF;
		}
		else
		{
			MECHKOLEEEN.color = NBKJLOJDEAA;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void GMCJAJOJMEM()
	{
		NICEOGKFICB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FJNGPNLAKCA()
	{
		IGEALEDCLKD.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void CKGHHNDNFOJ(List<uint> AEBDKOGJPPK)
	{
		uint num = EFBEMALADAI.LLKNKMMEJBI(AEBDKOGJPPK);
		uint num2 = JOJJKCOPHBP.JNOOCBHKNPD + num;
		if (num != 0)
		{
			MECHKOLEEEN.color = FIHGNGGIIOF;
		}
		else
		{
			MECHKOLEEEN.color = NBKJLOJDEAA;
		}
		MECHKOLEEEN.text = num2.ToString();
	}

	public void NCPABFEDFHF(bool ECACABAAFDJ)
	{
		MGBBCKJMLIP.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void BAOGKKJALKL()
	{
		HLAKOBLHHIN();
	}

	public void EPFKOGBAAGC(string OEIPDCMDMME)
	{
		NICEOGKFICB.KJKHOEOBEPE(JLDANEKNAAH: true);
		CBCFIMLEJBE.text = OEIPDCMDMME;
		MOPEIKJHCIP.Play();
		AnimationWatcher.KDDFGHGBFJK(MOPEIKJHCIP, () =>
		{
			NICEOGKFICB.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	[IteratorStateMachine(typeof(KLLDLCDBGDC))]
	private IEnumerator HBNBHNJBONM(float JDDJFLGAFHK, float MKLGCENPBKL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KLLDLCDBGDC(0)
		{
			_003C_003E4__this = this,
			targetValue = JDDJFLGAFHK,
			duration = MKLGCENPBKL
		};
	}

	public OPMOEDNENNO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NBKJLOJDEAA = MECHKOLEEEN.color;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MECHKOLEEEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Power");
		IAOCHLIGOKG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlide_Supply");
		MGBBCKJMLIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupplyRoot");
		IGEALEDCLKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BackRoot");
		KPOIGGADEAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HelpRoot");
		FJLBBCLBLGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PopTextRoot");
		ODGCOCAMABO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PopText");
		MOJAMOKMPEK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Slide");
		BHMOIEPLGPL = EBPOFLJGDIC.GMBACJEEACH<TestColor>("mConfig_SlideColor");
		NICEOGKFICB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PopupMessage");
		MOPEIKJHCIP = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_PopupMessage");
		CBCFIMLEJBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PopupMessage");
		JBPMJHOGJIA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_HpHud");
		BDBADHHECND = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_InfoHud");
	}

	public void FOOMKGEGKIL(uint DAMIGHKBOIL)
	{
		uint num = JOJJKCOPHBP.JNOOCBHKNPD + DAMIGHKBOIL;
		MECHKOLEEEN.text = num.ToString();
	}

	public void MHEEICBDOEE()
	{
		NICEOGKFICB.KJKHOEOBEPE(JLDANEKNAAH: false);
		MECHKOLEEEN.color = NBKJLOJDEAA;
	}

	public void OABHCNLNEBE()
	{
		IGEALEDCLKD.KJKHOEOBEPE(JLDANEKNAAH: false);
		KPOIGGADEAM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void IBMFACPGEIM(MIJGPIOECCC JOJJKCOPHBP)
	{
		this.JOJJKCOPHBP = JOJJKCOPHBP;
		HLAKOBLHHIN();
		FDBLNNKIHOP((float)JOJJKCOPHBP.OMDOIKFEDDI / (float)JOJJKCOPHBP.LJHELKJOAOD);
	}

	public void IPPHGLHMOEI()
	{
		IAOCHLIGOKG.StartCoroutine(HBNBHNJBONM((float)JOJJKCOPHBP.OMDOIKFEDDI / (float)JOJJKCOPHBP.LJHELKJOAOD, 0.5f));
		HLAKOBLHHIN();
	}

	private void FDBLNNKIHOP(float IMBDBDFDNLH)
	{
		IAOCHLIGOKG.FillAmount = IMBDBDFDNLH;
		int num = BJMENJHCOMK.OLPDPBEIMJF(IMBDBDFDNLH);
		if (num >= BHMOIEPLGPL.colorList.Count)
		{
			num = BHMOIEPLGPL.colorList.Count - 1;
		}
		if (num >= 0)
		{
			MOJAMOKMPEK.color = BHMOIEPLGPL.colorList.get_Item(num);
		}
	}

	public void DLHGIJNEBOI()
	{
		KPOIGGADEAM.KJKHOEOBEPE(JLDANEKNAAH: true);
	}
}
