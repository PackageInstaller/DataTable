using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengshenTrainAttributesUIController : UIControllerBase
{
	private List<CommonUIStateController> m_propStateCtrl = new List<CommonUIStateController>();

	private List<Text> m_propNameText = new List<Text>();

	private List<Text> m_propValueText = new List<Text>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propStateCtrl.Clear();
		m_propNameText.Clear();
		m_propValueText.Clear();
		foreach (GameObject child in gameObject.GetChildren())
		{
			CommonUIStateController component = child.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				m_propStateCtrl.Add(component);
			}
			Transform transform = child.transform.Find("Text");
			if (transform != null)
			{
				Text component2 = transform.GetComponent<Text>();
				m_propNameText.Add(component2);
			}
			if (child.transform.Find("NumText") != null)
			{
				Text component3 = child.transform.Find("NumText").GetComponent<Text>();
				m_propValueText.Add(component3);
			}
		}
	}

	public void UpdatePanel(Dictionary<FengShenTrainingPropertyType, int> _1)
	{
		foreach (CommonUIStateController item in m_propStateCtrl)
		{
			if (item != null)
			{
				item.SetToUIStateExtra("Normal");
			}
		}
		for (int i = 0; i < m_propNameText.Count && i < m_propValueText.Count; i++)
		{
			if (Enum.IsDefined(typeof(FengShenTrainingPropertyType), i + 1))
			{
				m_propNameText.get_Item(i).SetTextSafely(FengShenEventUtil.GetPropStringByPropType((FengShenTrainingPropertyType)(i + 1)));
				int value = 0;
				_1.TryGetValue((FengShenTrainingPropertyType)(i + 1), out value);
				m_propValueText.get_Item(i).SetTextSafely(value);
			}
		}
	}
}
