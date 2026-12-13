using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankRewardItemUIController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_colorStateCtrl;

	[AutoBind("./NumState/RankValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_rewardItemRoot.transform, null);
	}

	public void Init()
	{
		CommonItemIconUIController componentInChildren = m_rewardItemRoot.GetComponentInChildren<CommonItemIconUIController>();
		m_itemPool.Setup(componentInChildren.gameObject, m_rewardItemRoot);
		componentInChildren.SetActiveSafely(_1: false);
	}

	public void UpdateItem(int _1)
	{
		ConfigDataJiuRuProRankRewardInfo configDataJiuRuProRankRewardInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProRankRewardInfo(_1);
		if (configDataJiuRuProRankRewardInfo.RankRange.get_Item(1) > 0)
		{
			m_text.SetTextSafely($"{configDataJiuRuProRankRewardInfo.RankRange.get_Item(0)}-{configDataJiuRuProRankRewardInfo.RankRange.get_Item(1)}");
		}
		else
		{
			m_text.SetTextSafely($"{configDataJiuRuProRankRewardInfo.RankRange.get_Item(0)}+");
		}
		m_itemPool.Deactive();
		foreach (ItemInfo rewardInfo in configDataJiuRuProRankRewardInfo.RewardInfos)
		{
			bool _2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out _2);
			if (_2)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(rewardInfo);
		}
		m_colorStateCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Normal");
	}
}
