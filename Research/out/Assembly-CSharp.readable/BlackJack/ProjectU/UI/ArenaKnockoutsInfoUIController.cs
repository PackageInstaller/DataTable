using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsInfoUIController : UIControllerBase
{
	public ProjectUPlayerContext m_playerContext;

	public int m_seasonId;

	public List<ArenaKnockoutsInfoItemUIController> m_infoItemUIControllers = new List<ArenaKnockoutsInfoItemUIController>();

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CenterPanel/CenterScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewContent;

	[AutoBind("./Detail/Image", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/CenterPanel/CenterScrollView/Viewport/Content/InfoGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_infoItem;

	public event Action EventOnClosePanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	private void Init()
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_closeBtn.OnClick.RemoveAllListeners();
		m_closeBtn.OnClick.AddListener(() =>
		{
			if (EventOnClosePanel != null)
			{
				EventOnClosePanel();
			}
		});
		m_blackBGButton.OnClick.RemoveAllListeners();
		m_blackBGButton.OnClick.AddListener(() =>
		{
			if (EventOnClosePanel != null)
			{
				EventOnClosePanel();
			}
		});
		m_seasonId = PeakArenaHelper._0024Hkb(m_playerContext.GetCurrServerTime());
		ArenaKnockoutsInfoItemUIController item = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsInfoItemUIController>(m_infoItem);
		m_infoItemUIControllers.Add(item);
		for (int num = 0; num < 7; num++)
		{
			m_infoItemUIControllers.Add(UnityEngine.Object.Instantiate(m_infoItem, m_scrollViewContent.transform).GetComponent<ArenaKnockoutsInfoItemUIController>());
		}
		for (int num2 = 0; num2 < m_infoItemUIControllers.Count; num2++)
		{
			m_infoItemUIControllers.get_Item(num2).Init((ArenaKnockoutRoundType)num2, m_seasonId);
			m_infoItemUIControllers.get_Item(num2).SetActiveSafely(p2: false);
		}
	}

	public void UpdateKnockoutsInfo()
	{
		if (m_seasonId <= -1)
		{
			Debug.LogError($"赛季Id错误： seasonId: {m_seasonId.ToString()} ");
			return;
		}
		for (int i = 0; i < m_infoItemUIControllers.Count; i++)
		{
			if (m_infoItemUIControllers.get_Item(i).m_arenaSeasonInfo == null)
			{
				Debug.LogError($"找不到对应的赛程配置： seasonId: {m_seasonId.ToString()} ");
				break;
			}
			m_infoItemUIControllers.get_Item(i).SetActiveSafely(p2: true);
			m_infoItemUIControllers.get_Item(i).UpdateInfo();
		}
	}
}
