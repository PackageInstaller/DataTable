using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Guild.Client;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditBGUIController : UIControllerBase
{
	protected GuildExpeditMonsterItemUIController[] m_monsterItems = new GuildExpeditMonsterItemUIController[7];

	protected GuildExpeditMonsterTipUIController m_bossTipCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TopRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TopRoot/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemGroup;

	[AutoBind("./TaoFaTip", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bossTip;

	public event Action EventOnCloseBtnClick;

	public event Action EventOnExplainBtnClick;

	public event Action<ConfigDataGuildExpeditionBossInfo> EventOnItemBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int num = 7;
		for (int i = 0; i < num; i++)
		{
			Transform child = m_itemGroup.GetChild(i);
			Transform transform = ((null != child) ? child.GetChild(0) : null);
			m_monsterItems[i] = ((null != transform) ? transform.gameObject.GetOrAddComponent<GuildExpeditMonsterItemUIController>() : null);
			m_monsterItems[i].EventOnItemBtnClick += OnItemBtnClick;
		}
		m_bossTipCtrl = m_bossTip.gameObject.AddComponent<GuildExpeditMonsterTipUIController>();
		m_backButton.onClick.AddListener(OnBackBtnClick);
		m_explainButton.onClick.AddListener(OnExplainBtnClick);
	}

	public void UpdateExpeditionInfo(IGuild _1)
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		m_stateCtrl.SetToUIStateExtra("Show");
		m_bossTipCtrl.UpdateInfo(_1);
		if (_1 == null)
		{
			return;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _1._0024rAC();
		if (iLBGuildExpeditionActivityBase != null)
		{
			ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(iLBGuildExpeditionActivityBase._0024BAC());
			iLBGuildExpeditionActivityBase._0024DAC();
			RepeatedField<int> bossList = configDataGuildBossGroupInfo.BossList;
			for (int i = 0; i < m_monsterItems.Length; i++)
			{
				m_monsterItems[i].UpdateInfo((bossList.Count > i) ? bossList.get_Item(i) : 0);
			}
		}
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
		for (int i = 0; i < m_monsterItems.Length; i++)
		{
			m_monsterItems[i].Close();
		}
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private void OnExplainBtnClick()
	{
		if (EventOnExplainBtnClick != null)
		{
			EventOnExplainBtnClick();
		}
	}

	private void OnItemBtnClick(ConfigDataGuildExpeditionBossInfo _1)
	{
		if (EventOnItemBtnClick != null)
		{
			EventOnItemBtnClick(_1);
		}
	}
}
