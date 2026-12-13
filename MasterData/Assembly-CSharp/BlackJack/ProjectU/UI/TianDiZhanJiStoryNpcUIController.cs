using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryNpcUIController : UIControllerBase
{
	public static Action<int> EventOnClickBubble;

	public int m_waypoint;

	public GameObject m_bubbleObj;

	public CommonUIStateController m_bubbleStateCtrl;

	private Button m_bubbleBtn;

	private SpineActor m_actor;

	public SpineActor actor => m_actor;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		RectTransform obj = transform as RectTransform;
		obj.anchorMin = new Vector2(0.5f, 0f);
		obj.anchorMax = new Vector2(0.5f, 0f);
		obj.pivot = new Vector2(0.5f, 0f);
		m_actor = gameObject.GetComponent<SpineActor>();
		if (m_actor != null)
		{
			m_actor.Init();
		}
	}

	public override void Clear()
	{
		base.Clear();
		ClearBubble();
		if (m_actor != null)
		{
			m_actor.Clear();
			m_actor = null;
		}
	}

	public void SetPos(Vector2 _1, int _1)
	{
		transform.localPosition = _1;
		transform.SetLocalScaleX(-_1);
	}

	public Vector2 GetPos()
	{
		return transform.localPosition;
	}

	public int GetDirection()
	{
		if (!(transform.localScale.x < 0f))
		{
			return -1;
		}
		return 1;
	}

	public void PlayAnim(string _1, bool _1 = true, Action _1 = null)
	{
		if ((bool)m_actor)
		{
			m_actor.Play(_1, 0.2f, _1, _1);
		}
	}

	public void ShowBubble(int _1, GameObject _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (m_bubbleObj == null || m_bubbleObj.name != _1.name)
		{
			ClearBubble();
			m_bubbleObj = GameObjectInstanteUtil.Instantiate(_1, transform);
			m_bubbleStateCtrl = m_bubbleObj.GetComponent<CommonUIStateController>();
			m_bubbleBtn = m_bubbleObj.GetComponentInChildren<Button>();
			if ((bool)m_bubbleBtn)
			{
				m_bubbleBtn.onClick.AddListener(OnBubbleClick);
			}
		}
		if (m_bubbleObj != null)
		{
			RectTransform obj = m_bubbleObj.transform as RectTransform;
			Vector2 anchorMin = (obj.anchorMax = new Vector2(0.5f, 1f));
			obj.anchorMin = anchorMin;
			obj.pivot = new Vector2(0.5f, 0f);
			obj.anchoredPosition = new Vector2(0f, 10f);
		}
		if (m_bubbleStateCtrl != null)
		{
			m_bubbleStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void HideBubble(bool _1 = true)
	{
		if ((bool)m_bubbleStateCtrl)
		{
			m_bubbleStateCtrl.SetToUIStateExtra("Close", !_1, _1);
		}
	}

	private void ClearBubble()
	{
		if (m_bubbleObj != null)
		{
			if ((bool)m_bubbleBtn)
			{
				m_bubbleBtn.onClick.RemoveAllListeners();
			}
			UnityEngine.Object.Destroy(m_bubbleObj);
			m_bubbleStateCtrl = null;
			m_bubbleObj = null;
			m_bubbleBtn = null;
		}
	}

	private void OnBubbleClick()
	{
		if (EventOnClickBubble != null)
		{
			EventOnClickBubble(m_waypoint);
		}
	}
}
