using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BossCoffinItem : ItemEntity
{
	private new Animator m_animator;

	private float m_intervalTime = 3f;

	private float m_checkTargetRadius = 15f;

	private float m_bornStartTime;

	private bool m_playBornEffect;

	private float m_deadDelayTime = 0.9f;

	private bool m_delayDead;

	private int m_deadCount;

	private int m_deadCountMax;

	private float m_skill2Delay;

	private float m_skill2Interval = 2f;

	private bool m_castSkill2;

	private float m_skill2Timer = -1f;

	private float m_passFadeTime;

	private float m_inFadeTime = 0.2f;

	private float m_passLifeTime;

	private float m_inLifeTime = 1f;

	private float m_passFadeInTime;

	private float m_inFadeInTime = 0.2f;

	private SkinnedMeshRenderer m_skinMeshRenderer;

	private bool m_hasStoppedSkill;

	private int m_elementMonitorId = -1;

	private const int SummonID1 = 480147;

	private const int SummonID2 = 480148;

	private const int SummonID3 = 480145;

	private const int SummonID4 = 480149;

	private const int SummonID5 = 480150;

	private const int ElementDisappear = 400086064;

	private const int ElementSkill2Loop = 400086065;

	private const int ElementJump145 = 400086061;

	private const int ElementJump149 = 400086062;

	private const int ElementJump150 = 400086063;

	private const int ElementForceClose = 400086066;

	private bool summonType3
	{
		get
		{
			if (data.itemConfig.id != 480145 && data.itemConfig.id != 480149)
			{
				return data.itemConfig.id == 480150;
			}
			return true;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
		m_elementMonitorId = ElementMonitorManager.RegisterCheck(data.entityId, FitSignalElement, OnSignalElementAdded);
		model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
		m_animator = model.Get<Animator>();
		m_skinMeshRenderer = model.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
		EffectUtility.SetFadeClip(m_skinMeshRenderer.material, 0f, withFadeOn: false);
		EffectUtility.EnableFadeOnKeyword(m_skinMeshRenderer.material, enable: true);
		m_passFadeTime = 0f;
		m_hasStoppedSkill = false;
	}

	public override void OnReset()
	{
		handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
		if (m_elementMonitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(data.entityId, m_elementMonitorId);
			m_elementMonitorId = -1;
		}
		m_animator = null;
		m_playBornEffect = false;
		m_delayDead = false;
		m_passFadeTime = 0f;
		m_passFadeInTime = 0f;
		m_passLifeTime = 0f;
		m_deadDelayTime = 0.9f;
		m_hasStoppedSkill = false;
		m_castSkill2 = false;
		m_skill2Timer = -1f;
		m_skinMeshRenderer = null;
		base.OnReset();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_hasLoadedConfig)
		{
			BornFadeIn();
			DieFade();
			switch (data.itemConfig.id)
			{
			case 480147:
				OnUpdateCoffin1();
				break;
			case 480148:
				OnUpdateCoffin2();
				break;
			case 480145:
			case 480149:
			case 480150:
				OnUpdateCoffin3();
				break;
			}
			LifeTimeCheck();
			UpdateDelayDead();
		}
	}

	private void OnUpdateCoffin1()
	{
		if (!m_playBornEffect)
		{
			if (m_animator != null)
			{
				m_animator.CrossFade("Born", 0f, -1, m_bornStartTime);
			}
			if (data.isMainControl)
			{
				FindTarget();
				CastSkill(1);
			}
			m_playBornEffect = true;
		}
	}

	private void OnUpdateCoffin2()
	{
		if (!m_playBornEffect)
		{
			if (m_animator != null)
			{
				m_animator.CrossFade("Smash", 0f, -1, m_bornStartTime);
			}
			if (data.isMainControl)
			{
				FindTarget();
				CastSkill(2);
			}
			m_playBornEffect = true;
		}
	}

	private void OnUpdateCoffin3()
	{
		if (!m_playBornEffect)
		{
			m_playBornEffect = true;
			m_deadCount = m_deadCountMax;
			if (m_animator != null)
			{
				m_animator.CrossFade("Born2", 0f, -1, 0.32f);
			}
			if (data.isMainControl)
			{
				CastSkill(1);
			}
		}
		if (!m_castSkill2 || !isAlive)
		{
			return;
		}
		if (m_skill2Timer > 0f)
		{
			m_skill2Timer -= data.deltaTime;
			return;
		}
		if (m_animator != null)
		{
			m_animator.CrossFade("OnJumped", 0f, -1, m_bornStartTime);
		}
		if (data.isMainControl)
		{
			FindTarget();
			CastSkill(2);
		}
		m_skill2Timer = m_skill2Interval;
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_checkTargetRadius = data.behaviourData.GetValue<float>("CheckTargetRadius");
		m_intervalTime = data.behaviourData.GetValue<float>("IntervalTime");
		m_bornStartTime = data.behaviourData.GetValue<float>("AnimStartTime") / 10000f;
		m_deadCountMax = (int)data.behaviourData.GetValue<float>("DeadCount");
		m_skill2Delay = data.behaviourData.GetValue<float>("DelaySkill2") / 1000f;
		m_skill2Interval = data.behaviourData.GetValue<float>("SkillRepeatInterval") / 1000f;
		m_inLifeTime = data.behaviourData.GetValue<float>("ItemLifeTime") / 1000f;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystem(ClassManager.Get<AliveSearchSystem>(), _token);
	}

	private void CastSkill(int skillSlot)
	{
		data.behaviourData.SetValue("skillSlot", skillSlot);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		ItemBehaviourUtil.CastSkill(this);
	}

	private void PlayAnimator(string StateName)
	{
		if (m_animator != null)
		{
			m_animator.CrossFade(StateName, 0f);
		}
	}

	private void FindTarget()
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
	}

	private static bool FitSignalElement(ElementSnapshot snapshot)
	{
		int elementId = snapshot.elementId;
		return elementId == 400086064 || elementId == 400086065 || elementId == 400086061 || elementId == 400086062 || elementId == 400086063 || elementId == 400086066;
	}

	private void OnSignalElementAdded(ElementSnapshot snapshot)
	{
		switch (snapshot.elementId)
		{
		case 400086064:
			m_animator?.CrossFade("Disappear", 0.25f);
			break;
		case 400086065:
			if (summonType3)
			{
				m_animator?.CrossFade("OnJumped", 0.05f);
				m_castSkill2 = true;
				m_skill2Timer = m_skill2Delay;
			}
			break;
		case 400086061:
		case 400086062:
		case 400086063:
			OnJumpSignal(snapshot.elementId);
			break;
		case 400086066:
			MediaPackUtility.MediaPackPlay("11_101014_035", _bindHandle, 3f);
			m_delayDead = true;
			m_deadDelayTime = 0.5f;
			break;
		}
	}

	private void OnJumpSignal(int elementId)
	{
		int id = data.itemConfig.id;
		if ((elementId != 400086061 || id == 480145) && (elementId != 400086062 || id == 480149) && (elementId != 400086063 || id == 480150) && !m_castSkill2)
		{
			m_animator?.CrossFade("OnJumped", 0.05f);
			m_castSkill2 = false;
			m_skill2Timer = 0.5f;
			if (data.isMainControl)
			{
				FindTarget();
				CastSkill(3);
			}
		}
	}

	private void OnCommonDamageRecord(DamageRecord record)
	{
		PresentationUtility.SyncMediaPackPlay(_bindHandle, "04_198003_020", 3f, EEffectBindType.Local, Vector3.zero);
		if (data.aliveProperty.LocalHp <= 0f && isAlive && !m_delayDead)
		{
			PresentationUtility.SyncMediaPackPlay(_bindHandle, "04_198003_110", 3f, EEffectBindType.World, Vector3.zero);
			m_delayDead = true;
			m_deadDelayTime = 0.5f;
		}
	}

	private void DieFade()
	{
		if (!m_delayDead || m_skinMeshRenderer == null)
		{
			return;
		}
		m_passFadeTime += data.deltaTime;
		float num = Mathf.Min(m_passFadeTime / m_inFadeTime, 1f);
		EffectUtility.SetFadeClip(m_skinMeshRenderer.material, 1f - num, withFadeOn: false);
		if (m_hasStoppedSkill || !data.isMainControl)
		{
			return;
		}
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		Transmit(ETransmitType.SkillStop, args);
		m_hasStoppedSkill = true;
	}

	private void BornFadeIn()
	{
		if (!(m_skinMeshRenderer == null) && !(m_passFadeInTime > m_inFadeInTime))
		{
			m_passFadeInTime += data.deltaTime;
			float value = Mathf.Min(m_passFadeInTime / m_inFadeInTime, 1f);
			EffectUtility.SetFadeClip(m_skinMeshRenderer.material, value, withFadeOn: false);
		}
	}

	private void LifeTimeCheck()
	{
		if (!m_delayDead)
		{
			m_passLifeTime += data.deltaTime;
			if (m_passLifeTime >= m_inLifeTime)
			{
				m_deadDelayTime = 0.5f;
				m_delayDead = true;
			}
		}
	}

	private void UpdateDelayDead()
	{
		if (m_delayDead && isAlive && !(m_deadDelayTime <= 0f))
		{
			m_deadDelayTime -= data.deltaTime;
			if (m_deadDelayTime <= 0f)
			{
				RequestDie();
			}
		}
	}

	private void RequestDie()
	{
		if (data.isMainControl && isAlive)
		{
			data.summonProperty?.summonAgent?.DieWithKilled();
		}
	}
}
