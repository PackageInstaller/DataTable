using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryItemUIController : UIControllerBase
{
	private int m_index;

	private bool m_attachFaBaoEnergy;

	private bool m_attachSMatch;

	private bool m_attachSMatchChallenge;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./FaBaoEnergy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoEnergyRoot;

	[AutoBind("./Time", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_faBaoTimeRoot;

	[AutoBind("./Time/Text (1)", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_faBaoTimeText;

	[AutoBind("./FaBaoEnergy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoEnergyDetailButton;

	[AutoBind("./SMatchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sMatchGroup;

	[AutoBind("./SMatchChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sMatchChallengeGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(int _1, bool _1, bool _1, bool _1)
	{
		m_attachFaBaoEnergy = _1;
		m_attachSMatch = _1;
		m_attachSMatchChallenge = _1;
		m_index = _1;
		m_stateCtrl.SetToUIStateExtra(JianghuPracticeUtil.IsUIIndexUnlock(_1) ? "Normal" : "Lock");
		m_faBaoEnergyRoot.SetActiveSafely(_1);
		m_faBaoTimeRoot.SetActiveSafely(_1: false);
		m_sMatchGroup.SetActiveSafely(_1);
		m_sMatchChallengeGroup.SetActiveSafely(_1);
	}

	public void Init(Action<int> _1, Action<int, GameObject> _1)
	{
		m_button.onClick.AddListener(() =>
		{
			if (_1 != null)
			{
				_1(m_index);
			}
		});
		m_faBaoEnergyDetailButton.onClick.AddListener(() =>
		{
			if (_1 != null)
			{
				_1(m_index, m_faBaoEnergyDetailButton.gameObject);
			}
		});
	}

	public void UpdateFaBaoEnergyTime(TimeSpan _1)
	{
		if (m_attachFaBaoEnergy)
		{
			if (_1.TotalSeconds > 0.0)
			{
				m_faBaoTimeRoot.SetActiveSafely(_1: true);
				m_faBaoTimeText.SetTextSafely(UIUtility.TimeSpanToString(_1));
			}
			else
			{
				m_faBaoEnergyRoot.SetActiveSafely(_1: false);
				m_faBaoTimeRoot.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_faBaoTimeRoot.SetActiveSafely(_1: false);
		}
	}
}
