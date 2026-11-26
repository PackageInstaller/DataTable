using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class RealTimeCatchRejectHud : MonoBehaviour
{
	public GameObject rejectRoot;

	public GameObject kuangbao;

	public GameObject xiongshou;

	public GameObject juqing;

	public GameObject highLevel;

	public GameObject hpAboveThreshold;

	public GameObject mythicalBeastCountLimit;

	private RectTransform m_rectTransform;

	private RectTransform m_parentTransform;

	private EntityHandle m_monsterEntity;

	private Transform m_target;

	private Vector4 m_offset;

	private void Awake()
	{
		m_rectTransform = transform as RectTransform;
		m_parentTransform = transform.parent as RectTransform;
		HideRoot();
	}

	public void SetTargetMonster(EntityHandle monsterEntity)
	{
		m_monsterEntity = monsterEntity;
		m_target = null;
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			HideRoot();
			return;
		}
		MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
		if (entity == null || entity.data == null)
		{
			HideRoot();
			return;
		}
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(entity.data));
		List<float> bloodBarPos = data.GetBloodBarPos();
		float w = ((bloodBarPos.Count > 3) ? bloodBarPos.get_Item(3) : 0f);
		m_offset = new Vector4(bloodBarPos.get_Item(0), bloodBarPos.get_Item(1), bloodBarPos.get_Item(2), w);
		if (entity.transform != null)
		{
			Transform transform = entity.model.GetTransform(data.bloodBarNode);
			if (transform == null)
			{
				transform = entity.model.GetTransform("HitPoint");
				m_offset = Vector4.zero;
			}
			m_target = transform;
		}
	}

	public void Hide()
	{
		m_monsterEntity = null;
		m_target = null;
		HideRoot();
	}

	private void LateUpdate()
	{
		if (m_monsterEntity == null || !m_monsterEntity.IsValid())
		{
			HideRoot();
			return;
		}
		if (m_rectTransform == null || m_parentTransform == null || m_target == null)
		{
			HideRoot();
			return;
		}
		MonsterEntity entity = m_monsterEntity.GetEntity<MonsterEntity>();
		if (entity == null || entity.data == null)
		{
			HideRoot();
			return;
		}
		PetCatchManager.ECatchRejectReason reason = PetCatchManager.CheckCatchRejectReason(entity.data);
		if (!PetCatchManager.ShouldShowCatchRejectHud(reason))
		{
			HideRoot();
			return;
		}
		if (!AzurWorld.PetCatchManagerMgr.IsInScreen(m_monsterEntity))
		{
			HideRoot();
			return;
		}
		UpdateFollow();
		if (rejectRoot != null && !rejectRoot.activeSelf)
		{
			rejectRoot.SetActive(value: true);
		}
		SetChildActive(reason, entity.data);
	}

	private void UpdateFollow()
	{
		Vector3 zero = Vector3.zero;
		zero.y = m_offset.y;
		Vector3 position = m_target.position + zero;
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, CameraManager.uiCamera, out var localPoint))
		{
			float num = global::Azur.Gameplay.UI.UIManager.recorder.canvasScaler.referenceResolution.y / 2f - (float)TDGameTable.QueryInt(ConstType.PET_CATCH_HUD_SHOW_RANGE, 110);
			localPoint.y = Mathf.Clamp(localPoint.y, 0f - num, num);
			m_rectTransform.anchoredPosition = localPoint;
		}
	}

	private void SetChildActive(PetCatchManager.ECatchRejectReason reason, MonsterData monsterData)
	{
		bool active = reason == PetCatchManager.ECatchRejectReason.SkillUncatchable;
		bool active2 = reason == PetCatchManager.ECatchRejectReason.LevelOverLimit;
		bool active3 = reason == PetCatchManager.ECatchRejectReason.HpAboveThreshold;
		bool active4 = reason == PetCatchManager.ECatchRejectReason.MythicalBeastCountLimit;
		bool active5 = false;
		bool active6 = false;
		if (reason == PetCatchManager.ECatchRejectReason.FierceOrStory)
		{
			switch (monsterData.CatchType)
			{
			case MonsterData.ECatchType.FierceMonster:
				active5 = true;
				break;
			case MonsterData.ECatchType.StoryEnemy:
				active6 = true;
				break;
			}
		}
		SetActiveSafe(kuangbao, active);
		SetActiveSafe(xiongshou, active5);
		SetActiveSafe(juqing, active6);
		SetActiveSafe(highLevel, active2);
		SetActiveSafe(hpAboveThreshold, active3);
		SetActiveSafe(mythicalBeastCountLimit, active4);
	}

	private void HideRoot()
	{
		if (rejectRoot != null && rejectRoot.activeSelf)
		{
			rejectRoot.SetActive(value: false);
		}
	}

	private static void SetActiveSafe(GameObject go, bool active)
	{
		if (go != null && go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}
}
