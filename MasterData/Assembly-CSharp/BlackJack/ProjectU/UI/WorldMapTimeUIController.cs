using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapTimeUIController : UIControllerBase
{
	private WorldMapTimeItemUIController m_itemCtrl;

	private WorldMapTimeItemUIController m_itemCtrl2;

	private WorldMapTimeUIType m_uiType;

	[AutoBind("./LeaveBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leaveBtn;

	[AutoBind("./Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detail1;

	[AutoBind("./Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detail2;

	[AutoBind("./Detail1/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail1/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item1;

	[AutoBind("./Detail1/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item2;

	[AutoBind("./Detail2/EventNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventNameText;

	public event Action<ConfigDataWorldGroupInfo> EventOnChange;

	public UIProcess CreateUIProcess(WorldMapTimeUIType _1, bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo((_1 == WorldMapTimeUIType.Transfer) ? m_detail1 : m_detail2, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(WorldMapTimeUIType _1)
	{
		m_uiType = _1;
		int groupId = WorldMapUtil.GetCurMapInfo().GroupId;
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(groupId);
		if (_1 == WorldMapTimeUIType.Transfer)
		{
			ConfigDataWorldGroupInfo configDataWorldGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(3);
			m_itemCtrl.ShowView(configDataWorldGroupInfo2, groupId == 3);
			ConfigDataWorldGroupInfo configDataWorldGroupInfo3 = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(2);
			m_itemCtrl2.ShowView(configDataWorldGroupInfo3, groupId == 2);
			m_detail2.SetActiveSafely(_1: false);
		}
		else
		{
			m_detail1.SetActiveSafely(_1: false);
			if (configDataWorldGroupInfo != null)
			{
				m_eventNameText.text = configDataWorldGroupInfo.Desc;
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<WorldMapTimeItemUIController>(m_item1.gameObject);
		m_itemCtrl2 = GameObjectUtility.AddControllerToGameObject<WorldMapTimeItemUIController>(m_item2.gameObject);
		m_itemCtrl.EventOnEnter = ItemCtrlOnEventOnEnter;
		m_itemCtrl2.EventOnEnter = ItemCtrlOnEventOnEnter;
	}

	private void ItemCtrlOnEventOnEnter(WorldMapTimeItemUIController _1)
	{
		if (EventOnChange != null)
		{
			EventOnChange(_1.ConfGroupInfo);
		}
	}
}
