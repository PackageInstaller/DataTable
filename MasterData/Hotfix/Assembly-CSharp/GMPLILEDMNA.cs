using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GMPLILEDMNA : PlayableBehaviour
{
	private LobbyCaffePostEffectAsset BLGMHKBCFID;

	private float NNGMBEAHCCB;

	private Volume MJOAENIOJFG;

	private ColorAdjustments FIKPLDOHGLF;

	private PaniniProjection ODBKONIJHDP;

	private ChromaticAberration PCJGEKCKLMP;

	private RollbackEffect FKNNLLNKOKD;

	private RadialBlur LADIGPKCLHG;

	private LensDistortion ONENDLFDHIC;

	private LobbyPostEffectData JAKJCHHBHND;

	private bool MGAENHIMKNK;

	private double NMBNOGDJENO;

	private float GACOMHEPFHO;

	private float NJGANAFNJKD;

	private float DOOCEGCNDIE;

	private float DONCGKCLFJG;

	private Color HHCCHGIIFAC;

	private float FLHCIEJLIPA;

	private float MEEPBPJJGMN;

	private float LAJCCEKFKPI;

	private Vector3 LLIKHCHMBEN;

	private Vector4 JBMGBMCMHFO;

	private Vector3 HBPNOJNEANB;

	private Vector2 MCJGEJONBGA;

	private float GHLFKNJBGLA;

	private float AMGKBPDLBGO;

	private float JJJJIAOHFDG;

	private int IBFKGLNGCDJ;

	private int ALCOJGFANMF;

	private Vector2 CDABLMAOLNE;

	private float AOAPHFDELBI;

	private float KCDJPHOACPE;

	private float BJNMCDNDEIH;

	private float AJIDLOFBLCO;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPlay(GJIMKFDJNAL, CBJNHMPKKCN);
		MGAENHIMKNK = false;
		NNGMBEAHCCB = (float)BLGMHKBCFID.Duration;
		GameObject gameObject = GameObject.Find("_LightSetting/_PostEffect");
		MJOAENIOJFG = gameObject.GetComponent<Volume>();
		VolumeProfile profile = MJOAENIOJFG.profile;
		FIKPLDOHGLF = (profile.TryGet<ColorAdjustments>(out var component) ? component : profile.Add<ColorAdjustments>());
		ODBKONIJHDP = (profile.TryGet<PaniniProjection>(out var component2) ? component2 : profile.Add<PaniniProjection>());
		PCJGEKCKLMP = (profile.TryGet<ChromaticAberration>(out var component3) ? component3 : profile.Add<ChromaticAberration>());
		FKNNLLNKOKD = (profile.TryGet<RollbackEffect>(out var component4) ? component4 : profile.Add<RollbackEffect>());
		LADIGPKCLHG = (profile.TryGet<RadialBlur>(out var component5) ? component5 : profile.Add<RadialBlur>());
		ONENDLFDHIC = (profile.TryGet<LensDistortion>(out var component6) ? component6 : profile.Add<LensDistortion>());
	}

	private float DEGKPHBPOEG(float JDDJFLGAFHK, float OPECJMCDENM, float BGLGFIOOHLK, float PHLIBECGKMO)
	{
		return (JDDJFLGAFHK - OPECJMCDENM) * (PHLIBECGKMO / BGLGFIOOHLK);
	}

	private void KFEFLBLFLHH()
	{
		GACOMHEPFHO = FIKPLDOHGLF.contrast.value;
		NJGANAFNJKD = FIKPLDOHGLF.saturation.value;
		DOOCEGCNDIE = FIKPLDOHGLF.hueShift.value;
		DONCGKCLFJG = FIKPLDOHGLF.postExposure.value;
		HHCCHGIIFAC = FIKPLDOHGLF.colorFilter.value;
		FLHCIEJLIPA = ODBKONIJHDP.cropToFit.value;
		MEEPBPJJGMN = ODBKONIJHDP.distance.value;
		LAJCCEKFKPI = PCJGEKCKLMP.intensity.value;
		MCJGEJONBGA = LADIGPKCLHG.center.value;
		GHLFKNJBGLA = LADIGPKCLHG.intensity.value;
		AMGKBPDLBGO = LADIGPKCLHG.blurStep.value;
		JJJJIAOHFDG = LADIGPKCLHG.centerRadius.value;
		IBFKGLNGCDJ = LADIGPKCLHG.downScale.value;
		ALCOJGFANMF = LADIGPKCLHG.gaussianStep.value;
		CDABLMAOLNE = ONENDLFDHIC.center.value;
		AOAPHFDELBI = ONENDLFDHIC.intensity.value;
		KCDJPHOACPE = ONENDLFDHIC.xMultiplier.value;
		BJNMCDNDEIH = ONENDLFDHIC.yMultiplier.value;
		AJIDLOFBLCO = ONENDLFDHIC.scale.value;
	}

	private Color MKOMIBGPDIL(Color JDDJFLGAFHK, Color OPECJMCDENM, float BGLGFIOOHLK, float PHLIBECGKMO)
	{
		float r = (JDDJFLGAFHK.r - OPECJMCDENM.r) * (PHLIBECGKMO / BGLGFIOOHLK);
		float g = (JDDJFLGAFHK.g - OPECJMCDENM.g) * (PHLIBECGKMO / BGLGFIOOHLK);
		float b = (JDDJFLGAFHK.b - OPECJMCDENM.b) * (PHLIBECGKMO / BGLGFIOOHLK);
		float a = (JDDJFLGAFHK.a - OPECJMCDENM.a) * (PHLIBECGKMO / BGLGFIOOHLK);
		return new Color(r, g, b, a);
	}

	private void EBNKCMCKHDL()
	{
		switch (BLGMHKBCFID.EffectData.PostEffect)
		{
		case LobbyPostEffectData.KDOFMLPNEHG.ColorAdjustments:
		{
			float intensity = BLGMHKBCFID.EffectData.ColorAdjustments.contrast;
			FIKPLDOHGLF.contrast.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.ColorAdjustments.saturation;
			FIKPLDOHGLF.saturation.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.ColorAdjustments.hueShift;
			FIKPLDOHGLF.hueShift.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.ColorAdjustments.postExposure;
			FIKPLDOHGLF.postExposure.Override(intensity);
			Color colorFilter = BLGMHKBCFID.EffectData.ColorAdjustments.colorFilter;
			FIKPLDOHGLF.colorFilter.Override(colorFilter);
			FIKPLDOHGLF.active = BLGMHKBCFID.EffectData.ColorAdjustments.IsActive;
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.PaniniProjection:
		{
			float intensity = BLGMHKBCFID.EffectData.PaniniProjection.distance;
			ODBKONIJHDP.distance.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.PaniniProjection.cropToFit;
			ODBKONIJHDP.cropToFit.Override(intensity);
			ODBKONIJHDP.active = BLGMHKBCFID.EffectData.PaniniProjection.IsActive;
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.ChromaticAberration:
		{
			float intensity = BLGMHKBCFID.EffectData.ChromaticAberration.intensity;
			PCJGEKCKLMP.intensity.Override(intensity);
			PCJGEKCKLMP.active = BLGMHKBCFID.EffectData.ChromaticAberration.IsActive;
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.RollbackEffect:
		{
			Vector3 intensity2 = BLGMHKBCFID.EffectData.RollbackEffect.intensity;
			FKNNLLNKOKD.intensity.Override(intensity2);
			Vector2 center = BLGMHKBCFID.EffectData.RollbackEffect.texturePanner;
			FKNNLLNKOKD.texturePanner.Override(center);
			Vector4 textureTiling = BLGMHKBCFID.EffectData.RollbackEffect.textureTiling;
			FKNNLLNKOKD.textureTiling.Override(textureTiling);
			FKNNLLNKOKD.active = BLGMHKBCFID.EffectData.RollbackEffect.IsActive;
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.RadialBlur:
		{
			Vector2 center = BLGMHKBCFID.EffectData.RadialBlur.center;
			LADIGPKCLHG.center.Override(center);
			float intensity = BLGMHKBCFID.EffectData.RadialBlur.intensity;
			LADIGPKCLHG.intensity.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.RadialBlur.blurStep;
			LADIGPKCLHG.blurStep.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.RadialBlur.centerRadius;
			LADIGPKCLHG.centerRadius.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.RadialBlur.downScale;
			LADIGPKCLHG.downScale.Override((int)intensity);
			intensity = BLGMHKBCFID.EffectData.RadialBlur.gaussianStep;
			LADIGPKCLHG.gaussianStep.Override((int)intensity);
			LADIGPKCLHG.active = BLGMHKBCFID.EffectData.RadialBlur.IsActive;
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.LensDistortion:
		{
			float intensity = BLGMHKBCFID.EffectData.LensDistortion.intensity;
			ONENDLFDHIC.intensity.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.LensDistortion.scale;
			ONENDLFDHIC.scale.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.LensDistortion.xMultiplier;
			ONENDLFDHIC.xMultiplier.Override(intensity);
			intensity = BLGMHKBCFID.EffectData.LensDistortion.yMultiplier;
			ONENDLFDHIC.yMultiplier.Override(intensity);
			Vector2 center = BLGMHKBCFID.EffectData.LensDistortion.center;
			ONENDLFDHIC.center.Override(center);
			ONENDLFDHIC.active = BLGMHKBCFID.EffectData.LensDistortion.IsActive;
			break;
		}
		}
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		base.ProcessFrame(GJIMKFDJNAL, CBJNHMPKKCN, IOMJJOIODFH);
		float pHLIBECGKMO = CBJNHMPKKCN.deltaTime;
		if (!Application.isPlaying)
		{
			pHLIBECGKMO = (float)(GJIMKFDJNAL.GetTime() - NMBNOGDJENO);
			pHLIBECGKMO = ((pHLIBECGKMO > 0f) ? pHLIBECGKMO : 0f);
			NMBNOGDJENO = GJIMKFDJNAL.GetTime();
		}
		if (!MGAENHIMKNK)
		{
			KFEFLBLFLHH();
		}
		if (BLGMHKBCFID.EffectData.IsImmediateSet)
		{
			if (MGAENHIMKNK)
			{
				return;
			}
			EBNKCMCKHDL();
		}
		MGAENHIMKNK = true;
		if (!BLGMHKBCFID.EffectData.IsImmediateSet)
		{
			OGICKAOPCPO(pHLIBECGKMO);
		}
	}

	private void OGICKAOPCPO(float PHLIBECGKMO)
	{
		switch (BLGMHKBCFID.EffectData.PostEffect)
		{
		case LobbyPostEffectData.KDOFMLPNEHG.ColorAdjustments:
		{
			LobbyPostEffectData.ColorAdjustmentsAssetData colorAdjustments = BLGMHKBCFID.EffectData.ColorAdjustments;
			float num = DEGKPHBPOEG(colorAdjustments.contrast, GACOMHEPFHO, NNGMBEAHCCB, PHLIBECGKMO);
			FIKPLDOHGLF.contrast.Override(FIKPLDOHGLF.contrast.value + num);
			num = DEGKPHBPOEG(colorAdjustments.saturation, NJGANAFNJKD, NNGMBEAHCCB, PHLIBECGKMO);
			FIKPLDOHGLF.saturation.Override(FIKPLDOHGLF.saturation.value + num);
			num = DEGKPHBPOEG(colorAdjustments.hueShift, DOOCEGCNDIE, NNGMBEAHCCB, PHLIBECGKMO);
			FIKPLDOHGLF.hueShift.Override(FIKPLDOHGLF.hueShift.value + num);
			num = DEGKPHBPOEG(colorAdjustments.postExposure, DONCGKCLFJG, NNGMBEAHCCB, PHLIBECGKMO);
			FIKPLDOHGLF.postExposure.Override(FIKPLDOHGLF.postExposure.value + num);
			Color color = MKOMIBGPDIL(colorAdjustments.colorFilter, HHCCHGIIFAC, NNGMBEAHCCB, PHLIBECGKMO);
			FIKPLDOHGLF.colorFilter.Override(FIKPLDOHGLF.colorFilter.value + color);
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.PaniniProjection:
		{
			LobbyPostEffectData.PaniniProjectionAssetData paniniProjection = BLGMHKBCFID.EffectData.PaniniProjection;
			float num = DEGKPHBPOEG(paniniProjection.cropToFit, FLHCIEJLIPA, NNGMBEAHCCB, PHLIBECGKMO);
			ODBKONIJHDP.cropToFit.Override(ODBKONIJHDP.cropToFit.value + num);
			num = DEGKPHBPOEG(paniniProjection.distance, MEEPBPJJGMN, NNGMBEAHCCB, PHLIBECGKMO);
			ODBKONIJHDP.distance.Override(ODBKONIJHDP.distance.value + num);
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.ChromaticAberration:
		{
			LobbyPostEffectData.ChromaticAberrationAssetData chromaticAberration = BLGMHKBCFID.EffectData.ChromaticAberration;
			float num = DEGKPHBPOEG(chromaticAberration.intensity, LAJCCEKFKPI, NNGMBEAHCCB, PHLIBECGKMO);
			PCJGEKCKLMP.intensity.Override(PCJGEKCKLMP.intensity.value + num);
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.RollbackEffect:
		{
			LobbyPostEffectData.RollbackEffectAssetData rollbackEffect = BLGMHKBCFID.EffectData.RollbackEffect;
			Vector4 vector = DAIOIGJFPNK(rollbackEffect.intensity, LLIKHCHMBEN, NNGMBEAHCCB, PHLIBECGKMO);
			FKNNLLNKOKD.intensity.Override(FKNNLLNKOKD.intensity.GetValue<Vector4>() + vector);
			vector = DAIOIGJFPNK(rollbackEffect.textureTiling, JBMGBMCMHFO, NNGMBEAHCCB, PHLIBECGKMO);
			FKNNLLNKOKD.textureTiling.Override(FKNNLLNKOKD.textureTiling.GetValue<Vector4>() + vector);
			vector = DAIOIGJFPNK(rollbackEffect.texturePanner, HBPNOJNEANB, NNGMBEAHCCB, PHLIBECGKMO);
			FKNNLLNKOKD.texturePanner.Override(FKNNLLNKOKD.texturePanner.GetValue<Vector4>() + vector);
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.RadialBlur:
		{
			LobbyPostEffectData.RadialBlurAssetData radialBlur = BLGMHKBCFID.EffectData.RadialBlur;
			Vector4 vector = DAIOIGJFPNK(radialBlur.center, MCJGEJONBGA, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.center.Override(LADIGPKCLHG.center.GetValue<Vector4>() + vector);
			float num = DEGKPHBPOEG(radialBlur.intensity, GHLFKNJBGLA, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.intensity.Override(LADIGPKCLHG.intensity.value + num);
			num = DEGKPHBPOEG(radialBlur.blurStep, AMGKBPDLBGO, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.blurStep.Override(LADIGPKCLHG.blurStep.value + num);
			num = DEGKPHBPOEG(radialBlur.centerRadius, JJJJIAOHFDG, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.centerRadius.Override(LADIGPKCLHG.centerRadius.value + num);
			num = DEGKPHBPOEG(radialBlur.downScale, IBFKGLNGCDJ, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.downScale.Override(LADIGPKCLHG.downScale.value + (int)num);
			num = DEGKPHBPOEG(radialBlur.gaussianStep, ALCOJGFANMF, NNGMBEAHCCB, PHLIBECGKMO);
			LADIGPKCLHG.gaussianStep.Override(LADIGPKCLHG.gaussianStep.value + (int)num);
			break;
		}
		case LobbyPostEffectData.KDOFMLPNEHG.LensDistortion:
		{
			LobbyPostEffectData.LensDistortionAssetData lensDistortion = BLGMHKBCFID.EffectData.LensDistortion;
			Vector4 vector = DAIOIGJFPNK(lensDistortion.center, CDABLMAOLNE, NNGMBEAHCCB, PHLIBECGKMO);
			ONENDLFDHIC.center.Override(ONENDLFDHIC.center.GetValue<Vector4>() + vector);
			float num = DEGKPHBPOEG(lensDistortion.intensity, AOAPHFDELBI, NNGMBEAHCCB, PHLIBECGKMO);
			ONENDLFDHIC.intensity.Override(ONENDLFDHIC.intensity.value + num);
			num = DEGKPHBPOEG(lensDistortion.xMultiplier, KCDJPHOACPE, NNGMBEAHCCB, PHLIBECGKMO);
			ONENDLFDHIC.xMultiplier.Override(ONENDLFDHIC.xMultiplier.value + num);
			num = DEGKPHBPOEG(lensDistortion.yMultiplier, BJNMCDNDEIH, NNGMBEAHCCB, PHLIBECGKMO);
			ONENDLFDHIC.yMultiplier.Override(ONENDLFDHIC.yMultiplier.value + num);
			num = DEGKPHBPOEG(lensDistortion.scale, AJIDLOFBLCO, NNGMBEAHCCB, PHLIBECGKMO);
			ONENDLFDHIC.scale.Override(ONENDLFDHIC.scale.value + (float)(int)num);
			break;
		}
		}
	}

	public static Playable KFBFMEFDEEI(PlayableGraph AGPJGJBJACB, LobbyCaffePostEffectAsset PDPDNNHGBML)
	{
		ScriptPlayable<GMPLILEDMNA> scriptPlayable = ScriptPlayable<GMPLILEDMNA>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().BLGMHKBCFID = PDPDNNHGBML;
		return scriptPlayable;
	}

	private Vector4 DAIOIGJFPNK(Vector4 JDDJFLGAFHK, Vector4 OPECJMCDENM, float BGLGFIOOHLK, float PHLIBECGKMO)
	{
		float x = (JDDJFLGAFHK.x - OPECJMCDENM.x) * (PHLIBECGKMO / BGLGFIOOHLK);
		float y = (JDDJFLGAFHK.y - OPECJMCDENM.y) * (PHLIBECGKMO / BGLGFIOOHLK);
		float z = (JDDJFLGAFHK.z - OPECJMCDENM.z) * (PHLIBECGKMO / BGLGFIOOHLK);
		return new Vector4(x, y, z);
	}
}
