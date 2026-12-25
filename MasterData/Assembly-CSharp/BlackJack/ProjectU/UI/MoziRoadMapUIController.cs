using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMapUIController : MonoBehaviour
{
	private bool m_isFreezeMap;

	private float m_rangeX;

	private float m_rangeY;

	private Transform m_aimObj;

	private Transform m_mapRoot;

	private RectTransform m_mapTrans;

	private Dictionary<string, Transform> m_mapNode2MapTrans = new Dictionary<string, Transform>();

	private void Awake()
	{
		m_aimObj = base.transform.Find("StoryMaskImage");
		m_mapRoot = base.transform.Find("MapRoot");
		Transform transform = m_mapRoot.Find("NodeList");
		m_mapTrans = m_mapRoot.Find("BGGroup") as RectTransform;
		m_mapNode2MapTrans.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			m_mapNode2MapTrans.set_Item(child.name, child);
		}
		m_rangeX = (m_mapTrans.rect.width - (float)Screen.width) / 2f;
		m_rangeY = (m_mapTrans.rect.height - (float)Screen.height) / 2f;
	}

	public void SetMapFreeze(bool p1)
	{
		m_isFreezeMap = p1;
		if (p1)
		{
			m_mapRoot.localPosition = new Vector3(60f, 30f, 0f);
			m_mapTrans.localScale = new Vector3(0.41f, 0.47f, 1f);
		}
		else
		{
			m_mapTrans.DOKill();
			m_mapTrans.DOScale(Vector3.one, 1f);
		}
	}

	public void SetFocus(string p1)
	{
		if (!m_isFreezeMap)
		{
			Transform value = null;
			if (m_mapNode2MapTrans.TryGetValue(p1, out value))
			{
				Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
				RectTransform p2 = transform as RectTransform;
				Vector3 vector = m_aimObj.position - value.position;
				Vector2 p3 = UIUtility.WorldToLocalPosition(m_mapRoot.position + vector, uiSceneGroup1Camera, p2, uiSceneGroup1Camera);
				p3 = ClampCameraPosition(p3);
				m_mapRoot.DOKill();
				m_mapRoot.DOLocalMove(p3, 1f);
			}
		}
	}

	private Vector2 ClampCameraPosition(Vector2 p1)
	{
		p1.x = Mathf.Clamp(p1.x, 0f - m_rangeX, m_rangeX);
		p1.y = Mathf.Clamp(p1.y, 0f - m_rangeY, m_rangeY);
		return p1;
	}
}
