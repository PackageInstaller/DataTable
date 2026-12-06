using System;
using UnityEngine;
using UnityEngine.UI;

namespace DarKov.UI;

public class Crosshair : MonoBehaviour
{
	private enum NMAGIBFKHOP
	{
		Normal,
		Weak
	}

	public enum JEMHMOLIMMD
	{
		Normal = 0,
		Red = 8,
		X2 = 9,
		X4 = 10,
		X8 = 11
	}

	[Serializable]
	public struct PointStyle
	{
		[SerializeField]
		public JEMHMOLIMMD type;

		[SerializeField]
		public Sprite sprite;
	}

	public enum NNOBHNDJLOM
	{
		None,
		HG,
		SMG,
		RF,
		AR,
		MG,
		SG,
		BLD
	}

	[Serializable]
	public struct GunStyle
	{
		[SerializeField]
		public NNOBHNDJLOM type;

		[SerializeField]
		public GunCrosshairStyle style;
	}

	public Animator animator;

	public RectTransform notFireTrans;

	public PointStyle[] pointTypes;

	public GunStyle[] gunTypes;

	public GunCrosshairStyle defaultStyle;

	public GunCrosshairStyle scopeStyle;

	public float aimFadeTime = 0.3f;

	public float mobileFireFadeTime = 0.2f;

	public float hitRotateAngle = 3f;

	public CanvasGroup reloadGroup;

	public Image reload;

	public RectTransform forbiddenTrans;

	public RectTransform bulletTrans;

	public CanvasGroup bulletGroup;

	public Text bulletLeft;

	public Image magazineProgress;

	public RectTransform magazineEmptyTrans;

	public RectTransform bagEmptyTrans;

	private int JHACPNCGHOD = -1;

	private GunCrosshairStyle NNAEJIFNBKN;

	private float PLNBBDBPFCI;

	private bool HBMMBFKNOPJ;

	private float DFAKKMOOHIO;

	private float HBMOMAIDNKK;

	private NMAGIBFKHOP EMFPBKIBEIP;

	private bool ELAJAMECBCB;

	private float JADDOBFECLG;

	private float PDOMEMEHHAI;

	private bool JPPBFDBKDCE;

	private int LPMGHIJFILL;

	private float GLJJMNDOCAG;

	private float BKKJIDGGNML;

	private float MKLFGLJKHDP;

	private bool PEAEEKNKDHB;

	private bool LDDFEHAPKMD;

	private CanvasGroup HCFPADLKJAO;

	private float LPLBLPBIBMC;

	private float AEMCBDFLEIN = 1f;

	private float FPFIBOAMMHI = 1f;

	private float OPPGLONBAPB;

	private float EGNFPFEFLBG
	{
		get
		{
			if (!HBMMBFKNOPJ || !(NNAEJIFNBKN != null))
			{
				return defaultStyle.bulletAngleOffset;
			}
			return NNAEJIFNBKN.bulletAngleOffset;
		}
	}

	private float HNBAGKBNHBF
	{
		get
		{
			if (!HBMMBFKNOPJ || !(NNAEJIFNBKN != null))
			{
				return defaultStyle.bulletRadiusRate;
			}
			return NNAEJIFNBKN.bulletRadiusRate;
		}
	}

	private float GFAALNDNMEE
	{
		get
		{
			if (!HBMMBFKNOPJ || !(NNAEJIFNBKN != null))
			{
				return defaultStyle.bulletExtraRadius;
			}
			return NNAEJIFNBKN.bulletExtraRadius;
		}
	}

	private void OGNMGNFCCMG(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			switch (EMFPBKIBEIP)
			{
			case NMAGIBFKHOP.Normal:
				NNAEJIFNBKN?.normalHitGroup?.gameObject.SetActive(value: true);
				break;
			case NMAGIBFKHOP.Weak:
				NNAEJIFNBKN?.weakHitGroup?.gameObject.SetActive(value: true);
				break;
			}
		}
		else
		{
			NNAEJIFNBKN?.normalHitGroup?.gameObject.SetActive(value: false);
			NNAEJIFNBKN?.weakHitGroup?.gameObject.SetActive(value: false);
		}
	}

	public void NLNPBHPJNEH(uint DHGMFPJDFNG, uint MKLGCENPBKL)
	{
		JADDOBFECLG = DHGMFPJDFNG;
		PDOMEMEHHAI = (float)MKLGCENPBKL / 1000f;
	}

	private void BPFHGPDFDKJ()
	{
		if (!(bulletTrans == null))
		{
			float num = PLNBBDBPFCI * HNBAGKBNHBF - 10f + GFAALNDNMEE;
			float f = (EGNFPFEFLBG + MKLFGLJKHDP) * ((float)Math.PI / 180f);
			bulletTrans.anchoredPosition = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num;
		}
	}

	public void HCCCGKJEDEJ(bool COLNMPIDDFI)
	{
		bool eLAJAMECBCB = ELAJAMECBCB;
		ELAJAMECBCB = COLNMPIDDFI;
		if (ELAJAMECBCB)
		{
			if (PEAEEKNKDHB)
			{
				notFireTrans.gameObject.SetActive(value: false);
			}
			reloadGroup.gameObject.SetActive(value: true);
			GunCrosshairStyle gunCrosshairStyle = defaultStyle;
			if ((object)gunCrosshairStyle != null)
			{
				gunCrosshairStyle.hipFireGroup.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			GunCrosshairStyle nNAEJIFNBKN = NNAEJIFNBKN;
			if ((object)nNAEJIFNBKN != null)
			{
				nNAEJIFNBKN.adsFireGroup.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			bulletTrans.gameObject.SetActive(value: false);
			OGNMGNFCCMG(ECACABAAFDJ: false);
			return;
		}
		if (PEAEEKNKDHB)
		{
			notFireTrans.gameObject.SetActive(value: true);
		}
		reloadGroup.gameObject.SetActive(value: false);
		GunCrosshairStyle gunCrosshairStyle2 = defaultStyle;
		if ((object)gunCrosshairStyle2 != null)
		{
			gunCrosshairStyle2.hipFireGroup.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		GunCrosshairStyle nNAEJIFNBKN2 = NNAEJIFNBKN;
		if ((object)nNAEJIFNBKN2 != null)
		{
			nNAEJIFNBKN2.adsFireGroup.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (eLAJAMECBCB && HBMMBFKNOPJ)
		{
			NNAEJIFNBKN?.FLMHGBNFKHB(JGKHNFNFFLD: true);
		}
		bulletTrans.gameObject.SetActive(value: true);
		OGNMGNFCCMG(ECACABAAFDJ: true);
	}

	private void ABBAONILBMC()
	{
		if (gunTypes != null)
		{
			GunStyle[] array = gunTypes;
			for (int i = 0; i < array.Length; i++)
			{
				GunStyle gunStyle = array[i];
				if (gunStyle.style != null)
				{
					gunStyle.style.gameObject.SetActive(value: false);
				}
			}
		}
		if (scopeStyle != null)
		{
			scopeStyle.gameObject.SetActive(value: false);
		}
	}

	public void HBOLBGDLFIM(bool NLJNAIIPKDK)
	{
		if (PEAEEKNKDHB)
		{
			LDDFEHAPKMD = NLJNAIIPKDK;
		}
	}

	public void BDECDKOIEJO(uint DEMPCKPCKPG)
	{
		animator?.SetTrigger("FadeIn");
	}

	public void FPPMBFIHCFF()
	{
		JPPBFDBKDCE = true;
		BKKJIDGGNML = PDOMEMEHHAI;
		LPMGHIJFILL = UnityEngine.Random.Range(0, 2);
		if (LPMGHIJFILL == 0)
		{
			LPMGHIJFILL = -1;
		}
		GLJJMNDOCAG = UnityEngine.Random.Range(0.4f, 1f);
	}

	public void FCIHMKJGOLL(float CJKIMHCCNEJ)
	{
		reload.fillAmount = 1f - CJKIMHCCNEJ;
	}

	public void NLINLEJALCP(int CANCDAMJPBC)
	{
		if (JHACPNCGHOD == CANCDAMJPBC)
		{
			return;
		}
		JHACPNCGHOD = CANCDAMJPBC;
		int num = CANCDAMJPBC & 0xFF;
		int num2 = CANCDAMJPBC >> 8;
		ABBAONILBMC();
		if (num2 > 9)
		{
			NNAEJIFNBKN = scopeStyle;
			NNAEJIFNBKN.AHBDKIMJKEP((JEMHMOLIMMD)num2, null);
		}
		else
		{
			GunCrosshairStyle gunCrosshairStyle = null;
			GunCrosshairStyle gunCrosshairStyle2 = null;
			GunStyle[] array = gunTypes;
			for (int i = 0; i < array.Length; i++)
			{
				GunStyle gunStyle = array[i];
				if (gunStyle.type == (NNOBHNDJLOM)num)
				{
					gunCrosshairStyle = gunStyle.style;
				}
				if (gunStyle.type == NNOBHNDJLOM.AR)
				{
					gunCrosshairStyle2 = gunStyle.style;
				}
			}
			NNAEJIFNBKN = ((gunCrosshairStyle != null) ? gunCrosshairStyle : gunCrosshairStyle2);
			if (pointTypes != null)
			{
				Sprite sprite = pointTypes[0].sprite;
				if (num2 != 0)
				{
					PointStyle[] array2 = pointTypes;
					for (int i = 0; i < array2.Length; i++)
					{
						PointStyle pointStyle = array2[i];
						if (pointStyle.type == (JEMHMOLIMMD)num2)
						{
							sprite = pointStyle.sprite;
							break;
						}
					}
				}
				NNAEJIFNBKN.AHBDKIMJKEP((JEMHMOLIMMD)num2, sprite);
			}
		}
		BOEAEFAANFK();
	}

	public void OCNJHFNPKGA(bool DFOHHLDOJHC, bool LHONLGLADFD)
	{
		if (ELAJAMECBCB)
		{
			return;
		}
		HBMOMAIDNKK = (float)NOPECNBKLGJ.IMEHFOJFKKB.BIEHFECEGKA / 1000f;
		string text = null;
		if (DFOHHLDOJHC)
		{
			EMFPBKIBEIP = NMAGIBFKHOP.Weak;
			if (LHONLGLADFD)
			{
				NNAEJIFNBKN?.weakHitGroup?.GPAHFGCPCKK(Color.white);
			}
			else
			{
				NNAEJIFNBKN?.weakHitGroup?.GPAHFGCPCKK(new Color(1f, 1f, 1f, 0.6f));
			}
			text = "Weak";
		}
		else
		{
			EMFPBKIBEIP = NMAGIBFKHOP.Normal;
			if (LHONLGLADFD)
			{
				NNAEJIFNBKN?.normalHitGroup?.GPAHFGCPCKK(Color.white);
			}
			else
			{
				NNAEJIFNBKN?.normalHitGroup?.GPAHFGCPCKK(new Color(1f, 1f, 1f, 0.6f));
			}
			text = "Hit";
		}
		OGNMGNFCCMG(ECACABAAFDJ: true);
		NNAEJIFNBKN?.animator?.SetTrigger(text);
	}

	public void OACLGNMPGPJ(bool JGKHNFNFFLD)
	{
		HBMMBFKNOPJ = JGKHNFNFFLD;
		DFAKKMOOHIO = aimFadeTime;
		NNAEJIFNBKN?.FLMHGBNFKHB(HBMMBFKNOPJ);
	}

	public void MPPPPONADCC(float KKLLNAOJDIL)
	{
		PLNBBDBPFCI = KKLLNAOJDIL;
		defaultStyle?.hipFireGroup?.CAKBEDDDAKG(PLNBBDBPFCI);
		NNAEJIFNBKN?.adsFireGroup?.CAKBEDDDAKG(PLNBBDBPFCI);
		BPFHGPDFDKJ();
	}

	public void BCFJKBHDIBM(int INBEPFFJIJG, int EBOEPCHPNGF, int KJINGCOFNIN)
	{
		magazineProgress.fillAmount = 1f * (float)INBEPFFJIJG / (float)EBOEPCHPNGF;
		if (INBEPFFJIJG == 0)
		{
			if (KJINGCOFNIN == 0)
			{
				bulletLeft.text = "";
				magazineEmptyTrans?.gameObject.SetActive(value: true);
				bagEmptyTrans?.gameObject.SetActive(value: true);
			}
			else
			{
				bulletLeft.text = $"<color=#eb3a3a>{INBEPFFJIJG}</color>";
				magazineEmptyTrans?.gameObject.SetActive(value: false);
				bagEmptyTrans?.gameObject.SetActive(value: false);
			}
		}
		else
		{
			bulletLeft.text = $"{INBEPFFJIJG}";
			magazineEmptyTrans?.gameObject.SetActive(value: false);
			bagEmptyTrans?.gameObject.SetActive(value: false);
		}
	}

	private void Start()
	{
		PEAEEKNKDHB = LBKIEKEGODH.KAKGOBDGHCI();
		if (notFireTrans != null)
		{
			if (PEAEEKNKDHB)
			{
				HCFPADLKJAO = notFireTrans.GetComponent<CanvasGroup>();
				if (HCFPADLKJAO == null)
				{
					HCFPADLKJAO = notFireTrans.gameObject.AddComponent<CanvasGroup>();
				}
				LPLBLPBIBMC = 0f;
				HCFPADLKJAO.alpha = LPLBLPBIBMC;
				notFireTrans.gameObject.SetActive(value: true);
			}
			else
			{
				notFireTrans.gameObject.SetActive(value: false);
			}
		}
		if (bulletGroup == null && bulletTrans != null)
		{
			bulletGroup = bulletTrans.GetComponent<CanvasGroup>();
			if (bulletGroup == null)
			{
				bulletGroup = bulletTrans.gameObject.AddComponent<CanvasGroup>();
			}
		}
	}

	public void GJCLGOGBEKO(bool DAKEKLNPJBF)
	{
		forbiddenTrans?.gameObject.SetActive(DAKEKLNPJBF);
	}

	private void Update()
	{
		if (DFAKKMOOHIO > 0f)
		{
			DFAKKMOOHIO -= Time.deltaTime;
			if (DFAKKMOOHIO < 0f)
			{
				DFAKKMOOHIO = 0f;
			}
			float num = 1f - DFAKKMOOHIO / aimFadeTime;
			float time = (HBMMBFKNOPJ ? (1f - num) : num);
			FPFIBOAMMHI = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.AimFadeCurve.Evaluate(time);
			float time2 = (HBMMBFKNOPJ ? num : (1f - num));
			OPPGLONBAPB = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.AimFadeCurve.Evaluate(time2);
			GAOBGOIKLEI();
		}
		if (PEAEEKNKDHB)
		{
			float target = (LDDFEHAPKMD ? 1f : 0f);
			float target2 = (LDDFEHAPKMD ? 0f : 1f);
			float maxDelta = ((mobileFireFadeTime > 0f) ? (Time.deltaTime / mobileFireFadeTime) : 1f);
			LPLBLPBIBMC = Mathf.MoveTowards(LPLBLPBIBMC, target, maxDelta);
			AEMCBDFLEIN = Mathf.MoveTowards(AEMCBDFLEIN, target2, maxDelta);
			if (HCFPADLKJAO != null)
			{
				HCFPADLKJAO.alpha = LPLBLPBIBMC;
			}
			GAOBGOIKLEI();
		}
		if (HBMOMAIDNKK > 0f)
		{
			HBMOMAIDNKK -= Time.deltaTime;
			if (HBMOMAIDNKK < 0f)
			{
				HBMOMAIDNKK = 0f;
			}
			float time3 = 1f - HBMOMAIDNKK * 1000f / (float)NOPECNBKLGJ.IMEHFOJFKKB.BIEHFECEGKA;
			NNAEJIFNBKN?.NLIKENCFJJG(PLNBBDBPFCI + Mathf.LerpUnclamped(NOPECNBKLGJ.IMEHFOJFKKB.LLAFGILCLOO.x, NOPECNBKLGJ.IMEHFOJFKKB.LLAFGILCLOO.y, NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HitRadiusFadeCurve.Evaluate(time3)));
			float dHGMFPJDFNG = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HitRotationFadeCurve.Evaluate(time3) * hitRotateAngle;
			NNAEJIFNBKN?.DBCIPOPADJI(dHGMFPJDFNG);
		}
		if (JPPBFDBKDCE)
		{
			BKKJIDGGNML -= Time.deltaTime;
			if (BKKJIDGGNML <= 0f)
			{
				BKKJIDGGNML = 0f;
				JPPBFDBKDCE = false;
			}
			MKLFGLJKHDP = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.ShakeCurve.Evaluate(1f - BKKJIDGGNML / PDOMEMEHHAI) * JADDOBFECLG * GLJJMNDOCAG * (float)LPMGHIJFILL;
			defaultStyle?.GPAOMCHKMHC(MKLFGLJKHDP);
			NNAEJIFNBKN?.MBGPAJPLDEE(MKLFGLJKHDP);
			BPFHGPDFDKJ();
		}
		else
		{
			MKLFGLJKHDP = 0f;
		}
	}

	private void GAOBGOIKLEI()
	{
		defaultStyle?.IECBBCIDMLE(FPFIBOAMMHI * AEMCBDFLEIN);
		NNAEJIFNBKN?.PNHGFDAPPNC(OPPGLONBAPB * AEMCBDFLEIN);
		if (bulletGroup != null)
		{
			bulletGroup.alpha = AEMCBDFLEIN;
		}
	}

	private void BOEAEFAANFK()
	{
		NNAEJIFNBKN?.gameObject.SetActive(value: true);
		NNAEJIFNBKN?.MBGPAJPLDEE(MKLFGLJKHDP);
		if (Application.isPlaying && HBMMBFKNOPJ && !ELAJAMECBCB)
		{
			NNAEJIFNBKN?.FLMHGBNFKHB(JGKHNFNFFLD: true);
		}
		GAOBGOIKLEI();
	}
}
