using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenGameMainBuffItemUIController : UIControllerBase
{
	private FengShenEffectGroupInfo m_effectInfo;

	private int m_groupEffectId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public event Action<int, int> OnBuffBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnBtnClick);
	}

	public void UpdateItem(FengShenEffectGroupInfo p1)
	{
		m_effectInfo = p1;
		m_groupEffectId = ((m_effectInfo != null) ? m_effectInfo.GroupId : 0);
	}

	public void UpdateItem(int p1)
	{
		m_effectInfo = null;
		m_groupEffectId = p1;
	}

	public void UpdateSelect(int p1)
	{
		if (gameObject.activeSelf)
		{
			m_stateCtrl.SetToUIStateExtra((m_groupEffectId == p1) ? "Select" : "Normal");
		}
	}

	private void OnBtnClick()
	{
		if (OnBuffBtnClick != null)
		{
			OnBuffBtnClick(m_groupEffectId, (m_effectInfo != null) ? m_effectInfo.LifeTime : 0);
		}
	}
}
