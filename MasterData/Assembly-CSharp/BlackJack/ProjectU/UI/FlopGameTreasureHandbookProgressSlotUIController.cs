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

	public void Refresh(int _1, FlopGameTreasureHandbookTabData.ProgressSlotData _1)
	{
		m_index = _1;
		if (_1 != null)
		{
			m_numTxt.text = _1.key.ToString();
			if (_1.rewardState == FlopGameRewardState.CanGet)
			{
				m_rootStateCtrl.SetToUIStateExtra("CanOpen", true, false);
			}
			else if (_1.rewardState == FlopGameRewardState.HasGot)
			{
				m_rootStateCtrl.SetToUIStateExtra("Open", true, false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
			}
		}
	}

	private void OnSlotBtnClick(UIControllerBase _1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(m_index);
		}
	}
}
