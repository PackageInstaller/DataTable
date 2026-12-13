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

	public void UpdateView(XiyouRelicInfo _1, int _1, List<XiyouRelicInfo> _1)
	{
		m_relicInfo = _1;
		m_relicRawList = _1;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ((m_relicInfo != null) ? ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_relicInfo.m_id) : null);
		if (configDataXiyouRelicsInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, _1.ToString());
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		XiYouRelicTipUITask.StartUITask(null, m_relicInfo.m_id, gameObject, m_relicRawList);
	}
}
