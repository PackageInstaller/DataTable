using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;

namespace BlackJack.ProjectU.UI;

public class FlopRevealGridEventAction : FlopGameCommonAction
{
	private bool m_isAniEnd;

	public List<FlopGameGridItemUIBaseController> m_ctrlLst = new List<FlopGameGridItemUIBaseController>();

	private int m_curIndex;

	protected override void OnStart()
	{
		TearlessGateRevealGridEventResultInfo classParam = GetClassParam<TearlessGateRevealGridEventResultInfo>("TearlessGateResultInfo");
		Debug.LogWarning("FlopRevealGridEventAction  start ~~~ ");
		if (GameTask != null && classParam != null)
		{
			m_isAniEnd = false;
			m_ctrlLst.Clear();
			FlopGameGridUIController curGridCtrl = GameTask.GetCurGridCtrl();
			foreach (TearlessGateGridInfo revealedGridInfo in classParam.RevealedGridInfos)
			{
				if (revealedGridInfo.GridState == TearlessGateGridState.Reveal)
				{
					FlopGameGridItemUIBaseController itemCtrlByGrid = curGridCtrl.GetItemCtrlByGrid(revealedGridInfo.Pos);
					if ((bool)itemCtrlByGrid)
					{
						itemCtrlByGrid.ShowOpenAni();
						m_ctrlLst.Add(itemCtrlByGrid);
					}
				}
			}
			Singleton<TimerManager>.Instance.Start(0.5f, SetEnd);
		}
		else
		{
			End();
		}
	}

	private void SetEnd()
	{
		if (m_isAniEnd)
		{
			return;
		}
		m_isAniEnd = true;
		foreach (FlopGameGridItemUIBaseController item in m_ctrlLst)
		{
			TearlessGateGridInfo gridInfo = GameTask.GameContext.GetGridInfo(item.m_gridInfo.Pos);
			if (gridInfo != null)
			{
				item.ShowView(gridInfo);
			}
		}
		m_ctrlLst.Clear();
		End();
	}
}
