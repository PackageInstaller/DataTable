using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CoffinItem : ItemEntity
{
	private const int checkElementId = 101014086;

	private const int checkBornElementId = 101014087;

	private float m_intervalTime = 3f;

	private float m_checkTargetRadius = 15f;

	private bool m_castBornSkill;

	private float m_time;

	private int curElementCount;

	private bool m_playBornEffect;

	private float m_bornEffectDelay;

	private int effectId1;

	private int effectId2;

	private int effectId3;

	private int m_ghostEffectId;

	private EffectControl ghostEffectControl;

	private Animator m_animator2;

	private bool m_dead;

	private float fadeTime;

	private SkinnedMeshRenderer m_skinMeshRenderer;

	private int m_bornSkill1Slot = 5;

	private int m_bornSkill2Slot = 6;

	private int m_heroGrade;

	private int m_upgradeElement = 101014129;

	private int m_bornGen;

	private uint m_invokeId;

	public override void OnReset()
	{
		if (m_invokeId != 0)
		{
			InvokeManager.Cancel(m_invokeId);
			m_invokeId = 0u;
		}
		base.OnReset();
		m_time = 0f;
		m_castBornSkill = false;
		m_animator = null;
		m_animator2 = null;
		curElementCount = 0;
		m_playBornEffect = false;
		m_bornEffectDelay = 0f;
		effectId1 = 0;
		effectId2 = 0;
		effectId3 = 0;
		m_ghostEffectId = 0;
		ghostEffectControl = null;
		data.owner?.GetEntity<AliveEntity>().handler.elementTriggerHandler.RemoveElementTriggerHandle(TriggerEventElementHandler);
		m_dead = false;
		fadeTime = 0f;
		m_skinMeshRenderer = null;
		m_heroGrade = 0;
		m_bornSkill1Slot = 5;
		m_bornSkill2Slot = 6;
		m_upgradeElement = 101014129;
	}

	public override void OnBorn()
	{
		base.OnBorn();
		m_skinMeshRenderer = model.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
		EffectUtility.SetFadeClip(m_skinMeshRenderer.material, 0f, withFadeOn: false);
		EffectUtility.EnableFadeOnKeyword(m_skinMeshRenderer.material, enable: true);
		m_animator = model.Get<Animator>();
		m_heroGrade = data.owner?.GetEntity<HeroEntity>().data.star ?? 0;
		LoadHeroGradeConfig();
		m_bornGen++;
		int bornGen = m_bornGen;
		m_ghostEffectId = MediaPackUtility.MediaPackPlay("11_101014_014", _bindHandle, -1f, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, (IEffect iEffect) =>
		{
			if (bornGen == m_bornGen && !m_dead && _bindHandle != null && _bindHandle.IsValid())
			{
				ghostEffectControl = iEffect as EffectControl;
				if (ghostEffectControl != null)
				{
					m_animator2 = ghostEffectControl.animator.get_Item(0);
					ghostEffectControl.gameObject.SetActive(value: false);
					CastBornSkill();
				}
			}
		});
		if (data.isMainControl && data.owner != null)
		{
			InjectElement(480141024, data.owner);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig)
		{
			if (model != null && model.gameObject.activeSelf)
			{
				model.gameObject.SetActive(value: false);
			}
			return;
		}
		m_time += data.deltaTime;
		DieFade();
		if (!m_dead)
		{
			PlayBornEffect();
			if (data.isMainControl && data.owner != null && data.owner.IsValid() && m_playBornEffect && m_time >= m_intervalTime && FindTarget())
			{
				PlayAnimator("Skill", isCrossFade: true);
				PlayAnimator("Skill", isCrossFade: true, isEffect: true);
				CastSkill(curElementCount);
				m_time = 0f;
			}
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_checkTargetRadius = data.behaviourData.GetValue<float>("CheckTargetRadius");
		m_intervalTime = data.behaviourData.GetValue<float>("IntervalTime");
	}

	private void LoadHeroGradeConfig()
	{
		if (m_heroGrade >= 1)
		{
			InjectElement(101014130, _bindHandle);
		}
		if (m_heroGrade >= 2)
		{
			m_bornSkill1Slot = 7;
			m_bornSkill2Slot = 8;
		}
		if (m_heroGrade >= 6)
		{
			m_upgradeElement = 101014137;
		}
	}

	public override void StartDie(CommonSummonAgent.ESummonDieType summonDieType)
	{
		if (!data.isMainControl || m_dead)
		{
			return;
		}
		if (m_invokeId != 0)
		{
			InvokeManager.Cancel(m_invokeId);
			m_invokeId = 0u;
		}
		InjectElement(480141025, _bindHandle.GetEntity<AliveEntity>().data.owner);
		RemoveEffect();
		m_dead = true;
		if (m_skinMeshRenderer != null)
		{
			EffectUtility.EnableFadeOnKeyword(m_skinMeshRenderer.material, enable: true);
		}
		if (ghostEffectControl != null)
		{
			ghostEffectControl.gameObject.SetActive(value: false);
		}
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.isShow = false;
		dissolveArgs.dissolveTime = 0.5f;
		dissolveArgs.delaySolveTime = 0f;
		Transmit(ETransmitType.DyingDissolve, dissolveArgs);
	}

	private void DieFade()
	{
		if (m_dead && !(m_skinMeshRenderer == null))
		{
			fadeTime += data.deltaTime;
			float num = Mathf.Min(fadeTime / 0.5f, 1f);
			EffectUtility.SetFadeClip(m_skinMeshRenderer.material, 1f - num, withFadeOn: false);
		}
	}

	private void PlayBornEffect()
	{
		if (m_castBornSkill && !m_playBornEffect && m_time >= m_bornEffectDelay)
		{
			EntityHandle bindHandle = _bindHandle;
			EffectSourceInfo effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
			effectId1 = MediaPackUtility.MediaPackPlay("11_101014_016", bindHandle, -1f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
			curElementCount = GetElementLayer(101014086);
			if (curElementCount >= 3 && effectId2 <= 0)
			{
				EntityHandle bindHandle2 = _bindHandle;
				effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
				effectId2 = MediaPackUtility.MediaPackPlay("11_101014_020", bindHandle2, -1f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
			}
			else if (curElementCount >= 2 && effectId3 <= 0)
			{
				EntityHandle bindHandle3 = _bindHandle;
				effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
				effectId3 = MediaPackUtility.MediaPackPlay("11_101014_019", bindHandle3, -1f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
			}
			m_playBornEffect = true;
		}
	}

	private void CastBornSkill()
	{
		if (m_castBornSkill)
		{
			return;
		}
		if (model != null)
		{
			model.gameObject.SetActive(value: true);
		}
		FindTarget();
		EffectUtility.SetFadeClip(m_skinMeshRenderer.material, 1f, withFadeOn: false);
		EffectUtility.EnableFadeOnKeyword(m_skinMeshRenderer.material, enable: false);
		if (GetElementLayer(101014087) == 0)
		{
			ghostEffectControl?.gameObject.SetActive(value: true);
			PlayAnimator("Born_1", isCrossFade: false);
			PlayAnimator("Born_1", isCrossFade: false, isEffect: true);
			CastSkill(m_bornSkill1Slot);
			m_bornEffectDelay = data.behaviourData.GetValue<float>("BornEffectDelay1");
		}
		else
		{
			PlayAnimator("Born_2", isCrossFade: false);
			m_invokeId = InvokeManager.Call((int a) =>
			{
				ghostEffectControl?.gameObject.SetActive(value: true);
				PlayAnimator("Born_1", isCrossFade: false, isEffect: true);
			}, 0, 666);
			CastSkill(m_bornSkill2Slot);
			m_bornEffectDelay = data.behaviourData.GetValue<float>("BornEffectDelay2");
		}
		m_castBornSkill = true;
		data.owner?.GetEntity<AliveEntity>().handler.elementTriggerHandler.RegisterElementTriggerHandler(TriggerEventElementHandler);
	}

	private bool FindTarget()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle entityHandle = null;
		float num = m_checkTargetRadius * m_checkTargetRadius;
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && LockUtility.IsTargetVaild(item) && ((uint)LockUtility.GetTargetCampType(data.campType, ETargetType.Enemy) & (uint)(1 << (int)entity.data.campType)) != 0)
			{
				float sqrMagnitude = (entity.data.transform.position - data.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					entityHandle = item;
				}
			}
		}
		data.SetLockTarget(entityHandle ?? data.owner?.entity.data.lockTarget);
		return data.lockTarget != null;
	}

	private int GetElementLayer(int elementId)
	{
		List<BaseElement> list = data.owner?.GetEntity<AliveEntity>()?.data.elementProperty.existElements;
		if (list == null)
		{
			return 0;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).elementId == elementId)
			{
				return list.get_Item(i).numberLayers;
			}
		}
		return 0;
	}

	private void CastSkill(int skillSlot)
	{
		data.behaviourData.SetValue("skillSlot", skillSlot);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		ItemBehaviourUtil.CastSkill(this);
	}

	private void PlayAnimator(string StateName, bool isCrossFade, bool isEffect = false)
	{
		if (isEffect)
		{
			if (m_animator2 != null)
			{
				if (isCrossFade)
				{
					m_animator2.CrossFade(StateName, 0.1f);
				}
				else
				{
					m_animator2.Play(StateName);
				}
			}
		}
		else if (m_animator != null)
		{
			if (isCrossFade)
			{
				m_animator.CrossFade(StateName, 0.1f);
			}
			else
			{
				m_animator.Play(StateName);
			}
		}
	}

	private void TriggerEventElementHandler(ElementTriggerDataBase triggerData)
	{
		if (triggerData.triggerEventType == EElementTriggerEventType.AfterGetElement)
		{
			if (triggerData is ElementTriggerData_Element { ElementConfigID: 101014086 })
			{
				PlayUpGradeEffect();
			}
		}
		else if (triggerData.triggerEventType == EElementTriggerEventType.AfterLostElement && triggerData is ElementTriggerData_Element { ElementConfigID: 101014086 })
		{
			curElementCount = GetElementLayer(101014086);
		}
	}

	private void PlayUpGradeEffect()
	{
		if (m_dead)
		{
			return;
		}
		int elementLayer = GetElementLayer(101014086);
		if (curElementCount == elementLayer)
		{
			return;
		}
		InjectElement(m_upgradeElement, data.owner);
		EntityHandle bindHandle = _bindHandle;
		EffectSourceInfo effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
		MediaPackUtility.MediaPackPlay("11_101014_017", bindHandle, 3f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
		curElementCount = elementLayer;
		if (curElementCount >= 3 && effectId2 <= 0)
		{
			EntityHandle bindHandle2 = _bindHandle;
			effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
			effectId2 = MediaPackUtility.MediaPackPlay("11_101014_020", bindHandle2, -1f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
			if (effectId3 > 0)
			{
				MediaPackUtility.MediaPackRemove(_bindHandle, effectId3);
				effectId3 = 0;
			}
		}
		else if (curElementCount >= 2 && effectId3 <= 0)
		{
			EntityHandle bindHandle3 = _bindHandle;
			effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
			effectId3 = MediaPackUtility.MediaPackPlay("11_101014_019", bindHandle3, -1f, default, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, effectSourceInfo);
			if (effectId2 > 0)
			{
				MediaPackUtility.MediaPackRemove(_bindHandle, effectId2);
				effectId2 = 0;
			}
		}
	}

	private void RemoveEffect()
	{
		if (effectId1 > 0)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, effectId1);
			effectId1 = 0;
		}
		if (effectId3 > 0)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, effectId3);
			effectId3 = 0;
		}
		if (effectId2 > 0)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, effectId2);
			effectId2 = 0;
		}
		if (m_ghostEffectId > 0)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, m_ghostEffectId);
			m_ghostEffectId = 0;
		}
		ghostEffectControl = null;
		m_animator2 = null;
	}

	private void InjectElement(int elementId, EntityHandle entity)
	{
		if (entity != null && entity.IsValid())
		{
			ConfigObject element = SkillConfigManager.GetElement(elementId);
			if (!(element == null))
			{
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill,
					source_id = 16L,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(_bindHandle, entity, _bindHandle.GetData<AliveData>().owner);
				element2?.Parse(element, new SkillSourceStruct(data.ownSkillId, 0, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeNone, data.configId)), verifyInfo);
				entity.entity.Execute(element2);
			}
		}
	}
}
