using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineEffectBehavior : IAnimatorTimelineBehavior, IClass, IAnimatorTimelineFrameSync
{
	private AnimatorTimelineEffectBehaviorData m_data;

	private EffectPool.EffectHandleRef m_effectHandleRef;

	private EntityHandle m_entity;

	private bool m_baseOnParam;

	private string m_paramName;

	private float m_paramMinValue;

	private float m_paramMaxValue;

	private bool m_canPlayEffect = true;

	private bool m_manualUpdate;

	private int m_curFrame;

	private int m_lastEvaluatedFrame;

	public bool evaluatingUpdate;

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => m_data.isLoop;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(EntityHandle unit, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineEffectBehaviorData;
		m_entity = unit;
		m_baseOnParam = m_data.baseOnParam;
		m_paramName = m_data.paramName;
		m_paramMinValue = m_data.paramMinValue;
		m_paramMaxValue = m_data.paramMaxValue;
		m_manualUpdate = m_data.manualUpdate;
		m_curFrame = startFrame;
		m_lastEvaluatedFrame = startFrame - Mathf.Max(0, m_data.effectStartFrame);
	}

	public void SyncCurrentFrame(int frame)
	{
		m_curFrame = frame;
	}

	public void Start()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		m_lastEvaluatedFrame = startFrame - Mathf.Max(0, m_data.effectStartFrame);
		if (m_baseOnParam)
		{
			float num = entity.data.animator.blackBoard.GetFloat(m_paramName);
			if (num < m_paramMinValue || num > m_paramMaxValue)
			{
				m_canPlayEffect = false;
			}
			else
			{
				m_canPlayEffect = true;
			}
		}
		if ((!entity.data.isMainControl && m_data.effectBindTarget == EEffectBindTarget.Camera) || m_effectHandleRef.effectHandle != null)
		{
			return;
		}
		Vector3 scale = m_data.scale;
		EEffectScaleType bindScaleType = (EEffectScaleType)m_data.effectScaleType;
		if (m_data.isScaleByModelScale)
		{
			Vector3 localScale = entity.transform.localScale;
			scale = new Vector3(localScale.x * m_data.scale.x, localScale.y * m_data.scale.y, localScale.z * m_data.scale.z);
			bindScaleType = EEffectScaleType.World;
		}
		string vfxPrefab = TDMediaPackTable.GetMediaPack(m_data.mediaPackName).GetVfxPrefab(0);
		if (!string.IsNullOrEmpty(vfxPrefab) && m_canPlayEffect)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
			Quaternion quaternion = Quaternion.identity;
			if (m_data.effectBindType != 1)
			{
				quaternion = entity.data.transform.rotation;
			}
			Vector3 vector = Vector3.zero;
			if (m_data.effectType == EffectType.LineRender)
			{
				vector = entity.data.transform.position.ToVector3();
			}
			effectTransmitArgs.id = EffectManager.GetEffectId();
			effectTransmitArgs.offset = quaternion * m_data.offset + vector;
			effectTransmitArgs.euler = m_data.euler;
			effectTransmitArgs.rotateType = m_data.rotateType;
			effectTransmitArgs.bindPoint = m_data.bindPoint;
			effectTransmitArgs.bindType = (EEffectBindType)m_data.effectBindType;
			effectTransmitArgs.duration = m_data.duration;
			effectTransmitArgs.path = vfxPrefab;
			effectTransmitArgs.resourceId = m_data.path.GetHashCode();
			effectTransmitArgs.freezeRotX = m_data.freezeRotX;
			effectTransmitArgs.freezeRotY = m_data.freezeRotY;
			effectTransmitArgs.freezeRotZ = m_data.freezeRotZ;
			effectTransmitArgs.effectType = m_data.effectType;
			effectTransmitArgs.startFrame = m_data.effectStartFrame;
			effectTransmitArgs.bindTarget = m_data.effectBindTarget;
			effectTransmitArgs.mediaPackName = m_data.mediaPackName;
			if (!string.IsNullOrEmpty(m_data.audioPackName))
			{
				effectTransmitArgs.overrideAudio = true;
				effectTransmitArgs.audioPackName = m_data.audioPackName;
			}
			effectTransmitArgs.manualUpdate = m_manualUpdate;
			effectTransmitArgs.scale = scale;
			effectTransmitArgs.bindScaleType = bindScaleType;
			effectTransmitArgs.onEffectCreated = OnEffectCreated;
			entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			m_effectHandleRef = effectTransmitArgs.effectHandleRef;
			effectTransmitArgs.Free();
		}
	}

	public void Update(int frame)
	{
		m_curFrame = frame;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || m_effectHandleRef.effectHandle == null)
		{
			return;
		}
		if (m_baseOnParam && m_effectHandleRef.effectHandle != null)
		{
			float num = entity.data.animator.blackBoard.GetFloat(m_paramName);
			if (num < m_paramMinValue || num > m_paramMaxValue)
			{
				FreeEffect();
			}
		}
		if (m_manualUpdate)
		{
			IEffect effect = m_effectHandleRef.effectHandle?.effectGo;
			if (effect != null)
			{
				EvaluateManualEffect(effect, frame);
			}
		}
	}

	public void End()
	{
		if (evaluatingUpdate)
		{
			FreeEffect(imm: true);
			evaluatingUpdate = false;
		}
		else
		{
			FreeEffect();
		}
	}

	private void OnEffectCreated(IEffect effect)
	{
		if (!m_data.isScaleByModelScale && m_data.effectScaleType != 1 && effect.transform.parent != null)
		{
			Transform parent = effect.transform.parent;
			effect.transform.localScale = parent.localScale.x / parent.lossyScale.x * m_data.scale;
		}
		if (m_data.setTarget)
		{
			Transform transform = m_entity.GetEntity<AliveEntity>().model.GetTransform(m_data.targetBoneName);
			if ((object)transform != null)
			{
				effect.SetTarget(transform);
			}
		}
		if (!m_manualUpdate)
		{
			return;
		}
		bool flag = m_curFrame > m_lastEvaluatedFrame;
		EvaluateManualEffect(effect, m_curFrame);
		if (flag)
		{
			effect.Agent.ReplayProperties();
			effect.RefreshParticlePlaybackSpeed();
		}
		if (effect is EffectControl effectControl)
		{
			for (int i = 0; i < effectControl.subEffectsMono.Count; i++)
			{
				(effectControl.subEffectsMono.get_Item(i) as ISubEffect)?.Play();
			}
		}
	}

	private void EvaluateManualEffect(IEffect effect, int targetFrame)
	{
		int num = targetFrame - m_lastEvaluatedFrame;
		if (num < 0)
		{
			ResampleManualEffect(effect, targetFrame);
		}
		else if (num != 0)
		{
			effect.Evaluate((float)num * TimeManager.fixedDeltaTime);
			m_lastEvaluatedFrame = targetFrame;
		}
	}

	private void ResampleManualEffect(IEffect effect, int targetFrame)
	{
		float dt = (float)Mathf.Max(0, m_data.effectStartFrame + targetFrame - startFrame) * TimeManager.fixedDeltaTime;
		if (effect is EffectControl effectControl)
		{
			effectControl.EvaluateAnimatorTimeline(dt, isSimulate: true);
		}
		else
		{
			effect.Evaluate(dt, restart: true, restartAnim: true);
		}
		effect.RefreshParticlePlaybackSpeed();
		m_lastEvaluatedFrame = targetFrame;
	}

	private void FreeEffect(bool imm = false)
	{
		if (m_effectHandleRef.effectHandle == null)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_data.exitEffect)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = m_effectHandleRef.handleIndex;
			entity?.Transmit(ETransmitType.ExitEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
		if (imm || m_data.duration <= 0)
		{
			if (m_manualUpdate)
			{
				m_effectHandleRef.effectHandle.effectGo?.ResumeManualPlayback();
			}
			EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs2.id = m_effectHandleRef.handleIndex;
			entity?.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs2);
			effectTransmitArgs2.Free();
		}
		else if (m_manualUpdate)
		{
			IEffect effectGo = m_effectHandleRef.effectHandle.effectGo;
			if (effectGo != null)
			{
				effectGo.ResumeManualPlayback();
				EffectTransmitArgs effectTransmitArgs3 = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs3.id = m_effectHandleRef.handleIndex;
				entity?.Transmit(ETransmitType.ExitEffect, effectTransmitArgs3);
				effectTransmitArgs3.Free();
			}
		}
		m_effectHandleRef = default;
	}

	public void OnReset()
	{
		if (m_effectHandleRef.effectHandle != null)
		{
			EffectManager.FreeEffectHandleRef(m_effectHandleRef, -1);
			m_effectHandleRef = default;
		}
		((IAnimatorTimelineBehavior)this).isStart = false;
		m_canPlayEffect = true;
		m_data = null;
		m_manualUpdate = false;
		m_curFrame = 0;
		m_lastEvaluatedFrame = 0;
		evaluatingUpdate = false;
	}

	public void Evaluate(int frame)
	{
		float num = (float)(frame - startFrame) / 60f;
		if (!isStart || (m_data.duration > 0 && num * 1000f >= (float)m_data.duration))
		{
			FreeEffect(imm: true);
			return;
		}
		if (m_effectHandleRef.effectHandle == null)
		{
			m_effectHandleRef = default;
			m_canPlayEffect = true;
			Start();
		}
		if (m_effectHandleRef.effectHandle != null)
		{
			IEffect effectGo = m_effectHandleRef.effectHandle.effectGo;
			if (effectGo != null)
			{
				bool isSimulate = Macro.EFFECT_AUTO_PLAY_OPTIMIZATION || !Macro.EFFECT_SIMULATE_OPTIMIZATION;
				effectGo.Evaluate(num, restart: true, restartAnim: true, isSimulate);
				effectGo.Agent.SetSpeed(0f, EffectConst.Sign.EffectSystem);
			}
		}
	}

	public void Stop()
	{
		End();
	}

	public void PreStop()
	{
		if (m_data.freeOnStatePreExit)
		{
			FreeEffect();
		}
	}
}
