using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LToggle Group", 32)]
[DisallowMultipleComponent]
public class LToggleGroup : UIBehaviour
{
	[Serializable]
	public class ToggleGroupEvent : UnityEvent2<int>
	{
	}

	public ToggleGroupEvent onValueChanged = new ToggleGroupEvent();

	[SerializeField]
	private bool m_AllowSwitchOff;

	[SerializeField]
	private bool m_CreateDefualtSwitchOn = true;

	[SerializeField]
	private bool m_AllowUISwitchOff;

	protected List<LToggle> m_Toggles = new List<LToggle>();

	private int m_Selected;

	public bool allowSwitchOff
	{
		get
		{
			return m_AllowSwitchOff;
		}
		set
		{
			m_AllowSwitchOff = value;
		}
	}

	public bool allowCreateDefualtOn
	{
		get
		{
			return m_CreateDefualtSwitchOn;
		}
		set
		{
			m_CreateDefualtSwitchOn = value;
		}
	}

	public bool allowUISwitchOff
	{
		get
		{
			return m_AllowUISwitchOff;
		}
		set
		{
			m_AllowUISwitchOff = value;
		}
	}

	public int selected
	{
		get
		{
			return m_Selected;
		}
		set
		{
			if (m_Selected != value)
			{
				m_Selected = value;
				NotifyToggleOn(value, sendCallback: false);
			}
		}
	}

	protected LToggleGroup()
	{
	}

	private void ValidateToggleIsInGroup(LToggle toggle)
	{
		if (toggle == null || !m_Toggles.Contains(toggle))
		{
			throw new ArgumentException(string.Format("Toggle {0} is not part of ToggleGroup {1}", new object[2] { toggle, this }));
		}
	}

	public void NotifyToggleOn(int index, bool sendCallback = true)
	{
		if (index < m_Toggles.Count && !m_Toggles.get_Item(index).isOn)
		{
			NotifyToggleOn(m_Toggles.get_Item(index), sendCallback);
		}
	}

	public void NotifyToggleOn(LToggle toggle, bool sendCallback = true)
	{
		ValidateToggleIsInGroup(toggle);
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles.get_Item(i) == toggle)
			{
				if (sendCallback)
				{
					m_Selected = i;
					onValueChanged.Invoke(i);
				}
				m_Toggles.get_Item(i).SetIsOnWithoutNotify(value: true);
			}
			else if (sendCallback)
			{
				m_Toggles.get_Item(i).Set(value: false);
			}
			else
			{
				m_Toggles.get_Item(i).SetIsOnWithoutNotify(value: false);
			}
		}
	}

	public void UnregisterToggle(LToggle toggle)
	{
		if (m_Toggles.Contains(toggle))
		{
			m_Toggles.Remove(toggle);
		}
	}

	public void RegisterToggle(LToggle toggle)
	{
		if (!m_Toggles.Contains(toggle))
		{
			m_Toggles.Add(toggle);
		}
		StartCoroutine(SortToggle());
	}

	private IEnumerator SortToggle()
	{
		yield return new WaitForEndOfFrame();
		m_Toggles.Sort((LToggle a, LToggle b) => (a.transform.GetSiblingIndex() != b.transform.GetSiblingIndex()) ? ((a.transform.GetSiblingIndex() >= b.transform.GetSiblingIndex()) ? 1 : (-1)) : 0);
		EnsureValidState();
		int num = m_Selected;
		for (int num2 = 0; num2 < m_Toggles.Count; num2++)
		{
			if (m_Toggles.get_Item(num2).isOn)
			{
				m_Selected = num2;
				break;
			}
		}
		if (num != m_Selected)
		{
			onValueChanged.Invoke(m_Selected);
		}
	}

	public void EnsureValidState()
	{
		if (!allowSwitchOff && m_CreateDefualtSwitchOn && !AnyTogglesOn() && m_Toggles.Count != 0)
		{
			m_Toggles.get_Item(0).Set(value: true);
			NotifyToggleOn(m_Toggles.get_Item(0));
		}
	}

	public bool AnyTogglesOn()
	{
		return m_Toggles.Find((LToggle x) => x.isOn) != null;
	}

	public IEnumerable<LToggle> ActiveToggles()
	{
		return m_Toggles.Where((LToggle x) => x.isOn);
	}

	public void SetAllTogglesOff(bool sendCallback = true)
	{
		bool flag = m_AllowSwitchOff;
		m_AllowSwitchOff = true;
		if (sendCallback)
		{
			for (int i = 0; i < m_Toggles.Count; i++)
			{
				m_Toggles.get_Item(i).Set(value: false);
			}
		}
		else
		{
			for (int j = 0; j < m_Toggles.Count; j++)
			{
				m_Toggles.get_Item(j).SetIsOnWithoutNotify(value: false);
			}
		}
		m_AllowSwitchOff = flag;
	}

	protected override void OnDestroy()
	{
		onValueChanged?.RemoveAllListeners();
		base.OnDestroy();
	}

	public int GetIndexOfToggleIsOn()
	{
		return m_Toggles.FindIndex((LToggle x) => x.isOn);
	}

	public bool SwitchToggle(bool toNext, bool isCycle)
	{
		if (m_Toggles.Count == 0)
		{
			return false;
		}
		int indexOfToggleIsOn = GetIndexOfToggleIsOn();
		if (indexOfToggleIsOn < 0)
		{
			return false;
		}
		if (m_Toggles.Count == 1)
		{
			return true;
		}
		int num = (toNext ? (indexOfToggleIsOn + 1) : (indexOfToggleIsOn - 1));
		if (num >= 0 && num < m_Toggles.Count)
		{
			m_Toggles.get_Item(num).OnSubmit(null);
		}
		else if (isCycle)
		{
			if (num < 0)
			{
				num = m_Toggles.Count - 1;
			}
			else if (num >= m_Toggles.Count)
			{
				num = 0;
			}
			m_Toggles.get_Item(num).OnSubmit(null);
		}
		return true;
	}
}
