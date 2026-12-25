using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueGroupRelicItemController : ScrollItemBaseUIController
{
	private List<XiyouRelicInfo> m_relicRawList;

	private XiyouRelicInfo m_relicInfo;

	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnItemClick);
	}

	public void UpdateView(XiyouRelicInfo p1, int p2, List<XiyouRelicInfo> p3)
	{
		m_relicInfo = p1;
		m_relicRawList = p3;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ((m_relicInfo != null) ? ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_relicInfo.m_id) : null);
		if (configDataXiyouRelicsInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, p2.ToString());
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		XiYouRelicTipUITask.StartUITask(null, m_relicInfo.m_id, gameObject, m_relicRawList);
	}
}
