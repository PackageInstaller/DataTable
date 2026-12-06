using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFMPHBLPNAD
{
	[CompilerGenerated]
	private sealed class PBPJIIJNPOC
	{
		public GFMPHBLPNAD _003C_003E4__this;

		public int callbackVersion;

		public PBPJIIJNPOC()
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

		internal void ACLHKICHIGO(object _)
		{
			_003C_003E4__this.IFBHDKCAMLI = null;
			if (callbackVersion == _003C_003E4__this.DGGCENHIEBD)
			{
				_003C_003E4__this.AFGCCACMPIH.speed = 0f;
				_003C_003E4__this.EMNHAEABHBN(NGADOECMJMP: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GJJADCEMLHI
	{
		public int callbackVersion;

		public GFMPHBLPNAD _003C_003E4__this;

		public Action onCompleted;

		public GJJADCEMLHI()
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

		internal void HBDOHBAOFON(object _)
		{
			if (callbackVersion != _003C_003E4__this.DGGCENHIEBD)
			{
				return;
			}
			if (_003C_003E4__this.AFGCCACMPIH != null && _003C_003E4__this.AFGCCACMPIH.isActiveAndEnabled && _003C_003E4__this.AFGCCACMPIH.runtimeAnimatorController != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = _003C_003E4__this.AFGCCACMPIH.GetCurrentAnimatorStateInfo(0);
				if (!currentAnimatorStateInfo.IsName("Switch_2") || currentAnimatorStateInfo.normalizedTime < 1f || _003C_003E4__this.AFGCCACMPIH.IsInTransition(0))
				{
					return;
				}
			}
			_003C_003E4__this.IFBHDKCAMLI?.CMDIPCEEPHO();
			_003C_003E4__this.IFBHDKCAMLI = null;
			onCompleted?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class KELMGEIOAKM
	{
		public GFMPHBLPNAD _003C_003E4__this;

		public int callbackVersion;

		public Action onCompleted;

		public KELMGEIOAKM()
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

		internal void CLPCGGGKJML(object _)
		{
			_003C_003E4__this.IFBHDKCAMLI = null;
			if (callbackVersion == _003C_003E4__this.DGGCENHIEBD)
			{
				onCompleted?.Invoke();
			}
		}
	}

	private const string CHBAPHKCENP = "Switch";

	private const string PNIMLFBMJFF = "Switch_0";

	private const string CNJKCNAKHME = "Switch_1";

	private const string LFCOLLBMDFO = "Switch_2";

	private const string INHGAIOCFKM = "Ani_ESMainPuzzle2Item_Switch_1";

	private const string CFHFMJOGJKE = "Ani_ESMainPuzzle2Item_Switch_2";

	private const int LMILFKIJAJD = 0;

	private const int CLLGDCJBELG = 1;

	private const int HOLCGHKOBPN = 2;

	private const float JHDNBOEKCLA = 2f / 3f;

	private const float GAMMIPDJJEP = 1.2f;

	private const float GLNIFGMJLNN = 1f;

	private AJKNCHEJGEA IFBHDKCAMLI;

	private Action COOBNNJFCNM;

	private int DGGCENHIEBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFABKFCOFDA;

	private Animator AFGCCACMPIH;

	private Button KNGFHHPBIAI;

	public bool CPKOKLBKPPO
	{
		get
		{
			if (IIOABMACGMK != null && JFABKFCOFDA != null)
			{
				return KNGFHHPBIAI != null;
			}
			return false;
		}
	}

	private void EMNHAEABHBN(bool NGADOECMJMP)
	{
		if (KNGFHHPBIAI != null)
		{
			KNGFHHPBIAI.interactable = NGADOECMJMP;
		}
	}

	public GFMPHBLPNAD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BHGGDOCCCPF(int DCNCKLOKFJM, string BJJOMCGHLOM, float ADMNLHCIEIB)
	{
		if (!(AFGCCACMPIH == null))
		{
			AFGCCACMPIH.speed = 1f;
			AFGCCACMPIH.SetInteger("Switch", DCNCKLOKFJM);
			AFGCCACMPIH.Play(BJJOMCGHLOM, 0, ADMNLHCIEIB);
			AFGCCACMPIH.Update(0f);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JFABKFCOFDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Root");
		AFGCCACMPIH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESMainPuzzle2Item(Clone)");
		KNGFHHPBIAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Try");
	}

	public void GALIPCNPKHB()
	{
		JJFNHJMLEFM(CKDOBLMCFHD: false);
		if (AFGCCACMPIH != null)
		{
			float num = DLIMCIMHHME("Ani_ESMainPuzzle2Item_Switch_1", 1.2f);
			float aDMNLHCIEIB = ((num > 0f) ? Mathf.Clamp01(2f / 3f / num) : 0f);
			BHGGDOCCCPF(1, "Switch_1", aDMNLHCIEIB);
			AFGCCACMPIH.speed = 0f;
		}
		EMNHAEABHBN(NGADOECMJMP: true);
	}

	public void KFPPMHFFKPK()
	{
		PBPJIIJNPOC CS_0024_003C_003E8__locals7 = new PBPJIIJNPOC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		JJFNHJMLEFM(CKDOBLMCFHD: false);
		EMNHAEABHBN(NGADOECMJMP: true);
		if (AFGCCACMPIH == null)
		{
			return;
		}
		BHGGDOCCCPF(1, "Switch_1", 0f);
		float b = DLIMCIMHHME("Ani_ESMainPuzzle2Item_Switch_1", 1.2f);
		CS_0024_003C_003E8__locals7.callbackVersion = DGGCENHIEBD;
		IFBHDKCAMLI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(Mathf.Min(2f / 3f, b), (object _) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.IFBHDKCAMLI = null;
			if (CS_0024_003C_003E8__locals7.callbackVersion == CS_0024_003C_003E8__locals7._003C_003E4__this.DGGCENHIEBD)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.AFGCCACMPIH.speed = 0f;
				CS_0024_003C_003E8__locals7._003C_003E4__this.EMNHAEABHBN(NGADOECMJMP: true);
			}
		});
	}

	public void JJFNHJMLEFM(bool CKDOBLMCFHD)
	{
		DGGCENHIEBD++;
		if (IFBHDKCAMLI != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(IFBHDKCAMLI);
			IFBHDKCAMLI = null;
		}
		if (AFGCCACMPIH != null)
		{
			AFGCCACMPIH.speed = 1f;
		}
		if (CKDOBLMCFHD)
		{
			EMNHAEABHBN(NGADOECMJMP: false);
			BHGGDOCCCPF(0, "Switch_0", 0f);
		}
	}

	private float DLIMCIMHHME(string MCIGEDGMPKK, float HHENFOPAKGD)
	{
		AnimationClip[] array = AFGCCACMPIH?.runtimeAnimatorController?.animationClips;
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].name == MCIGEDGMPKK && array[i].length > 0f)
				{
					return array[i].length;
				}
			}
		}
		return HHENFOPAKGD;
	}

	private void CPBKCJAPLLK()
	{
		COOBNNJFCNM?.Invoke();
	}

	public void MHEEICBDOEE()
	{
		JJFNHJMLEFM(CKDOBLMCFHD: true);
		if (KNGFHHPBIAI != null)
		{
			KNGFHHPBIAI.onClick.RemoveListener(CPBKCJAPLLK);
		}
		COOBNNJFCNM = null;
	}

	public void OKKCCPOEPCF(Action JFNHFLAOKNJ)
	{
		JJFNHJMLEFM(CKDOBLMCFHD: true);
		if (KNGFHHPBIAI != null)
		{
			KNGFHHPBIAI.onClick.RemoveListener(CPBKCJAPLLK);
			KNGFHHPBIAI.onClick.AddListener(CPBKCJAPLLK);
			KNGFHHPBIAI.interactable = false;
		}
		COOBNNJFCNM = JFNHFLAOKNJ;
	}

	public void KDEBDICFKIE(Action HNLPNIFPNNG)
	{
		GJJADCEMLHI CS_0024_003C_003E8__locals15 = new GJJADCEMLHI();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.onCompleted = HNLPNIFPNNG;
		JJFNHJMLEFM(CKDOBLMCFHD: false);
		EMNHAEABHBN(NGADOECMJMP: false);
		if (AFGCCACMPIH == null)
		{
			CS_0024_003C_003E8__locals15.onCompleted?.Invoke();
			return;
		}
		BHGGDOCCCPF(2, "Switch_2", 0f);
		if (!AFGCCACMPIH.HasState(0, Animator.StringToHash("Switch_2")))
		{
			GEJGFPOBONI(DLIMCIMHHME("Ani_ESMainPuzzle2Item_Switch_2", 1f), CS_0024_003C_003E8__locals15.onCompleted);
			return;
		}
		CS_0024_003C_003E8__locals15.callbackVersion = DGGCENHIEBD;
		IFBHDKCAMLI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals15.callbackVersion == CS_0024_003C_003E8__locals15._003C_003E4__this.DGGCENHIEBD)
			{
				if (CS_0024_003C_003E8__locals15._003C_003E4__this.AFGCCACMPIH != null && CS_0024_003C_003E8__locals15._003C_003E4__this.AFGCCACMPIH.isActiveAndEnabled && CS_0024_003C_003E8__locals15._003C_003E4__this.AFGCCACMPIH.runtimeAnimatorController != null)
				{
					AnimatorStateInfo currentAnimatorStateInfo = CS_0024_003C_003E8__locals15._003C_003E4__this.AFGCCACMPIH.GetCurrentAnimatorStateInfo(0);
					if (!currentAnimatorStateInfo.IsName("Switch_2") || currentAnimatorStateInfo.normalizedTime < 1f || CS_0024_003C_003E8__locals15._003C_003E4__this.AFGCCACMPIH.IsInTransition(0))
					{
						return;
					}
				}
				CS_0024_003C_003E8__locals15._003C_003E4__this.IFBHDKCAMLI?.CMDIPCEEPHO();
				CS_0024_003C_003E8__locals15._003C_003E4__this.IFBHDKCAMLI = null;
				CS_0024_003C_003E8__locals15.onCompleted?.Invoke();
			}
		}, null, -1);
	}

	internal OLGDMJNMKHL BCOAFJELMEE()
	{
		return new OLGDMJNMKHL(IIOABMACGMK, JFABKFCOFDA, IIOABMACGMK as RectTransform, PBHPHDAAODH: false);
	}

	private void GEJGFPOBONI(float GBCDHGCNHLD, Action HNLPNIFPNNG)
	{
		KELMGEIOAKM CS_0024_003C_003E8__locals8 = new KELMGEIOAKM();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onCompleted = HNLPNIFPNNG;
		CS_0024_003C_003E8__locals8.callbackVersion = DGGCENHIEBD;
		if (GBCDHGCNHLD <= 0f)
		{
			CS_0024_003C_003E8__locals8.onCompleted?.Invoke();
			return;
		}
		IFBHDKCAMLI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GBCDHGCNHLD, (object _) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.IFBHDKCAMLI = null;
			if (CS_0024_003C_003E8__locals8.callbackVersion == CS_0024_003C_003E8__locals8._003C_003E4__this.DGGCENHIEBD)
			{
				CS_0024_003C_003E8__locals8.onCompleted?.Invoke();
			}
		});
	}
}
