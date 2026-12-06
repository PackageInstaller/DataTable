using UnityEngine;

public class DebugDarKovGlobalConfig : DarKovMonoDebugBase<DebugDarKovGlobalConfig>
{
	private const string EEBBFAHNAFN = "全局参数";

	public int ParameterRate;

	public Vector2Int SpreadRandom;

	public Vector2Int RecoilVerticalRandom;

	public Vector2Int RecoilHorizontalRandom;

	public int CrosshairVerticalLine;

	public int CrosshairHitFadeTime;

	public Vector2Int CrosshairHitRadiusRange;

	public uint CrosshairMagazineShakeAmplitude;

	public float CrosshairMagazineShakeTime;

	public int CoverEngagementRange;

	public Vector2Int CameraScreenRange;

	public int CameraOffsetMax;

	public Vector2Int CloseShootRange;

	public int HpTextFadeTime;

	public int HpTextDisplacement;

	[Range(0f, 1f)]
	public float HpBarMinFillAmount = 0.02f;

	public Vector2 HpTextDisplacementAngle;

	public float ParabolicTime;

	public float ParabolicG;

	public float ParabolicAttenuationRate;

	public float[] WeightRate;

	public float StandardHorizontalAcceleration;

	public float[] HitIntensity;

	public float AssistedAimingDecelerationRatio;

	public float AssistedAimMagneticTime;

	public float AssistedAimMagneticSpeed;

	public float AssistedAimMagneticRange;

	public float AssistedAimMagneticSpeedInRange;

	public float AssistedAimManualDragHeightRatio = 0.1f;

	public float AssistedAimRetargetProtectionTime = 0.5f;

	public float AssistedAimDragProtectionTime = 0.5f;

	public uint CharacterHitEffectId;

	public float ArmorPiercingBaseRate;

	public float CameraShakeEffectRange;

	public float CameraShakeDirectionRequire;

	private const string PGEFHIJCFGA = "曲线配置";

	public AnimationCurve AimFadeCurve;

	public AnimationCurve ShakeCurve;

	public AnimationCurve HitAlphaFadeCurve;

	public AnimationCurve HitRadiusFadeCurve;

	public AnimationCurve HpTextAlphaFadeCurve;

	public AnimationCurve HpTextXFadeCurve;

	public AnimationCurve HpTextYFadeCurve;

	private const string GCPEKIJLKMN = "镜头阻挡";

	public bool CameraBlockGizmo;

	private bool GGPCNLGBNII;

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void KIGCNJKPHPJ()
	{
		NOPECNBKLGJ.IMEHFOJFKKB.OEOKOIIJHPA = ParameterRate;
		NOPECNBKLGJ.IMEHFOJFKKB.JAPMLMEMPPN = SpreadRandom;
		NOPECNBKLGJ.IMEHFOJFKKB.LJLMIKEPOLK = RecoilHorizontalRandom;
		NOPECNBKLGJ.IMEHFOJFKKB.FPKJHEGMINA = RecoilVerticalRandom;
		NOPECNBKLGJ.IMEHFOJFKKB.PAHDLMLPLMI = CrosshairVerticalLine;
		NOPECNBKLGJ.IMEHFOJFKKB.BIEHFECEGKA = CrosshairHitFadeTime;
		NOPECNBKLGJ.IMEHFOJFKKB.LLAFGILCLOO = CrosshairHitRadiusRange;
		NOPECNBKLGJ.IMEHFOJFKKB.ABDNECEIFNI = CrosshairMagazineShakeAmplitude;
		NOPECNBKLGJ.IMEHFOJFKKB.DIAEPDDINNP = CrosshairMagazineShakeTime;
		NOPECNBKLGJ.IMEHFOJFKKB.FNPPGKCDOAK = CoverEngagementRange;
		NOPECNBKLGJ.IMEHFOJFKKB.CBKDHOKDKOC = CameraScreenRange;
		NOPECNBKLGJ.IMEHFOJFKKB.OJBHBIFDFGF = CameraOffsetMax;
		NOPECNBKLGJ.IMEHFOJFKKB.JGJPGKAFDHH = CloseShootRange;
		NOPECNBKLGJ.IMEHFOJFKKB.FGMGKMKELHJ = HpTextFadeTime;
		NOPECNBKLGJ.IMEHFOJFKKB.DIFNAFEAFNL = HpTextDisplacement;
		NOPECNBKLGJ.IMEHFOJFKKB.HBHAHDPONGI = Mathf.Clamp01(HpBarMinFillAmount);
		NOPECNBKLGJ.IMEHFOJFKKB.PEBDIKPOPJN = ParabolicTime;
		NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN = ParabolicG;
		NOPECNBKLGJ.IMEHFOJFKKB.NGCGKBEBLIJ = ParabolicAttenuationRate;
		NOPECNBKLGJ.IMEHFOJFKKB.AAONECJLHKO = WeightRate;
		NOPECNBKLGJ.IMEHFOJFKKB.NAMAJLNENLF = StandardHorizontalAcceleration;
		NOPECNBKLGJ.IMEHFOJFKKB.NGBEBINKNPA = HitIntensity;
		NOPECNBKLGJ.IMEHFOJFKKB.CFANDBDCCOA = AssistedAimingDecelerationRatio;
		NOPECNBKLGJ.IMEHFOJFKKB.KBENBNKIBBD = AssistedAimMagneticTime;
		NOPECNBKLGJ.IMEHFOJFKKB.ADGFKIFIIGB = AssistedAimMagneticSpeed;
		NOPECNBKLGJ.IMEHFOJFKKB.POIKIELCIJP = AssistedAimMagneticRange;
		NOPECNBKLGJ.IMEHFOJFKKB.IAKDKKFDHNE = AssistedAimMagneticSpeedInRange;
		NOPECNBKLGJ.IMEHFOJFKKB.FMAHNEGEAFH = AssistedAimManualDragHeightRatio;
		NOPECNBKLGJ.IMEHFOJFKKB.DHBKIMFIPGK = Mathf.Max(0f, AssistedAimRetargetProtectionTime);
		NOPECNBKLGJ.IMEHFOJFKKB.OKGNNBFONLB = Mathf.Max(0f, AssistedAimDragProtectionTime);
		NOPECNBKLGJ.IMEHFOJFKKB.FLPAFAJOPFC = CharacterHitEffectId;
		NOPECNBKLGJ.IMEHFOJFKKB.JGOINJJAIPK = ArmorPiercingBaseRate;
		NOPECNBKLGJ.IMEHFOJFKKB.IPFLKKCAEOE = CameraShakeEffectRange;
		NOPECNBKLGJ.IMEHFOJFKKB.ACDACNABAOH = CameraShakeDirectionRequire;
	}

	private void BJJHPPAFKHO()
	{
		ParameterRate = NOPECNBKLGJ.IMEHFOJFKKB.OEOKOIIJHPA;
		SpreadRandom = NOPECNBKLGJ.IMEHFOJFKKB.JAPMLMEMPPN;
		RecoilHorizontalRandom = NOPECNBKLGJ.IMEHFOJFKKB.LJLMIKEPOLK;
		RecoilVerticalRandom = NOPECNBKLGJ.IMEHFOJFKKB.FPKJHEGMINA;
		CrosshairVerticalLine = NOPECNBKLGJ.IMEHFOJFKKB.PAHDLMLPLMI;
		CrosshairHitFadeTime = NOPECNBKLGJ.IMEHFOJFKKB.BIEHFECEGKA;
		CrosshairHitRadiusRange = NOPECNBKLGJ.IMEHFOJFKKB.LLAFGILCLOO;
		CrosshairMagazineShakeAmplitude = NOPECNBKLGJ.IMEHFOJFKKB.ABDNECEIFNI;
		CrosshairMagazineShakeTime = NOPECNBKLGJ.IMEHFOJFKKB.DIAEPDDINNP;
		CoverEngagementRange = NOPECNBKLGJ.IMEHFOJFKKB.FNPPGKCDOAK;
		CameraScreenRange = NOPECNBKLGJ.IMEHFOJFKKB.CBKDHOKDKOC;
		CameraOffsetMax = NOPECNBKLGJ.IMEHFOJFKKB.OJBHBIFDFGF;
		CloseShootRange = NOPECNBKLGJ.IMEHFOJFKKB.JGJPGKAFDHH;
		HpTextFadeTime = NOPECNBKLGJ.IMEHFOJFKKB.FGMGKMKELHJ;
		HpTextDisplacement = NOPECNBKLGJ.IMEHFOJFKKB.DIFNAFEAFNL;
		HpBarMinFillAmount = NOPECNBKLGJ.IMEHFOJFKKB.HBHAHDPONGI;
		HpTextDisplacementAngle = new Vector2(30f, 150f);
		ParabolicTime = NOPECNBKLGJ.IMEHFOJFKKB.PEBDIKPOPJN;
		ParabolicG = NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN;
		ParabolicAttenuationRate = NOPECNBKLGJ.IMEHFOJFKKB.NGCGKBEBLIJ;
		WeightRate = NOPECNBKLGJ.IMEHFOJFKKB.AAONECJLHKO;
		StandardHorizontalAcceleration = NOPECNBKLGJ.IMEHFOJFKKB.NAMAJLNENLF;
		HitIntensity = NOPECNBKLGJ.IMEHFOJFKKB.NGBEBINKNPA;
		AssistedAimingDecelerationRatio = NOPECNBKLGJ.IMEHFOJFKKB.CFANDBDCCOA;
		AssistedAimMagneticTime = NOPECNBKLGJ.IMEHFOJFKKB.KBENBNKIBBD;
		AssistedAimMagneticSpeed = NOPECNBKLGJ.IMEHFOJFKKB.ADGFKIFIIGB;
		AssistedAimMagneticRange = NOPECNBKLGJ.IMEHFOJFKKB.POIKIELCIJP;
		AssistedAimMagneticSpeedInRange = NOPECNBKLGJ.IMEHFOJFKKB.IAKDKKFDHNE;
		AssistedAimManualDragHeightRatio = NOPECNBKLGJ.IMEHFOJFKKB.FMAHNEGEAFH;
		AssistedAimRetargetProtectionTime = NOPECNBKLGJ.IMEHFOJFKKB.DHBKIMFIPGK;
		AssistedAimDragProtectionTime = NOPECNBKLGJ.IMEHFOJFKKB.OKGNNBFONLB;
		CharacterHitEffectId = NOPECNBKLGJ.IMEHFOJFKKB.FLPAFAJOPFC;
		ArmorPiercingBaseRate = NOPECNBKLGJ.IMEHFOJFKKB.JGOINJJAIPK;
		CameraShakeEffectRange = NOPECNBKLGJ.IMEHFOJFKKB.IPFLKKCAEOE;
		CameraShakeDirectionRequire = NOPECNBKLGJ.IMEHFOJFKKB.ACDACNABAOH;
	}

	public override string NFOHNMBCPAM()
	{
		return "全局配置";
	}

	private void PFEFMEEGJNG()
	{
	}

	private void Update()
	{
		FHLMMNBGDOA.LNFDEFKOODF = CameraBlockGizmo;
		if (GGPCNLGBNII)
		{
			return;
		}
		if (PHLALMOHEID.NJDAHKKCOKB == null || PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL == null)
		{
			GGPCNLGBNII = false;
			return;
		}
		GGPCNLGBNII = true;
		if (AimFadeCurve == null && NOPECNBKLGJ.IMEHFOJFKKB != null)
		{
			PEBBECHKMNI();
		}
	}

	private void PEBBECHKMNI()
	{
		AimFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.AimFadeCurve;
		ShakeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.ShakeCurve;
		HitAlphaFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HitAlphaFadeCurve;
		HitRadiusFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HitRadiusFadeCurve;
		HpTextAlphaFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HpTextAlphaFadeCurve;
		HpTextXFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HpTextXFadeCurve;
		HpTextYFadeCurve = NOPECNBKLGJ.IMEHFOJFKKB.OHHMHMIBPNP.HpTextYFadeCurve;
	}
}
