using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FreshLevelActivityLevelItemUIController : UIControllerBase
{
	private int m_level;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_redMark;

	[AutoBind("./Completed", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_complete;

	private event Action<int> m_eventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.AddListener(OnLevelBtnClick);
	}

	public void UpdateView(int p1, Action<int> p2)
	{
		m_level = p1;
		m_eventOnClick = p2;
		m_txtLevel.text = p1.ToString() ?? "";
		m_redMark.SetActiveSafely(FreshLevelActivityUITask.IsLevelMissionsHaveRedMark(p1));
		bool p3 = true;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(p1).AcceptQuest)
		{
			if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || !projectUPlayerContext.GamePlayer._0024tyD(item))
			{
				p3 = false;
				break;
			}
		}
		m_complete.SetActiveSafely(p3);
	}

	public void UpdateSelect(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = projectUPlayerContext.GamePlayer._0024wjD() >= m_level;
			CommonUIStateController state = m_state;
			string p2;
			if (m_level == p1)
			{
				p2 = "Normal";
			}
			else
			{
				p2 = (flag ? "Gray" : "Gray2");
			}
			state.SetToUIStateExtra(p2);
		}
	}

	private void OnLevelBtnClick()
	{
		if (m_eventOnClick != null)
		{
			m_eventOnClick(m_level);
		}
	}
}
