using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TabInputField : MonoBehaviour
{
	[SerializeField]
	private List<InputField> m_InputFieldList = new List<InputField>();

	[SerializeField]
	private bool m_IsArrayType;

	private EventSystem m_EventSystem;

	private bool m_IsEnable;

	private void Start()
	{
		m_EventSystem = EventSystem.current;
	}

	private void OnEnable()
	{
		m_IsEnable = true;
	}

	private void OnDisable()
	{
		m_IsEnable = false;
	}

	private void Update()
	{
		if ((!Input.GetKeyDown(KeyCode.Tab) && !Input.GetKeyDown(KeyCode.Return)) || !m_IsEnable || m_InputFieldList == null || m_InputFieldList.Count <= 0 || m_EventSystem.currentSelectedGameObject == null)
		{
			return;
		}
		InputField component = m_EventSystem.currentSelectedGameObject.GetComponent<InputField>();
		if (m_InputFieldList.Contains(component))
		{
			if (!m_IsArrayType)
			{
				GameObject selectedGameObject = NextInput(m_EventSystem.currentSelectedGameObject);
				m_EventSystem.SetSelectedGameObject(selectedGameObject);
			}
			else
			{
				GameObject selectedGameObject2 = LastInput(m_EventSystem.currentSelectedGameObject);
				m_EventSystem.SetSelectedGameObject(selectedGameObject2);
			}
		}
	}

	private GameObject LastInput(GameObject input)
	{
		int num = IndexNow(input);
		if (num - 1 >= 0)
		{
			return m_InputFieldList.get_Item(num - 1).gameObject;
		}
		return m_InputFieldList.get_Item(m_InputFieldList.Count - 1).gameObject;
	}

	private int IndexNow(GameObject input)
	{
		if (input == null)
		{
			return 0;
		}
		InputField component = input.GetComponent<InputField>();
		return m_InputFieldList.IndexOf(component);
	}

	private GameObject NextInput(GameObject input)
	{
		int num = IndexNow(input);
		if (num >= 0 && num + 1 < m_InputFieldList.Count)
		{
			return m_InputFieldList.get_Item(num + 1).gameObject;
		}
		return m_InputFieldList.get_Item(0).gameObject;
	}
}
