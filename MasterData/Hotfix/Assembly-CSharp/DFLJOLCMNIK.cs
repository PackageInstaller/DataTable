using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFLJOLCMNIK
{
	public enum CPKPGJEFLLP
	{
		Normal,
		WeeklyPoints
	}

	public GameObject LLJMDMEOLKJ;

	private Text GABFFHMAILG;

	private EEGLHOPCEOB DPNOOAKNGAM;

	public Animator OKFLJFIDGIM;

	private LayoutElement DKINNJOBJOG;

	private LayoutGroup FPLBACLAKNF;

	private Transform EANLGNOHIBE;

	private string FMOEECAKCFB;

	private int JBLLILBLLIJ;

	private bool DHKPNMOHNGL;

	public bool MBIOBHIEBGK;

	public string CMFNIEPKBMG;

	public CPKPGJEFLLP LMBBACCACKF;

	private bool FDAEGJJEHCD;

	public bool KELAGKMBLLE => DHKPNMOHNGL;

	private void PIKMKPELACD()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object BPHHALPPCME) =>
		{
			DHKPNMOHNGL = false;
			if (LLJMDMEOLKJ != null && OKFLJFIDGIM != null)
			{
				OKFLJFIDGIM.SetInteger("Switch", 3);
			}
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6666666f, GCCHKIAPGFC);
		});
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
		LLJMDMEOLKJ = null;
		LMBBACCACKF = CPKPGJEFLLP.Normal;
	}

	public void DAICJNFOHJJ(CPKNBNPMLNJ LPFHIDOKDBM, bool EECHJBEKAJE = false)
	{
		if (!(GABFFHMAILG == null))
		{
			EEGLHOPCEOB dataById = LKPKEOCIFAI.FLAABKOHOHH.GetDataById(LPFHIDOKDBM.IJNFOGCCCBH);
			if (!string.IsNullOrEmpty(CMFNIEPKBMG) && LPFHIDOKDBM.LGBNACMBEJD != CMFNIEPKBMG)
			{
				FMOEECAKCFB = string.Empty;
				NDDLALEAHDA(CMFNIEPKBMG);
			}
			CMFNIEPKBMG = LPFHIDOKDBM.LGBNACMBEJD;
			if (EECHJBEKAJE)
			{
				JBLLILBLLIJ = 0;
			}
			if (!string.IsNullOrEmpty(FMOEECAKCFB) && JBLLILBLLIJ > 0)
			{
				GABFFHMAILG.text = CMFNIEPKBMG.Replace(FMOEECAKCFB, $"/{JBLLILBLLIJ}");
			}
			else
			{
				GABFFHMAILG.text = CMFNIEPKBMG;
			}
			if (dataById.BIDPNOPFPGL != 2)
			{
				LLJMDMEOLKJ.SetActive(LPFHIDOKDBM.JJEIJPAPPME == IBNMKMMAJFP.DAMNAHFEPDJ.MMBMHHPCDJJ.EventOpen);
			}
		}
	}

	[CompilerGenerated]
	private void ILBJOOGKOEP(object BPHHALPPCME)
	{
		PIKMKPELACD();
	}

	private void GCCHKIAPGFC(object DGFEBFLBECB)
	{
		if (LLJMDMEOLKJ != null && EANLGNOHIBE != null)
		{
			EANLGNOHIBE.gameObject.SetActive(value: false);
			FPLBACLAKNF.enabled = false;
			DKINNJOBJOG.minHeight = LHNGKALMHLN.LMMECNLGAOD(LLJMDMEOLKJ.GetComponent<RectTransform>());
			DKINNJOBJOG.DOMinSize(new Vector2(0f, 0f), 0.3f);
		}
	}

	private void MPKADOCJKHE()
	{
		LLJMDMEOLKJ.SetActive(value: false);
	}

	public bool IBOBOFAHPJK()
	{
		return LMBBACCACKF == CPKPGJEFLLP.WeeklyPoints;
	}

	private void NDDLALEAHDA(string LJBNPCINILA)
	{
		string[] array = LJBNPCINILA.Split(FOLNGIKNDAM.CKOIMEADDLI);
		FMOEECAKCFB = "/" + array[array.Length - 1];
	}

	public void GONMDIAFIKN()
	{
		FDAEGJJEHCD = false;
	}

	private void LPGHBBNLIFA(bool BLFLDCCDJPK = true)
	{
		LuaBindingNew component = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
		GABFFHMAILG = component.GMBACJEEACH<Text>("mStageStepDesc");
		EANLGNOHIBE = component.GMBACJEEACH<Transform>("mRoot");
		EANLGNOHIBE.gameObject.SetActive(value: true);
		OKFLJFIDGIM = LLJMDMEOLKJ.GetComponent<Animator>();
		DKINNJOBJOG = LLJMDMEOLKJ.GetComponent<LayoutElement>();
		FPLBACLAKNF = LLJMDMEOLKJ.GetComponent<LayoutGroup>();
		if (BLFLDCCDJPK)
		{
			OKFLJFIDGIM.SetInteger("Switch", 2);
		}
	}

	[CompilerGenerated]
	private void OAJBDJOGJHJ(object BPHHALPPCME)
	{
		DHKPNMOHNGL = false;
		if (LLJMDMEOLKJ != null && OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.SetInteger("Switch", 3);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6666666f, GCCHKIAPGFC);
	}

	public void OOBMAFNFHCM()
	{
		if (DHKPNMOHNGL)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				PIKMKPELACD();
			});
		}
	}

	public void DAICJNFOHJJ(JAGNALFBOEH LPFHIDOKDBM, bool EECHJBEKAJE = false)
	{
		MBIOBHIEBGK = (EECHJBEKAJE ? LPFHIDOKDBM.NJDIDGHHPBM : MBIOBHIEBGK);
		if (GABFFHMAILG == null || MBIOBHIEBGK || FDAEGJJEHCD)
		{
			return;
		}
		if (LPFHIDOKDBM.JJEIJPAPPME == IBNMKMMAJFP.DAMNAHFEPDJ.MMBMHHPCDJJ.EventClose)
		{
			LLJMDMEOLKJ.SetActive(value: false);
			LPFHIDOKDBM.NJDIDGHHPBM = true;
			MBIOBHIEBGK = true;
			return;
		}
		EEGLHOPCEOB dataById = LKPKEOCIFAI.FLAABKOHOHH.GetDataById(LPFHIDOKDBM.IJNFOGCCCBH);
		if (!string.IsNullOrEmpty(CMFNIEPKBMG) && LPFHIDOKDBM.LGBNACMBEJD != CMFNIEPKBMG)
		{
			FMOEECAKCFB = string.Empty;
			NDDLALEAHDA(CMFNIEPKBMG);
		}
		CMFNIEPKBMG = LPFHIDOKDBM.LGBNACMBEJD;
		if (EECHJBEKAJE)
		{
			JBLLILBLLIJ = 0;
		}
		if (!string.IsNullOrEmpty(FMOEECAKCFB) && JBLLILBLLIJ > 0)
		{
			GABFFHMAILG.text = CMFNIEPKBMG.Replace(FMOEECAKCFB, $"/{JBLLILBLLIJ}");
		}
		else
		{
			GABFFHMAILG.text = CMFNIEPKBMG;
		}
		if (dataById.BIDPNOPFPGL != 2)
		{
			LLJMDMEOLKJ.SetActive(LPFHIDOKDBM.JJEIJPAPPME == IBNMKMMAJFP.DAMNAHFEPDJ.MMBMHHPCDJJ.EventOpen);
			if (LPFHIDOKDBM.JJEIJPAPPME == IBNMKMMAJFP.DAMNAHFEPDJ.MMBMHHPCDJJ.EventOpen)
			{
				EANLGNOHIBE.gameObject.SetActive(value: true);
				FPLBACLAKNF.enabled = true;
			}
		}
	}

	public void DAICJNFOHJJ(EGKBNGKGBDA NBMJLJKCNKL)
	{
		if (GABFFHMAILG == null)
		{
			return;
		}
		string[] array = CMFNIEPKBMG.Split(FOLNGIKNDAM.CKOIMEADDLI);
		if (array.Length > 1)
		{
			if (string.IsNullOrEmpty(FMOEECAKCFB))
			{
				FMOEECAKCFB = "/" + array[array.Length - 1];
			}
			if (JBLLILBLLIJ == 0 && int.TryParse(array[array.Length - 1], out var result))
			{
				JBLLILBLLIJ = result;
			}
			switch (NBMJLJKCNKL.BDECDKOIEJO)
			{
			case IICEDEAPOKO.Add:
				JBLLILBLLIJ += NBMJLJKCNKL.DNKINNAGKKE;
				break;
			case IICEDEAPOKO.Sub:
				JBLLILBLLIJ -= NBMJLJKCNKL.DNKINNAGKKE;
				break;
			case IICEDEAPOKO.Replace:
				JBLLILBLLIJ = NBMJLJKCNKL.DNKINNAGKKE;
				break;
			}
			GABFFHMAILG.text = CMFNIEPKBMG.Replace(FMOEECAKCFB, $"/{JBLLILBLLIJ}");
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC("替换失败 原文：" + GABFFHMAILG.text);
		}
	}

	public DFLJOLCMNIK(GameObject PJIBLJBPEAO, uint CDOCBGKIHDE, CPKPGJEFLLP PAPJDGEPNMB = CPKPGJEFLLP.Normal, bool BLFLDCCDJPK = true)
	{
		LLJMDMEOLKJ = PJIBLJBPEAO;
		DPNOOAKNGAM = LKPKEOCIFAI.FLAABKOHOHH.GetDataById(CDOCBGKIHDE);
		LMBBACCACKF = PAPJDGEPNMB;
		LPGHBBNLIFA(BLFLDCCDJPK);
	}

	public void EDCPAHMMPKP()
	{
		if (IBOBOFAHPJK() && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH cEGMFEDDFFH)
		{
			float num = 0f;
			if (cEGMFEDDFFH.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
			{
				num = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG().JJIDAMGCEDH();
			}
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
			{
				num += (float)Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
			}
			GABFFHMAILG.text = string.Format(CMFNIEPKBMG, num);
		}
	}

	public void BJACJPNJDLN(bool PHPBDKPAJNO)
	{
		GABFFHMAILG.text += HOMJKCMHFCE.OEFJKLGKDEC(6017);
		if (ColorUtility.TryParseHtmlString("#BDC0C2", out var color))
		{
			GABFFHMAILG.color = color;
		}
		if (PHPBDKPAJNO)
		{
			GCCHKIAPGFC(null);
		}
		else if (!LLJMDMEOLKJ.activeInHierarchy)
		{
			DHKPNMOHNGL = true;
		}
		else
		{
			PIKMKPELACD();
		}
		FDAEGJJEHCD = true;
	}
}
