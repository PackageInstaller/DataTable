using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class UITweenManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class KJJOHBDICEN
	{
		public float timer;

		public Text t;

		internal void JEEJDMJMKPK(float x)
		{
			timer = x;
			t.text = timer.ToString("f0");
		}

		internal float HNOEDKAJAMA()
		{
			return timer;
		}

		public KJJOHBDICEN()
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

	public static void LBBPPFCKKGH(Transform OFMMBJAKPIN, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		bool flag = false;
		if ((bool)component)
		{
			Color color = component.color;
			component.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
			component.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
				.Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
		Text component2 = OFMMBJAKPIN.GetComponent<Text>();
		if ((bool)component2)
		{
			Color color2 = component2.color;
			component2.color = new Color(color2.r, color2.g, color2.b, FEJNILNCPEL);
			if (flag)
			{
				component2.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
					.Play();
			}
			else
			{
				component2.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
					.Play()
					.OnComplete(CBFDFEGPHDG);
			}
		}
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> LCEIHKKFAJM(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		OFMMBJAKPIN.localPosition = FEJNILNCPEL;
		return OFMMBJAKPIN.DOLocalMove(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void FOOIDLOIMFC(Transform OFMMBJAKPIN, float MKLGCENPBKL = 0.5f, float CONEILLICCH = 0f, float JCECOLIPJCB = 1f)
	{
		CanvasGroup component = OFMMBJAKPIN.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = CONEILLICCH;
		}
		component.DOFade(JCECOLIPJCB, MKLGCENPBKL).SetAutoKill(autoKillOnCompletion: true);
	}

	public static void CLKIHPGACAE(Transform OFMMBJAKPIN, Color FEJNILNCPEL, Color BHPNAHLMIHE, float MKLGCENPBKL)
	{
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		if ((bool)component)
		{
			component.color = FEJNILNCPEL;
			OFMMBJAKPIN.DOKill();
			component.DOColor(BHPNAHLMIHE, MKLGCENPBKL).Play().SetLoops(-1, LoopType.Yoyo);
		}
		Text component2 = OFMMBJAKPIN.GetComponent<Text>();
		if ((bool)component2)
		{
			component2.color = FEJNILNCPEL;
			OFMMBJAKPIN.DOKill();
			component2.DOColor(BHPNAHLMIHE, MKLGCENPBKL).Play().SetLoops(-1, LoopType.Yoyo);
		}
	}

	public static void MIPGLFGKOBK(Transform OFMMBJAKPIN, float IMBDBDFDNLH)
	{
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		if (component != null)
		{
			Color color = component.color;
			component.color = new Color(color.r, color.g, color.b, IMBDBDFDNLH);
		}
		Text component2 = OFMMBJAKPIN.GetComponent<Text>();
		if (component2 != null)
		{
			Color color2 = component2.color;
			component2.color = new Color(color2.r, color2.g, color2.b, IMBDBDFDNLH);
		}
	}

	public static List<Tweener> PDBGDMEOACA(Transform OFMMBJAKPIN, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, bool PMFMEPMDNFD = false, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		List<Tweener> list = new List<Tweener>();
		Image[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Image>(includeInactive: true);
		bool flag = false;
		Image[] array = componentsInChildren;
		foreach (Image image in array)
		{
			Color color = image.color;
			float endValue = BHPNAHLMIHE * color.a;
			if (!PMFMEPMDNFD)
			{
				image.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
			}
			if (flag)
			{
				Tweener item = image.DOFade(endValue, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
				list.Add(item);
			}
			else
			{
				Tweener item2 = image.DOFade(endValue, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
					.OnComplete(CBFDFEGPHDG);
				flag = true;
				list.Add(item2);
			}
		}
		Text[] componentsInChildren2 = OFMMBJAKPIN.GetComponentsInChildren<Text>(includeInactive: true);
		foreach (Text text in componentsInChildren2)
		{
			Color color2 = text.color;
			float endValue2 = BHPNAHLMIHE * color2.a;
			if (!PMFMEPMDNFD)
			{
				text.color = new Color(color2.r, color2.g, color2.b, FEJNILNCPEL);
			}
			if (flag)
			{
				Tweener item3 = text.DOFade(endValue2, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
				list.Add(item3);
			}
			else
			{
				Tweener item4 = text.DOFade(endValue2, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
					.OnComplete(CBFDFEGPHDG);
				flag = true;
				list.Add(item4);
			}
		}
		return list;
	}

	public static void IFCFOBPLNMB(ScrollRect GPOELMKMMCB, float BHPNAHLMIHE, float MKLGCENPBKL, Ease IBCPGDGGKBE = Ease.Linear, TweenCallback CBFDFEGPHDG = null)
	{
		GPOELMKMMCB.DOHorizontalNormalizedPos(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void IPDOJLOHDGI(Transform OFMMBJAKPIN, float IMBDBDFDNLH)
	{
		OFMMBJAKPIN.localRotation = Quaternion.Euler(0f, 0f, 0f);
		OFMMBJAKPIN.DOLocalRotate(new Vector3(0f, 0f, -360f), IMBDBDFDNLH, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(10000, LoopType.Restart)
			.Play();
	}

	public static void MMECPIIIKMD(Material DJJEAPHOLIM, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Color color = DJJEAPHOLIM.color;
		DJJEAPHOLIM.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
		Color endValue = new Color(color.r, color.g, color.b, BHPNAHLMIHE);
		DJJEAPHOLIM.DOColor(endValue, MKLGCENPBKL).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.Play()
			.OnComplete(CBFDFEGPHDG);
	}

	public static void KIGGLBFMIML(Tweener EMGHKJGHGNK, bool PNPKGJGDIMB = false)
	{
		EMGHKJGHGNK.Kill(PNPKGJGDIMB);
	}

	public static Tweener JNJFLBJOGLI(Transform OFMMBJAKPIN, Vector3 BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear, RotateMode GDOKHMHOCKH = RotateMode.FastBeyond360)
	{
		((Tween)null).Kill();
		return OFMMBJAKPIN.DOLocalRotate(BHPNAHLMIHE, MKLGCENPBKL, GDOKHMHOCKH).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void NMJBENFMHEF(RectTransform ODKMBEEDKME, Vector3 HJMPPPDBABL, float LMPKNNDBFFF)
	{
		ODKMBEEDKME.DOScale(HJMPPPDBABL, LMPKNNDBFFF);
	}

	public static Tweener JNJFLBJOGLI(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear, RotateMode GDOKHMHOCKH = RotateMode.FastBeyond360)
	{
		OFMMBJAKPIN.localRotation = Quaternion.Euler(FEJNILNCPEL.x, FEJNILNCPEL.y, FEJNILNCPEL.z);
		((Tween)null).Kill();
		return OFMMBJAKPIN.DOLocalRotateQuaternion(Quaternion.Euler(BHPNAHLMIHE), MKLGCENPBKL).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void HMKPKHLAIDO(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		OFMMBJAKPIN.localScale = FEJNILNCPEL;
		OFMMBJAKPIN.DOScale(BHPNAHLMIHE, MKLGCENPBKL).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void BIFKIOCNCNE(Transform OFMMBJAKPIN, Color FEJNILNCPEL, Color BHPNAHLMIHE, float MKLGCENPBKL, bool FKJLDJEBKDJ = true, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		bool flag = false;
		if ((bool)component)
		{
			if (FKJLDJEBKDJ)
			{
				component.color = FEJNILNCPEL;
			}
			component.DOColor(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
		Text component2 = OFMMBJAKPIN.GetComponent<Text>();
		if ((bool)component2)
		{
			if (FKJLDJEBKDJ)
			{
				component2.color = FEJNILNCPEL;
			}
			if (flag)
			{
				component2.DOColor(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
			}
			else
			{
				component2.DOColor(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
					.OnComplete(CBFDFEGPHDG);
			}
		}
	}

	public static void FBDPGDOINDK(RectTransform ODKMBEEDKME, int OMFJJHKHKNC, float LMPKNNDBFFF)
	{
		ODKMBEEDKME.DOAnchorPos(new Vector2(ODKMBEEDKME.anchoredPosition.x + (float)OMFJJHKHKNC, ODKMBEEDKME.anchoredPosition.y), LMPKNNDBFFF);
	}

	public static void BBJEFPBLAOO(Tween EMGHKJGHGNK)
	{
		EMGHKJGHGNK.Play();
	}

	public static bool KELAGKMBLLE(Tween EMGHKJGHGNK)
	{
		return EMGHKJGHGNK?.IsComplete() ?? true;
	}

	public static void EENIHCDNPDD(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL)
	{
		OFMMBJAKPIN.localPosition = FEJNILNCPEL;
		OFMMBJAKPIN.DOLocalMove(BHPNAHLMIHE, MKLGCENPBKL).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo)
			.Play();
	}

	public static void LACHEAANBMG(Transform OFMMBJAKPIN, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Vector3 endValue = new Vector3(OFMMBJAKPIN.localEulerAngles.x, 360f, OFMMBJAKPIN.localEulerAngles.z);
		OFMMBJAKPIN.DOLocalRotate(endValue, MKLGCENPBKL, RotateMode.FastBeyond360).SetDelay(LDFDKFBCNIF).SetEase(IBCPGDGGKBE)
			.SetLoops(-1, LoopType.Restart)
			.Play();
	}

	public static Tweener IHLDOMCGNIF(Image HOLIGFLIEDK, float ABLMEECPNBD, float AAOAAJLAKPK, float MKLGCENPBKL, int IBCPGDGGKBE = 1, TweenCallback CBFDFEGPHDG = null)
	{
		HOLIGFLIEDK.fillAmount = ABLMEECPNBD;
		return HOLIGFLIEDK.DOFillAmount(AAOAAJLAKPK, MKLGCENPBKL).SetEase((Ease)IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	public static void IJHFEMMGFIJ(RectTransform ODKMBEEDKME, int JCECOLIPJCB, int LMPKNNDBFFF)
	{
		ODKMBEEDKME.transform.DOScaleX(JCECOLIPJCB, LMPKNNDBFFF);
	}

	public UITweenManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void KBPPEJNDPKM(RectTransform OFMMBJAKPIN, float BHPNAHLMIHE, float MKLGCENPBKL, TweenCallback CBFDFEGPHDG = null)
	{
		OFMMBJAKPIN.DOAnchorPosY(BHPNAHLMIHE, MKLGCENPBKL).OnComplete(CBFDFEGPHDG).Play();
	}

	public static void OAIMJGHAAHG(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		OFMMBJAKPIN.position = FEJNILNCPEL;
		OFMMBJAKPIN.DOMove(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static bool JMPMDLNJKKJ(Tween EMGHKJGHGNK)
	{
		return EMGHKJGHGNK?.IsActive() ?? false;
	}

	public static void AFNFMAOJHJO(Transform OFMMBJAKPIN, float BHPNAHLMIHE, float MKLGCENPBKL, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		OFMMBJAKPIN.DOLocalMoveX(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static Tweener MBDOGGDCAPN(Camera NBKOHMKKJII, float LNCKHOIOCCK, float MKLGCENPBKL, Ease IBCPGDGGKBE = Ease.Linear)
	{
		return NBKOHMKKJII.DOFieldOfView(LNCKHOIOCCK, MKLGCENPBKL).SetEase(IBCPGDGGKBE);
	}

	public static void MLGJLOAGLLH(Transform OFMMBJAKPIN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float MKLGCENPBKL)
	{
		OFMMBJAKPIN.localScale = FEJNILNCPEL;
		OFMMBJAKPIN.DOScale(BHPNAHLMIHE, MKLGCENPBKL).SetLoops(10000, LoopType.Yoyo).Play();
	}

	public static void KCNBDJANFDP(Material DJJEAPHOLIM, float IMBDBDFDNLH)
	{
		Color color = DJJEAPHOLIM.color;
		DJJEAPHOLIM.color = new Color(color.r, color.g, color.b, IMBDBDFDNLH);
	}

	public static Tweener CADOJMLANDC(Text GIANBBJADPH, float ABLMEECPNBD, float GMOBBPEAJFL, float MKLGCENPBKL, TweenCallback JJKNCOLEFOO = null)
	{
		KJJOHBDICEN CS_0024_003C_003E8__locals6 = new KJJOHBDICEN();
		CS_0024_003C_003E8__locals6.t = GIANBBJADPH;
		CS_0024_003C_003E8__locals6.timer = ABLMEECPNBD;
		return FLDPHCBCHLC.BKEFJIPAPEF(() => CS_0024_003C_003E8__locals6.timer, (float x) =>
		{
			CS_0024_003C_003E8__locals6.timer = x;
			CS_0024_003C_003E8__locals6.t.text = CS_0024_003C_003E8__locals6.timer.ToString("f0");
		}, GMOBBPEAJFL, MKLGCENPBKL, JJKNCOLEFOO).SetAutoKill(autoKillOnCompletion: true);
	}

	public static void KIGGLBFMIML(Sequence EMGHKJGHGNK, bool PNPKGJGDIMB = false)
	{
		EMGHKJGHGNK.Kill(PNPKGJGDIMB);
	}

	public static void LJMEJMJHGEO(Transform OFMMBJAKPIN, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, float LDFDKFBCNIF, bool PMFMEPMDNFD = false, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Image[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Image>(includeInactive: true);
		bool flag = false;
		Image[] array = componentsInChildren;
		foreach (Image image in array)
		{
			Color color = image.color;
			if (!PMFMEPMDNFD)
			{
				image.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
			}
			if (flag)
			{
				image.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
					.Play();
				continue;
			}
			image.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
				.Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
		Text[] componentsInChildren2 = OFMMBJAKPIN.GetComponentsInChildren<Text>(includeInactive: true);
		foreach (Text text in componentsInChildren2)
		{
			Color color2 = text.color;
			if (!PMFMEPMDNFD)
			{
				text.color = new Color(color2.r, color2.g, color2.b, FEJNILNCPEL);
			}
			if (flag)
			{
				text.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
					.Play();
				continue;
			}
			text.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).SetDelay(LDFDKFBCNIF)
				.Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
	}

	public static void LNMHHKLOJMC(Transform OFMMBJAKPIN, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, bool PMFMEPMDNFD = false, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Image[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Image>(includeInactive: true);
		bool flag = false;
		Image[] array = componentsInChildren;
		foreach (Image image in array)
		{
			Color color = image.color;
			if (!PMFMEPMDNFD)
			{
				image.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
			}
			if (flag)
			{
				image.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
				continue;
			}
			image.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
		Text[] componentsInChildren2 = OFMMBJAKPIN.GetComponentsInChildren<Text>(includeInactive: true);
		foreach (Text text in componentsInChildren2)
		{
			Color color2 = text.color;
			if (!PMFMEPMDNFD)
			{
				text.color = new Color(color2.r, color2.g, color2.b, FEJNILNCPEL);
			}
			if (flag)
			{
				text.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
				continue;
			}
			text.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
				.OnComplete(CBFDFEGPHDG);
			flag = true;
		}
	}

	public static void MDPGCLADFDC(Transform OFMMBJAKPIN, Color FEJNILNCPEL, Color BHPNAHLMIHE, float MKLGCENPBKL, bool FKJLDJEBKDJ = true, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		Image[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Image>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (FKJLDJEBKDJ)
			{
				componentsInChildren[i].color = FEJNILNCPEL;
			}
			componentsInChildren[i].DOColor(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play()
				.OnComplete(CBFDFEGPHDG);
		}
	}

	public static void MCNJLJJLONN(Transform OFMMBJAKPIN)
	{
		OFMMBJAKPIN.DOKill();
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		if ((bool)component)
		{
			component.DOKill(complete: true);
		}
	}

	public static void CMLONGONPBI(Transform OFMMBJAKPIN, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL)
	{
		Image component = OFMMBJAKPIN.GetComponent<Image>();
		OFMMBJAKPIN.DOKill();
		if ((bool)component)
		{
			Color color = component.color;
			component.color = new Color(color.r, color.g, color.b, FEJNILNCPEL);
			component.DOKill(complete: true);
			component.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetLoops(10000, LoopType.Yoyo).Play();
		}
		Text component2 = OFMMBJAKPIN.GetComponent<Text>();
		if ((bool)component2)
		{
			Color color2 = component2.color;
			component2.color = new Color(color2.r, color2.g, color2.b, FEJNILNCPEL);
			component2.DOKill(complete: true);
			component2.DOFade(BHPNAHLMIHE, MKLGCENPBKL).SetLoops(10000, LoopType.Yoyo).Play();
		}
	}

	public static void EFOMLBHKPCH(RectTransform OFMMBJAKPIN, float BHPNAHLMIHE, float MKLGCENPBKL, TweenCallback CBFDFEGPHDG = null, Ease IBCPGDGGKBE = Ease.Linear)
	{
		OFMMBJAKPIN.DOAnchorPosX(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static Tweener AEEENFNOOPF(ScrollRect GPOELMKMMCB, float BHPNAHLMIHE, float MKLGCENPBKL, Ease IBCPGDGGKBE = Ease.Linear, TweenCallback CBFDFEGPHDG = null)
	{
		return GPOELMKMMCB.DOHorizontalNormalizedPos(BHPNAHLMIHE, MKLGCENPBKL).SetEase(IBCPGDGGKBE).OnComplete(CBFDFEGPHDG)
			.Play();
	}

	public static void HKEIKNIJOEB(Transform OFMMBJAKPIN, float IMBDBDFDNLH)
	{
		Image[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Image>(includeInactive: true);
		foreach (Image obj in componentsInChildren)
		{
			Color color = obj.color;
			obj.color = new Color(color.r, color.g, color.b, IMBDBDFDNLH);
		}
		Text[] componentsInChildren2 = OFMMBJAKPIN.GetComponentsInChildren<Text>(includeInactive: true);
		foreach (Text obj2 in componentsInChildren2)
		{
			Color color2 = obj2.color;
			obj2.color = new Color(color2.r, color2.g, color2.b, IMBDBDFDNLH);
		}
	}
}
