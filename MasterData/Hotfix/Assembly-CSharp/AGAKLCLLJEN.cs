using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public static class AGAKLCLLJEN
{
	public static void IBMAIAPBOFM(Button ILBHDFODPJI, UnityAction AHBNDPBCEGH)
	{
		ILBHDFODPJI?.onClick.AddListener(AHBNDPBCEGH);
	}

	public static void JOFDNLKLDNM(Transform PPJGFEAOAKE)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public static void KAPCDMDMCMP(Animation NGGAGLCLPCC, GameObject PJIBLJBPEAO, float LMPKNNDBFFF)
	{
		NGGAGLCLPCC.clip.SampleAnimation(PJIBLJBPEAO, LMPKNNDBFFF);
	}

	public static void GHFBIPNAGJM(Button ILBHDFODPJI, bool IMBDBDFDNLH)
	{
		ILBHDFODPJI.interactable = IMBDBDFDNLH;
	}

	public static void MNEKCHKEIJP(Image HOLIGFLIEDK, Material DJJEAPHOLIM)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法赋值");
		}
		else
		{
			HOLIGFLIEDK.material = DJJEAPHOLIM;
		}
	}

	public static void PADJHECFOCO(Animation NGGAGLCLPCC)
	{
		NGGAGLCLPCC.Play();
	}

	public static void GPAHFGCPCKK(Text EFAOABPGIJN, Color DEMILDDLMBN)
	{
		if (EFAOABPGIJN != null)
		{
			EFAOABPGIJN.color = DEMILDDLMBN;
		}
	}

	public static void OFCHJEBIIKP(Animation NGGAGLCLPCC)
	{
		NGGAGLCLPCC.Stop();
	}

	public static void IHDPIKDLLLP(EventTriggerListener ILBHDFODPJI, EventTriggerListener.ADAEIOBCAMB AHBNDPBCEGH)
	{
		if (ILBHDFODPJI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("btn为空，无法赋值");
		}
		else
		{
			ILBHDFODPJI.onClick = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(ILBHDFODPJI.onClick, AHBNDPBCEGH);
		}
	}

	public static void MEGBENKDIPG(Text EFAOABPGIJN, string IHIJNGMLPPK)
	{
		if (EFAOABPGIJN != null)
		{
			EFAOABPGIJN.text = IHIJNGMLPPK;
		}
	}

	public static Material IJHPDJCCLJE(Image HOLIGFLIEDK)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法赋值");
			return null;
		}
		return HOLIGFLIEDK.material;
	}

	public static float HLCOAODOHCF(Image HOLIGFLIEDK)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法取值");
		}
		return HOLIGFLIEDK.fillAmount;
	}

	internal static void DGGKOILCEBJ(CanvasGroup CNDAMCJJGPM, float NCAKKBGLALN)
	{
		CNDAMCJJGPM.alpha = NCAKKBGLALN;
	}

	public static T KELFAFLJCMA<T>(T PLCBPNIOECB, Transform NMMILDIJDLE = null) where T : UnityEngine.Object
	{
		return UnityEngine.Object.Instantiate(PLCBPNIOECB, NMMILDIJDLE);
	}

	public static void EILMHKEDAPK(GFButton ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: ldloc 195 (out-of-bounds)*/;
		/*Error near IL_0006: Unknown opcode: 0xB1*/;
	}

	public static Tweener OCNJGPKFGPE(RectTransform PPJGFEAOAKE, Vector2 HIBJHKBGELE, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, Ease IBCPGDGGKBE = Ease.Linear, TweenCallback JJKNCOLEFOO = null)
	{
		return PPJGFEAOAKE.DOAnchorPos(HIBJHKBGELE, MKLGCENPBKL).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.OnComplete(JJKNCOLEFOO);
	}

	public static void HOFNHGOGACB(Animator JODIKCJCEIP, string LOFOELMBDBM, bool IMBDBDFDNLH)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
		}
		else
		{
			JODIKCJCEIP.SetBool(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static void IBMAIAPBOFM(EventTriggerListener ILBHDFODPJI, EventTriggerListener.ADAEIOBCAMB AHBNDPBCEGH)
	{
		if (ILBHDFODPJI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("btn为空，无法赋值");
		}
		else
		{
			ILBHDFODPJI.onClick = (EventTriggerListener.ADAEIOBCAMB)Delegate.Combine(ILBHDFODPJI.onClick, AHBNDPBCEGH);
		}
	}

	public static void IHDPIKDLLLP(Button ILBHDFODPJI, UnityAction AHBNDPBCEGH)
	{
		ILBHDFODPJI?.onClick.RemoveListener(AHBNDPBCEGH);
	}

	public static void PNIDBDHIEIA<T>(T PLCBPNIOECB) where T : UnityEngine.Object
	{
		UnityEngine.Object.Destroy(PLCBPNIOECB);
	}

	internal static void OLEIHGHBMOF(Animator JODIKCJCEIP, bool IMBDBDFDNLH)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
		}
		else
		{
			JODIKCJCEIP.keepAnimatorControllerStateOnDisable = IMBDBDFDNLH;
		}
	}

	public static void DJOJEGCENBB(ClickResponseComponent KGEJAJFLOPD, bool IDJOLHPECMD)
	{
		if (KGEJAJFLOPD == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("clickResponseComponent为空，无法赋值");
		}
		else
		{
			KGEJAJFLOPD.raycastTarget = IDJOLHPECMD;
		}
	}

	public static void FPNPPHIPMGF(GameObject LLJMDMEOLKJ, bool ECACABAAFDJ)
	{
		if (!(LLJMDMEOLKJ == null) && LLJMDMEOLKJ.activeSelf != ECACABAAFDJ)
		{
			LLJMDMEOLKJ.SetActive(ECACABAAFDJ);
		}
	}

	public static void MANOOFEBNEE(ScrollRect DGDEAALIDFK)
	{
		DGDEAALIDFK.content.anchoredPosition = Vector2.zero;
	}

	public static void CJGPJJBDNEL(GFButton ILBHDFODPJI, UnityAction AHBNDPBCEGH)
	{
		ILBHDFODPJI?.ABKMCKCGHPF(AHBNDPBCEGH);
	}

	public static void EHMDJBPDNHP(Animator JODIKCJCEIP, string MGECHKNIMJO)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
		}
		else
		{
			JODIKCJCEIP.ResetTrigger(MGECHKNIMJO);
		}
	}

	public static void NHEEOCIMLBN(Transform PPJGFEAOAKE, int JFDBEBMJNEE)
	{
		PPJGFEAOAKE.SetSiblingIndex(JFDBEBMJNEE);
	}

	public static bool GCKEKIHDCJN(Animation NGGAGLCLPCC)
	{
		return NGGAGLCLPCC.isPlaying;
	}

	public static void AJCJJBBPHFH(Animator JODIKCJCEIP, string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
		}
		else
		{
			JODIKCJCEIP.SetInteger(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static void CIAEDPEJOJI(Animator JODIKCJCEIP, string MGECHKNIMJO)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
		}
		else
		{
			JODIKCJCEIP.SetTrigger(MGECHKNIMJO);
		}
	}

	public static Tweener CLHHNOPDOPI(ScrollRect DGDEAALIDFK, int FNABKCDNAAD, int KDPHNMDIKIB, float MKLGCENPBKL = 0.2f, float LDFDKFBCNIF = 0f, TweenCallback JJKNCOLEFOO = null)
	{
		RectTransform content = DGDEAALIDFK.content;
		RectTransform rectTransform = content.GetChild(FNABKCDNAAD) as RectTransform;
		if (rectTransform == null)
		{
			Debug.LogWarning("Selected child is not a RectTransform");
			return null;
		}
		float x = DGDEAALIDFK.viewport.rect.size.x;
		float num = 0f;
		float num2 = 0f;
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			num = component.cellSize.x * (float)KDPHNMDIKIB + component.spacing.x * (float)(KDPHNMDIKIB - 1);
			num2 = component.cellSize.x + component.spacing.x;
		}
		else
		{
			num = component.cellSize.x * (float)KDPHNMDIKIB;
			num2 = rectTransform.rect.size.x;
		}
		if (num <= x)
		{
			return null;
		}
		float num3 = (num - x) * 0.5f;
		int num4 = (int)(x * 0.5f / num2);
		float num5 = 0f;
		if (FNABKCDNAAD < num4)
		{
			num5 = num3;
		}
		else
		{
			num5 = ((FNABKCDNAAD <= content.childCount - num4 - 1) ? (num3 - (float)(FNABKCDNAAD - num4) * num2) : (0f - num3));
		}
		return OCNJGPKFGPE(content, new Vector2(num5, content.anchoredPosition.y), MKLGCENPBKL, LDFDKFBCNIF, Ease.InSine, JJKNCOLEFOO);
	}

	public static void FMGNAOLGJJO(RectTransform PPJGFEAOAKE, Vector2 KFLDKEJAGNM)
	{
		PPJGFEAOAKE.anchoredPosition = KFLDKEJAGNM;
	}

	public static void GDHPMKMKMNF(Text EFAOABPGIJN, Color DEMILDDLMBN)
	{
		DEMILDDLMBN.a = EFAOABPGIJN.color.a;
		EFAOABPGIJN.color = DEMILDDLMBN;
	}

	public static void FPNPPHIPMGF(Transform OFMMBJAKPIN, bool ECACABAAFDJ)
	{
		if (!(OFMMBJAKPIN == null))
		{
			FPNPPHIPMGF(OFMMBJAKPIN.gameObject, ECACABAAFDJ);
		}
	}

	public static void ACOPPHBBEJO(Image HOLIGFLIEDK, float EBJKNHPFAMB)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法赋值");
		}
		HOLIGFLIEDK.fillAmount = EBJKNHPFAMB;
	}

	public static void NCCPFNELJDC(GFButton ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: ldloc 195 (out-of-bounds)*/;
		/*Error near IL_0006: Unknown opcode: 0xB1*/;
	}

	public static double JKJOPJLNFIP(Animator JODIKCJCEIP, string EFGBOBEHCGC)
	{
		if (JODIKCJCEIP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("animator为空，无法赋值");
			return 0.0;
		}
		if (JODIKCJCEIP == null)
		{
			return 0.0;
		}
		AnimationClip[] animationClips = JODIKCJCEIP.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if ((bool)animationClip && animationClip.name.Contains(EFGBOBEHCGC))
			{
				return animationClip.length;
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC(JODIKCJCEIP.gameObject.name + "_" + EFGBOBEHCGC + "动画没有找到");
		return 0.0;
	}

	public static void NDFOKGJNPAC<T>(T EIKBPCDDPBM, Vector3 JIHAKLJLEHM) where T : Component
	{
		EIKBPCDDPBM.gameObject.transform.localPosition = JIHAKLJLEHM;
	}

	public static void FPNPPHIPMGF<T>(T EIKBPCDDPBM, bool ECACABAAFDJ) where T : Component
	{
		if (!(EIKBPCDDPBM == null))
		{
			FPNPPHIPMGF(EIKBPCDDPBM.gameObject, ECACABAAFDJ);
		}
	}

	public static void ACOPPHBBEJO(SmoothMask DKGJBHCCNCD, float EBJKNHPFAMB)
	{
		DKGJBHCCNCD.FillAmount = EBJKNHPFAMB;
	}

	public static void ACKGHGKFJDJ(Transform PPJGFEAOAKE)
	{
		PPJGFEAOAKE.SetAsLastSibling();
	}

	public static void GPAHFGCPCKK(Text EFAOABPGIJN, string MGGJLFCKDJH)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001a: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (!float.IsFinite(7))
		{
			throw new ArithmeticException();
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		float num = default;
		if ((long)/*Error near IL_001c: Stack underflow*/ > checked((long)num))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ <= /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0022: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ > /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static void JCDBOJLIDBB(UITemplate FNJCKHAJMCD, int JFDBEBMJNEE, Sprite IFECOKPIPNB)
	{
		if (FNJCKHAJMCD.Images == null || FNJCKHAJMCD.Images.Length <= JFDBEBMJNEE)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Set UITemplate Sprite Error!");
		}
		else
		{
			FNJCKHAJMCD.Images[JFDBEBMJNEE].sprite = IFECOKPIPNB;
		}
	}

	public static void JCDBOJLIDBB(Image HOLIGFLIEDK, Sprite IFECOKPIPNB)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法赋值");
		}
		HOLIGFLIEDK.sprite = IFECOKPIPNB;
	}

	public static void MGHDDJJGMBG(Material DJJEAPHOLIM, string LOFOELMBDBM, float IMBDBDFDNLH)
	{
		if (DJJEAPHOLIM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("mat为空，无法赋值");
		}
		else
		{
			DJJEAPHOLIM.SetFloat(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static void NDFOKGJNPAC(GameObject JKMODABLHPC, Vector3 JIHAKLJLEHM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public static void ABDJHMBFMBN<T>(T PKLGAOKENDO, bool DOPNDNCHIAB) where T : Behaviour
	{
		if (!(PKLGAOKENDO == null))
		{
			PKLGAOKENDO.enabled = DOPNDNCHIAB;
		}
	}

	public static void EFEGOAMGOPP(CanvasGroup DOBGCNIGHBB, bool NMBFAHLNFFF)
	{
		if (DOBGCNIGHBB == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("canvasGroup为空，无法赋值");
		}
		else
		{
			DOBGCNIGHBB.blocksRaycasts = NMBFAHLNFFF;
		}
	}

	public static void GPAHFGCPCKK(Image HOLIGFLIEDK, Color DEMILDDLMBN)
	{
		if (HOLIGFLIEDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("image为空，无法赋值");
		}
		HOLIGFLIEDK.color = DEMILDDLMBN;
	}

	public static bool DEEGNNPPAOH<T>(LuaBindingNew NMKEGBHPFGC, string JMEHJMHMAMH, out T LFMBGFBHEBI) where T : Component
	{
		return NMKEGBHPFGC.DEEGNNPPAOH<T>(JMEHJMHMAMH, out LFMBGFBHEBI);
	}

	public static T HFDJAMHIMAA<T>(GameObject JKMODABLHPC) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void GPAHFGCPCKK(Image HOLIGFLIEDK, string MGGJLFCKDJH)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001a: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (!float.IsFinite(7))
		{
			throw new ArithmeticException();
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		float num = default;
		if ((long)/*Error near IL_001c: Stack underflow*/ > checked((long)num))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ <= /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0022: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ > /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static T HFDJAMHIMAA<T>(Component AAKDAINNPBB) where T : Component
	{
		return AAKDAINNPBB.gameObject.GetComponent<T>();
	}
}
