using System.Collections.Generic;
using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHCLGBHAOKD
{
	public enum FGLIHDGMDIN
	{
		Current,
		PreCalculate,
		Hit
	}

	private RectTransform ELKHNBAJJNJ;

	private RectTransform FLCHGCCGHFL;

	private Character IEELGIJIDAL;

	private Vector3 MKEMAJFGGCH;

	private Material FJJBIOAPCNE;

	private Material DNBLENEOADI;

	private Material INJGJPFBBCC;

	private List<MILOOLGACKD> DNGGHEFGKHK = new List<MILOOLGACKD>();

	private List<BDMKHNIOJIE> AIODDFMCMFP = new List<BDMKHNIOJIE>();

	private List<BDMKHNIOJIE> EPBKKELNHHL = new List<BDMKHNIOJIE>();

	private float IMGBHEBKBKH = 1f;

	private float OMHOLCDBOKE;

	private float AFOOCPLODMG;

	private float LELNBKEFKPK;

	private float CCLGPFLACIM;

	private int JDKGKKNDGBH;

	private int IKGHBCAJMNJ = Shader.PropertyToID("_CurrentHP");

	private int EOEBICBAEIH = Shader.PropertyToID("_HitHP");

	private static readonly string GPHPGLDLAPK = "_DISPLAYMODE_CURRENT_HP";

	private static readonly string NIHKNGDHGEN = "_DISPLAYMODE_PRE_CAL_HP";

	private static readonly string IJDCIAPAIOB = "_DISPLAYMODE_HIT_HP";

	private FGLIHDGMDIN PLPFGGFIPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild NCNEGDELIEC;

	private RectTransform NGJJFAAJFAD;

	private RectTransform HHDONOGCEHC;

	private RectTransform HBKHCMHJCBD;

	private Image LICDBIOHFAP;

	private RectTransform FMDAHDKPMJP;

	private RectTransform FOLAKMFALEK;

	private RawImage IFCIPBBLHIL;

	private RawImage NKFDAJHELJP;

	private Animator KNLOEPNJDIK;

	public FGLIHDGMDIN KDLDBAJBLGI
	{
		get
		{
			return PLPFGGFIPPJ;
		}
		set
		{
			PLPFGGFIPPJ = value;
			GDHOAHIIIMP(value);
		}
	}

	private void ENDKBMDBOHK()
	{
		LELNBKEFKPK = (float)IEELGIJIDAL.shield / (float)IEELGIJIDAL.maxShield;
		if (!Mathf.Approximately(CCLGPFLACIM, LELNBKEFKPK))
		{
			CCLGPFLACIM = LELNBKEFKPK;
			LICDBIOHFAP.fillAmount = CCLGPFLACIM;
			if (IEELGIJIDAL.shield <= 0 && JDKGKKNDGBH > 0)
			{
				KNLOEPNJDIK.SetTrigger("Broken");
			}
			JDKGKKNDGBH = IEELGIJIDAL.shield;
		}
	}

	private void ECJMJIEGIDB()
	{
		float oMHOLCDBOKE = (float)IEELGIJIDAL.hp / (float)IEELGIJIDAL.maxHp;
		OMHOLCDBOKE = oMHOLCDBOKE;
		AFOOCPLODMG = OMHOLCDBOKE;
		KDLDBAJBLGI = FGLIHDGMDIN.Current;
		INJGJPFBBCC.SetFloat(IKGHBCAJMNJ, OMHOLCDBOKE);
	}

	private void AKMCPFKPPBE()
	{
		float lELNBKEFKPK = (float)IEELGIJIDAL.shield / (float)IEELGIJIDAL.maxShield;
		LELNBKEFKPK = lELNBKEFKPK;
		CCLGPFLACIM = LELNBKEFKPK;
		LICDBIOHFAP.fillAmount = CCLGPFLACIM;
		JDKGKKNDGBH = IEELGIJIDAL.shield;
	}

	public void AMLNMHGGPGJ(MILOOLGACKD HCPOADIFHII)
	{
		if (!string.IsNullOrEmpty(HCPOADIFHII.EAPDALGAFOH.KOEOHACHIOF) && !DNGGHEFGKHK.Contains(HCPOADIFHII))
		{
			DNGGHEFGKHK.Add(HCPOADIFHII);
			LMFDCLKMEMM();
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NCNEGDELIEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuff");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		HHDONOGCEHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHPBar");
		HBKHCMHJCBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShieldBar");
		LICDBIOHFAP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ShieldBar");
		FMDAHDKPMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerHPBar");
		FOLAKMFALEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyHPBar");
		IFCIPBBLHIL = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mRawImg_PlayeHPBar");
		NKFDAJHELJP = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mRawImg_EnemyHPBar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void LMFDCLKMEMM()
	{
		EPBKKELNHHL.ForEach((BDMKHNIOJIE item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		AIODDFMCMFP.Clear();
		for (int num = 0; num < DNGGHEFGKHK.Count; num++)
		{
			BDMKHNIOJIE bDMKHNIOJIE;
			if (num < EPBKKELNHHL.Count)
			{
				bDMKHNIOJIE = EPBKKELNHHL.get_Item(num);
			}
			else
			{
				bDMKHNIOJIE = new BDMKHNIOJIE(NCNEGDELIEC.GHHMGPGKEBD());
				EPBKKELNHHL.Add(bDMKHNIOJIE);
			}
			bDMKHNIOJIE.NEKNJFDNGGJ(DNGGHEFGKHK.get_Item(num));
			bDMKHNIOJIE.AGHHMENBCAK(IDJOLHPECMD: true);
			AIODDFMCMFP.Add(bDMKHNIOJIE);
		}
	}

	private void GDHOAHIIIMP(FGLIHDGMDIN GDOKHMHOCKH)
	{
		switch (GDOKHMHOCKH)
		{
		default:
			INJGJPFBBCC.EnableKeyword(GPHPGLDLAPK);
			INJGJPFBBCC.DisableKeyword(NIHKNGDHGEN);
			INJGJPFBBCC.DisableKeyword(IJDCIAPAIOB);
			break;
		case FGLIHDGMDIN.PreCalculate:
			INJGJPFBBCC.EnableKeyword(NIHKNGDHGEN);
			INJGJPFBBCC.DisableKeyword(GPHPGLDLAPK);
			INJGJPFBBCC.DisableKeyword(IJDCIAPAIOB);
			break;
		case FGLIHDGMDIN.Hit:
			INJGJPFBBCC.EnableKeyword(IJDCIAPAIOB);
			INJGJPFBBCC.DisableKeyword(NIHKNGDHGEN);
			INJGJPFBBCC.DisableKeyword(GPHPGLDLAPK);
			break;
		}
	}

	public void KFPGBENBMNM(Character IEELGIJIDAL)
	{
		this.IEELGIJIDAL = IEELGIJIDAL;
		AGHHMENBCAK(IDJOLHPECMD: false);
		HBKHCMHJCBD.KJKHOEOBEPE(IEELGIJIDAL.maxShield > 0);
		FMDAHDKPMJP.KJKHOEOBEPE(IEELGIJIDAL.characterType == NCKABGIEEJD.Player);
		FOLAKMFALEK.KJKHOEOBEPE(IEELGIJIDAL.characterType == NCKABGIEEJD.Enemy);
		if (IEELGIJIDAL.characterType == NCKABGIEEJD.Player)
		{
			IIOABMACGMK.transform.localScale = Vector3.one;
			if (FJJBIOAPCNE == null)
			{
				Material material = new Material(IFCIPBBLHIL.material);
				IFCIPBBLHIL.material = material;
				FJJBIOAPCNE = material;
				INJGJPFBBCC = FJJBIOAPCNE;
			}
		}
		else if (IEELGIJIDAL.characterType == NCKABGIEEJD.Enemy)
		{
			IIOABMACGMK.transform.localScale = Vector3.one * 0.6f;
			if (DNBLENEOADI == null)
			{
				Material material2 = new Material(NKFDAJHELJP.material);
				NKFDAJHELJP.material = material2;
				DNBLENEOADI = material2;
				INJGJPFBBCC = DNBLENEOADI;
			}
			MKEMAJFGGCH = Vector3.zero;
		}
		ECJMJIEGIDB();
		AKMCPFKPPBE();
	}

	public void Update()
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		if (IEELGIJIDAL.characterType == NCKABGIEEJD.Enemy && IEELGIJIDAL.hp == IEELGIJIDAL.maxHp && IEELGIJIDAL.shield == IEELGIJIDAL.maxShield)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		foreach (BDMKHNIOJIE item in AIODDFMCMFP)
		{
			item.Update();
		}
		if (IEELGIJIDAL.characterType == NCKABGIEEJD.Enemy)
		{
			Camera camera = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera;
			Camera cam = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
			Vector3 zero = Vector3.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: (!(IEELGIJIDAL.bindInfo != null) || !(IEELGIJIDAL.bindInfo.hpBarRoot != null)) ? camera.WorldToScreenPoint(IEELGIJIDAL.transform.position + MKEMAJFGGCH) : camera.WorldToScreenPoint(IEELGIJIDAL.bindInfo.hpBarRoot.position + MKEMAJFGGCH), rect: ELKHNBAJJNJ, cam: cam, localPoint: out var localPoint);
			FLCHGCCGHFL.anchoredPosition = localPoint;
		}
		LOMDACBFABI();
		ENDKBMDBOHK();
	}

	private void LOMDACBFABI()
	{
		OMHOLCDBOKE = (float)IEELGIJIDAL.hp / (float)IEELGIJIDAL.maxHp;
		if (Mathf.Approximately(AFOOCPLODMG, OMHOLCDBOKE))
		{
			KDLDBAJBLGI = FGLIHDGMDIN.Current;
			return;
		}
		KDLDBAJBLGI = FGLIHDGMDIN.Hit;
		if (AFOOCPLODMG < OMHOLCDBOKE)
		{
			AFOOCPLODMG += IMGBHEBKBKH * Time.deltaTime;
			AFOOCPLODMG = Mathf.Min(AFOOCPLODMG, OMHOLCDBOKE);
		}
		else if (AFOOCPLODMG > OMHOLCDBOKE)
		{
			AFOOCPLODMG -= IMGBHEBKBKH * Time.deltaTime;
			AFOOCPLODMG = Mathf.Max(AFOOCPLODMG, OMHOLCDBOKE);
		}
		INJGJPFBBCC.SetFloat(IKGHBCAJMNJ, OMHOLCDBOKE);
		INJGJPFBBCC.SetFloat(EOEBICBAEIH, OMHOLCDBOKE - AFOOCPLODMG);
	}

	public AHCLGBHAOKD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ELKHNBAJJNJ = IIOABMACGMK.parent.AJCPPGBMDJO();
		FLCHGCCGHFL = IIOABMACGMK.AJCPPGBMDJO();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PAGEJLGANJH(MILOOLGACKD HCPOADIFHII)
	{
		if (DNGGHEFGKHK.Contains(HCPOADIFHII))
		{
			DNGGHEFGKHK.Remove(HCPOADIFHII);
			LMFDCLKMEMM();
		}
	}
}
