using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[AddComponentMenu("UIEx/ExToggleGroup")]
public class ExToggleGroup : ToggleGroup, IUGUIEx
{
	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	public void UnRegisterAllToggles()
	{
		for (int num = m_Toggles.Count - 1; num >= 0; num--)
		{
			if (m_Toggles[num] != null)
			{
				m_Toggles[num].group = null;
			}
		}
		m_Toggles.Clear();
	}
}
