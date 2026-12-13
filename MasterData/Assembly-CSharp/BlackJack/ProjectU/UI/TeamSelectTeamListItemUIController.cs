using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectTeamListItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Title/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/ButtonState/JoinButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_joinBtn;

	[AutoBind("./Detail/ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_btnStateCtrl;

	[AutoBind("./Detail/Title/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/LevelRange1/LevelRangeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelRangeText1;

	[AutoBind("./Detail/LevelRangeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelRangeText2;

	[AutoBind("./Detail/Hero/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero1;

	[AutoBind("./Detail/Hero/Hero2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero2;

	[AutoBind("./Detail/Hero/Hero3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero3;

	public Action<TeamSelectTeamContext> actionOnJoinBtnClicked;

	private List<TeamSelectTeamPlayerItemUIController> m_playerItemList = new List<TeamSelectTeamPlayerItemUIController>();

	private TeamSelectTeamContext m_context;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_joinBtn.onClick.AddListener(OnJoinBtnClicked);
		InitPlayerItem(m_hero1);
		InitPlayerItem(m_hero2);
		InitPlayerItem(m_hero3);
	}

	public void UpdateView(TeamSelectTeamContext _1)
	{
		m_context = _1;
		string text = $"{_1.minLevel}-{_1.maxLevel}";
		m_levelRangeText1.text = text;
		m_levelRangeText2.text = text;
		m_levelText.text = _1.groupItemInfo.level.ToString();
		m_titleText.text = _1.groupItemInfo.groupInfo.name;
		for (int i = 0; i < m_context.players.Length; i++)
		{
			if (m_context.players[i].isEmpty)
			{
				m_playerItemList.get_Item(i).SetEmpty();
			}
			else
			{
				m_playerItemList.get_Item(i).UpdateView(m_context.players[i]);
			}
		}
	}

	public void SetLargeState(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Large" : "Small");
	}

	public void SetFullState(bool _1)
	{
		m_btnStateCtrl.SetToUIStateExtra(_1 ? "Full" : "NotFull");
	}

	private void InitPlayerItem(GameObject _1)
	{
		TeamSelectTeamPlayerItemUIController item = GameObjectUtility.AddControllerToGameObject<TeamSelectTeamPlayerItemUIController>(_1);
		m_playerItemList.Add(item);
	}

	private void OnJoinBtnClicked()
	{
		UnchartedUIUtility.CheckAutoMatchAndCancel(() =>
		{
			if (actionOnJoinBtnClicked != null)
			{
				actionOnJoinBtnClicked(m_context);
			}
		});
	}
}
