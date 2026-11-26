using System;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WaterEffectSystem : IClass, ISystem, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private bool isPlayEffect;

	private int m_flyWaterEffectId;

	private bool isIgnoreCamEffect;

	private UniTask _uniTask = UniTask.CompletedTask;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "WaterEffectSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
		isIgnoreCamEffect = false;
	}

	public void OnBeforeUpdate()
	{
	}

	private bool FlyMoving()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if ((entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air || entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.HookAir || entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Glide) && entity.state.IsMountMoving())
		{
			return true;
		}
		return false;
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		bool flag = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.flyWaterCheck && FlyMoving();
		if (isPlayEffect != flag)
		{
			isPlayEffect = flag;
			WaterEffectPlay(isPlayEffect);
		}
		if (isPlayEffect && m_flyWaterEffectId != 0)
		{
			Transform rawTransform = m_entity.GetEntity<AliveEntity>().data.transform.GetRawTransform();
			float y = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.waterLevel - rawTransform.position.y;
			MediaPackUtility.MediaPackRebind(m_entity, m_flyWaterEffectId, new Vector3(0f, y, 0f));
		}
	}

	private void WaterEffectPlay(bool playEffect)
	{
		if (playEffect)
		{
			if (m_flyWaterEffectId == 0)
			{
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				Transform rawTransform = entity.data.transform.GetRawTransform();
				float y = entity.data.characterControlProperty.waterLevel - rawTransform.position.y;
				DoPlayCamEffect();
				m_flyWaterEffectId = MediaPackUtility.MediaPackPlay(Macro.mountFlyWaterEffect, m_entity, -1f, EEffectBindType.Local, "", new Vector3(0f, y, 0f));
			}
		}
		else if (m_flyWaterEffectId != 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity, m_flyWaterEffectId);
			m_flyWaterEffectId = 0;
		}
	}

	private async UniTask DoPlayCamEffect()
	{
		if (!isIgnoreCamEffect && m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			isIgnoreCamEffect = true;
			MediaPackUtility.MediaPackPlay(Macro.mountFlyWaterCamEffect, m_entity, 2f, EEffectBindType.Local, "", Vector3.zero, EEffectBindTarget.Camera);
			await _uniTask.Timeout(TimeSpan.FromSeconds(2.0));
			isIgnoreCamEffect = false;
		}
	}

	public void OnReset()
	{
		if (m_flyWaterEffectId != 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity, m_flyWaterEffectId);
			m_flyWaterEffectId = 0;
		}
		isPlayEffect = false;
		isIgnoreCamEffect = false;
		_uniTask.Forget();
	}

	void IUpdate.OnLateUpdate()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.LeaveRide || type == ETransmitType.ChangeControlConfig)
		{
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetFlyWaterCheck(check: false);
			OnReset();
		}
	}
}
