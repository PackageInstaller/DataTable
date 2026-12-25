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

	public void UpdateItem(int p1, bool p2, bool p3, bool p4)
	{
		m_attachFaBaoEnergy = p2;
		m_attachSMatch = p3;
		m_attachSMatchChallenge = p4;
		m_index = p1;
		m_stateCtrl.SetToUIStateExtra(JianghuPracticeUtil.IsUIIndexUnlock(p1) ? "Normal" : "Lock");
		m_faBaoEnergyRoot.SetActiveSafely(p2);
		m_faBaoTimeRoot.SetActiveSafely(p2: false);
		m_sMatchGroup.SetActiveSafely(p3);
		m_sMatchChallengeGroup.SetActiveSafely(p4);
	}

	public void Init(Action<int> p1, Action<int, GameObject> p2)
	{
		m_button.onClick.AddListener(() =>
		{
			if (p1 != null)
			{
				p1(m_index);
			}
		});
		m_faBaoEnergyDetailButton.onClick.AddListener(() =>
		{
			if (p2 != null)
			{
				p2(m_index, m_faBaoEnergyDetailButton.gameObject);
			}
		});
	}

	public void UpdateFaBaoEnergyTime(TimeSpan p1)
	{
		if (m_attachFaBaoEnergy)
		{
			if (p1.TotalSeconds > 0.0)
			{
				m_faBaoTimeRoot.SetActiveSafely(p2: true);
				m_faBaoTimeText.SetTextSafely(UIUtility.TimeSpanToString(p1));
			}
			else
			{
				m_faBaoEnergyRoot.SetActiveSafely(p2: false);
				m_faBaoTimeRoot.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_faBaoTimeRoot.SetActiveSafely(p2: false);
		}
	}
}
