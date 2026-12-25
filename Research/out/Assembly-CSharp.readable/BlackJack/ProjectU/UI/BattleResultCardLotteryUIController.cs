using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleResultCardLotteryUIController : BattleResultProcessUIController
{
	private bool m_canStart;

	private List<int> m_cardPool = new List<int>();

	private SouShenLotteryUICtrl m_lotteryCtrl;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_lotteryCtrl = GameObjectUtility.AddControllerToGameObject<SouShenLotteryUICtrl>(gameObject);
		m_lotteryCtrl.m_clickButton.onClick.AddListener(OnContinueBtnClicked);
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		List<BagItem> list = new List<BagItem>();
		list.AddRange(p1.normalRewardList);
		list.AddRange(p1.dailyRewardList);
		list.AddRange(p1.teamRewardList);
		list.AddRange(p1.achieveRewardList);
		list.AddRange(p1.buddhaHighRewardList);
		list.AddRange(p1.treasureRewardList);
		list.AddRange(p1.newbeeRewardList);
		m_cardPool.Clear();
		foreach (BagItem item in list)
		{
			if (item.m_type == ItemType.ItemType_SouShenOriginalCard)
			{
				m_cardPool.Add(item.ItemConfig.FunParams.get_Item(0));
			}
		}
		m_canStart = m_cardPool.Count > 0;
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_lotteryCtrl.UpdateView(m_cardPool, m_cardPool, p3: false);
		m_lotteryCtrl.m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			Debug.Log("[BattleResultCardLotteryUIController]OnStartProcess m_canClick = true");
			m_lotteryCtrl.NormalShow();
		});
	}

	private void OnContinueBtnClicked()
	{
		Debug.Log("[BattleResultCardLotteryUIController]OnContinueBtnClicked");
		m_lotteryCtrl.m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			Debug.Log("[ResultReward]End");
			End();
		});
	}
}
