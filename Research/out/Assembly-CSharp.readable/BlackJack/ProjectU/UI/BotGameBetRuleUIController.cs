using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBetRuleUIController : UIControllerBase
{
	private GameObjectPool<BotGameBetRuleItemUIController> m_itemPool = new GameObjectPool<BotGameBetRuleItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/Panels/Prefabs/KnockOutItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ruleItemProto;

	[AutoBind("./Detail/Panels/KnockOut/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ruleItemRoot;

	public Action ActionOnCloseBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_itemPool.Setup(m_ruleItemProto, m_ruleItemRoot);
	}

	public void ShowUI()
	{
		m_mainState.SetToUIStateExtra("Show");
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		m_itemPool.Deactive();
		foreach (ConfigDataBotGameBotDistributeInfo value in ConfigDataLoader.Instance.GetAllConfigDataBotGameBotDistributeInfo().Values)
		{
			if (value.GroupId == botGameGSEntryInfo.Conf.BotDistributeGroupId)
			{
				m_itemPool.Allocate().FillInfo(value);
			}
		}
	}

	public void CloseUI(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}
}
