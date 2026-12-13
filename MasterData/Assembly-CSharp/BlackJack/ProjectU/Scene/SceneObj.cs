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

	public void Init(Vector3 _1, Vector3 _1, Vector3 _1, bool _1)
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			if (view != null)
			{
				view.Init();
			}
			isActive = _1;
			m_initActive = _1;
			initPos = _1;
			initRot = _1;
			initScale = _1;
		}
	}

	public void ResetState()
	{
		if (view != null)
		{
			view.SetActive(_1: false);
			view.transform.position = initPos;
			view.transform.eulerAngles = initRot;
			view.transform.localScale = initScale;
			view.SetActive(m_initActive);
			view.ResetView();
			isActive = m_initActive;
		}
	}

	public void UpdateState(Vector3 _1, Vector3 _1, Vector3 _1)
	{
		if (view != null)
		{
			view.transform.position = _1;
			view.transform.eulerAngles = _1;
			view.transform.localScale = _1;
		}
	}
}
