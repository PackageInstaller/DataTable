using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class CapsuleAOSystem : ISystem, IClass, ITransmit, IUpdate
{
	private CapsuleRD[] m_capsuleRds;

	private bool m_isControlEntity;

	private EntityHandle m_EntityHandle;

	private float m_capsuleAOIntensity;

	private float m_capsuleCompress;

	private bool m_hasCapsule;

	private Vector3 lastpos = Vector3.zero;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticLateUpdateCondition { get; } = true;

	public string className { get; set; } = "CapsuleAOSystem";

	public bool isUpdateFrameAble { get; } = true;

	private AliveEntity m_aliveEntity => m_EntityHandle?.GetEntity<AliveEntity>();

	public bool staticBeforeUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		List<CapsuleRD> list = new List<CapsuleRD>();
		m_aliveEntity.model.Gets(ref list);
		m_capsuleRds = list.ToArray();
		m_hasCapsule = m_capsuleRds.Length != 0;
		BiologyAvatar biologyAvatar = m_aliveEntity.model.Get<BiologyAvatar>();
		m_capsuleAOIntensity = biologyAvatar.capsuleAOIntensity;
		m_capsuleCompress = biologyAvatar.capsuleCompress;
		if (CapsuleDataManager.Instance == null)
		{
			new CapsuleDataManager();
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SetControlEntity:
			if (m_hasCapsule)
			{
				m_isControlEntity = true;
				CapsuleDataManager.Instance.CapsuleAOIntensity = m_capsuleAOIntensity;
				CapsuleDataManager.Instance.CapsuleCompress = m_capsuleCompress;
				CapsuleDataManager.Instance.InitData(m_capsuleRds);
			}
			break;
		case ETransmitType.UnsetControlEntity:
			if (m_hasCapsule)
			{
				m_isControlEntity = false;
				CapsuleDataManager.Instance.OnBreak();
			}
			break;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
		if (m_isControlEntity && !m_aliveEntity.data.controlProperty.background)
		{
			Vector3 position = m_aliveEntity.transform.position;
			if (!(Vector3.Distance(position, lastpos) < 0.1f))
			{
				CapsuleDataManager.Instance.UpdateCapsuleData(m_aliveEntity.transform.position);
				lastpos = position;
			}
		}
	}

	public void OnReset()
	{
		if (m_isControlEntity)
		{
			CapsuleDataManager.Instance.OnBreak();
		}
		m_hasCapsule = false;
		m_capsuleRds = null;
		lastpos = Vector3.zero;
	}
}
