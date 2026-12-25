using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerResultItemGroupUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	public void SetTitle(StringTableId p1)
	{
		m_titleText.text = ConfigDataUtils._0024thb(p1);
	}

	public void UpdateViewByLimiterList(List<int> p1, GameObjectPool p2)
	{
		foreach (int item in p1)
		{
			XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = p2.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
			xuanYuanSwordTowerResultItemUIController.UpdateViewByLimiterId(item);
			xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
		}
	}

	public void UpdateViewByTreasureList(List<ClimbTowerTreasureCardInfo> p1, GameObjectPool p2)
	{
		foreach (ClimbTowerTreasureCardInfo item in p1)
		{
			XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = p2.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
			xuanYuanSwordTowerResultItemUIController.UpdateViewByTreasure(item);
			xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
		}
	}

	public void UpdateViewByTalentChange(int p1, GameObjectPool p2)
	{
		XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = p2.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
		xuanYuanSwordTowerResultItemUIController.UpdateViewByTalent(p1);
		xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
	}

	public void UpdateViewByItemCountMap(List<ItemInfo> p1, GameObjectPool p2)
	{
		UIUtility.RefreshItemPool(p2, p1, p3: true, p4: true, (CommonItemIconUIController commonItemIconUIController, ItemInfo itemInfo) =>
		{
			commonItemIconUIController.transform.localScale = Vector3.one;
		}, m_content);
	}
}
