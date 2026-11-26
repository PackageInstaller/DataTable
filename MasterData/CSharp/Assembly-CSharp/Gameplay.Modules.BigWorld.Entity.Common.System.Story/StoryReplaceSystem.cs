using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.System.Story;

public class StoryReplaceSystem : ISystem, IClass
{
	private StoryReplaceRecord m_Record;

	private EntityHandle m_EntityHandle;

	private bool m_IsReverted;

	public string className { get; set; } = "StoryReplaceSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public StoryReplaceRecord Record => m_Record;

	public bool IsReverted => m_IsReverted;

	public void SetRecord(StoryReplaceRecord record)
	{
		m_Record = record;
		m_IsReverted = false;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
	}

	public void OnReset()
	{
		if (m_Record != null)
		{
			Revert();
			m_Record = null;
		}
	}

	public void Revert()
	{
		if (m_Record == null || m_IsReverted)
		{
			return;
		}
		m_IsReverted = true;
		StoryReplaceRecord record = m_Record;
		if (record.gameObject == null)
		{
			return;
		}
		if (record.replaceType == StoryReplaceType.AliveEntity)
		{
			AliveEntity aliveEntity = record.aliveEntityHandle?.GetEntity<AliveEntity>();
			if (record.aliveEntityHandle != null && aliveEntity != null && aliveEntity.transform != null)
			{
				BiologyAvatar biologyAvatar = record.aliveEntityHandle.GetEntity<AliveEntity>().model?.Get<BiologyAvatar>();
				if (biologyAvatar != null)
				{
					if (biologyAvatar.animator != null)
					{
						biologyAvatar.animator.enabled = record.animatorEnabled;
						biologyAvatar.animator.applyRootMotion = record.animatorApplyRootMotion;
						biologyAvatar.animator.animator.cullingMode = record.animatorCullingMode;
					}
					if (record.biologyDataChanged)
					{
						biologyAvatar.CancelPreviewLevel();
						biologyAvatar.SetTheoryShadowLodLv(record.biologyDataTheoryShadowLodLv);
						biologyAvatar.UpdateAllPart();
						biologyAvatar.isSync = record.biologyDataIsSync;
					}
					biologyAvatar.GetComponent<KiboExpression>()?.CancelControl(KiboExpression.ELayer.EStory);
				}
				if (aliveEntity.transform.gameObject == record.gameObject || biologyAvatar?.gameObject == record.gameObject)
				{
					if (!string.IsNullOrEmpty(record.aliveEntityName))
					{
						record.aliveEntityHandle.entity.transform.gameObject.name = record.aliveEntityName;
					}
					aliveEntity.SetLogicActive(active: true, EntityVisibleData.EEntityVisibleSourceType.SupStoryManager);
					AzurWorld.Instance.SetEntityAttachToNode(record.aliveEntityHandle, record.aliveEntityHandle.entity.data.relatedWorldNode);
					if (record.hasRecordEntityParentTRS && record.entityParent != null)
					{
						Transform rawTransform = aliveEntity.transform.GetRawTransform();
						rawTransform.SetParent(record.entityParent);
						rawTransform.SetSiblingIndex(record.entitySiblingIndex);
						rawTransform.localPosition = record.entityLocalPosition;
						rawTransform.localRotation = record.entityLocalRotation;
						rawTransform.localScale = record.entityLocalScale;
					}
					AzurWorld.visbleMgr.SetEntityVisibleForStoryLogic(show: true, record.aliveEntityHandle.entity.data.entityId);
				}
				AzurWorld.AOI.SetIgnoreRangeCheck(record.aliveEntityHandle.entity.data.entityId, ignore: false);
			}
			if (record.hasRecordParentTRS)
			{
				record.gameObject.transform.parent.localPosition = record.parentLocalPosition;
				record.gameObject.transform.parent.localRotation = record.parentLocalRotation;
				record.gameObject.transform.parent.localScale = record.parentLocalScale;
			}
			record.gameObject.transform.localPosition = record.localPosition;
			record.gameObject.transform.localRotation = record.localRotation;
			record.gameObject.transform.localScale = record.localScale;
			if (!string.IsNullOrEmpty(record.bindBiologyName))
			{
				BiologyAvatar biologyAvatar2 = aliveEntity?.model?.Get<BiologyAvatar>();
				if (biologyAvatar2 != null)
				{
					biologyAvatar2.gameObject.name = record.bindBiologyName;
				}
			}
			record.gameObject.transform.gameObject.SetActive(record.active);
			foreach (Component newComponent in record.newComponents)
			{
				if (newComponent is StoryCharacterAnimationControl storyCharacterAnimationControl)
				{
					if (storyCharacterAnimationControl.PlayableAnimancer == null)
					{
						continue;
					}
					Object.Destroy(storyCharacterAnimationControl.PlayableAnimancer);
				}
				Object.Destroy(newComponent);
			}
		}
		ClassManager.Free(record);
	}
}
