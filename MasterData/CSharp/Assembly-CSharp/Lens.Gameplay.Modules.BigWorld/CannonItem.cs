using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CannonItem : ItemEntity
{
	private float m_updateTime;

	private float m_updateTime2;

	private float m_updateTime3;

	private bool m_dead;

	private float m_dyingTime = 0.5f;

	private ECampTypeFilter m_eCampType;

	private List<int> m_injectElements = new List<int>();

	private int skill1Hash = Animator.StringToHash("Skill1");

	private int skill2Hash = Animator.StringToHash("Skill2");

	private int skill3Hash = Animator.StringToHash("Skill3");

	private int skill4Hash = Animator.StringToHash("Skill4");

	private int deadHash = Animator.StringToHash("Dead");

	private int bornHash = Animator.StringToHash("Born");

	private bool castingSkill;

	private bool castingNormalSkill;

	private bool isUpgrade1;

	private bool isUpgrade2;

	private bool isExtra;

	private int skill1Id;

	private int skill2Id;

	private int skill3Id;

	private int skill4Id;

	private float m_bornTime;

	private float intervalTime = 3f;

	private float m_skill3CD = 3f;

	private float m_skill4CD = 3f;

	private bool playBornEffect;

	private bool talent1Active;

	private bool talent2Active;

	private bool playAlertEffect;

	private float m_passFadeTime;

	private SkinnedMeshRenderer m_skinMeshRenderer;

	private Material m_skinMaterial;

	private Material m_skinSharedMaterial;

	public override void OnReset()
	{
		base.OnReset();
		if (!data.isMainControl)
		{
			return;
		}
		foreach (EntityHandle item in EntityManager.MainPlayer?.GetEntity<PlayerEntity>().data.childEntities)
		{
			HeroEntity entity = item.GetEntity<HeroEntity>();
			if (entity != null && entity.isAlive)
			{
				if (talent1Active || talent2Active)
				{
					entity.handler.elementTriggerHandler.RemoveElementTriggerHandle(TriggerEventElementHandler);
				}
				PetEntity petEntity = entity.data.petEntity?.GetEntity<PetEntity>();
				if (petEntity != null && petEntity.isAlive && (talent1Active || talent2Active))
				{
					petEntity.handler.elementTriggerHandler.RemoveElementTriggerHandle(TriggerEventElementHandler);
				}
			}
		}
		m_dead = false;
		m_updateTime = 0f;
		m_updateTime2 = 0f;
		m_updateTime3 = 0f;
		playBornEffect = false;
		isUpgrade1 = false;
		isUpgrade2 = false;
		talent1Active = false;
		talent2Active = false;
		playAlertEffect = false;
		castingSkill = false;
		castingNormalSkill = false;
		isExtra = false;
		if (m_skinMaterial != null)
		{
			if (m_skinMeshRenderer != null && m_skinSharedMaterial != null)
			{
				m_skinMeshRenderer.sharedMaterial = m_skinSharedMaterial;
			}
			Object.Destroy(m_skinMaterial);
			m_skinMaterial = null;
		}
		m_skinSharedMaterial = null;
		m_skinMeshRenderer = null;
		m_injectElements.Clear();
		m_animator = null;
		handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (!data.isMainControl || data.owner == null || data.owner.GetData<HeroData>() == null)
		{
			return;
		}
		m_animator = model.Get<Animator>();
		m_skinMeshRenderer = model.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
		m_skinSharedMaterial = ((m_skinMeshRenderer != null) ? m_skinMeshRenderer.sharedMaterial : null);
		m_skinMaterial = ((m_skinMeshRenderer != null) ? m_skinMeshRenderer.material : null);
		handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopEvent);
		_bindHandle.entity.data.SetCorpseTime(m_dyingTime);
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			foreach (BaseElement existElement in playerEntity.data.elementProperty.existElements)
			{
				if (existElement.elementId == 18012003)
				{
					isUpgrade2 = true;
				}
				if (existElement.elementId == 18012002)
				{
					isUpgrade1 = true;
				}
				if (existElement.elementId == 18012004)
				{
					talent1Active = true;
				}
				if (existElement.elementId == 18012005)
				{
					talent2Active = true;
				}
				if (existElement.elementId == 18012006)
				{
					InjectElement(480157015, _bindHandle);
				}
				if (existElement.elementId == 18012007)
				{
					InjectElement(480157016, _bindHandle);
				}
				if (existElement.elementId == 18012009)
				{
					InjectElement(480157011, _bindHandle);
				}
				if (existElement.elementId == 18012010)
				{
					InjectElement(480157012, _bindHandle);
				}
				if (existElement.elementId == 18012011)
				{
					InjectElement(480157013, _bindHandle);
				}
				if (existElement.elementId == 18012012)
				{
					InjectElement(480157014, _bindHandle);
				}
			}
			foreach (EntityHandle childEntity in playerEntity.data.childEntities)
			{
				HeroEntity entity = childEntity.GetEntity<HeroEntity>();
				if (entity != null && entity.isAlive)
				{
					if (talent1Active || talent2Active)
					{
						entity.handler.elementTriggerHandler.RegisterElementTriggerHandler(TriggerEventElementHandler);
					}
					PetEntity petEntity = entity.data.petEntity?.GetEntity<PetEntity>();
					if (petEntity != null && petEntity.isAlive && (talent1Active || talent2Active))
					{
						petEntity.handler.elementTriggerHandler.RegisterElementTriggerHandler(TriggerEventElementHandler);
					}
				}
			}
		}
		if ((bool)m_skinMaterial)
		{
			EffectUtility.SetFadeClip(m_skinMaterial, 1f, withFadeOn: false);
			EffectUtility.EnableFadeOnKeyword(m_skinMaterial, enable: false);
		}
		EntityHandle bindHandle = _bindHandle;
		Vector3? customScale = Vector3.one;
		MediaPackUtility.MediaPackPlay("pre_rogue_gun_lv01_01", bindHandle, 2f, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		EntityHandle bindHandle2 = _bindHandle;
		Vector3 pos = new Vector3(0f, 1.5f, 0f);
		customScale = Vector3.one;
		MediaPackUtility.MediaPackPlay("pre_rogue_gun_lv01_02", bindHandle2, 2f, EEffectBindType.Local, "", pos, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		if (data.summonProperty.summonTime < 100f)
		{
			isExtra = true;
			EntityHandle bindHandle3 = _bindHandle;
			customScale = Vector3.one;
			MediaPackUtility.MediaPackPlay("pre_rogue_gun_lv03_03", bindHandle3, -1f, EEffectBindType.Local, "MidMainBall", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		}
		if (m_animator != null && isExtra)
		{
			m_bornTime = 2.3f;
			m_animator.Play(bornHash, 0);
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		data.behaviourData.SetValue("skillCastPos", _bindHandle.entity.transform.position);
		intervalTime = data.behaviourData.GetValue<float>("IntervalTime") / 1000f;
		m_skill3CD = data.behaviourData.GetValue<float>("Skill3CoolDown") / 1000f;
		m_skill4CD = data.behaviourData.GetValue<float>("Skill5CoolDown") / 1000f;
		m_updateTime = intervalTime;
		m_updateTime2 = m_skill3CD;
		m_updateTime3 = m_skill4CD;
		data.itemConfig.skillList.TryGetValue(1, out skill1Id);
		data.itemConfig.skillList.TryGetValue(2, out skill2Id);
		data.itemConfig.skillList.TryGetValue(3, out skill3Id);
		data.itemConfig.skillList.TryGetValue(4, out skill4Id);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig || !data.isMainControl)
		{
			return;
		}
		DieFade();
		if (m_dead)
		{
			return;
		}
		if (m_bornTime > 0f)
		{
			m_bornTime -= data.deltaTime;
			return;
		}
		if (isExtra && !playAlertEffect && data.summonProperty.summonTime <= 5f)
		{
			playAlertEffect = true;
			EntityHandle bindHandle = _bindHandle;
			Vector3? customScale = Vector3.one;
			MediaPackUtility.MediaPackPlay("pre_rogue_gun_lv03_04", bindHandle, -1f, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		}
		if (!playBornEffect)
		{
			playBornEffect = true;
			if (isUpgrade2)
			{
				EntityHandle bindHandle2 = _bindHandle;
				Vector3? customScale = Vector3.one;
				MediaPackUtility.MediaPackPlay("pre_rogue_gun_owner_lv03", bindHandle2, -1f, EEffectBindType.Local, "MidMainBall", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
			}
			else if (isUpgrade1)
			{
				EntityHandle bindHandle3 = _bindHandle;
				Vector3? customScale = Vector3.one;
				MediaPackUtility.MediaPackPlay("pre_rogue_gun_owner_lv02", bindHandle3, -1f, EEffectBindType.Local, "MidMainBall", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
			}
		}
		m_updateTime += data.deltaTime;
		m_updateTime2 += data.deltaTime;
		m_updateTime3 += data.deltaTime;
		if (!(m_updateTime < intervalTime) && !castingSkill && !castingNormalSkill)
		{
			m_updateTime = 0f;
			bool flag = isUpgrade1 || isUpgrade2;
			CastSkill((!flag) ? 1 : 2);
		}
	}

	public override void StartDie(CommonSummonAgent.ESummonDieType summonDieType)
	{
		if (data.isMainControl && !m_dead)
		{
			m_dead = true;
			if ((bool)m_skinMaterial)
			{
				EffectUtility.EnableFadeOnKeyword(m_skinMaterial, enable: true);
			}
			EntityHandle bindHandle = _bindHandle;
			Vector3? customScale = Vector3.one;
			MediaPackUtility.MediaPackPlay("pre_rogue_gun_lv01_dead", bindHandle, -1f, EEffectBindType.Local, "MidMainBall", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		}
	}

	private void OnSkillStopEvent(SkillStopInfo info)
	{
		if (info.skillId == skill1Id || info.skillId == skill2Id)
		{
			castingNormalSkill = false;
		}
		if (info.skillId == skill3Id || info.skillId == skill4Id)
		{
			castingSkill = false;
		}
	}

	private void TriggerEventElementHandler(ElementTriggerDataBase triggerData)
	{
		if (triggerData.triggerEventType == EElementTriggerEventType.BeforeSkill && triggerData is IElementTrigger_Skill elementTrigger_Skill)
		{
			if (elementTrigger_Skill.SkillSlot == 3 && talent1Active && m_updateTime2 >= m_skill3CD)
			{
				m_updateTime2 = 0f;
				CastSkill(3);
			}
			else if (elementTrigger_Skill.SkillSlot == 206 && talent2Active && m_updateTime3 >= m_skill4CD)
			{
				m_updateTime3 = 0f;
				CastSkill(4);
			}
		}
	}

	private void CastSkill(int skillSlot)
	{
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.entity.data.lockTarget != null && _bindHandle.entity.data.lockTarget != EntityManager.ControllingEntity.entity.data.lockTarget)
		{
			_bindHandle.entity.data.SetLockTarget(EntityManager.ControllingEntity.entity.data.lockTarget);
		}
		if (_bindHandle.entity.data.lockTarget == null)
		{
			return;
		}
		if (m_animator != null)
		{
			switch (skillSlot)
			{
			case 1:
				m_animator.Play(skill1Hash, -1, 0f);
				castingNormalSkill = true;
				break;
			case 2:
				m_animator.Play(skill2Hash, -1, 0f);
				castingNormalSkill = true;
				break;
			case 3:
				FindPoint();
				m_animator.Play(skill3Hash, -1, 0f);
				castingSkill = true;
				InjectElement(18012106, EntityManager.ControllingEntity);
				break;
			case 4:
				m_animator.Play(skill4Hash, -1, 0f);
				castingSkill = true;
				InjectElement(18012107, EntityManager.ControllingEntity);
				break;
			default:
				m_animator.Play(skill1Hash, -1, 0f);
				break;
			}
		}
		Vector3 normalized = (_bindHandle.entity.data.lockTarget.entity.transform.position - _bindHandle.entity.transform.position).normalized;
		normalized.y = 0f;
		_bindHandle.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized));
		data.behaviourData.SetValue("skillSlot", skillSlot);
		ItemBehaviourUtil.CastSkill(this);
	}

	private void FindPoint()
	{
		Vector3 normalized = (_bindHandle.entity.transform.position - _bindHandle.entity.data.lockTarget.entity.transform.position).normalized;
		normalized.y = 0f;
		Vector3 position = _bindHandle.GetEntity<ItemEntity>().data.owner.entity.transform.position;
		int num = Random.Range(1, 9);
		Vector3 vector = _bindHandle.entity.data.lockTarget.entity.transform.position + Quaternion.Euler(0f, 45 * num, 0f) * normalized * 3f;
		FindPointCheckParam summonPosition = SkillUtility.GetSummonPosition(position, vector, new Vector3(0f, 2f, 0f), 4f, 2f, EColliderDefinitionType.NormalMonster, 0.2f, 6);
		summonPosition.SetCheckGroundInfo(2f);
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(summonPosition);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			_bindHandle.GetEntity<ItemEntity>().SafeSetPosition(findPointResult.point);
		}
		else
		{
			_bindHandle.GetEntity<ItemEntity>().SafeSetPosition(vector);
		}
	}

	private void InjectElement(int elementId, EntityHandle entity)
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

	private void DieFade()
	{
		if (m_dead)
		{
			m_passFadeTime += data.deltaTime;
			float num = Mathf.Min(m_passFadeTime / m_dyingTime, 1f);
			if ((bool)m_skinMaterial)
			{
				EffectUtility.SetFadeClip(m_skinMaterial, 1f - num, withFadeOn: false);
			}
		}
	}
}
