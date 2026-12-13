using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueRelicItemUIController : UIControllerBase
{
	private XiyouRelicInfo m_relicInfo;

	private int m_relicId;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./TimesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeObj;

	[AutoBind("./TimesGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public XiyouRelicInfo RelicInfo => m_relicInfo;

	public int RelicId => m_relicId;

	public event Action<XiYouRogueRelicItemUIController> EventOnRelicItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_itemObj);
	}

	public void Init()
	{
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(m_itemObj);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnButtonClick);
		EventOnRelicItemClick = null;
	}

	public void UpdateItem(XiyouRelicInfo _1)
	{
		m_relicInfo = _1;
		m_relicId = _1.m_id;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_relicId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		if (configDataItemInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", _1: false);
		}
		m_valueText.text = 1.ToString();
		int relicLeftTime = XiYouRogueUIUtil.GetRelicLeftTime(_1);
		m_timeText.text = relicLeftTime.ToString();
		m_timeObj.SetActiveSafely(relicLeftTime > 0);
	}

	public void UpdateItem(List<XiyouRelicInfo> _1)
	{
		m_relicInfo = null;
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		if (_1.Count == 1)
		{
			UpdateItem(_1.get_Item(0));
			return;
		}
		m_relicId = _1.get_Item(0).m_id;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_relicId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		if (configDataItemInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", _1: false);
		}
		m_valueText.text = _1.Count.ToString();
		m_timeObj.SetActiveSafely(_1: false);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnRelicItemClick != null)
		{
			EventOnRelicItemClick(this);
		}
	}

	public void OnDefaultButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueRelicItemUIController.OnDefaultButtonClick");
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024lae();
		if (m_relicInfo != null)
		{
			XiYouRelicTipUITask.StartUITask(null, m_relicInfo, gameObject, xiyouGameInfo?.RelicInfos);
		}
		else
		{
			XiYouRelicTipUITask.StartUITask(null, m_relicId, gameObject, xiyouGameInfo?.RelicInfos);
		}
	}
}
