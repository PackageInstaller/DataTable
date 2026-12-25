using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookProgressSlotUIController : UIControllerBase
{
	public Action<int> EventOnSlotClick;

	private int m_index;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	public int index => m_index;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_slotBtn", OnSlotBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSlotClick = null;
	}

	public void Refresh(int p1, FlopGameTreasureHandbookTabData.ProgressSlotData p2)
	{
		m_index = p1;
		if (p2 != null)
		{
			m_numTxt.text = p2.key.ToString();
			if (p2.rewardState == FlopGameRewardState.CanGet)
			{
				m_rootStateCtrl.SetToUIStateExtra("CanOpen", p2: true, p3: false);
			}
			else if (p2.rewardState == FlopGameRewardState.HasGot)
			{
				m_rootStateCtrl.SetToUIStateExtra("Open", p2: true, p3: false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			}
		}
	}

	private void OnSlotBtnClick(UIControllerBase p1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(m_index);
		}
	}
}
