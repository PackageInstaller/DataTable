using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;

public class MILOOLGACKD
{
	public uint JDIOPLGDMBD;

	public FJFPLIBNPEL PAPJDGEPNMB;

	public float MKLGCENPBKL;

	private Player FOKCCMBPPMC;

	private KCCNJPMMHIE AHIMLLJCLLP;

	public BNKDCBLCCDK EAPDALGAFOH;

	public float CBNEDKGBAFE;

	public void OOBMAFNFHCM()
	{
		CBNEDKGBAFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public void BPHECINOEEH()
	{
		switch (PAPJDGEPNMB)
		{
		case FJFPLIBNPEL.UnlimitedBullets:
			if (!MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.LOAEAAOELGI(PAPJDGEPNMB, JDIOPLGDMBD))
			{
				AHIMLLJCLLP.JEGDKPGJPFH = false;
				AHIMLLJCLLP.HILCEABJOLC();
			}
			break;
		case FJFPLIBNPEL.ShieldRecoveryRateIncrease:
			FOKCCMBPPMC.exShieldRecover -= EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.AttackPowerIncrease:
			FOKCCMBPPMC.exAtkRate -= (float)EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f;
			break;
		case FJFPLIBNPEL.MagazineCapacityIncrease:
			AHIMLLJCLLP.GAPECPJJNHJ -= EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.ExtraFirePowerOnHit:
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.exAddFirePower -= EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.WeakPointDamageIncrease:
			AHIMLLJCLLP.AHFCDBMGLGI -= (float)EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f;
			break;
		case FJFPLIBNPEL.ChargeTimeDecrease:
			AHIMLLJCLLP.INFDHJHGMPF -= (float)(-EAPDALGAFOH.BLBAOLKJKLI[0]) * 0.001f;
			break;
		case FJFPLIBNPEL.ReloadTimeDecrease:
			AHIMLLJCLLP.IPBOONIAFHA -= (float)(-EAPDALGAFOH.BLBAOLKJKLI[0]) * 0.001f;
			break;
		case FJFPLIBNPEL.ExtraBulletOnShoot:
			AHIMLLJCLLP.PBOHGPNCOMI -= EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.RecoilDecrease:
			AHIMLLJCLLP.GAKEGNPLBMJ -= EAPDALGAFOH.BLBAOLKJKLI[0];
			AHIMLLJCLLP.JFJLENCNBCB -= EAPDALGAFOH.BLBAOLKJKLI[1];
			break;
		case FJFPLIBNPEL.SplashRangeIncrease:
			AHIMLLJCLLP.IJNAIHLLCNJ -= EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.EnemySpeedDecrease:
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemyTimeScale = 1f;
			break;
		case FJFPLIBNPEL.UpWeakness:
			AHIMLLJCLLP.MGHNLPNDFNI = false;
			break;
		case FJFPLIBNPEL.StunPlayer:
			FOKCCMBPPMC.EAPKCHJILCB(DOJHOMCMCFH: false);
			break;
		}
	}

	public void GMBACJEEACH(Player ADJLDNENEON, uint IAKBKOCGKEE)
	{
		FOKCCMBPPMC = ADJLDNENEON;
		JDIOPLGDMBD = IAKBKOCGKEE;
		AHIMLLJCLLP = FOKCCMBPPMC.playerGun;
		EAPDALGAFOH = LKPKEOCIFAI.LAEOHPCPPNO.GetDataById(JDIOPLGDMBD);
		PAPJDGEPNMB = (FJFPLIBNPEL)EAPDALGAFOH.IEELGIJIDAL;
		MKLGCENPBKL = (float)EAPDALGAFOH.NMKLMIDEPGB * 0.001f;
		switch (PAPJDGEPNMB)
		{
		case FJFPLIBNPEL.UnlimitedBullets:
			AHIMLLJCLLP.JEGDKPGJPFH = true;
			break;
		case FJFPLIBNPEL.ShieldRecoveryRateIncrease:
			FOKCCMBPPMC.exShieldRecover += EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.FirePowerIncrease:
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.BFMKFGEFFAL(EAPDALGAFOH.BLBAOLKJKLI[0]);
			break;
		case FJFPLIBNPEL.AttackPowerIncrease:
			FOKCCMBPPMC.exAtkRate += (float)EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f;
			break;
		case FJFPLIBNPEL.MagazineCapacityIncrease:
			AHIMLLJCLLP.GAPECPJJNHJ += EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.ShieldIncrease:
			FOKCCMBPPMC.ADLBGNDDGPG(EAPDALGAFOH.BLBAOLKJKLI[0]);
			break;
		case FJFPLIBNPEL.ExtraFirePowerOnHit:
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.exAddFirePower += EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.WeakPointDamageIncrease:
			AHIMLLJCLLP.AHFCDBMGLGI += (float)EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f;
			break;
		case FJFPLIBNPEL.ChargeTimeDecrease:
			AHIMLLJCLLP.INFDHJHGMPF += (float)(-EAPDALGAFOH.BLBAOLKJKLI[0]) * 0.001f;
			break;
		case FJFPLIBNPEL.ReloadTimeDecrease:
			AHIMLLJCLLP.IPBOONIAFHA += (float)(-EAPDALGAFOH.BLBAOLKJKLI[0]) * 0.001f;
			break;
		case FJFPLIBNPEL.ExtraBulletOnShoot:
			AHIMLLJCLLP.PBOHGPNCOMI += EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.RecoilDecrease:
			AHIMLLJCLLP.GAKEGNPLBMJ += EAPDALGAFOH.BLBAOLKJKLI[0];
			AHIMLLJCLLP.JFJLENCNBCB += EAPDALGAFOH.BLBAOLKJKLI[1];
			break;
		case FJFPLIBNPEL.SplashRangeIncrease:
			AHIMLLJCLLP.IJNAIHLLCNJ += EAPDALGAFOH.BLBAOLKJKLI[0];
			break;
		case FJFPLIBNPEL.EnemySpeedDecrease:
		{
			float num = 1f - (float)EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f;
			MKLGCENPBKL = (float)EAPDALGAFOH.NMKLMIDEPGB * 0.001f * num;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemyTimeScale = num;
			break;
		}
		case FJFPLIBNPEL.UpWeakness:
			AHIMLLJCLLP.MGHNLPNDFNI = true;
			break;
		case FJFPLIBNPEL.StunPlayer:
			FOKCCMBPPMC.EAPKCHJILCB(DOJHOMCMCFH: true);
			break;
		}
		CBNEDKGBAFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public float DPNHHMCGAOC()
	{
		if (MKLGCENPBKL <= 0f)
		{
			return -1f;
		}
		return Mathf.Max(MKLGCENPBKL - (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE), 0f);
	}

	public MILOOLGACKD()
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

	public void Update()
	{
		if (MKLGCENPBKL > 0f && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= MKLGCENPBKL)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.LLKMDLBHLIO(this);
		}
	}
}
