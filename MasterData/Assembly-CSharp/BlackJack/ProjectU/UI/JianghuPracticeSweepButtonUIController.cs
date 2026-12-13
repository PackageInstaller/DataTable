using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeSweepButtonUIController : UIControllerBase
{
	private int m_sweepType;

	private GameObject m_sweepTimeRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./NewTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectLimitObj;

	public event Action<int> EventOnSweepButtonClick;

	public void Init(int _1, GameObject _1)
	{
		m_sweepType = _1;
		m_sweepTimeRoot = _1;
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
		EventOnSweepButtonClick = null;
	}

	public void UpdateItem()
	{
		bool flag = JianghuPracticeUtil.IsSweepTypeShow(m_sweepType);
		m_stateCtrl.SetToUIStateExtra(flag ? "Show" : "Close");
		m_sweepTimeRoot.SetActiveSafely(_1: false);
		m_collectLimitObj.SetActiveSafely(JianghuPracticeUtil.IsCollectLimitOpen(m_sweepType));
	}

	public void HideButton()
	{
		m_stateCtrl.SetToUIStateExtra("Close", false, false);
	}

	private void OnButtonClick()
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(m_sweepType);
		}
	}
}
