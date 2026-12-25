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

	private void OnSetStateEnd(CommonUIStateController p1, string p2)
	{
		m_stateCtrl = p1;
		m_stateName = p2;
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
