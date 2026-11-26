using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineBindModelBehavior : IAnimatorTimelineBehavior, IClass, IAnimatorTimelineModelActiveChange
{
	private int m_weaponId;

	private int m_weaponIndex;

	private string m_bindTarget;

	private int m_animationStartFrame;

	private EntityHandle m_aliveEntity;

	private EntityHandle m_ownerPlayer;

	private AnimatorTimelineBindModelBehaviorData m_data;

	private List<WeaponFollow> m_weaponList = new List<WeaponFollow>();

	private List<string> m_weaponPathList = new List<string>();

	private bool isAllModel = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => m_data.isLoop;

	public void OnReset()
	{
		if (m_weaponList.Count > 0)
		{
			for (int i = 0; i < m_weaponList.Count; i++)
			{
				ClassManager.Free(m_weaponList.get_Item(i));
			}
			m_weaponList.Clear();
		}
		if (m_ownerPlayer != null)
		{
			m_ownerPlayer.GetEntity<PlayerEntity>()?.handler?.onControllingEntitySwitch.Remove(OnEntityChange);
			m_ownerPlayer = null;
		}
		m_aliveEntity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_aliveEntity = entity;
		m_data = data as AnimatorTimelineBindModelBehaviorData;
		m_weaponIndex = m_data.weaponIndex;
		isAllModel = m_data.weaponIndex == 0;
		m_weaponId = m_data.weaponId;
		if (m_data.manualBindModel)
		{
			m_bindTarget = m_data.bindTarget;
		}
		else
		{
			m_bindTarget = null;
		}
		m_animationStartFrame = m_data.animationStartFrame;
		if (m_weaponList.Count == 0)
		{
			WeaponSkinHelper.GetWeaponPathList(m_aliveEntity.GetEntity<AliveEntity>().data, m_weaponId, m_weaponPathList, m_data.useHeroWeaponSkin);
			for (int i = 0; i < m_weaponPathList.Count; i++)
			{
				if (isAllModel || i == m_weaponIndex - 1)
				{
					WeaponFollow weaponFollow = ClassManager.Get<WeaponFollow>();
					weaponFollow.Initialize(m_aliveEntity, m_weaponId, i, m_weaponPathList.get_Item(i), OnLoadCallBack, followSkillState: false, m_bindTarget);
					m_weaponList.Add(weaponFollow);
				}
			}
		}
		m_ownerPlayer = m_aliveEntity.GetEntity<AliveEntity>()?.GetPlayer();
		if (m_ownerPlayer != null)
		{
			m_ownerPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Add(OnEntityChange);
		}
	}

	private void OnLoadCallBack(ModelControl obj)
	{
		if (!isStart)
		{
			return;
		}
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity != null && entity.data.controlProperty.show)
		{
			for (int i = 0; i < m_weaponList.Count; i++)
			{
				m_weaponList.get_Item(i).SetWeaponActiveState(operateShow: true);
			}
		}
	}

	private void OnEntityChange(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (lastEntity != null && m_aliveEntity != null && lastEntity.entity == m_aliveEntity.entity)
		{
			for (int i = 0; i < m_weaponList.Count; i++)
			{
				m_weaponList.get_Item(i).SetWeaponActiveState(operateShow: false);
			}
		}
	}

	public void Start()
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.show)
		{
			return;
		}
		for (int i = 0; i < m_weaponList.Count; i++)
		{
			m_weaponList.get_Item(i).SetWeaponActiveState(operateShow: true);
			Animator weaponAnimator = m_weaponList.get_Item(i).weaponAnimator;
			if (weaponAnimator == null)
			{
				break;
			}
			AnimatorStateInfo currentAnimatorStateInfo = weaponAnimator.GetCurrentAnimatorStateInfo(0);
			float normalizedTime = (float)m_animationStartFrame / 60f / currentAnimatorStateInfo.length;
			weaponAnimator.Play(currentAnimatorStateInfo.fullPathHash, 0, normalizedTime);
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
		for (int i = 0; i < m_weaponList.Count; i++)
		{
			m_weaponList.get_Item(i).SetWeaponActiveState(operateShow: false);
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		for (int i = 0; i < m_weaponList.Count; i++)
		{
			m_weaponList.get_Item(i).SetWeaponActiveState(operateShow: false);
		}
	}

	public void PreStop()
	{
	}

	public void OnModelActiveChange()
	{
		if (m_weaponList == null)
		{
			return;
		}
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		bool show = entity.data.controlProperty.show;
		if (!show)
		{
			for (int i = 0; i < m_weaponList.Count; i++)
			{
				m_weaponList.get_Item(i).SetWeaponActiveState(show);
			}
		}
		else if (isStart)
		{
			for (int j = 0; j < m_weaponList.Count; j++)
			{
				m_weaponList.get_Item(j).SetWeaponActiveState(show);
			}
		}
	}
}
