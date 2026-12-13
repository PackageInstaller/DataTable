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

	public void UpdateView(int _1, Action<int> _1)
	{
		m_level = _1;
		m_eventOnClick = _1;
		m_txtLevel.text = _1.ToString() ?? "";
		m_redMark.SetActiveSafely(FreshLevelActivityUITask.IsLevelMissionsHaveRedMark(_1));
		bool flag = true;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1).AcceptQuest)
		{
			if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || !projectUPlayerContext.GamePlayer._0024rxD(item))
			{
				flag = false;
				break;
			}
		}
		m_complete.SetActiveSafely(flag);
	}

	public void UpdateSelect(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = projectUPlayerContext.GamePlayer._0024uiD() >= m_level;
			CommonUIStateController state = m_state;
			string text;
			if (m_level == _1)
			{
				text = "Normal";
			}
			else
			{
				text = (flag ? "Gray" : "Gray2");
			}
			state.SetToUIStateExtra(text);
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
