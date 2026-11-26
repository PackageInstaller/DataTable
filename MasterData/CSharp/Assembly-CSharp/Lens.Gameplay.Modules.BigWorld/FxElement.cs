using System.Collections.Generic;
using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class FxElement : BaseElement
{
	private EFxElementType m_fxElementType;

	private MyVector3 m_myVector3Param1 = MyVector3.zero;

	private CameraShakeType m_shakeType;

	private List<MyVector3> m_rotationList = new List<MyVector3>(1);

	private List<MyVector3> m_offsetList = new List<MyVector3>(1);

	private List<MyVector3> m_frameDataInfoList = new List<MyVector3>(1);

	private MyFloat m_floatParam1 = 1;

	private MyFloat m_floatParam2 = 1;

	private MyFloat m_floatParam3 = 1;

	private MyFloat m_floatParam4 = 1;

	private bool m_flag1;

	private int m_intParam1;

	private int m_intParam2;

	private int m_intParam3;

	private int m_intParam4;

	private int m_currentFrame;

	private ConfigMyCurve blurCurve;

	private MyVector3 m_posFreParam;

	private MyVector3 m_posAmpParam;

	private MyVector3 m_rotFreParam;

	private MyVector3 m_rotAmpParam;

	private bool isRandom;

	private MyFloat m_dampingTime = 0;

	private CollisionInfo m_collisionInfo;

	private bool isMainControl;

	private TDamageElementParams.EDamageRotateType m_rotateType;

	private float m_displacementRotation;

	private TDamageElementParams.EEntityRotateType m_entityRotateType;

	private int m_selectKnockId;

	private int m_selectKnockIndex;

	private int m_knockBackForce;

	private bool m_isModifyKnockBackConfig;

	private Vector3 m_groundCurveRatio;

	private Vector3 m_airCurveRatio;

	private bool m_isLimitHeight;

	private float m_limitHeight;

	private float m_limitFallSpeed;

	private bool m_disableBoneShake;

	private bool useConfigHeight;

	private float damageEffectHeight = 1f;

	private TDamageElementParams.HitType m_hitType;

	private float m_amp;

	private List<string> m_selectKnockConfig;

	private Vector3 m_attackerPosition;

	private Vector3 m_attackerForward;

	private bool m_setAttackerParam;

	public override bool BeforeExecute()
	{
		isMainControl = false;
		if (m_fxElementType == EFxElementType.CameraShake)
		{
			if (attacker.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform)
			{
				return false;
			}
			EEntityBackgroundState eEntityBackgroundState = p_attacker.GetData<AliveData>()?.GetBackgroundState() ?? EEntityBackgroundState.None;
			isMainControl = eEntityBackgroundState == EEntityBackgroundState.Controlling;
			if (eEntityBackgroundState != EEntityBackgroundState.Controlling)
			{
				return false;
			}
			return true;
		}
		return base.BeforeExecute();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (isMainControl)
		{
			AliveData data = p_attacker.GetData<AliveData>();
			if (data == null || data.GetBackgroundState() != EEntityBackgroundState.Controlling)
			{
				CameraManager.GetTactics()?.StopShakeCamera();
				free = true;
			}
		}
		m_currentFrame++;
		if (m_intParam1 > 0 && m_currentFrame >= m_intParam1)
		{
			_ = m_fxElementType;
			_ = 1;
		}
		if (m_currentFrame >= m_intParam2)
		{
			free = true;
		}
	}

	public override void PreRemoteExecute()
	{
		CameraShake();
		base.PreRemoteExecute();
	}

	public override void ExecuteEffect()
	{
		base.ExecuteEffect();
		if (m_fxElementType == EFxElementType.CameraShake)
		{
			if (p_attacker.GetEntity<AliveEntity>().data.isMainControl && isRemote)
			{
				return;
			}
			CameraShake();
		}
		_ = m_fxElementType;
		_ = 1;
		if (m_fxElementType == EFxElementType.RadialBlur)
		{
			float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			RadialBlurInfo value = default;
			value.time = num / 1000.ToFloat();
			value.center = p_executeData.transform.position + p_executeData.transform.rotation * m_posAmpParam;
			value.blurType = m_intParam1;
			value.blurIterations = m_intParam2;
			value.blurScale = m_floatParam1;
			value.radialBlurDir = m_intParam3;
			value.radialBlurScale = m_floatParam2;
			value.radialBlurIteration = m_intParam4;
			value.range1 = m_myVector3Param1.x;
			value.range1FallOff = m_myVector3Param1.y;
			value.range2 = m_myVector3Param1.z;
			value.range2FallOff = m_floatParam3;
			value.intensity = m_floatParam4;
			value.blurCurve = blurCurve;
			p_executeData.setRadialBlurHandle.Invoke(value);
		}
		if (m_fxElementType == EFxElementType.BoneShaker)
		{
			using BoneShakeTransmitArgs boneShakeTransmitArgs = ClassManager.Get<BoneShakeTransmitArgs>();
			boneShakeTransmitArgs.dir = p_executeData.transform.TransformDirection(m_myVector3Param1);
			boneShakeTransmitArgs.shakeTime = (float)m_intParam2 / 1000f;
			boneShakeTransmitArgs.shakeRange = m_floatParam1;
			boneShakeTransmitArgs.bodyPart = (EBodyPart)m_intParam1;
			p_executor.entity.Transmit(ETransmitType.BoneShaker, boneShakeTransmitArgs);
		}
		if (m_fxElementType == EFxElementType.KnockUp)
		{
			HitEffectUtility.ExecuteKnockBack(CreateExecuteKnockBackArgs());
		}
	}

	protected void CameraShake()
	{
		if ((p_source.entity as AliveEntity).data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && (m_shakeType == CameraShakeType.Random || m_shakeType == CameraShakeType.NoiseProfiler))
		{
			float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			num /= 1000f;
			CameraShakeData shakeData = default;
			shakeData.amplitudeGain = m_floatParam1;
			shakeData.frequencyGain = m_floatParam2;
			shakeData.offset = m_myVector3Param1;
			shakeData.time = num;
			shakeData.fadeOut = m_intParam1 / 1000.ToFloat();
			shakeData.posFreParam = m_posFreParam;
			shakeData.posAmpParam = m_posAmpParam;
			shakeData.rotFreParam = m_rotFreParam;
			shakeData.rotAmpParam = m_rotAmpParam;
			shakeData.type = (int)m_shakeType;
			shakeData.time = num;
			shakeData.isRandom = isRandom;
			shakeData.m_dampingTime = m_dampingTime;
			int entityId = controllingEntity.entity.data.entityId;
			if (entityId == p_attackerData?.entityId || entityId == p_executeData?.entityId || m_flag1)
			{
				CameraManager.GetTactics()?.ShakeCamera(shakeData, num);
			}
		}
	}

	public void SetAttackerCacheInfo(Vector3 attackerPosition, Vector3 attackerForward)
	{
		m_setAttackerParam = true;
		m_attackerPosition = attackerPosition;
		m_attackerForward = attackerForward;
	}

	private ExecuteKnockBackArgs CreateExecuteKnockBackArgs()
	{
		Vector3 attackerPosition = (m_setAttackerParam ? m_attackerPosition : p_attacker.entity.transform.position);
		Vector3 attackerForward = (m_setAttackerParam ? m_attackerForward : p_attacker.entity.transform.forward);
		ExecuteKnockBackArgs executeKnockBackArgs = ClassManager.Get<ExecuteKnockBackArgs>();
		executeKnockBackArgs.SetValue(p_attackerData, p_executeData, p_executor, attackerPosition, m_entityRotateType, m_rotateType, useAttackerCacheInfo: true, attackerForward, m_displacementRotation, m_selectKnockId, m_knockBackForce, m_groundCurveRatio, elementConfigId, 0, m_isModifyKnockBackConfig, m_airCurveRatio, m_isLimitHeight, m_limitHeight, m_limitFallSpeed, TDamageElementParams.HitType.None, hitIgnoreTimeScale: false, 0uL);
		return executeKnockBackArgs;
	}

	public override void SetCurrentCollisionInfo(CollisionInfo collisionInfo)
	{
		m_collisionInfo = collisionInfo;
	}

	public override CollisionInfo GetCurrentCollisionInfo()
	{
		return m_collisionInfo;
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTFxElementParams configTFxElementParams = param.ReadAs<ConfigTFxElementParams>();
		ParseBase(configTFxElementParams, source, verifyInfo);
		ConfigTFxElementParams configTFxElementParams2 = configTFxElementParams;
		m_rotationList.Clear();
		m_offsetList.Clear();
		m_frameDataInfoList.Clear();
		m_fxElementType = configTFxElementParams2.fxElementType;
		m_currentFrame = 0;
		if (m_fxElementType == EFxElementType.CameraShake)
		{
			m_floatParam1 = configTFxElementParams2.floatParam1;
			m_floatParam2 = configTFxElementParams2.floatParam2;
			m_myVector3Param1 = configTFxElementParams2.myVector3Param1;
			m_flag1 = configTFxElementParams2.flag;
			m_intParam1 = configTFxElementParams2.intParam1;
			m_shakeType = configTFxElementParams2.shakeType;
			if (m_shakeType == CameraShakeType.Custom)
			{
				for (int i = 0; i < configTFxElementParams2.rotationList.Count; i++)
				{
					m_rotationList.Add(configTFxElementParams2.rotationList[i]);
					m_offsetList.Add(configTFxElementParams2.offsetList[i]);
					m_frameDataInfoList.Add(configTFxElementParams2.frameDataInfoList[i]);
				}
			}
			else if (m_shakeType == CameraShakeType.NoiseProfiler)
			{
				m_posAmpParam = configTFxElementParams2.posAmpParam;
				m_posFreParam = configTFxElementParams2.posFreParam;
				m_rotAmpParam = configTFxElementParams2.rotAmpParam;
				m_rotFreParam = configTFxElementParams2.rotFreParam;
				isRandom = configTFxElementParams2.isRandom;
				m_dampingTime = configTFxElementParams2.m_dampingTime;
			}
		}
		if (m_fxElementType == EFxElementType.Flash)
		{
			isLasting = true;
			m_myVector3Param1 = configTFxElementParams2.myVector3Param1;
			m_intParam1 = configTFxElementParams2.intParam1;
		}
		if (m_fxElementType == EFxElementType.RadialBlur)
		{
			m_floatParam1 = configTFxElementParams2.floatParam1;
			m_floatParam2 = configTFxElementParams2.floatParam2;
			m_myVector3Param1 = configTFxElementParams2.myVector3Param1;
			m_floatParam3 = configTFxElementParams2.floatParam3;
			m_floatParam4 = configTFxElementParams2.floatParam4;
			m_posAmpParam = configTFxElementParams2.posAmpParam;
			m_intParam1 = configTFxElementParams2.intParam1;
			m_intParam2 = configTFxElementParams2.intParam2;
			m_intParam3 = configTFxElementParams2.intParam3;
			m_intParam4 = configTFxElementParams2.intParam4;
			blurCurve = configTFxElementParams2.curveParam1;
		}
		if (m_fxElementType == EFxElementType.BoneShaker)
		{
			m_floatParam1 = configTFxElementParams2.floatParam1;
			m_intParam1 = configTFxElementParams2.intParam1;
			m_intParam2 = configTFxElementParams2.intParam2;
			m_myVector3Param1 = configTFxElementParams2.myVector3Param1;
		}
		if (m_fxElementType == EFxElementType.KnockUp)
		{
			ParseKnockUpParam(param.ReadAs<ConfigTFxElementParams>());
		}
	}

	private void ParseKnockUpParam(ConfigTFxElementParams param)
	{
		if (!(param == null))
		{
			m_selectKnockId = param.knockBackId;
			m_knockBackForce = param.knockBackForce;
			m_isModifyKnockBackConfig = param.isModifyKnockBackConfig;
			m_entityRotateType = param.entityRotateType;
			m_rotateType = param.rotateType;
			m_displacementRotation = param.displacementRotation;
			m_groundCurveRatio = param.groundCurveRatio;
			m_airCurveRatio = param.airCurveRatio;
			m_isLimitHeight = param.isLimitHeight;
			m_limitHeight = param.limitHeight;
			m_limitFallSpeed = param.limitFallSpeed;
			m_disableBoneShake = param.disableBoneShake;
			m_amp = param.amp;
		}
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		element.Execute();
		ClassManager.Free(element);
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		FxElement fxElement = element as FxElement;
		fxElement.m_floatParam1 = m_floatParam1;
		fxElement.m_floatParam2 = m_floatParam2;
		fxElement.m_floatParam3 = m_floatParam3;
		fxElement.m_floatParam4 = m_floatParam4;
		fxElement.m_flag1 = m_flag1;
		fxElement.m_myVector3Param1 = m_myVector3Param1;
		fxElement.m_fxElementType = m_fxElementType;
		fxElement.m_intParam1 = m_intParam1;
		fxElement.m_intParam2 = m_intParam2;
		fxElement.m_intParam3 = m_intParam3;
		fxElement.m_intParam4 = m_intParam4;
		fxElement.blurCurve = blurCurve;
		fxElement.m_currentFrame = m_currentFrame;
		fxElement.m_shakeType = m_shakeType;
		fxElement.m_posAmpParam = m_posAmpParam;
		fxElement.m_posFreParam = m_posFreParam;
		fxElement.m_rotAmpParam = m_rotAmpParam;
		fxElement.m_rotFreParam = m_rotFreParam;
		fxElement.m_rotationList.Clear();
		for (int i = 0; i < m_rotationList.Count; i++)
		{
			fxElement.m_rotationList.Add(m_rotationList.get_Item(i));
		}
		fxElement.m_offsetList.Clear();
		for (int j = 0; j < m_offsetList.Count; j++)
		{
			fxElement.m_offsetList.Add(m_offsetList.get_Item(j));
		}
		fxElement.m_frameDataInfoList.Clear();
		for (int k = 0; k < m_frameDataInfoList.Count; k++)
		{
			fxElement.m_frameDataInfoList.Add(m_frameDataInfoList.get_Item(k));
		}
	}

	protected override void OnReset_Internal()
	{
		_ = p_executed;
		isMainControl = false;
		m_rotationList.Clear();
		m_offsetList.Clear();
		m_frameDataInfoList.Clear();
		m_currentFrame = 0;
		m_collisionInfo = default;
	}
}
