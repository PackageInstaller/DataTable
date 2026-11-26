using System;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class ControlElement : BaseElement
{
	private AliveData m_data;

	public EControlPreset controlPreset;

	private EControlType m_controlType;

	private EControlAnimationType m_animationType;

	private bool m_frozenHit;

	private bool m_frozenShake = true;

	private bool m_noFrozenShader;

	private int m_frozenCd;

	private int m_frozenTransitionTime;

	private bool m_frozenFadeEnable;

	private ConfigMyCurve m_frozenCurve;

	private int ignoreSwitchHeroHandle;

	private int ignorePetCatchHandle;

	private int m_freezingControlUid;

	private int m_freezeAnimateUid;

	private ConfigTControlElementParams realConfig;

	public Action injectElement { get; private set; }

	public override void Update(float deltaTime, float timeScale)
	{
		timeScale = TimeScaleManager.GetTimeScale(m_data.campType, m_data.entityType);
		base.Update(deltaTime, timeScale);
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(realConfig.baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		float localTime = TimeManager.localTime;
		if (ElementUtility.RecorderDecayElementTimePercent(executor, realConfig.types, realConfig.elementConfigId, localTime, out var decayPercent))
		{
			totalTime *= decayPercent;
			if (totalTime == 0f)
			{
				free = true;
				executor.GetData<AliveData>()?.damageRecordProperty.Immune(p_attackerData);
				return false;
			}
		}
		return true;
	}

	protected override void OnInitTotalTime()
	{
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		totalTime = elementFormulaConfig.GetId(realConfig.baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData) / 1000.ToFloat();
	}

	public override void Execute()
	{
		m_data = p_executor.entity.data as AliveData;
		if (m_controlType.HasFlag(EControlType.CannotAttack))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeAttack);
		}
		if (m_controlType.HasFlag(EControlType.CannotMove) || controlPreset == EControlPreset.Entangle)
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeMove);
		}
		if (m_controlType.HasFlag(EControlType.CannotSkill))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.Silence);
		}
		if (m_controlType.HasFlag(EControlType.CannotRotate))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeRotate);
		}
		if (m_controlType.HasFlag(EControlType.CannotJump))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeJump);
		}
		if (m_controlType.HasFlag(EControlType.CannotDodge))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeDodge);
		}
		if (m_controlType.HasFlag(EControlType.CannotSkillSlot1))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeSkillSlot1);
		}
		if (m_controlType.HasFlag(EControlType.CannotSkillSlot2))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeSkillSlot2);
		}
		if (m_controlType.HasFlag(EControlType.CannotSkillSlot3))
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeSkillSlot3);
		}
		if (m_controlType.HasFlag(EControlType.CannotPetCatch))
		{
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity != null && p_executeData is HeroData)
			{
				ignorePetCatchHandle = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch);
			}
		}
		if (m_controlType.HasFlag(EControlType.CannotSwitchHero))
		{
			PlayerEntity entity2 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity2 != null && p_executeData is HeroData)
			{
				ignoreSwitchHeroHandle = entity2.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero);
			}
		}
		if (m_controlType.HasFlag(EControlType.CannotSwitchIn) && m_data != null)
		{
			m_data.controlProperty.canSwitchIn = false;
		}
		if ((m_controlType.HasFlag(EControlType.Taunt) || controlPreset == EControlPreset.Taunt) && p_attacker.entity is AliveEntity)
		{
			p_executeData.SetTauntTarget(p_attacker);
		}
		if (m_controlType.HasFlag(EControlType.CannotSkillDisplacement) || controlPreset == EControlPreset.Entangle)
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeSkillMove);
		}
		if (m_controlType.HasFlag(EControlType.CannotAnimate))
		{
			m_freezeAnimateUid = FreezeManager.Start(p_executeData.entityId, new FreezeManager.FreezeControlData
			{
				time = totalTime,
				curve = default,
				callback = null,
				elementId = elementId,
				enableHit = false,
				enableShake = false,
				enableFade = false,
				cd = m_frozenCd,
				ignoreEffect = true
			});
		}
		if (controlPreset == EControlPreset.Frozen)
		{
			ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.FreezeControl);
			m_freezingControlUid = FreezeManager.Start(p_executeData.entityId, new FreezeManager.FreezeControlData
			{
				time = totalTime,
				curve = m_frozenCurve,
				callback = injectElement,
				elementId = elementId,
				enableHit = m_frozenHit,
				enableShake = m_frozenShake,
				disableFrozenShader = m_noFrozenShader,
				enableFade = m_frozenFadeEnable,
				cd = m_frozenCd
			});
		}
		if (m_animationType == EControlAnimationType.Down)
		{
			using KnockTransmitArgs knockTransmitArgs = ClassManager.Get<KnockTransmitArgs>();
			knockTransmitArgs.duration = totalTime;
			p_executor.entity.Transmit(ETransmitType.KnockDown, knockTransmitArgs);
		}
		if (m_animationType == EControlAnimationType.Stun)
		{
			p_executeData?.controlProperty.AddControlElementMask(EControlElementType.Stun);
		}
		if (p_source.entity?.data is HeroData heroData)
		{
			heroData.SetUnderControlWarningState(EUnderControlWarningType.EControlElement, isAdd: true);
		}
		base.Execute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		int skillId = source.skillId;
		realConfig = param.ReadAs<ConfigTControlElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTControlElementParams controlParams = realConfig;
		isLasting = true;
		controlPreset = controlParams.eControlPreset;
		m_controlType = controlParams.eControlType;
		m_animationType = controlParams.animationType;
		m_frozenHit = controlParams.frozenHit;
		m_frozenShake = controlParams.frozenShake;
		m_noFrozenShader = controlParams.noFrozenShader;
		m_frozenCd = controlParams.frozenCd;
		m_frozenFadeEnable = controlParams.frozenFadeEnable;
		m_frozenCurve = controlParams.frozenCurve;
		injectElement = () =>
		{
			foreach (UObjectId item in controlParams.injectElementAfterFrozen)
			{
				CustomBattleVerifyInfo verifyInfo2 = CreateRelatedVerifyInfo();
				IElement element = ElementRuntimeTypeMap.ParseToElement(item);
				element.SetExecutor(p_attacker, p_executor, p_attacker, p_creator);
				element?.Parse(ConfigUObjectTable.GetConfigObject(item), new SkillSourceStruct(skillId, skillIndex, sourceParam), verifyInfo2);
				p_executor.entity.Execute(element);
			}
		};
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		free = false;
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		_ = element.combineType;
		_ = 4;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ControlElement obj = element as ControlElement;
		obj.totalTime = totalTime;
		obj.m_controlType = m_controlType;
		obj.m_animationType = m_animationType;
		obj.realConfig = realConfig;
	}

	public override void OnProcessKiBoCard()
	{
		base.OnProcessKiBoCard();
		AliveData data = executor.GetData<AliveData>();
		if (data.entityType == EEntityType.KiBo && data.kiBoCardProperty.state == KiBoCardProperty.State.Card && controlPreset == EControlPreset.Frozen)
		{
			free = true;
		}
	}

	protected override void OnReset_Internal()
	{
		if (p_executed)
		{
			if (m_controlType.HasFlag(EControlType.CannotAttack))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeAttack);
			}
			if (m_controlType.HasFlag(EControlType.CannotMove) || controlPreset == EControlPreset.Entangle)
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeMove);
			}
			if (m_controlType.HasFlag(EControlType.CannotSkill))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.Silence);
			}
			if (m_controlType.HasFlag(EControlType.CannotRotate))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeRotate);
			}
			if (m_controlType.HasFlag(EControlType.CannotJump))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeJump);
			}
			if (m_controlType.HasFlag(EControlType.CannotDodge))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeDodge);
			}
			if (m_controlType.HasFlag(EControlType.CannotSkillSlot1))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeSkillSlot1);
			}
			if (m_controlType.HasFlag(EControlType.CannotSkillSlot2))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeSkillSlot2);
			}
			if (m_controlType.HasFlag(EControlType.CannotSkillSlot3))
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeSkillSlot3);
			}
			if (m_controlType.HasFlag(EControlType.CannotPetCatch))
			{
				EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch, ignorePetCatchHandle);
			}
			if (m_controlType.HasFlag(EControlType.CannotSwitchHero))
			{
				EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero, ignoreSwitchHeroHandle);
			}
			if (m_controlType.HasFlag(EControlType.CannotSwitchIn) && m_data != null)
			{
				m_data.controlProperty.canSwitchIn = true;
			}
			if (m_controlType.HasFlag(EControlType.Taunt) || controlPreset == EControlPreset.Taunt)
			{
				p_executeData.SetTauntTarget(null);
			}
			if (m_controlType.HasFlag(EControlType.CannotSkillDisplacement) || controlPreset == EControlPreset.Entangle)
			{
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeSkillMove);
			}
			if (m_controlType.HasFlag(EControlType.CannotAnimate))
			{
				FreezeManager.StopFreezeControl(m_data.entityId, m_freezeAnimateUid);
			}
			if (controlPreset == EControlPreset.Frozen)
			{
				FreezeManager.StopFreezeControl(m_data.entityId, m_freezingControlUid);
				ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.FreezeControl);
			}
			if (m_animationType == EControlAnimationType.Down)
			{
				using KnockTransmitArgs knockTransmitArgs = ClassManager.Get<KnockTransmitArgs>();
				knockTransmitArgs.duration = -1;
				p_executor.entity.Transmit(ETransmitType.KnockDown, knockTransmitArgs);
			}
			if (m_animationType == EControlAnimationType.Stun)
			{
				p_executeData?.controlProperty.RemoveControlElementMask(EControlElementType.Stun);
			}
			if (p_source != null && p_source.IsValid() && p_source.entity.data is HeroData heroData)
			{
				heroData.SetUnderControlWarningState(EUnderControlWarningType.EControlElement, isAdd: false);
			}
		}
		totalTime = 0f;
		controlPreset = EControlPreset.None;
		m_controlType = EControlType.None;
		realConfig = default;
		m_freezeAnimateUid = 0;
		m_freezingControlUid = 0;
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		m_data = p_executor.entity.data as AliveData;
		if (m_controlType.HasFlag(EControlType.CannotAnimate))
		{
			m_freezeAnimateUid = FreezeManager.Start(p_executeData.entityId, new FreezeManager.FreezeControlData
			{
				time = totalTime,
				curve = default,
				callback = null,
				elementId = elementId,
				enableHit = false,
				enableShake = false,
				enableFade = false,
				cd = m_frozenCd,
				ignoreEffect = true
			});
		}
		if (controlPreset == EControlPreset.Frozen)
		{
			m_freezingControlUid = FreezeManager.Start(p_executeData.entityId, new FreezeManager.FreezeControlData
			{
				time = totalTime,
				curve = m_frozenCurve,
				callback = injectElement,
				elementId = elementId,
				enableHit = m_frozenHit,
				enableShake = m_frozenShake,
				disableFrozenShader = m_noFrozenShader,
				enableFade = m_frozenFadeEnable,
				cd = m_frozenCd
			});
		}
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		if (p_executed)
		{
			if (m_controlType.HasFlag(EControlType.CannotAnimate))
			{
				FreezeManager.StopFreezeControl(m_data.entityId, m_freezeAnimateUid);
			}
			if (controlPreset == EControlPreset.Frozen)
			{
				FreezeManager.StopFreezeControl(m_data.entityId, m_freezingControlUid);
			}
		}
	}
}
