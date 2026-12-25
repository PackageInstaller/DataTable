using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

public class UserGuideStepInfo
{
	public interface IPageInfo
	{
		bool IsShowNPCDialog();

		string GetNPCIconPath();

		bool IsRemoteNPC();

		string GetNPCName();

		string GetDialogStr();

		string GetDialogAudioPath();
	}

	public int m_stepId;

	public bool isShowOperationAreaEffect;

	public string OpreationAreaEffectMode;

	public bool isShowOperationNotice;

	public bool isShowMaskPanel;

	public bool isStepEndByOpreatorAreaClick;

	public bool isPassEventOnStepEnd = true;

	public bool isQuitStepWhenClickMaskArea;

	public bool m_useNPCChat;

	public int m_npcChatDummyIndex;

	public Vector2 m_npcChatOffset;

	public UITaskBase m_targetTask;

	public int m_dragFlag;

	public float m_dragDistance;

	public string m_waitForTaskName;

	public List<IPageInfo> m_pageList = new List<IPageInfo>();

	private Vector2 m_operationAreaCenter;

	private Vector2 m_operationAreaSize;

	public int m_dragFlagTypeOnStepEnd;

	private const float DefaultClickRadious = 100f;

	private const float MiniClickRadious = 15f;

	public Vector2 OperationAreaCenter => m_operationAreaCenter;

	public Vector2 OperationAreaSize => m_operationAreaSize;

	public void SetOperationAreaInfo(Vector2 p1, Vector2 p2)
	{
		m_operationAreaCenter = p1;
		m_operationAreaSize = SetRectransform(p2);
	}

	public void SetOperationAreaInfo(Camera p1, RectTransform p2)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(p1, p2.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.GetComponentInChildren<Canvas>(includeInactive: true).gameObject.transform as RectTransform, screenPoint, p1, out var localPoint);
		m_operationAreaSize = SetRectransform(p2.rect.size);
		m_operationAreaCenter = localPoint - new Vector2(m_operationAreaSize.x * (p2.pivot.x - 0.5f), m_operationAreaSize.y * (p2.pivot.y - 0.5f));
	}

	public void SetOperationAreaInfo(Camera p1, Vector2 p2, Vector2 p3)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.GetComponentInChildren<Canvas>(includeInactive: true).gameObject.transform as RectTransform, p2, p1, out var localPoint);
		m_operationAreaSize = SetRectransform(p3);
		m_operationAreaCenter = localPoint;
	}

	public void SetOperationAreaSize(Vector2 p1)
	{
		m_operationAreaSize = p1;
	}

	private Vector2 SetRectransform(Vector2 p1)
	{
		if (p1.x < 15f && p1.y < 15f)
		{
			return new Vector2(100f, 100f);
		}
		return p1;
	}
}
