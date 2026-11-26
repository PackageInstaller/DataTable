using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.Update;

public class LauchErrorMessageBox : MonoBehaviour
{
	public Text Txt;

	public Button leftBtn;

	public Button rightBtn;

	public GameObject obj;

	private Action m_action;

	private void Awake()
	{
		leftBtn.onClick.AddListener(OnLeftClick);
		rightBtn.onClick.AddListener(OnRightClick);
		Camera component = GameObject.Find("[UI Camera]").GetComponent<Camera>();
		Canvas component2 = GetComponent<Canvas>();
		if (component2 != null)
		{
			component2.worldCamera = component;
		}
	}

	private void OnDestroy()
	{
		m_action = null;
	}

	private void OnLeftClick()
	{
		Hide();
		Application.Quit();
	}

	private void OnRightClick()
	{
		Hide();
		if (m_action != null)
		{
			m_action();
			m_action = null;
		}
		else
		{
			Debug.LogError("error:LauchErrorMessageBox action is null");
		}
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	public void Show(Action action)
	{
		m_action = action;
		obj.SetActive(value: true);
		gameObject.SetActive(value: true);
	}
}
