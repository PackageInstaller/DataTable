using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class SceneObj
{
	public int id;

	public SceneObjView view;

	[HideInInspector]
	public bool isActive;

	[HideInInspector]
	public Vector3 initPos;

	[HideInInspector]
	public Vector3 initRot;

	[HideInInspector]
	public Vector3 initScale;

	private bool m_initActive;

	private bool m_isInitialized;

	public void Init()
	{
		Init(view.transform.position, view.transform.eulerAngles, view.transform.localScale, view.gameObject.activeSelf);
	}

	public void Init(Vector3 p1, Vector3 p2, Vector3 p3, bool p4)
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			if (view != null)
			{
				view.Init();
			}
			isActive = p4;
			m_initActive = p4;
			initPos = p1;
			initRot = p2;
			initScale = p3;
		}
	}

	public void ResetState()
	{
		if (view != null)
		{
			view.SetActive(p1: false);
			view.transform.position = initPos;
			view.transform.eulerAngles = initRot;
			view.transform.localScale = initScale;
			view.SetActive(m_initActive);
			view.ResetView();
			isActive = m_initActive;
		}
	}

	public void UpdateState(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		if (view != null)
		{
			view.transform.position = p1;
			view.transform.eulerAngles = p2;
			view.transform.localScale = p3;
		}
	}
}
