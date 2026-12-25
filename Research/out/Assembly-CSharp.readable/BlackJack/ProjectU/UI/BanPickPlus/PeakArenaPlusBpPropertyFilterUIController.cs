using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpPropertyFilterUIController : UIControllerBase
{
	public Action<bool, ActorSign> ActionOnActorSignFilter;

	private bool m_currFilterToggleOn;

	private ActorSign m_currFilterActorSign;

	private Dictionary<ActorSign, CommonUIStateController> m_actorSignFilters = new Dictionary<ActorSign, CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorSignFilterRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		string text = "ActorSign_";
		CommonUIStateController[] componentsInChildren = m_actorSignFilterRoot.transform.GetComponentsInChildren<CommonUIStateController>();
		foreach (CommonUIStateController commonUIStateController in componentsInChildren)
		{
			if (!Enum.IsDefined(typeof(ActorSign), text + commonUIStateController.gameObject.name))
			{
				UnityEngine.Object.Destroy(commonUIStateController.gameObject);
				continue;
			}
			ActorSign actorSignType = (ActorSign)Enum.Parse(typeof(ActorSign), text + commonUIStateController.gameObject.name);
			m_actorSignFilterRoot.SetActiveSafely(p2: true);
			commonUIStateController.GetComponent<ButtonEx>().AddClickListener(() =>
			{
				OnJobFilterBtnClicked(actorSignType);
			});
			m_actorSignFilters.Add(actorSignType, commonUIStateController);
		}
	}

	public void UpdateFilters(bool p1, ActorSign p2, HashSet<ActorSign> p3)
	{
		m_currFilterToggleOn = p1;
		m_currFilterActorSign = p2;
		foreach (KeyValuePair<ActorSign, CommonUIStateController> actorSignFilter in m_actorSignFilters)
		{
			if (!p3.Contains(actorSignFilter.Key))
			{
				if ((bool)actorSignFilter.Value && actorSignFilter.Value.gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(actorSignFilter.Value.gameObject);
				}
			}
			else if (!(actorSignFilter.Value == null) && !(actorSignFilter.Value.gameObject == null))
			{
				actorSignFilter.Value.SetToUIStateExtra((!p1 || actorSignFilter.Key == p2) ? "Normal" : "Gray");
			}
		}
	}

	private void OnJobFilterBtnClicked(ActorSign p1)
	{
		if (ActionOnActorSignFilter != null)
		{
			bool flag = m_currFilterActorSign == p1 && m_currFilterToggleOn;
			ActionOnActorSignFilter(!flag, p1);
		}
	}
}
