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
			m_actorSignFilterRoot.SetActiveSafely(_1: true);
			commonUIStateController.GetComponent<ButtonEx>().AddClickListener(() =>
			{
				OnJobFilterBtnClicked(actorSignType);
			});
			m_actorSignFilters.Add(actorSignType, commonUIStateController);
		}
	}

	public void UpdateFilters(bool _1, ActorSign _1, HashSet<ActorSign> _1)
	{
		m_currFilterToggleOn = _1;
		m_currFilterActorSign = _1;
		foreach (KeyValuePair<ActorSign, CommonUIStateController> actorSignFilter in m_actorSignFilters)
		{
			if (!_1.Contains(actorSignFilter.Key))
			{
				if ((bool)actorSignFilter.Value && actorSignFilter.Value.gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(actorSignFilter.Value.gameObject);
				}
			}
			else if (!(actorSignFilter.Value == null) && !(actorSignFilter.Value.gameObject == null))
			{
				actorSignFilter.Value.SetToUIStateExtra((!_1 || actorSignFilter.Key == _1) ? "Normal" : "Gray");
			}
		}
	}

	private void OnJobFilterBtnClicked(ActorSign _1)
	{
		if (ActionOnActorSignFilter != null)
		{
			bool flag = m_currFilterActorSign == _1 && m_currFilterToggleOn;
			ActionOnActorSignFilter(!flag, _1);
		}
	}
}
