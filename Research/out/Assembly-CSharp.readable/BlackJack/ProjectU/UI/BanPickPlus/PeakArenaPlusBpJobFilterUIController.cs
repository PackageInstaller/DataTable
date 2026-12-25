using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpJobFilterUIController : UIControllerBase
{
	public Action<bool, CareerType> ActionOnJobFilter;

	private bool m_currFilterToggleOn;

	private CareerType m_currFilterCareer;

	private Dictionary<CareerType, CommonUIStateController> m_jobFilters = new Dictionary<CareerType, CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jobFilterRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		string text = "CareerType_";
		CommonUIStateController[] componentsInChildren = m_jobFilterRoot.transform.GetComponentsInChildren<CommonUIStateController>();
		foreach (CommonUIStateController commonUIStateController in componentsInChildren)
		{
			if (!Enum.IsDefined(typeof(CareerType), text + commonUIStateController.gameObject.name))
			{
				UnityEngine.Object.Destroy(commonUIStateController.gameObject);
				continue;
			}
			CareerType careerType = (CareerType)Enum.Parse(typeof(CareerType), text + commonUIStateController.gameObject.name);
			m_jobFilterRoot.SetActiveSafely(p2: true);
			commonUIStateController.GetComponent<ButtonEx>().AddClickListener(() =>
			{
				OnJobFilterBtnClicked(careerType);
			});
			m_jobFilters.Add(careerType, commonUIStateController);
		}
	}

	public void UpdateFilters(bool p1, CareerType p2, HashSet<CareerType> p3)
	{
		m_currFilterToggleOn = p1;
		m_currFilterCareer = p2;
		foreach (KeyValuePair<CareerType, CommonUIStateController> jobFilter in m_jobFilters)
		{
			if (!p3.Contains(jobFilter.Key))
			{
				if ((bool)jobFilter.Value && jobFilter.Value.gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(jobFilter.Value.gameObject);
				}
			}
			else if (!(jobFilter.Value == null) && !(jobFilter.Value.gameObject == null))
			{
				jobFilter.Value.SetToUIStateExtra((!p1 || jobFilter.Key == p2) ? "Normal" : "Gray");
			}
		}
	}

	private void OnJobFilterBtnClicked(CareerType p1)
	{
		if (ActionOnJobFilter != null)
		{
			bool flag = m_currFilterCareer == p1 && m_currFilterToggleOn;
			ActionOnJobFilter(!flag, p1);
		}
	}
}
