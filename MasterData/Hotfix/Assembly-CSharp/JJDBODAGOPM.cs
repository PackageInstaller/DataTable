using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJDBODAGOPM
{
	public RectTransform AJCPPGBMDJO;

	private Player FOKCCMBPPMC;

	private GIFFKPOBHJF DEMPCKPCKPG;

	private Animator NONFPDEKGEH;

	private OOBFANIBCHM PCGHDFDHJGP;

	private float IGGJIGCDGHA;

	private bool BJCFAKCHPGJ;

	private bool AHBFNCKLGBF;

	private float HLIHKGPAEPN;

	private float FHIJHMIJAML = 0.1f;

	private float KBIJKDBNKAE = 1.1f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform KGMLKJGLJOL;

	private RectTransform CKHLBGDNMAN;

	private RectTransform FACAPDIFBPA;

	private RectTransform OEGLDIGEGIH;

	private RectTransform KGNHAFAKMKA;

	private RawImage GDDPGOBBEGI;

	private Animator AJLIMAHPFCK;

	private Animator DOPMDNOBOPH;

	private Animator LFIBKNAIBHE;

	private Image NJMEDPLGNPG;

	private RectTransform IJCACIFAPOE;

	private Animator MPAOKPFCCGL;

	public void MNFFKANOJNE()
	{
		NONFPDEKGEH.SetTrigger("Fire");
	}

	public void Update()
	{
		EPOCFEKLAGI();
		NMKEHOLDLMF();
		FDIMOPHBINN playerState = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.playerState;
		if (DEMPCKPCKPG == GIFFKPOBHJF.SniperRifle && playerState == FDIMOPHBINN.Attack)
		{
			KGNHAFAKMKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KGNHAFAKMKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (FOKCCMBPPMC.aimState == OOBFANIBCHM.AimingCharging || FOKCCMBPPMC.aimState == OOBFANIBCHM.AimingCharged)
		{
			NJMEDPLGNPG.KJKHOEOBEPE(JLDANEKNAAH: true);
			float fillAmount = FOKCCMBPPMC.COMIONGDDFM();
			NJMEDPLGNPG.fillAmount = fillAmount;
		}
		else
		{
			NJMEDPLGNPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (FOKCCMBPPMC.playerGun.JEGDKPGJPFH)
		{
			ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
			IJCACIFAPOE.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (FOKCCMBPPMC.playerState == FDIMOPHBINN.Attack)
			{
				MPAOKPFCCGL.SetInteger("Switch", 2);
			}
			else
			{
				MPAOKPFCCGL.SetInteger("Switch", 0);
			}
			return;
		}
		ALECGJNLLNK.text = FOKCCMBPPMC.playerGun.DFEKMJOBHHJ.ToString("D3");
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
		IJCACIFAPOE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (FOKCCMBPPMC.playerState == FDIMOPHBINN.Attack)
		{
			if (FOKCCMBPPMC.playerGun.GAPECPJJNHJ > 0)
			{
				MPAOKPFCCGL.SetInteger("Switch", 2);
			}
			else
			{
				MPAOKPFCCGL.SetInteger("Switch", 1);
			}
		}
		else
		{
			MPAOKPFCCGL.SetInteger("Switch", 0);
		}
	}

	private void NMKEHOLDLMF()
	{
		if (BJCFAKCHPGJ)
		{
			IGGJIGCDGHA -= Time.deltaTime;
			if (IGGJIGCDGHA <= 0f)
			{
				BJCFAKCHPGJ = false;
				NKHJACLDNMD(PCGHDFDHJGP);
			}
		}
	}

	public void GADLGNDNDHP(bool OAPPFGCJBJJ)
	{
		BJCFAKCHPGJ = true;
		IGGJIGCDGHA = 0.2f;
		if (OAPPFGCJBJJ)
		{
			NKHJACLDNMD(OOBFANIBCHM.FiredHitWeakPoint);
		}
		else
		{
			NKHJACLDNMD(OOBFANIBCHM.FiredHit);
		}
	}

	private void EPOCFEKLAGI()
	{
		OOBFANIBCHM aimState = FOKCCMBPPMC.aimState;
		if (!BJCFAKCHPGJ && PCGHDFDHJGP != aimState)
		{
			PCGHDFDHJGP = aimState;
			if (aimState == OOBFANIBCHM.NotReadyToFire || aimState == OOBFANIBCHM.AimingCharging || aimState == OOBFANIBCHM.AimingCharged)
			{
				NKHJACLDNMD(aimState);
			}
		}
	}

	public JJDBODAGOPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AJCPPGBMDJO = IIHMKDNGOAA.AJCPPGBMDJO();
	}

	public void LPGHBBNLIFA()
	{
		PCGHDFDHJGP = OOBFANIBCHM.None;
		FOKCCMBPPMC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player;
		DEMPCKPCKPG = FOKCCMBPPMC.playerGun.DEMPCKPCKPG;
		GMGGJJCFEPJ(DEMPCKPCKPG);
	}

	private void NKHJACLDNMD(OOBFANIBCHM KMNPBCLHIDM)
	{
		switch (KMNPBCLHIDM)
		{
		case OOBFANIBCHM.NotReadyToFire:
			if (DEMPCKPCKPG == GIFFKPOBHJF.SniperRifle)
			{
				GMGGJJCFEPJ(GIFFKPOBHJF.AssaultRifle);
				NONFPDEKGEH.SetInteger("Switch", 0);
			}
			else
			{
				GMGGJJCFEPJ(DEMPCKPCKPG);
				NONFPDEKGEH.SetInteger("Switch", 0);
			}
			break;
		case OOBFANIBCHM.AimingCharging:
			GMGGJJCFEPJ(DEMPCKPCKPG);
			if (DEMPCKPCKPG == GIFFKPOBHJF.SniperRifle)
			{
				NONFPDEKGEH.SetInteger("Switch", 0);
			}
			else
			{
				NONFPDEKGEH.SetInteger("Switch", 1);
			}
			break;
		case OOBFANIBCHM.AimingCharged:
			GMGGJJCFEPJ(DEMPCKPCKPG);
			NONFPDEKGEH.SetInteger("Switch", 1);
			break;
		case OOBFANIBCHM.FiredHit:
			GMGGJJCFEPJ(DEMPCKPCKPG);
			NONFPDEKGEH.SetTrigger("FiringHit_2");
			break;
		case OOBFANIBCHM.FiredHitWeakPoint:
			GMGGJJCFEPJ(DEMPCKPCKPG);
			NONFPDEKGEH.SetTrigger("Fire_3");
			break;
		}
	}

	public void JCMABNEKKLP(RenderTexture AOADCNPBNJH)
	{
		GDDPGOBBEGI.texture = AOADCNPBNJH;
	}

	private void GMGGJJCFEPJ(GIFFKPOBHJF DEMPCKPCKPG)
	{
		KGMLKJGLJOL.KJKHOEOBEPE(DEMPCKPCKPG == GIFFKPOBHJF.AssaultRifle);
		CKHLBGDNMAN.KJKHOEOBEPE(DEMPCKPCKPG == GIFFKPOBHJF.Shotgun);
		FACAPDIFBPA.KJKHOEOBEPE(DEMPCKPCKPG == GIFFKPOBHJF.SniperRifle);
		switch (DEMPCKPCKPG)
		{
		case GIFFKPOBHJF.AssaultRifle:
			NONFPDEKGEH = AJLIMAHPFCK;
			break;
		case GIFFKPOBHJF.Shotgun:
			NONFPDEKGEH = DOPMDNOBOPH;
			break;
		case GIFFKPOBHJF.SniperRifle:
			NONFPDEKGEH = LFIBKNAIBHE;
			break;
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
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KGMLKJGLJOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRifle");
		CKHLBGDNMAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShotgun");
		FACAPDIFBPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSniperRifle");
		OEGLDIGEGIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BulletNum");
		KGNHAFAKMKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SnipeSightRoot");
		GDDPGOBBEGI = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mRawImg_SnipeSight");
		AJLIMAHPFCK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpRifle");
		DOPMDNOBOPH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpShotgun");
		LFIBKNAIBHE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpSniperRifle");
		NJMEDPLGNPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgProgress");
		IJCACIFAPOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgWireless");
		MPAOKPFCCGL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BulletNum");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
