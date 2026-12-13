using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MidAutumnActivityFuncItemController : ActivitySceneIFuncBaseItemController
{
	protected override void OnBindFiledsCompleted()
	{
		InitViews();
		base.OnBindFiledsCompleted();
	}

	private void InitViews()
	{
		m_btn = gameObject.GetComponent<ButtonEx>();
		m_panelState = gameObject.GetComponent<CommonUIStateController>();
		Transform transform = base.transform.Find("Text");
		m_nameText = (transform ? transform.GetComponent<Text>() : null);
		m_redCmp = gameObject.GetComponent<RedPointComponent>();
	}

	protected override void ShowInternal()
	{
		base.ShowInternal();
		bool flag = MidAutumnActivityUtils.CanActivityGameFunOpen(m_funType);
		int num = 0;
		if (m_redCmp != null)
		{
			num = Singleton<RedPointSystem>.Instance._0024mpb(m_redCmp.msTreeNodeName);
		}
		if ((bool)m_panelState)
		{
			CommonUIStateController panelState = m_panelState;
			string text;
			if (num > 0)
			{
				text = "Light2";
			}
			else
			{
				text = (flag ? "Light" : "Gray");
			}
			panelState.SetToUIStateExtra(text);
		}
	}
}
