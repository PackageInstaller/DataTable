using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class WardrobeClipComponent : MonoBehaviour
{
	public int currentIndex;

	public List<WardrobeGroupClipData> groups;

	private bool m_toFade;

	public int m_targetIndex;

	public float crossDuration = 0.25f;

	private float m_crossTime;

	private List<Transform> m_transList = new List<Transform>();

	private List<ClipData> m_clipDatas = new List<ClipData>();

	private void Start()
	{
		Transform parent = transform.Find("Global");
		GetChildTransform(parent, ref m_transList);
		for (int i = 0; i < groups.Count; i++)
		{
			groups.get_Item(i)?.Start(ref m_transList);
		}
	}

	private void Update()
	{
		m_clipDatas.Clear();
		if (groups.Count <= 0)
		{
			return;
		}
		groups.get_Item(currentIndex)?.Update();
		groups.get_Item(currentIndex)?.GetClips(ref m_clipDatas);
		if (m_toFade)
		{
			groups.get_Item(m_targetIndex)?.Update();
			m_crossTime -= Time.deltaTime;
			float num = m_crossTime / crossDuration;
			groups.get_Item(m_targetIndex)?.Combine(ref m_clipDatas, num, 1f - num);
			if (num <= 0f)
			{
				groups.get_Item(currentIndex)?.Reset();
				m_toFade = false;
				currentIndex = m_targetIndex;
			}
		}
		for (int i = 0; i < m_clipDatas.Count; i++)
		{
			ClipData clipData = m_clipDatas.get_Item(i);
			Transform trans = clipData.trans;
			if (trans != null)
			{
				trans.localPosition = clipData.localPosition;
				trans.localRotation = clipData.localRotation;
				trans.localScale = clipData.localScale;
			}
		}
	}

	public void CrossFade(int clipIndex)
	{
		if (m_targetIndex != clipIndex)
		{
			m_crossTime = crossDuration;
			m_toFade = true;
			m_targetIndex = clipIndex;
			if (m_targetIndex >= groups.Count)
			{
				m_targetIndex = -1;
			}
			if (m_targetIndex < 0)
			{
				m_targetIndex = -1;
			}
			if (groups.get_Item(m_targetIndex) == null)
			{
				m_targetIndex = -1;
			}
		}
	}

	private void GetChildTransform(Transform parent, ref List<Transform> list)
	{
		int childCount = parent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = parent.GetChild(i);
			list.Add(child);
			if (child.childCount > 0)
			{
				GetChildTransform(child, ref list);
			}
		}
	}
}
