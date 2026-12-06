using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.GFUIHelper;

[Serializable]
public class GFUIComponentGroup
{
	[SerializeField]
	public string Name;

	[SerializeField]
	public List<UnityEngine.Object> uiGroups = new List<UnityEngine.Object>();

	public void BILLGAHBPAO()
	{
		uiGroups.Add(null);
	}

	public void FBLHIBKMDDF(bool HAGLNLAFGNA)
	{
		foreach (UnityEngine.Object uiGroup in uiGroups)
		{
			if (uiGroup is Behaviour behaviour)
			{
				behaviour.enabled = HAGLNLAFGNA;
			}
			else if (uiGroup is Component component)
			{
				component.gameObject.SetActive(value: true);
			}
			else if (uiGroup is GameObject gameObject)
			{
				gameObject.SetActive(HAGLNLAFGNA);
			}
		}
	}
}
