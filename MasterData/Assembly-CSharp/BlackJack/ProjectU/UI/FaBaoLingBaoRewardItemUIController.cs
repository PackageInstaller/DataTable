using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using MarchingBytes;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoRewardItemUIController : UIControllerBase
{
	public Action<FaBaoLingBaoRewardItemUIController> EventOnItemUpdate;

	private int m_itemIndex;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonItemIconUIController m_itemCtrl;

	public int ItemIndex => m_itemIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
	}

	public void Init()
	{
		if (m_itemCtrl != null)
		{
			m_itemCtrl.RegisterDefaultItemClick();
		}
	}

	public void Refresh(BagItem p1)
	{
		if (p1 != null)
		{
			m_itemCtrl.SetItemInfo(p1);
		}
		else
		{
			m_itemCtrl.SetNoItemInfo();
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}
}
