using Azur.Gameplay.Table;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Modules.BigWorld;

public class GlobalEffectManager : Singleton<GlobalEffectManager>
{
	public static GameObject globalEffectNode;

	public static GameObject controlEntityNode;

	private EffectPool.EffectHandleRef darkenEffect;

	private int darkenEffectParam = Shader.PropertyToID("_DarkenIntensity");

	private int darkenEffectColor = Shader.PropertyToID("_DarkenColor");

	private MaterialPropertyBlock darkenPropertyBlock = new MaterialPropertyBlock();

	private MyCurve darkenCurve;

	private float darkenCurveReamin;

	private float darkenCurveTime;

	private bool darkenStart;

	private Color darkenColor;

	private float darkenTarget;

	private float darkenOrigin;

	private float darkenNowParam;

	private int darkenIndex;

	private bool isDarkenFadeout;

	private int darkenPriority;

	private static QualityAgent<AzurBCSSettings> bcsAgent;

	private readonly LiteTimer _updateTimer = new LiteTimer();

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		globalEffectNode = new GameObject("[GlobalEffectNode]");
		controlEntityNode = new GameObject("controlEntityNode");
		controlEntityNode.transform.SetParent(globalEffectNode.transform);
		PreloadGlobalEffect();
		darkenStart = false;
		darkenPriority = -1;
		isDarkenFadeout = false;
		darkenIndex = 0;
		bcsAgent = AzurPipelineQualityIDs.BCS;
	}

	private void PreloadGlobalEffect()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(BattleConfigManager.Data.switchEffectName);
		int hashCode = mediaPack.GetVfxPrefab(0).GetHashCode();
		EffectManager.StoreOneByPath(new EffectStoreData
		{
			index = hashCode,
			path = mediaPack.GetVfxPrefab(0),
			count = 1,
			streamLoadPriority = EStreamLoadPriority.PriorityMax,
			priority = EffectManager.EGroupPriority.INVALID
		});
		UnpreloadComponent.AddEffectMark(hashCode, Singleton<GlobalEffectManager>.p_instance.GetHashCode());
		TDMediaPack mediaPack2 = TDMediaPackTable.GetMediaPack(BattleConfigManager.Data.switchExitEffectName);
		int hashCode2 = mediaPack2.GetVfxPrefab(0).GetHashCode();
		EffectManager.StoreOneByPath(new EffectStoreData
		{
			index = hashCode2,
			path = mediaPack2.GetVfxPrefab(0),
			count = 1,
			streamLoadPriority = EStreamLoadPriority.PriorityMax,
			priority = EffectManager.EGroupPriority.INVALID
		});
		UnpreloadComponent.AddEffectMark(hashCode2, Singleton<GlobalEffectManager>.p_instance.GetHashCode());
		int hashCode3 = BattleConfigManager.Data.sceneDarken.GetHashCode();
		EffectManager.StoreOneByPath(new EffectStoreData
		{
			index = hashCode3,
			path = BattleConfigManager.Data.sceneDarken,
			count = 1,
			streamLoadPriority = EStreamLoadPriority.PriorityMax,
			priority = EffectManager.EGroupPriority.INVALID
		});
		UnpreloadComponent.AddEffectMark(hashCode3, Singleton<GlobalEffectManager>.p_instance.GetHashCode());
		TDMediaPack mediaPack3 = TDMediaPackTable.GetMediaPack(BattleConfigManager.Data.enterSkillSwitchEffectName);
		int hashCode4 = mediaPack3.GetVfxPrefab(0).GetHashCode();
		EffectManager.StoreOneByPath(new EffectStoreData
		{
			index = hashCode4,
			path = mediaPack3.GetVfxPrefab(0),
			count = 1,
			streamLoadPriority = EStreamLoadPriority.PriorityMax,
			priority = EffectManager.EGroupPriority.INVALID
		});
		UnpreloadComponent.AddEffectMark(hashCode4, Singleton<GlobalEffectManager>.p_instance.GetHashCode());
		UnpreloadComponent.MarkAllReference();
	}

	public override void Update()
	{
		base.Update();
		_updateTimer.Update(TimeManager.globalTimeAsDouble);
		UpdateSceneDarken();
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			controlEntityNode.transform.position = controllingEntity.entity.transform.position;
			controlEntityNode.transform.rotation = controllingEntity.entity.transform.rotation;
		}
	}

	private void UpdateSceneDarken()
	{
		if (!darkenStart || !Singleton<GlobalEffectManager>.p_instance.darkenEffect.IsValid() || !Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.IsDone)
		{
			return;
		}
		darkenCurveReamin += _updateTimer.deltaTime;
		if (darkenCurveReamin >= darkenCurveTime)
		{
			darkenCurveReamin = darkenCurveTime;
			if (isDarkenFadeout)
			{
				darkenStart = false;
				Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.effectGo.gameObject.SetActive(value: false);
			}
		}
		Singleton<GlobalEffectManager>.p_instance.darkenPropertyBlock.Clear();
		float num = Mathf.Clamp(darkenCurve.Evaluate(darkenCurveReamin / darkenCurveTime), 0f, 1f);
		darkenNowParam = darkenOrigin + (darkenTarget - darkenOrigin) * num;
		Singleton<GlobalEffectManager>.p_instance.darkenPropertyBlock.SetColor(Singleton<GlobalEffectManager>.p_instance.darkenEffectColor, Singleton<GlobalEffectManager>.p_instance.darkenColor);
		Singleton<GlobalEffectManager>.p_instance.darkenPropertyBlock.SetFloat(Singleton<GlobalEffectManager>.p_instance.darkenEffectParam, darkenNowParam);
		Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.effectGo.SetMaterialBlock(Singleton<GlobalEffectManager>.p_instance.darkenPropertyBlock);
	}

	public static int FadeInSceneDarken(int priority, MyCurve curve, int time, Color color, float target)
	{
		if (!Singleton<GlobalEffectManager>.p_instance.darkenEffect.IsValid())
		{
			Singleton<GlobalEffectManager>.p_instance.darkenEffect = EffectManager.GetEffectHandleRef(BattleConfigManager.Data.sceneDarken, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
			{
				effectGo.transform.SetParent(controlEntityNode.transform);
				effectGo.transform.localPosition = Vector3.zero;
				effectGo.transform.localRotation = Quaternion.identity;
				effectGo.gameObject.SetActive(value: true);
				effectGo.Play();
			});
		}
		if (priority < Singleton<GlobalEffectManager>.p_instance.darkenPriority && !Singleton<GlobalEffectManager>.p_instance.isDarkenFadeout)
		{
			return -1;
		}
		Singleton<GlobalEffectManager>.p_instance.darkenPriority = priority;
		Singleton<GlobalEffectManager>.p_instance.isDarkenFadeout = false;
		if (Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.IsDone)
		{
			Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.effectGo.gameObject.SetActive(value: true);
			Singleton<GlobalEffectManager>.p_instance.darkenEffect.effectHandle.effectGo.Play();
		}
		Singleton<GlobalEffectManager>.p_instance.SetSceneDarken(curve, time, color, target);
		return ++Singleton<GlobalEffectManager>.p_instance.darkenIndex;
	}

	public static void FadeOutSceneDarken(int index, MyCurve curve, int time)
	{
		if (index == Singleton<GlobalEffectManager>.p_instance.darkenIndex)
		{
			Singleton<GlobalEffectManager>.p_instance.isDarkenFadeout = true;
			Singleton<GlobalEffectManager>.p_instance.SetSceneDarken(curve, time, Singleton<GlobalEffectManager>.p_instance.darkenColor, 0f);
		}
	}

	private void SetSceneDarken(MyCurve curve, int time, Color color, float target)
	{
		darkenCurve = curve;
		darkenCurveTime = (float)time * 0.001f;
		darkenColor = color;
		darkenCurveReamin = 0f;
		darkenTarget = target;
		darkenOrigin = darkenNowParam;
		darkenPropertyBlock = new MaterialPropertyBlock();
		darkenStart = true;
	}

	public static void SetBSCBright(float bright)
	{
		if (bcsAgent != null)
		{
			bcsAgent.Data.Brightness = bright;
		}
	}

	public static void SetBSCSaturation(float saturation)
	{
		if (bcsAgent != null)
		{
			bcsAgent.Data.Saturation = saturation;
		}
	}

	public static void SetBSCContrast(float contrast)
	{
		if (bcsAgent != null)
		{
			bcsAgent.Data.Contrast = contrast;
		}
	}
}
