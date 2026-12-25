using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class ActivitySceneIFuncBaseItemController : ActivityEntrySceneItemBaseController
{
	public Action<GameFunctionType> OnClickCb;

	public GameFunctionType m_funType;

	public CommonUIStateController m_panelState;

	public Button m_btn;

	public Text m_nameText;

	public RedPointComponent m_redCmp;

	public void ShowItem(int p1)
	{
		ShowItem((GameFunctionType)p1);
	}

	public void ShowItem(GameFunctionType p1)
	{
		m_funType = p1;
		ShowInternal();
	}

	public void RefreshUI()
	{
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if ((bool)m_btn)
		{
			m_btn.onClick.AddListener(OnSendCb);
		}
	}

	protected virtual void ShowInternal()
	{
	}

	public virtual void RefreshRedPoint()
	{
		if (m_redCmp != null)
		{
			m_redCmp._0024nPb();
		}
	}

	private void OnSendCb()
	{
		if (OnClickCb != null)
		{
			OnClickCb(m_funType);
		}
	}
}
