using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using MarchingBytes;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableRewardRecordItemController : UIControllerBase
{
	public Action<RotaryTableRewardRecordItemController> EventOnUIItemUpdate;

	private int m_itemIndex;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./DescText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateTxt;

	public int ItemIndex => m_itemIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
	}

	public void UpdateView(DiceHistoryInfo _1)
	{
		if (_1 != null)
		{
			m_nameTxt.text = $"{BagItemHelper._0024lLB(ItemType.ItemType_Item, _1.RewardId)}*{_1.RewardCount}";
			m_dateTxt.text = new DateTime(_1.RewardTime).ToString("yyyy-MM-dd HH:mm:ss");
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this);
		}
	}
}
