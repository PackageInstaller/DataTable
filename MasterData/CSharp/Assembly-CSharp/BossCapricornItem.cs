using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

public class BossCapricornItem : ItemEntity
{
	private float _timeT1;

	private float _timeT2;

	private float _timeT3;

	private float _timeT4;

	private float _skillIntervalTime;

	private float _elapsedTime;

	private float _lastSkillCastTime;

	private bool _isDead;

	private bool _isT4Reached;

	private bool _isWaitingForBossNoticeB;

	private EntityHandle _lastTargetAlly;

	private List<EntityHandle> _targetLists = new List<EntityHandle>(6);

	private int FX_INITIAL;

	private int FX_T1;

	private int FX_T2;

	private int FX_DEATH;

	private int FX_DEATH_A;

	private int FX_T3;

	private int FX_T4;

	private int FX_T4_B;

	private bool _hasPlayedT1;

	private bool _hasPlayedT2;

	private bool _hasPlayedT3;

	private bool _hasPlayedT4;

	private uint m_DieTimer;

	private bool m_startTimer;

	private int _bossNoticeBElementMonitorId = -1;

	public override void OnReset()
	{
		base.OnReset();
		_elapsedTime = 0f;
		_lastSkillCastTime = 0f;
		_isDead = false;
		_isT4Reached = false;
		_isWaitingForBossNoticeB = false;
		_targetLists.Clear();
		_hasPlayedT1 = false;
		_hasPlayedT2 = false;
		_hasPlayedT3 = false;
		_hasPlayedT4 = false;
		m_startTimer = false;
		SetInvincible(isInvincible: true);
		handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
		AliveEntity entity = data.owner.GetEntity<AliveEntity>();
		if (entity != null && _bossNoticeBElementMonitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(entity.data.entityId, _bossNoticeBElementMonitorId);
			_bossNoticeBElementMonitorId = -1;
		}
		if (m_DieTimer != 0)
		{
			InvokeManager.Cancel(m_DieTimer);
			m_DieTimer = 0u;
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		_timeT1 = data.behaviourData.GetValue<float>("T1") / 1000f;
		_timeT2 = data.behaviourData.GetValue<float>("T2") / 1000f;
		_timeT3 = data.behaviourData.GetValue<float>("T3") / 1000f;
		_timeT4 = data.behaviourData.GetValue<float>("T4") / 1000f;
		_skillIntervalTime = data.behaviourData.GetValue<float>("SkillIntervalTime") / 1000f;
	}

	public override void OnBorn()
	{
		base.OnBorn();
		FX_INITIAL = MediaPackUtility.MediaPackPlay("12_500364_0501", _bindHandle, -1f);
		data.behaviourData.SetValue("skillSlot", 1);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
		AliveEntity entity = data.owner.GetEntity<AliveEntity>();
		if (entity != null)
		{
			_bossNoticeBElementMonitorId = ElementMonitorManager.RegisterCheck(entity.data.entityId, (ElementSnapshot snapshot) =>
			{
				int elementId = snapshot.elementId;
				return elementId == 400072000 || elementId == 400072004 || elementId == 400072005 || elementId == 400072006;
			}, OnBossNoticeBElementAdded);
		}
		if (data.isMainControl)
		{
			SetInvincible(isInvincible: true);
			ItemBehaviourUtil.AddElement(this, this, 400072003);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig || _isDead || _isWaitingForBossNoticeB || !m_startTimer)
		{
			return;
		}
		_elapsedTime += TimeManager.globalDeltaTime;
		if (_elapsedTime >= _timeT1 && !_hasPlayedT1)
		{
			_hasPlayedT1 = true;
			FX_T1 = MediaPackUtility.MediaPackPlay("12_500364_0515", _bindHandle, -1f, EEffectBindType.Local);
		}
		if (_elapsedTime >= _timeT2 && !_hasPlayedT2)
		{
			_hasPlayedT2 = true;
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_INITIAL);
			FX_T2 = MediaPackUtility.MediaPackPlay("12_500364_0502", _bindHandle, -1f, EEffectBindType.Local);
			SetInvincible(isInvincible: false);
		}
		if (_elapsedTime >= _timeT2 && _elapsedTime < _timeT3 && _elapsedTime - _lastSkillCastTime >= _skillIntervalTime)
		{
			if (FindTarget())
			{
				ItemBehaviourUtil.CastSkill(this);
			}
			_lastSkillCastTime = _elapsedTime;
		}
		if (_elapsedTime >= _timeT3 && !_hasPlayedT3)
		{
			_hasPlayedT3 = true;
			SetInvincible(isInvincible: true);
			FX_T3 = MediaPackUtility.MediaPackPlay("12_500364_0516", _bindHandle, -1f, EEffectBindType.Local);
		}
		if (_elapsedTime >= _timeT4 && !_hasPlayedT4)
		{
			_hasPlayedT4 = true;
			_isT4Reached = true;
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_T2);
			FX_T4 = MediaPackUtility.MediaPackPlay("12_500364_0503", _bindHandle, -1f, EEffectBindType.Local);
			NotifyBossCastSkill(40007208);
			_isWaitingForBossNoticeB = true;
		}
	}

	private bool FindTarget()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle entityHandle = null;
		EntityHandle entityHandle2 = null;
		int num = 0;
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity == null)
			{
				continue;
			}
			int configId = entity.data.configId;
			if ((configId != 310920 && configId != 310921) || entity.data.aliveState != EEntityAliveState.Alive || _targetLists.Contains(item))
			{
				continue;
			}
			if (item == _lastTargetAlly)
			{
				entityHandle2 = item;
				continue;
			}
			num++;
			if (Random.Range(0, num) == 0)
			{
				entityHandle = item;
			}
		}
		EntityHandle entityHandle3 = entityHandle ?? entityHandle2;
		if (entityHandle3 != null)
		{
			data.SetLockTarget(entityHandle3);
			_lastTargetAlly = entityHandle3;
			return true;
		}
		return false;
	}

	private void SetInvincible(bool isInvincible)
	{
		data.banishProperty.SetCanBeCollided("BossCapricornItem", isInvincible ? MixBool.ETriState.False : MixBool.ETriState.None);
	}

	private void NotifyBossCastSkill(int skillId)
	{
		AliveEntity entity = data.owner.GetEntity<AliveEntity>();
		if (entity == null || entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(skillId);
		SkillSyncInfo skillSyncInfo = entity.data.skillSyncInfo;
		Vector2 zero = Vector2.zero;
		if (skill == null)
		{
			return;
		}
		if (skillSyncInfo.skillState == ESkillStateType.None)
		{
			using (SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>())
			{
				skillTransmitArgs.skillId = skill.id;
				skillTransmitArgs.costHint = true;
				skillTransmitArgs.direction = LockUtility.GetSkillLockDirection(skill.config, data.owner);
				skillTransmitArgs.slot = entity.data.skillProperty.GetSlotBySkillID(skill.id);
				entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
				return;
			}
		}
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.nextSkillId = skill.id;
		skillStopTransmitArgs.lockSkillCast = true;
		skillStopTransmitArgs.nextSkillDirection = zero;
		entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
	}

	private void EventReceive(EBoardCastEventType type, int value)
	{
		if (_isWaitingForBossNoticeB && type == EBoardCastEventType.PetSkillFire && value == 40007208)
		{
			_isWaitingForBossNoticeB = false;
			MediaPackUtility.MediaPackPlay("12_500364_0602", _bindHandle, -1f, EEffectBindType.Local);
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_T4);
			InvokeManager.Call((int a) =>
			{
				ItemBehaviourUtil.GoDie(this);
			}, 0, 3000);
		}
	}

	private void OnBossNoticeBElementAdded(ElementSnapshot snapshot)
	{
		if (snapshot.elementId == 400072000)
		{
			if (_isWaitingForBossNoticeB)
			{
				_isWaitingForBossNoticeB = false;
				MediaPackUtility.MediaPackPlayOnPosition("12_500364_0602", 3f, data.transform.position, data.transform.rotation);
				MediaPackUtility.MediaPackRemove(_bindHandle, FX_T4);
				if (data.isMainControl)
				{
					ItemBehaviourUtil.GoDie(this);
				}
			}
		}
		else if (snapshot.elementId == 400072004)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_T1);
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_T2);
			MediaPackUtility.MediaPackRemove(_bindHandle, FX_DEATH);
			MediaPackUtility.MediaPackPlayOnPosition("12_500364_0603", 3f, data.transform.position, data.transform.rotation);
			if (data.isMainControl)
			{
				data.summonProperty?.summonAgent.DieWithKilled();
			}
		}
		else if (snapshot.elementId == 400072005)
		{
			Quaternion quaternion = Quaternion.LookRotation(EntityManager.ControllingEntity.entity.data.transform.position - data.transform.position);
			EntityHandle bindHandle = _bindHandle;
			Vector3 eulerAngles = (quaternion * _bindHandle.entity.transform.rotation).eulerAngles;
			FX_DEATH = MediaPackUtility.MediaPackPlay("12_500364_0505", bindHandle, -1f, EEffectBindType.Local, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, eulerAngles);
		}
		else if (snapshot.elementId == 400072006)
		{
			m_startTimer = true;
		}
	}

	private void OnCommonDamageRecord(DamageRecord record)
	{
		if (data.aliveProperty.LocalHp / data.aliveProperty.maxHp <= 0.01f && isAlive && !_isDead)
		{
			_isDead = true;
			AliveEntity entity = data.owner.GetEntity<AliveEntity>();
			if (entity != null)
			{
				ItemBehaviourUtil.AddElement(this, entity, 400072005);
			}
			NotifyBossCastSkill(40007212);
			SetInvincible(isInvincible: true);
		}
	}
}
