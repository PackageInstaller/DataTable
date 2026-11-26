using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletModelControl : IClass
{
	private List<BulletModelEffectComponent> m_bulletModelEffects = new List<BulletModelEffectComponent>();

	private Quaternion m_initModelRot;

	private BulletData m_data;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnBulletModelInit(BulletData bulletData, float catchUpTime)
	{
		m_data = bulletData;
		if (bulletData.bulletModelEffect != null)
		{
			if (!bulletData.bulletModelEffect.gameObject.activeSelf)
			{
				bulletData.bulletModelEffect.gameObject.SetActive(value: true);
			}
			m_initModelRot = bulletData.bulletModelEffect.gameObject.transform.rotation;
			BulletModelEffectComponent bulletModelEffectComponent = ClassManager.Get<BulletModelEffectComponent>();
			bulletModelEffectComponent.OnInit(bulletData.bulletModelEffect, catchUpTime);
			m_bulletModelEffects.Add(bulletModelEffectComponent);
		}
	}

	public void OnUpdate(float _deltaTime)
	{
		if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
		{
			float num = ((m_data.deltaTime > 0f && TimeManager.globalDeltaTime > 0f) ? (m_data.deltaTime / TimeManager.globalDeltaTime) : 0f);
			float num2 = ((m_data.bulletConfig.effectPlaySpeed > 0f) ? m_data.bulletConfig.effectPlaySpeed : 1f);
			m_data.bulletModelEffect?.Agent.SetSpeed(num * num2, EffectConst.Sign.RawSpeed);
		}
		else
		{
			foreach (BulletModelEffectComponent bulletModelEffect in m_bulletModelEffects)
			{
				bulletModelEffect.Update(_deltaTime);
			}
		}
		int effectDuration = m_data.effectDuration;
		if (effectDuration == -1 || effectDuration <= 0 || !(m_data.lifeTime * 1000f > (float)effectDuration))
		{
			return;
		}
		foreach (BulletModelEffectComponent bulletModelEffect2 in m_bulletModelEffects)
		{
			bulletModelEffect2.OnBulletEnd();
		}
	}

	public void OnLateUpdate()
	{
		if (m_data.bulletModelEffect != null && (m_data.freezeEffectRotX || m_data.freezeEffectRotY || m_data.freezeEffectRotZ))
		{
			Transform transform = m_data.bulletModelEffect.transform;
			Vector3 eulerAngles = transform.rotation.eulerAngles;
			Vector3 euler = new Vector3(m_data.freezeEffectRotX ? m_initModelRot.eulerAngles.x : eulerAngles.x, m_data.freezeEffectRotY ? m_initModelRot.eulerAngles.y : eulerAngles.y, m_data.freezeEffectRotZ ? m_initModelRot.eulerAngles.z : eulerAngles.z);
			transform.rotation = Quaternion.Euler(euler);
		}
	}

	public void OnBulletModelEnd()
	{
		for (int i = 0; i < m_bulletModelEffects.Count; i++)
		{
			m_bulletModelEffects.get_Item(i).OnBulletEnd();
		}
	}

	public void OnReset()
	{
		for (int i = 0; i < m_bulletModelEffects.Count; i++)
		{
			ClassManager.Free(m_bulletModelEffects.get_Item(i));
		}
		m_bulletModelEffects.Clear();
	}
}
