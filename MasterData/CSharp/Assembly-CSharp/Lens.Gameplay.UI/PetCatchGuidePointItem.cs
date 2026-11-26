using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.ScreenGuide;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PetCatchGuidePointItem : UIModule
{
	protected const string CLOVER_ANIM_PLAYER = "cloverAnimPlayer";

	protected const string MODULE_CAPTURE = "moduleCapture";

	protected PetCatchCloverAnimPlayer m_cloverAnimPlayer;

	protected RectTransform m_moduleCapture;

	private bool m_isInitialized;

	private bool m_pageOpening;

	private const string PET_CATCH_PAGE_NAME = "pageGetPet";

	public int EntityId { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_cloverAnimPlayer = bind.GetComponent<PetCatchCloverAnimPlayer>("cloverAnimPlayer");
		m_moduleCapture = bind.GetComponent<RectTransform>("moduleCapture");
	}

	public override void Created()
	{
		if ((bool)m_moduleCapture)
		{
			m_moduleCapture.SetActive(_active: false);
		}
	}

	public override void OnOpen()
	{
		if ((bool)m_cloverAnimPlayer)
		{
			m_cloverAnimPlayer.Init();
		}
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
	}

	public override void OnHide()
	{
		m_isInitialized = false;
		m_pageOpening = false;
		EntityId = 0;
		if ((bool)m_cloverAnimPlayer)
		{
			m_cloverAnimPlayer.Clear();
		}
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
	}

	private void OnPageOpen(EUIStatus id, VarList args)
	{
		if (!(args.GetString(0) != "pageGetPet"))
		{
			if ((bool)m_cloverAnimPlayer)
			{
				m_cloverAnimPlayer.PageOpening = true;
			}
			m_pageOpening = true;
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		if (!(args.GetString(0) != "pageGetPet"))
		{
			if ((bool)m_cloverAnimPlayer)
			{
				m_cloverAnimPlayer.PageOpening = false;
			}
			m_pageOpening = false;
		}
	}

	public void InitInfo(ScreenGuidePetCatchItemInfo info)
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			EntityId = info.entityId;
			ShowClover();
			if ((bool)m_cloverAnimPlayer)
			{
				m_cloverAnimPlayer.SetData(info.initCount, info.success, info.maxJumpTimes);
			}
		}
	}

	public void RefreshChallengeTarget(RectTransform guidePointViewPort, Vector3 worldPos)
	{
		bool flag = UIManager.GetPageCount(EUIGroup.Stack) <= 1;
		if (m_pageOpening || !flag)
		{
			m_moduleCapture.localPosition = new Vector3(0f, 10000f, 0f);
			return;
		}
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(worldPos);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(guidePointViewPort, vector, CameraManager.uiCamera, out var localPoint);
		Rect rect = guidePointViewPort.rect;
		float num = rect.width * 0.5f;
		float num2 = rect.height * 0.5f;
		bool flag2 = IsTargetBehindPlayer(CameraManager.mainCamera.transform, worldPos);
		bool flag3 = localPoint.x < 0f - num || localPoint.x > num || localPoint.y < 0f - num2 || localPoint.y > num2;
		if (flag2 | flag3)
		{
			localPoint = GetIntersectionWithEdge(Vector2.zero, localPoint, num, num2);
		}
		else
		{
			localPoint.x = Mathf.Clamp(localPoint.x, 0f - num, num);
			localPoint.y = Mathf.Clamp(localPoint.y, 0f - num2, num2);
		}
		m_moduleCapture.localPosition = localPoint;
	}

	private bool IsTargetBehindPlayer(Transform cameraTrans, Vector3 targetWorldPos)
	{
		if (!cameraTrans)
		{
			return false;
		}
		Vector3 forward = cameraTrans.forward;
		forward.y = 0f;
		Vector3 rhs = targetWorldPos - cameraTrans.position;
		rhs.y = 0f;
		if (rhs.sqrMagnitude < 0.01f)
		{
			return false;
		}
		rhs.Normalize();
		return Vector3.Dot(forward, rhs) < 0f;
	}

	private Vector2 GetIntersectionWithEdge(Vector2 startPoint, Vector2 endPoint, float halfWidth, float halfHeight)
	{
		Vector2 vector = endPoint - startPoint;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return startPoint;
		}
		float num = (0f - halfWidth - startPoint.x) / vector.x;
		float num2 = (halfWidth - startPoint.x) / vector.x;
		float num3 = (0f - halfHeight - startPoint.y) / vector.y;
		float num4 = (halfHeight - startPoint.y) / vector.y;
		float num5 = float.MaxValue;
		if (num > 0.001f)
		{
			num5 = Mathf.Min(num5, num);
		}
		if (num2 > 0.001f)
		{
			num5 = Mathf.Min(num5, num2);
		}
		if (num3 > 0.001f)
		{
			num5 = Mathf.Min(num5, num3);
		}
		if (num4 > 0.001f)
		{
			num5 = Mathf.Min(num5, num4);
		}
		Vector2 result = startPoint + vector * num5;
		result.x = Mathf.Clamp(result.x, 0f - halfWidth, halfWidth);
		result.y = Mathf.Clamp(result.y, 0f - halfHeight, halfHeight);
		return result;
	}

	private void ShowClover()
	{
		if ((bool)m_moduleCapture && !m_moduleCapture.gameObject.activeSelf)
		{
			m_moduleCapture.SetActive(_active: true);
		}
	}
}
