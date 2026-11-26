using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchLineRender : ICatchEffectt
{
	public List<Transform> start = new List<Transform>();

	public List<Transform> move = new List<Transform>();

	public List<Transform> ends = new List<Transform>();

	public float height;

	public GameObject root;

	public Vector3 startOffset;

	public Vector3 endOffset;

	private Transform m_StartTrans;

	private Transform m_targetTransform;

	private float m_catchMaxDistance;

	private Vector3 m_targetPos;

	private Vector3 m_startPos;

	private bool m_IsShow;

	public void Init()
	{
	}

	public void Stop()
	{
	}

	public void Show()
	{
		root.SetActive(value: true);
		m_IsShow = true;
	}

	public void Hide()
	{
		root.SetActive(value: false);
		m_IsShow = false;
	}

	public void Update()
	{
		if (m_IsShow)
		{
			RefreshPos();
		}
	}

	public void ChangeTarget(Transform _start, Transform target, float maxDistance)
	{
		m_catchMaxDistance = maxDistance;
		m_targetTransform = target;
		m_StartTrans = _start;
		RefreshPos();
		Show();
	}

	private void RefreshPos()
	{
		if (!(null == m_targetTransform) && !(null == m_StartTrans))
		{
			m_targetPos = m_targetTransform.position + endOffset;
			m_startPos = m_StartTrans.position + startOffset;
			Vector3 pos = (m_targetPos - m_startPos) / 2f;
			pos.y = 0f;
			pos += m_startPos;
			float num = Mathf.Max(m_targetPos.y, m_startPos.y);
			Vector3 targetPos = m_targetPos;
			targetPos.y = m_startPos.y;
			pos.y = num + Vector3.Distance(targetPos, m_startPos) / m_catchMaxDistance * height;
			ApplyPos(start, m_startPos);
			ApplyPos(move, pos);
			ApplyPos(ends, m_targetPos);
		}
	}

	private void ApplyPos(List<Transform> trans, Vector3 pos)
	{
		if (trans == null)
		{
			return;
		}
		for (int i = 0; i < trans.Count; i++)
		{
			if (!(trans.get_Item(i) == null))
			{
				trans.get_Item(i).position = pos;
			}
		}
	}
}
