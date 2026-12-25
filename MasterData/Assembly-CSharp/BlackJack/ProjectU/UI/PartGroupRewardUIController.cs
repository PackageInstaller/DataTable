using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PartGroupRewardUIController : UIControllerBase
{
	private GameObjectPool<RewardItemSlot> m_rewardPool = new GameObjectPool<RewardItemSlot>();

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_groupTitle;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardSlotPoolRoot;

	[AutoBind("./ItemGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardSlot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardPool.Setup(m_rewardSlot, m_rewardSlotPoolRoot);
		m_rewardSlot.SetActiveSafely(p2: false);
	}

	public void FillItems(IEnumerable<CatBoxRewardItem> p1, string p2)
	{
		m_rewardPool.Deactive();
		foreach (CatBoxRewardItem item in p1)
		{
			m_rewardPool.Allocate().FillItemInfo(item);
		}
		m_groupTitle.SetTextSafely(p2);
		m_groupTitle.SetActiveSafely(p1.Any());
	}
}
