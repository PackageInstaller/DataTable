using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using TMPro;
using UnityEngine;

namespace GF2.MNCandyCatch;

public class CandyCatchFoodItem : MonoBehaviour
{
	public bool isPause;

	private SpriteRenderer PBFEMMLALJG;

	private Transform EBIMIKBGLCD;

	private TextMeshPro GJPMBECGBIH;

	private Transform NGJAIBICGIG;

	private Animator ECGHONOLNHH;

	private BoxCollider JNHFBMJEEAF;

	private Vector3 KKMGPCFKKFN = Vector3.zero;

	private AMDIFMNMGLJ JPCDKDEOKMG;

	private float APKPCCICKFJ;

	private bool EJFGINGMPKD;

	private bool CJOFBBEAEMI;

	private AJKNCHEJGEA LHOHBODNCDL;

	public GBGOIONPLEG MKLHIFDIEGK()
	{
		return (GBGOIONPLEG)JPCDKDEOKMG.NLCEOGLCJCH;
	}

	[CompilerGenerated]
	private void EPPEFLLOOBO(object BPHHALPPCME)
	{
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.CNHOFICPCMD(this);
	}

	public void JJOFAIHCBKC()
	{
		LoggerHelper.Info($"获取了道具{(GBGOIONPLEG)JPCDKDEOKMG.PAPJDGEPNMB},参数1:{JPCDKDEOKMG.EFLIKCJBHDH}，参数2:{JPCDKDEOKMG.NLDNAJENIIB}");
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.ALKPHMHCNPG(HHKNBGNFBKK.ItemDisappear, NGJAIBICGIG, FFLBFMHNFIJ: false, GJOMELBPHEB: true);
		switch ((GBGOIONPLEG)JPCDKDEOKMG.PAPJDGEPNMB)
		{
		case GBGOIONPLEG.Point:
		{
			uint cFPDINLKEEA = (EJFGINGMPKD ? (JPCDKDEOKMG.EFLIKCJBHDH * 2) : JPCDKDEOKMG.EFLIKCJBHDH);
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.DABBBDDCCJN(cFPDINLKEEA, EJFGINGMPKD);
			break;
		}
		case GBGOIONPLEG.DoublePoint:
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.CDENMHKCFAN(JPCDKDEOKMG.EFLIKCJBHDH);
			break;
		case GBGOIONPLEG.DoubleDrop:
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.MEGPADEFCNM(JPCDKDEOKMG.EFLIKCJBHDH, JPCDKDEOKMG.NLDNAJENIIB);
			break;
		case GBGOIONPLEG.Magnet:
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.PALCIMPGHGF(JPCDKDEOKMG.EFLIKCJBHDH, JPCDKDEOKMG.NLDNAJENIIB);
			break;
		case GBGOIONPLEG.Hurt:
			if (!MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.IsInvincible)
			{
				MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.DAGDEHJPIOI(JPCDKDEOKMG.EFLIKCJBHDH);
			}
			else
			{
				MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.AICKGNCGOHG();
			}
			break;
		case GBGOIONPLEG.Invincible:
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.PHPLKMBOAKN(JPCDKDEOKMG.EFLIKCJBHDH);
			break;
		}
		NALMLFBHNBK();
	}

	public void NALMLFBHNBK()
	{
		GGEDAFGGFOG(KCILNKKMMAA: true);
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.CNHOFICPCMD(this);
	}

	public void PCLMHAPABJM()
	{
		GGEDAFGGFOG(KCILNKKMMAA: true);
		JNHFBMJEEAF.enabled = false;
		ECGHONOLNHH.SetTrigger("FadeOut");
		LHOHBODNCDL = Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.CNHOFICPCMD(this);
		});
	}

	public void Awake()
	{
		PBFEMMLALJG = transform.Find("Img_Icon")?.GetComponent<SpriteRenderer>();
		EBIMIKBGLCD = transform.Find("GrpDouble")?.GetComponent<Transform>();
		GJPMBECGBIH = transform.Find("GrpDouble/Text_Num")?.GetComponent<TextMeshPro>();
		NGJAIBICGIG = transform.Find("EffectPoint")?.GetComponent<Transform>();
		ECGHONOLNHH = transform.GetComponent<Animator>();
		JNHFBMJEEAF = transform.GetComponent<BoxCollider>();
	}

	public void PKBKGFGNFBL(IADHMLHGDHL DMLAAAJAFLL)
	{
		CJOFBBEAEMI = false;
		EJFGINGMPKD = MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.IsDoublePoint;
		JPCDKDEOKMG = LKPKEOCIFAI.GDCAAHCFBGC.GetDataById(DMLAAAJAFLL.HFECNFHCGGM);
		APKPCCICKFJ = JPCDKDEOKMG.LHGALDHMEGM;
		if (PBFEMMLALJG != null)
		{
			PBFEMMLALJG.sprite = APCFNMEIDEM.IMBNLJAMIFL(JPCDKDEOKMG.KOEOHACHIOF);
		}
		if (EBIMIKBGLCD != null)
		{
			EBIMIKBGLCD.KJKHOEOBEPE(JPCDKDEOKMG.PAPJDGEPNMB == 1 && EJFGINGMPKD);
		}
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
		JNHFBMJEEAF.enabled = true;
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void GGEDAFGGFOG(bool KCILNKKMMAA)
	{
		isPause = KCILNKKMMAA;
	}

	public void GCOIBHGFMOC()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	public void Update()
	{
		if (isPause)
		{
			return;
		}
		if (!CJOFBBEAEMI && JPCDKDEOKMG.PAPJDGEPNMB == 1 && MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.IsMagnetWork && Vector3.Distance(transform.position, MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.AIBHJGACMFL.transform.position) < (float)MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.MagnetWorkRange)
		{
			CJOFBBEAEMI = true;
		}
		if (CJOFBBEAEMI)
		{
			Vector3 vector = Vector3.Normalize(MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.AIBHJGACMFL.transform.position - transform.position);
			KKMGPCFKKFN = vector * APKPCCICKFJ * 2f * Time.deltaTime;
			transform.localPosition += KKMGPCFKKFN;
			return;
		}
		KKMGPCFKKFN = Vector3.down * APKPCCICKFJ * Time.deltaTime;
		transform.localPosition += KKMGPCFKKFN;
		if (transform.localPosition.y < (float)LAKBOGLJOCL.EDDFPJPLBGE)
		{
			PCLMHAPABJM();
		}
	}
}
