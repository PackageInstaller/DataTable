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

	public void SetTitle(StringTableId _1)
	{
		m_titleText.text = ConfigDataUtils._0024KGb(_1);
	}

	public void UpdateViewByLimiterList(List<int> _1, GameObjectPool _1)
	{
		foreach (int item in _1)
		{
			XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = _1.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
			xuanYuanSwordTowerResultItemUIController.UpdateViewByLimiterId(item);
			xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
		}
	}

	public void UpdateViewByTreasureList(List<ClimbTowerTreasureCardInfo> _1, GameObjectPool _1)
	{
		foreach (ClimbTowerTreasureCardInfo item in _1)
		{
			XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = _1.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
			xuanYuanSwordTowerResultItemUIController.UpdateViewByTreasure(item);
			xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
		}
	}

	public void UpdateViewByTalentChange(int _1, GameObjectPool _1)
	{
		XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = _1.FetchComponent<XuanYuanSwordTowerResultItemUIController>(m_content);
		xuanYuanSwordTowerResultItemUIController.UpdateViewByTalent(_1);
		xuanYuanSwordTowerResultItemUIController.transform.localScale = Vector3.one;
	}

	public void UpdateViewByItemCountMap(List<ItemInfo> _1, GameObjectPool _1)
	{
		UIUtility.RefreshItemPool(_1, _1, _1: true, _1: true, (CommonItemIconUIController commonItemIconUIController, ItemInfo itemInfo) =>
		{
			commonItemIconUIController.transform.localScale = Vector3.one;
		}, m_content);
	}
}
