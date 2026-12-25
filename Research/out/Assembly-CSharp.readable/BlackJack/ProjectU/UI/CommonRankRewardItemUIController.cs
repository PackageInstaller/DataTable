using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonRankRewardItemUIController : UIControllerBase
{
	private int m_rewardCount;

	private GameObjectPoolIns m_itemPool = new GameObjectPoolIns();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_colorStateCtrl;

	[AutoBind("./NumState/RankValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ItemDummyGroup/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardItemRoot;

	[AutoBind("./ItemDummyGroup/ViewPort/Content/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rewardScrollView;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_rewardItemObj.transform, null);
	}

	public void Init()
	{
		m_itemPool.Setup(m_rewardItemObj, m_rewardItemRoot.gameObject);
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public void UpdateItem(int p1)
	{
		ConfigDataRankingListRewardInfo configDataRankingListRewardInfo = ConfigDataLoader.Instance.GetConfigDataRankingListRewardInfo(p1);
		if (configDataRankingListRewardInfo.RankRange.get_Item(1) > 0)
		{
			m_text.SetTextSafely($"{configDataRankingListRewardInfo.RankRange.get_Item(0)}-{configDataRankingListRewardInfo.RankRange.get_Item(1)}");
		}
		else
		{
			m_text.SetTextSafely($"{configDataRankingListRewardInfo.RankRange.get_Item(0)}+");
		}
		m_itemPool.Deactive();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(configDataRankingListRewardInfo.RewardMailTemplateId);
		m_rewardScrollView.horizontal = false;
		if (configDataMailInfo != null)
		{
			int num = 0;
			foreach (ItemInfo attachment in configDataMailInfo.Attachments)
			{
				bool p2 = false;
				CommonItemIconUIController componentInChildren = m_itemPool.Allocate(out p2).GetComponentInChildren<CommonItemIconUIController>();
				if (p2)
				{
					componentInChildren.RegisterDefaultItemClick();
				}
				componentInChildren.SetItemInfo(attachment);
				componentInChildren.SetActiveSafely(p2: true);
				num++;
			}
			m_rewardCount = configDataMailInfo.Attachments.Count;
			for (int i = num; i < 4; i++)
			{
				bool p3 = false;
				CommonItemIconUIController componentInChildren2 = m_itemPool.Allocate(out p3).GetComponentInChildren<CommonItemIconUIController>();
				if (p3)
				{
					componentInChildren2.RegisterDefaultItemClick();
				}
				componentInChildren2.SetActiveSafely(p2: false);
			}
		}
		else
		{
			for (int j = 0; j < 4; j++)
			{
				bool p4 = false;
				CommonItemIconUIController componentInChildren3 = m_itemPool.Allocate(out p4).GetComponentInChildren<CommonItemIconUIController>();
				if (p4)
				{
					componentInChildren3.RegisterDefaultItemClick();
				}
				componentInChildren3.SetActiveSafely(p2: false);
			}
			m_rewardCount = 0;
		}
		m_rewardItemRoot.anchoredPosition = Vector3.zero;
		m_colorStateCtrl.SetToUIStateExtra((p1 % 2 == 0) ? "White" : "Normal");
	}

	public void SetScrollRect()
	{
		m_rewardScrollView.horizontal = m_rewardCount > 4;
	}
}
