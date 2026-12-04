using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class ClientShaderEffectService : IShaderEffectService, IUpdateableService, IService
{
	private HashSet<IShaderEffectHolder> ShaderEffectHolderSet = new HashSet<IShaderEffectHolder>(150);

	private const int MaxRemoveCount = 10;

	private FShaderEffectHandle[] RemoveLerpCtrlList = new FShaderEffectHandle[10];

	private static Dictionary<string, string> m_BrokenMaterials;

	private static Shader m_CharacterShader;

	private static Shader m_CharacterTransShader;

	private static Shader m_WeaponShader;

	private static Shader m_NoDCShader = Shader.Find("gf_shader/vfx/NoDC");

	private static readonly Shader m_VFXShader = Shader.Find("gf_shader/vfx/ProjectX/Effect_Universal");

	public static Color[] EliteColors = new Color[3]
	{
		new Color(0.55f, 0.443f, 0f, 1f),
		new Color(1f, 0.028f, 0.007f, 1f),
		new Color(1f, 0.47f, 0.063f, 1f)
	};

	private static AnimationCurve m_Curve;

	private static int m_BaseMapID = Shader.PropertyToID("_BaseMap");

	private static int m_NormalMapID = Shader.PropertyToID("_BumpMap");

	private static int m_RMOMapID = Shader.PropertyToID("_RMOTex");

	public static Color[] CampColors = new Color[2]
	{
		new Color(0.118f, 0.49f, 0.925f, 1f),
		new Color(0.46f, 0f, 0.03f, 1f)
	};

	public EServiceType ServiceType => World.GetServiceType("ClientShaderEffectService");

	private static AnimationCurve Curve
	{
		get
		{
			if (m_Curve == null)
			{
				m_Curve = new AnimationCurve();
				m_Curve.AddKey(new Keyframe(0f, 1f, 6.3f, 6.3f));
				m_Curve.AddKey(new Keyframe(0.1f, 2f, 0f, 0f));
				m_Curve.AddKey(new Keyframe(1f, 0f, -5.8f, -5.8f));
			}
			return m_Curve;
		}
	}

	public void Initialize()
	{
		m_BrokenMaterials = new Dictionary<string, string>(64);
		m_BrokenMaterials.Add("Pkp_005_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/MG_Pkp/MG_Pkp_005/Materials/MG_Pkp_005_C_01_broken_uber.mat");
		m_BrokenMaterials.Add("Pkp_006_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/MG_Pkp/MG_Pkp_006/Materials/MG_Pkp_006_C_01_broken_uber.mat");
		m_BrokenMaterials.Add("Ump9_003_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/SMG_Ump9/SMG_Ump9_003/Materials/SMG_Ump9_003_C_01_broken_uber.mat");
		m_BrokenMaterials.Add("M1895_007_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/HG_M1895/HG_M1895_007/Materials/HG_M1895_007_C_01_broken_uber.mat");
		m_BrokenMaterials.Add("M1891_003_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/SR_M1891/SR_M1891_003/Materials/SR_M1891_003_C_01_broken_uber.mat");
		m_BrokenMaterials.Add("Ots14_005_C_01", "Assets/GameRes/GameResMobile/Battle/Avatar/Player/AR_Ots14/AR_Ots14_005/Materials/AR_Ots14_005_C_01_broken_uber.mat");
		Texture value = AssetFacade4Battle.LoadAsset<Texture>("Assets/GameRes/GameResMobile/Battle/Avatar/Monster/Common/Textures/Moster_Ice_manual.png");
		Texture value2 = AssetFacade4Battle.LoadAsset<Texture>("Assets/GameRes/GameResMobile/Battle/Avatar/Monster/Common/Textures/Moster_Dissolve_manual.png");
		m_CharacterShader = AssetFacade4Battle.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_uber.shader");
		m_CharacterTransShader = AssetFacade4Battle.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_ubertrans.shader");
		m_WeaponShader = AssetFacade4Battle.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_weapon_uber.shader");
		Shader.SetGlobalTexture("_FreezeTex", value);
		Shader.SetGlobalTexture("_DissolveTex", value2);
		Shader.SetGlobalVector("_FreezeTex_ST", new Vector4(5f, 5f, 0f, 0f));
		Shader.SetGlobalVector("_DissolveTex_ST", new Vector4(1.6f, 1.3f, 0f, 0f));
		Shader.SetGlobalTexture("_GlobalDissolveTex", value2);
		Shader.SetGlobalVector("_GlobalDissolveTex_ST", new Vector4(1.6f, 1.3f, 0f, 0f));
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		ReleaseAll();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public void Update(float deltaTime)
	{
		foreach (IShaderEffectHolder item in ShaderEffectHolderSet)
		{
			OnUpdate(item, deltaTime);
		}
	}

	public void RegisterShaderEffectHandler(IShaderEffectHolder holder)
	{
		if (!ShaderEffectHolderSet.Contains(holder))
		{
			ShaderEffectHolderSet.Add(holder);
		}
	}

	public void UnRegisterShaderEffectHandler(IShaderEffectHolder holder)
	{
		if (ShaderEffectHolderSet.Contains(holder))
		{
			ShaderEffectHolderSet.Remove(holder);
		}
		TryRemoveShaderEffectHolder(holder, force: true);
	}

	public void DisableShaderEffectHandlerUpdate(IShaderEffectHolder holder)
	{
		if (ShaderEffectHolderSet.Contains(holder))
		{
			ShaderEffectHolderSet.Remove(holder);
		}
	}

	private void TryRemoveShaderEffectHolder(IShaderEffectHolder shaderEffectHolder, bool force = false)
	{
		if ((!shaderEffectHolder.ShaderEffectEnabled() && shaderEffectHolder.GetCurrentShaderEffectDic() != null && shaderEffectHolder.GetCurrentShaderEffectDic().Count > 0) | force)
		{
			ReleaseOneShaderEffectHolder(shaderEffectHolder);
			ShaderEffectHolderSet.Remove(shaderEffectHolder);
		}
	}

	private void RemoveHolderShaderEffect(IShaderEffectHolder holder)
	{
		List<FShaderEffectHandle> removalData = holder.GetRemovalData();
		Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic = holder.GetCurrentShaderEffectDic();
		bool flag = true;
		foreach (FShaderEffectHandle item in removalData)
		{
			if (currentShaderEffectDic.TryGetValue(item, out var value))
			{
				if (flag)
				{
					value.Reset();
				}
				else
				{
					value.DoneFunc = null;
					value.Reset();
				}
				CommonObjectPool.Instance().RecycleToPool(ref value);
				currentShaderEffectDic.Remove(item);
			}
		}
		removalData.Clear();
	}

	protected void OnUpdate(IShaderEffectHolder shaderEffectHolder, float deltaTime)
	{
		TryRemoveShaderEffectHolder(shaderEffectHolder);
		PendingShaderEffect(shaderEffectHolder);
		RemoveHolderShaderEffect(shaderEffectHolder);
		UpdateShaderEffect(shaderEffectHolder, deltaTime);
	}

	private void UpdateShaderEffect(IShaderEffectHolder shaderEffectHolder, float deltaTime)
	{
		int num = 0;
		Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic = shaderEffectHolder.GetCurrentShaderEffectDic();
		foreach (KeyValuePair<FShaderEffectHandle, LerpEffectCtrl> item in currentShaderEffectDic)
		{
			if (item.Value != null)
			{
				item.Value.UpdateTime(deltaTime);
				if (item.Value.NeedAutoRelease && item.Value.Done)
				{
					EnsureRemoveListCapacity(num + 1);
					RemoveLerpCtrlList[num++] = item.Key;
				}
			}
		}
		for (int i = 0; i < num; i++)
		{
			FShaderEffectHandle key = RemoveLerpCtrlList[i];
			if (currentShaderEffectDic.TryGetValue(key, out var value))
			{
				value.Reset();
				CommonObjectPool.Instance().RecycleToPool(ref value);
				currentShaderEffectDic.Remove(key);
			}
		}
	}

	private void PendingShaderEffect(IShaderEffectHolder shaderEffectHolder)
	{
		List<FMaterialLerpSetData> pendingData = shaderEffectHolder.GetPendingData();
		if (pendingData == null)
		{
			return;
		}
		foreach (FMaterialLerpSetData item in pendingData)
		{
			OnProcessShaderEffectImmediately(shaderEffectHolder, item);
		}
		shaderEffectHolder.ClearPendingData();
	}

	public void OnProcessShaderEffectImmediately(IShaderEffectHolder shaderEffectHolder, FMaterialLerpSetData setData)
	{
		LerpEffectCtrl lerpEffectCtrl = null;
		switch (setData.effectType)
		{
		case EffectType.Elite:
		{
			LerpEffectCtrl staticEffectCtrl3 = (lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>());
			((StaticEffectCtrl)staticEffectCtrl3).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetEliteType, (Action<LerpEffectCtrl>)DisableEliteEffect);
			((StaticEffectCtrl)staticEffectCtrl3).SetLerpValue(0f);
			break;
		}
		case EffectType.Golden:
		{
			LerpEffectCtrl staticEffectCtrl2 = (lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>());
			((StaticEffectCtrl)staticEffectCtrl2).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetEliteType, (Action<LerpEffectCtrl>)DisableGoldenEffect);
			((StaticEffectCtrl)staticEffectCtrl2).SetLerpValue(2f);
			break;
		}
		case EffectType.Conceal:
			lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<LerpEffectCtrl>();
			lerpEffectCtrl.Init(setData.materials, setData.delayTime, setData.switchDurationTime, EnableConceal, SetConcealLerp, DisableConceal, setData.autoRelease);
			break;
		case EffectType.Attacked:
			lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<LerpEffectCtrl>();
			lerpEffectCtrl.Init(setData.materials, setData.delayTime, setData.switchDurationTime, EnableAttackedEffect, null, DisableAttackedEffect, setData.autoRelease);
			break;
		case EffectType.Entrance:
			((EntranceCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<EntranceCtrl>())).Init(setData.materials, setData.delayTime, setData.switchDurationTime, (Action<LerpEffectCtrl>)EnableEntrance, (Action<EntranceCtrl, float>)SetEntranceLerp, (Action<LerpEffectCtrl>)DisableEntrance, setData.autoRelease);
			break;
		case EffectType.FresnelBuff:
			lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<LerpEffectCtrl>();
			lerpEffectCtrl.Init(setData.materials, setData.delayTime, setData.switchDurationTime, EnableFresnelBuff, null, DisableFresnelBuff, setData.autoRelease);
			break;
		case EffectType.StrengthFresnel:
			lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<LerpEffectCtrl>();
			lerpEffectCtrl.Init(setData.materials, setData.delayTime, setData.switchDurationTime, EnableStrengthFresnel, null, DisableStrengthFresnel, setData.autoRelease);
			break;
		case EffectType.DitherAlpha:
			((StaticEffectCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>())).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetFadeToDitherAlpha, (Action<LerpEffectCtrl>)DisableDitherAlpha);
			break;
		case EffectType.ClothBroken:
		{
			LerpEffectCtrl staticEffectCtrl = (lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>());
			((StaticEffectCtrl)staticEffectCtrl).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetClothBrokenValue, (Action<LerpEffectCtrl>)DisableClothBroken);
			EnableClothBroken(staticEffectCtrl);
			break;
		}
		case EffectType.MuzzleEmission:
			((StaticEffectCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>())).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetMuzzleEmissionLerp, (Action<LerpEffectCtrl>)null);
			break;
		case EffectType.Dissolve:
			lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<LerpEffectCtrl>();
			lerpEffectCtrl.Init(setData.materials, setData.delayTime, setData.switchDurationTime, EnableDissolve, SetDissolveLerp, DisableDissolve, setData.autoRelease);
			break;
		case EffectType.CampOutline:
			((StaticEffectCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>())).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetCampIsEnemy, (Action<LerpEffectCtrl>)DisableCampOutline);
			break;
		case EffectType.Freeze:
			((FreezeCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<FreezeCtrl>())).Init(setData.materials, setData.delayTime, 0.5f, (Action<LerpEffectCtrl>)EnableFreeze, (Action<FreezeCtrl, float>)SetFreezeLerp, (Action<LerpEffectCtrl>)DisableFreeze, false);
			break;
		case EffectType.Distortion:
			((StaticEffectCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<StaticEffectCtrl>())).Init(setData.materials, (Action<LerpEffectCtrl, float>)SetDistortion, (Action<LerpEffectCtrl>)null);
			break;
		case EffectType.Holographic:
			((HolographicLerpCtrl)(lerpEffectCtrl = CommonObjectPool.Instance().GetOneObject<HolographicLerpCtrl>())).Init(setData.materials, setData.delayTime, setData.switchDurationTime, (Action<LerpEffectCtrl>)EnableHolographic, (Action<LerpEffectCtrl, float>)SetHolographic, (Action<LerpEffectCtrl>)DisableHolographic, setData.autoRelease, setData.animationCurve);
			break;
		}
		if (lerpEffectCtrl != null)
		{
			shaderEffectHolder.GetCurrentShaderEffectDic().TryAdd(setData.handle, lerpEffectCtrl);
		}
	}

	private static bool CheckIsCharacterShader(Material mat)
	{
		if (!(mat.shader == m_CharacterShader))
		{
			return mat.shader == m_NoDCShader;
		}
		return true;
	}

	private static bool CheckIsWeaponShader(Material mat)
	{
		return mat.shader == m_WeaponShader;
	}

	private static bool CheckIsCharacterTransShader(Material mat)
	{
		return mat.shader == m_CharacterTransShader;
	}

	private static void ResetCharacterEffectsLerp(Material mat)
	{
		if (mat.HasProperty(ShaderEffectUtils.FreezeLerpID))
		{
			mat.SetFloat(ShaderEffectUtils.FreezeLerpID, 0f);
		}
		if (mat.HasProperty(ShaderEffectUtils.FresnelWidthID))
		{
			mat.SetFloat(ShaderEffectUtils.FresnelWidthID, 0f);
		}
		if (mat.HasProperty(ShaderEffectUtils.DissolveIntensityID))
		{
			mat.SetFloat(ShaderEffectUtils.DissolveIntensityID, 0f);
		}
		if (mat.HasProperty(ShaderEffectUtils.GlitchIntensityID))
		{
			mat.SetFloat(ShaderEffectUtils.GlitchIntensityID, 0f);
		}
	}

	private static bool CheckCharacterEffectsValue(Material mat)
	{
		bool num = !mat.HasProperty(ShaderEffectUtils.FreezeLerpID) || mat.GetFloat(ShaderEffectUtils.FreezeLerpID) < 0.01f;
		bool flag = !mat.HasProperty(ShaderEffectUtils.FresnelWidthID) || mat.GetFloat(ShaderEffectUtils.FresnelWidthID) < 0.01f;
		bool flag2 = !mat.HasProperty(ShaderEffectUtils.StrengthFresnelWidthID) || mat.GetFloat(ShaderEffectUtils.StrengthFresnelWidthID) < 0.01f;
		bool flag3 = !mat.HasProperty(ShaderEffectUtils.DissolveIntensityID) || mat.GetFloat(ShaderEffectUtils.DissolveIntensityID) < 0.01f;
		bool flag4 = !mat.HasProperty(ShaderEffectUtils.GlitchIntensityID) || mat.GetFloat(ShaderEffectUtils.GlitchIntensityID) < 0.01f;
		bool flag5 = !mat.HasProperty(ShaderEffectUtils.DitherAlphaID) || mat.GetFloat(ShaderEffectUtils.DitherAlphaID) > 0.99f;
		return num & flag & flag3 & flag4 & flag5 & flag2;
	}

	private static void EnableDissolve(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				if (material.shader.name.Contains("enemy"))
				{
					SetKeywordState(material, ShaderEffectUtils.ConcealKeyword, enable: false);
					SetKeywordState(material, ShaderEffectUtils.FreezeKeyword, enable: false);
					SetKeywordState(material, ShaderEffectUtils.DissolveKeyword, enable: true);
				}
				else if (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material) || CheckIsWeaponShader(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: true);
				}
			}
		}
	}

	private static void DisableDissolve(LerpEffectCtrl controller)
	{
		SetDissolveLerp(controller, 0f);
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				continue;
			}
			if (material.shader.name.Contains("enemy"))
			{
				SetKeywordState(material, ShaderEffectUtils.DissolveKeyword, enable: false);
				continue;
			}
			material.SetFloat(ShaderEffectUtils.DissolveIntensityID, 0f);
			if (CheckCharacterEffectsValue(material))
			{
				SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: false);
			}
		}
	}

	private static void SetDissolveLerp(LerpEffectCtrl controller, float lerpValue)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.DissolveIntensityID, lerpValue);
			}
		}
	}

	private static void EnableConceal(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !(material.shader == m_VFXShader) && material.renderQueue <= 2999)
			{
				SetKeywordState(material, ShaderEffectUtils.ConcealKeyword, enable: true);
				material.renderQueue = 1950;
			}
		}
	}

	private static void DisableConceal(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !(material.shader == m_VFXShader) && material.renderQueue <= 2999)
			{
				SetKeywordState(material, ShaderEffectUtils.ConcealKeyword, enable: false);
				material.renderQueue = -1;
			}
		}
	}

	private static void SetConcealLerp(LerpEffectCtrl controller, float lerpValue)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.ConcealLerpID, lerpValue);
			}
		}
	}

	private static void EnableEliteEffect(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.EnableKeyword(ShaderEffectUtils.FresnelInnerKeyword);
				material.SetFloat(ShaderEffectUtils.FresnelPowerID, 4.86f);
				material.SetFloat(ShaderEffectUtils.FresnelIntensityID, 12.1f);
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, 0.659f);
			}
		}
	}

	private static void DisableEliteEffect(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.DisableKeyword(ShaderEffectUtils.FresnelInnerKeyword);
				material.SetFloat(ShaderEffectUtils.FresnelPowerID, 0.01f);
				material.SetFloat(ShaderEffectUtils.FresnelIntensityID, 1f);
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, -0.01f);
			}
		}
	}

	private static void DisableGoldenEffect(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.DisableKeyword(ShaderEffectUtils.FresnelInnerKeyword);
				material.SetFloat(ShaderEffectUtils.FresnelPowerID, 0.01f);
				material.SetFloat(ShaderEffectUtils.FresnelIntensityID, 1f);
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, -0.01f);
				material.SetFloat(ShaderEffectUtils.GoldLerpID, 0f);
			}
		}
	}

	private static void SetEliteColor(Material mat, int eliteType)
	{
		mat.SetColor(ShaderEffectUtils.FresnelColorID, EliteColors[eliteType]);
		if (eliteType == 2)
		{
			mat.SetFloat(ShaderEffectUtils.GoldLerpID, 1f);
		}
		else
		{
			mat.SetFloat(ShaderEffectUtils.GoldLerpID, 0f);
		}
	}

	private static void SetEliteType(LerpEffectCtrl controller, float eliteType)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		if (!staticEffectCtrl.EffectState)
		{
			EnableEliteEffect(controller);
			staticEffectCtrl.EffectState = true;
		}
		int eliteType2 = (int)eliteType;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				SetEliteColor(material, eliteType2);
			}
		}
	}

	private static void EnableAttackedEffect(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.EnableKeyword(ShaderEffectUtils.FresnelInnerKeyword);
				material.EnableKeyword(ShaderEffectUtils.BeAttackedKeyword);
				material.SetFloat(ShaderEffectUtils.TimeStampID, Time.time);
				material.SetColor(ShaderEffectUtils.AttackedColorID, new Color(1f, 0f, 0f, 1f));
				material.SetFloat(ShaderEffectUtils.FresnelPowerID, 0.55f);
				material.SetFloat(ShaderEffectUtils.FresnelIntensityID, 8f);
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, -1f);
			}
		}
	}

	private static void DisableAttackedEffect(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.DisableKeyword(ShaderEffectUtils.FresnelInnerKeyword);
				material.DisableKeyword(ShaderEffectUtils.BeAttackedKeyword);
			}
		}
	}

	private static void EnableFreeze(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				if (material.shader.name.Contains("enemy"))
				{
					SetKeywordState(material, ShaderEffectUtils.FreezeKeyword, enable: true);
				}
				else if (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: true);
				}
			}
		}
	}

	private static void DisableFreeze(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				continue;
			}
			material.SetFloat(ShaderEffectUtils.FreezeLerpID, 0f);
			if (material.shader.name.Contains("enemy"))
			{
				SetKeywordState(material, ShaderEffectUtils.FreezeKeyword, enable: false);
				continue;
			}
			material.SetFloat(ShaderEffectUtils.FreezeLerpID, 0f);
			if (CheckCharacterEffectsValue(material))
			{
				SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: false);
			}
		}
	}

	private static void SetFreezeLerp(FreezeCtrl controller, float lerpValue)
	{
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.FreezeLerpID, lerpValue);
				if (material.shader.name.Contains("enemy"))
				{
					material.SetVector(ShaderEffectUtils.UVFlowSpeedID, Vector4.Lerp(controller.OriginUVFlow[i], Vector4.zero, lerpValue));
				}
			}
		}
	}

	private static void EnableEntrance(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material)))
			{
				SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: true);
			}
		}
	}

	private static void DisableEntrance(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.GlitchIntensityID, 0f);
				if (CheckCharacterEffectsValue(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: false);
				}
			}
		}
	}

	private static void SetEntranceLerp(EntranceCtrl controller, float lerpValue)
	{
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.GlitchIntensityID, Curve.Evaluate(lerpValue));
			}
		}
	}

	private static void EnableFresnelBuff(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !material.name.Contains("faceuber") && (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material)))
			{
				SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: true);
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, 0.5f);
				if (material.name.Contains("_hair"))
				{
					material.SetFloat(ShaderEffectUtils.FresnelDistID, 0.175f);
				}
			}
		}
	}

	private static void DisableFresnelBuff(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.FresnelWidthID, 0f);
				if (CheckCharacterEffectsValue(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: false);
				}
			}
		}
	}

	private static void EnableStrengthFresnel(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !material.name.Contains("faceuber"))
			{
				if (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: true);
				}
				material.SetFloat(ShaderEffectUtils.StrengthFresnelWidthID, 0.5f);
				material.SetFloat(ShaderEffectUtils.StrengthFresnelTimeStampID, Time.time);
				if (material.name.Contains("_hair"))
				{
					material.SetFloat(ShaderEffectUtils.FresnelDistID, 0.175f);
				}
			}
		}
	}

	private static void DisableStrengthFresnel(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.StrengthFresnelWidthID, 0f);
				if (CheckCharacterEffectsValue(material))
				{
					SetKeywordState(material, ShaderEffectUtils.CharacterEffectName, enable: false);
				}
			}
		}
	}

	private static void EnableDitherAlpha(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				SetPassState(material, ShaderEffectUtils.GFOutlinePass, enable: false);
				SetKeywordState(material, ShaderEffectUtils.TransparentKeyword, enable: true);
				material.SetInt("_BlendSrc", 5);
				material.SetInt("_BlendDst", 10);
				material.SetFloat(ShaderEffectUtils.TransparentAlphaID, 0f);
				material.renderQueue = 3000;
			}
		}
	}

	private static void DisableDitherAlpha(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				SetPassState(material, ShaderEffectUtils.GFOutlinePass, enable: true);
				SetKeywordState(material, ShaderEffectUtils.TransparentKeyword, enable: false);
				material.SetInt("_BlendSrc", 1);
				material.SetInt("_BlendDst", 0);
				material.SetFloat(ShaderEffectUtils.TransparentAlphaID, 1f);
				material.renderQueue = -1;
			}
		}
	}

	private static void SetFadeToDitherAlpha(LerpEffectCtrl controller, float lerpValue)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		if (lerpValue > 0.99f)
		{
			if (staticEffectCtrl.EffectState)
			{
				DisableDitherAlpha(controller);
				staticEffectCtrl.EffectState = false;
			}
			return;
		}
		if (!staticEffectCtrl.EffectState)
		{
			EnableDitherAlpha(controller);
			staticEffectCtrl.EffectState = true;
		}
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.TransparentAlphaID, lerpValue);
			}
		}
	}

	private static bool CheckInBrokenDic(string matName, out Material targetMaterial)
	{
		foreach (KeyValuePair<string, string> brokenMaterial in m_BrokenMaterials)
		{
			if (matName.Contains(brokenMaterial.Key))
			{
				targetMaterial = AssetFacade4Battle.LoadAsset<Material>(brokenMaterial.Value);
				return true;
			}
		}
		targetMaterial = null;
		return false;
	}

	private static void EnableClothBroken(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !CheckInBrokenDic(material.name, out var _) && (material.name.Contains("C_02") || material.name.Contains("C_03")) && (CheckIsCharacterShader(material) || CheckIsCharacterTransShader(material)))
			{
				material.SetFloat(ShaderEffectUtils.ClothBrokenValueID, 0f);
				SetKeywordState(material, ShaderEffectUtils.ClothBrokenName, enable: true);
				material.SetShaderPassEnabled("GFOutline", enabled: false);
			}
		}
	}

	private static void DisableClothBroken(LerpEffectCtrl controller)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		for (int i = 0; i < staticEffectCtrl.TargetMaterials.Length; i++)
		{
			Material material = staticEffectCtrl.TargetMaterials[i];
			if (!(material == null) && !CheckInBrokenDic(material.name, out var _) && (material.name.Contains("C_02") || material.name.Contains("C_03")))
			{
				material.shader = (staticEffectCtrl.IsTransparent[i] ? m_CharacterTransShader : m_CharacterShader);
				material.SetFloat(ShaderEffectUtils.ClothBrokenValueID, 0f);
				material.SetShaderPassEnabled("GFOutline", enabled: true);
				SetKeywordState(material, ShaderEffectUtils.ClothBrokenName, enable: false);
			}
		}
	}

	private static void EnableNoDC(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null) && !CheckInBrokenDic(material.name, out var _) && (material.name.Contains("C_02") || material.name.Contains("C_03")))
			{
				material.shader = m_NoDCShader;
			}
		}
	}

	private static void DisableNoDC(LerpEffectCtrl controller)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		if (staticEffectCtrl == null)
		{
			return;
		}
		for (int i = 0; i < staticEffectCtrl.TargetMaterials.Length; i++)
		{
			Material material = staticEffectCtrl.TargetMaterials[i];
			if (!(material == null) && !CheckInBrokenDic(material.name, out var _) && (material.name.Contains("C_02") || material.name.Contains("C_03")))
			{
				material.shader = (staticEffectCtrl.IsTransparent[i] ? m_CharacterTransShader : m_CharacterShader);
				SetKeywordState(material, ShaderEffectUtils.ClothBrokenName, enable: true);
			}
		}
	}

	private static void CheckTexture(Material mat, Material brokenMat, int textureID, Dictionary<Texture, Texture> dic)
	{
		Texture texture = mat.GetTexture(textureID);
		if (texture == null)
		{
			return;
		}
		if (dic.TryGetValue(texture, out var value))
		{
			mat.SetTexture(textureID, value);
			return;
		}
		Texture texture2 = brokenMat.GetTexture(textureID);
		if (texture2 != texture)
		{
			dic.Add(texture, texture2);
			mat.SetTexture(textureID, texture2);
		}
	}

	private static void SetClothBrokenValue(LerpEffectCtrl controller, float lerpValue)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		if (lerpValue < 0.01f)
		{
			DisableClothBroken(controller);
			return;
		}
		Material[] targetMaterials;
		if (lerpValue > 0.99f)
		{
			bool flag = false;
			targetMaterials = controller.TargetMaterials;
			for (int i = 0; i < targetMaterials.Length; i++)
			{
				if (targetMaterials[i].shader != m_NoDCShader)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				EnableNoDC(controller);
			}
			return;
		}
		bool flag2 = false;
		targetMaterials = controller.TargetMaterials;
		for (int i = 0; i < targetMaterials.Length; i++)
		{
			if (targetMaterials[i].shader == m_NoDCShader)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			DisableNoDC(controller);
		}
		EnableClothBroken(controller);
		for (int j = 0; j < controller.TargetMaterials.Length; j++)
		{
			Material material = controller.TargetMaterials[j];
			if (material == null || (material.shader != m_CharacterShader && material.shader != m_CharacterTransShader && material.shader != m_NoDCShader))
			{
				continue;
			}
			if (!CheckInBrokenDic(material.name, out var targetMaterial))
			{
				if (material.name.Contains("C_02") || material.name.Contains("C_03"))
				{
					material.SetFloat(ShaderEffectUtils.ClothBrokenValueID, lerpValue);
				}
				continue;
			}
			if (staticEffectCtrl.ChangedTextures == null)
			{
				staticEffectCtrl.ChangedTextures = new Dictionary<Texture, Texture>();
			}
			if (lerpValue > 0.45f)
			{
				CheckTexture(material, targetMaterial, m_BaseMapID, staticEffectCtrl.ChangedTextures);
				CheckTexture(material, targetMaterial, m_NormalMapID, staticEffectCtrl.ChangedTextures);
				CheckTexture(material, targetMaterial, m_RMOMapID, staticEffectCtrl.ChangedTextures);
				material.shader = m_CharacterTransShader;
				material.renderQueue = 1980;
				material.EnableKeyword(ShaderEffectUtils.CharacterAlphaClip);
				continue;
			}
			Texture texture = material.GetTexture(m_BaseMapID);
			Texture texture2 = material.GetTexture(m_NormalMapID);
			Texture texture3 = material.GetTexture(m_RMOMapID);
			foreach (KeyValuePair<Texture, Texture> changedTexture in staticEffectCtrl.ChangedTextures)
			{
				if (changedTexture.Value == texture)
				{
					material.SetTexture(m_BaseMapID, changedTexture.Key);
				}
				else if (changedTexture.Value == texture2)
				{
					material.SetTexture(m_NormalMapID, changedTexture.Key);
				}
				else if (changedTexture.Value == texture3)
				{
					material.SetTexture(m_RMOMapID, changedTexture.Key);
				}
			}
			material.renderQueue = -1;
			material.DisableKeyword(ShaderEffectUtils.CharacterAlphaClip);
			material.shader = (staticEffectCtrl.IsTransparent[j] ? m_CharacterTransShader : m_CharacterShader);
		}
	}

	private static void SetMuzzleEmissionLerp(LerpEffectCtrl controller, float lerpValue)
	{
		_ = (StaticEffectCtrl)controller;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.MuzzleLerpID, lerpValue);
			}
		}
	}

	private static void SetDistortion(LerpEffectCtrl controller, float lerpValue)
	{
		_ = (StaticEffectCtrl)controller;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null) && material.shader.name.Contains("distortion"))
			{
				material.SetFloat(ShaderEffectUtils.IntensityID, lerpValue);
			}
		}
	}

	private static void EnableCampOutline(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				if (material.name.Contains("_H_"))
				{
					material.SetFloat(ShaderEffectUtils.CampFresnelWidthName, 0.05f);
				}
				SetKeywordState(material, ShaderEffectUtils.CampOutlineName, enable: true);
			}
		}
	}

	private static void SetCampOutlineColor(Material mat, int campType)
	{
		mat.SetColor(ShaderEffectUtils.CampFresnelColorID, CampColors[campType]);
	}

	private static void DisableCampOutline(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (!(material == null))
			{
				SetKeywordState(material, ShaderEffectUtils.CampOutlineName, enable: false);
			}
		}
	}

	private static void SetCampIsEnemy(LerpEffectCtrl controller, float isEnemy)
	{
		StaticEffectCtrl staticEffectCtrl = (StaticEffectCtrl)controller;
		if (!staticEffectCtrl.EffectState)
		{
			EnableCampOutline(controller);
			staticEffectCtrl.EffectState = true;
		}
		int campType = (int)isEnemy;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				SetCampOutlineColor(material, campType);
			}
		}
	}

	public static void EnableHolographic(LerpEffectCtrl controller)
	{
		HolographicLerpCtrl holographicLerpCtrl = controller as HolographicLerpCtrl;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.DissolveValueID, holographicLerpCtrl._curve?.Evaluate(0f) ?? 0f);
			}
		}
	}

	public static void DisableHolographic(LerpEffectCtrl controller)
	{
		HolographicLerpCtrl holographicLerpCtrl = controller as HolographicLerpCtrl;
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.DissolveValueID, holographicLerpCtrl._curve?.Evaluate(holographicLerpCtrl._curve?.GetInitDuration() ?? 0f) ?? 0f);
			}
		}
	}

	public static void SetHolographic(LerpEffectCtrl controller, float value)
	{
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (!(material == null))
			{
				material.SetFloat(ShaderEffectUtils.DissolveValueID, value);
			}
		}
	}

	private static void SetKeywordState(Material mat, string keyWord, bool enable)
	{
		if (enable)
		{
			mat.EnableKeyword(keyWord);
		}
		else
		{
			mat.DisableKeyword(keyWord);
		}
	}

	private static void SetPassState(Material mat, string passName, bool enable)
	{
		mat.SetShaderPassEnabled(passName, enable);
	}

	public void UpdateOneController(LerpEffectCtrl effectController, float elapseTime)
	{
		effectController.UpdateTime(elapseTime);
		if (!effectController.Done)
		{
			return;
		}
		foreach (IShaderEffectHolder item in ShaderEffectHolderSet)
		{
			Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic = item.GetCurrentShaderEffectDic();
			bool flag = false;
			FShaderEffectHandle key = default;
			foreach (KeyValuePair<FShaderEffectHandle, LerpEffectCtrl> item2 in currentShaderEffectDic)
			{
				if (item2.Value == effectController)
				{
					flag = true;
					key = item2.Key;
					break;
				}
			}
			if (flag)
			{
				currentShaderEffectDic.Remove(key);
				CommonObjectPool.Instance().RecycleToPool(ref effectController);
				break;
			}
		}
	}

	public void ReleaseAll(bool needDoneFunc = true)
	{
		foreach (IShaderEffectHolder item in ShaderEffectHolderSet)
		{
			if (item == null)
			{
				continue;
			}
			Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic = item.GetCurrentShaderEffectDic();
			foreach (LerpEffectCtrl value in currentShaderEffectDic.Values)
			{
				if (needDoneFunc)
				{
					value.Reset();
				}
				else
				{
					value.DoneFunc = null;
					value.Reset();
				}
				LerpEffectCtrl obj = value;
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			item.GetRemovalData()?.Clear();
			currentShaderEffectDic.Clear();
		}
		ShaderEffectHolderSet.Clear();
	}

	public void ReleaseOneShaderEffectHolder(IShaderEffectHolder effectHolder, bool needDoneFunc = true)
	{
		if (!ShaderEffectHolderSet.TryGetValue(effectHolder, out var actualValue))
		{
			return;
		}
		Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic = actualValue.GetCurrentShaderEffectDic();
		foreach (LerpEffectCtrl value in currentShaderEffectDic.Values)
		{
			if (needDoneFunc)
			{
				value.Reset();
			}
			else
			{
				value.DoneFunc = null;
				value.Reset();
			}
			LerpEffectCtrl obj = value;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		currentShaderEffectDic.Clear();
	}

	private void EnsureRemoveListCapacity(int requiredCapacity)
	{
		if (RemoveLerpCtrlList.Length < requiredCapacity)
		{
			int newSize = math.max(RemoveLerpCtrlList.Length * 2, requiredCapacity);
			Array.Resize(ref RemoveLerpCtrlList, newSize);
		}
	}
}
