using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMKBDDHOLMM
{
	[CompilerGenerated]
	private sealed class HMILAHEGPFE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BMKBDDHOLMM _003C_003E4__this;

		public float targetValue;

		public float duration;

		private float _003CoriginValue_003E5__2;

		private float _003Ctime_003E5__3;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public HMILAHEGPFE(int _003C_003E1__state)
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
			BMKBDDHOLMM bMKBDDHOLMM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CoriginValue_003E5__2 = bMKBDDHOLMM.DIFHBFBKIGH.FillAmount;
				if (targetValue > _003CoriginValue_003E5__2)
				{
					bMKBDDHOLMM.LCBHGCAMGGN.DAFFGFLFCLP();
				}
				_003Ctime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__3 += Time.deltaTime;
				break;
			}
			if (_003Ctime_003E5__3 < duration)
			{
				bMKBDDHOLMM.CJPGDHCJEJC(Mathf.Lerp(_003CoriginValue_003E5__2, targetValue, _003Ctime_003E5__3 / duration));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			bMKBDDHOLMM.CJPGDHCJEJC(targetValue);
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

	private static readonly int BCFLEPFNNMJ = Animator.StringToHash("States");

	private MIJGPIOECCC HMEBFOMHJON;

	private Action<BMKBDDHOLMM> PCFDOOKIFOA;

	private int LDGAGDKEIHN = -1;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Image JLAOPHIJGLJ;

	private SmoothMask DIFHBFBKIGH;

	private Animator KNLOEPNJDIK;

	private RectTransform BMAPMKHCACE;

	private TestColor CKBOKMCIOHM;

	private Image MOJAMOKMPEK;

	private UIGuildWarParticleControl LCBHGCAMGGN;

	private RectTransform FPDPBIBMOHK;

	private PCKeyComponent KDALAGBKKIL;

	public uint NLCNMFGLMJJ => HMEBFOMHJON?.EEKPIJAHOFK ?? 0;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CJPGDHCJEJC(float JOKBIJBPNNB)
	{
		DIFHBFBKIGH.FillAmount = JOKBIJBPNNB;
		BMAPMKHCACE.KJKHOEOBEPE(JOKBIJBPNNB <= 0.0001f);
		int num = BJMENJHCOMK.OLPDPBEIMJF(JOKBIJBPNNB);
		if (num >= CKBOKMCIOHM.colorList.Count)
		{
			num = CKBOKMCIOHM.colorList.Count - 1;
		}
		if (num >= 0)
		{
			MOJAMOKMPEK.color = CKBOKMCIOHM.colorList.get_Item(num);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DIFHBFBKIGH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgHP");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BMAPMKHCACE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyHpLight");
		CKBOKMCIOHM = EBPOFLJGDIC.GMBACJEEACH<TestColor>("mConfig_HpColor");
		MOJAMOKMPEK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Slide");
		LCBHGCAMGGN = EBPOFLJGDIC.GMBACJEEACH<UIGuildWarParticleControl>("mTrans_Recover");
		FPDPBIBMOHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActionEnd");
		KDALAGBKKIL = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCInput_Hint");
	}

	public void PBLICEMOLNP()
	{
		HMEBFOMHJON = null;
		KNLOEPNJDIK.SetInteger(BCFLEPFNNMJ, 0);
		KKANOKHNIAJ();
	}

	public void IPPHGLHMOEI()
	{
		DIFHBFBKIGH.StartCoroutine(HBNBHNJBONM((float)HMEBFOMHJON.OMDOIKFEDDI / (float)HMEBFOMHJON.LJHELKJOAOD, 0.5f));
		FPDPBIBMOHK.KJKHOEOBEPE(HMEBFOMHJON.OGKNKBKNBDH);
	}

	public void PKBKGFGNFBL(MIJGPIOECCC HMEBFOMHJON)
	{
		this.HMEBFOMHJON = HMEBFOMHJON;
		if (HMEBFOMHJON != null && HMEBFOMHJON.IEENCDAKLJJ.Count != 0)
		{
			uint num = HMEBFOMHJON.IEENCDAKLJJ.get_Item(0);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById != null)
			{
				JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
			}
			CJPGDHCJEJC((float)HMEBFOMHJON.OMDOIKFEDDI / (float)HMEBFOMHJON.LJHELKJOAOD);
			KNLOEPNJDIK.SetInteger(BCFLEPFNNMJ, 3);
			FPDPBIBMOHK.KJKHOEOBEPE(HMEBFOMHJON.OGKNKBKNBDH);
		}
	}

	public void EOLGDPLKNEC()
	{
		KNLOEPNJDIK.SetInteger(BCFLEPFNNMJ, 1);
	}

	public BMKBDDHOLMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KDALAGBKKIL.LPGHBBNLIFA();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
		FFMKONOGMHJ.interactable = true;
	}

	private void LFOBCGNGCPB(GameObject ILBHDFODPJI)
	{
		PCFDOOKIFOA?.Invoke(this);
	}

	[IteratorStateMachine(typeof(HMILAHEGPFE))]
	private IEnumerator HBNBHNJBONM(float JDDJFLGAFHK, float MKLGCENPBKL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HMILAHEGPFE(0)
		{
			_003C_003E4__this = this,
			targetValue = JDDJFLGAFHK,
			duration = MKLGCENPBKL
		};
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public void CMMNJGFPGFI(Action<BMKBDDHOLMM> JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = null;
	}

	public void PJEPIINLPBJ(int INBEPFFJIJG)
	{
		if (LDGAGDKEIHN != INBEPFFJIJG)
		{
			LDGAGDKEIHN = INBEPFFJIJG;
			KDALAGBKKIL.HFMJBAMEBMN.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_InputKey").text = LDGAGDKEIHN.ToString();
		}
	}

	public void HNKBPNMPMJN(Action NBMEINEPCOJ = null)
	{
		KNLOEPNJDIK.SetInteger(BCFLEPFNNMJ, 2);
		if (HMEBFOMHJON != null)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HMEBFOMHJON.IEENCDAKLJJ.get_Item(0));
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(399494, dataById.LOFOELMBDBM.EFBNCCHMFCE);
		}
		AnimatorWatcher.KDDFGHGBFJK(KNLOEPNJDIK, NBMEINEPCOJ, 1);
	}

	public Button JMMBMPEOOIA()
	{
		return FFMKONOGMHJ;
	}

	public void KKANOKHNIAJ()
	{
		KDALAGBKKIL.HFMJBAMEBMN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
