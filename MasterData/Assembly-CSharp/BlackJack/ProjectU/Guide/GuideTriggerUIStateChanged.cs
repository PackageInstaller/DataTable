using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_UIStateChanged)]
public class GuideTriggerUIStateChanged : GuideTrigger
{
	private string m_stateName;

	private CommonUIStateController m_stateCtrl;

	public override void OnRelease()
	{
		base.OnRelease();
		m_stateCtrl = null;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		CommonUIStateController.EventOnSetStateEnd += OnSetStateEnd;
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		CommonUIStateController.EventOnSetStateEnd -= OnSetStateEnd;
	}

	private void OnSetStateEnd(CommonUIStateController _1, string _1)
	{
		m_stateCtrl = _1;
		m_stateName = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		GameObject gameObject = null;
		if (m_stateCtrl != null)
		{
			gameObject = m_stateCtrl.gameObject;
		}
		m_stateCtrl = null;
		if (gameObject == null)
		{
			return false;
		}
		if (!ContainsParam(m_stateName, 1))
		{
			return false;
		}
		GuideObjectBinder component = gameObject.GetComponent<GuideObjectBinder>();
		if (component == null || component.name != GetParam<string>(0))
		{
			return false;
		}
		return true;
	}
}
