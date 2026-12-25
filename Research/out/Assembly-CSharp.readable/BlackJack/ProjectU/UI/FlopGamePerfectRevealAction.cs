using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGamePerfectRevealAction : FlopGameAction
{
	public List<FlopGameGridItemUIBaseController> m_ctrlLst = new List<FlopGameGridItemUIBaseController>();

	private List<BagItem> m_bagItems = new List<BagItem>();

	protected override void OnStart()
	{
		GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		TearlessGatePerfectExplorationEventResultInfo tearlessGatePerfectExplorationEventResultInfo = GetClassParam<TearlessGateResultInfo>("TearlessGateResultInfo") as TearlessGatePerfectExplorationEventResultInfo;
		Debug.LogWarning("FlopGamePerfectRevealAction start ");
		if (tearlessGatePerfectExplorationEventResultInfo == null)
		{
			SetEnd();
			return;
		}
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		m_bagItems.Clear();
		if (tearlessGatePerfectExplorationEventResultInfo.RewardItems.Count > 0)
		{
			m_bagItems.AddRange(tearlessGatePerfectExplorationEventResultInfo.RewardItems);
		}
		m_ctrlLst.Clear();
		FlopGameGridUIController curGridCtrl = flopGameUITask.GetCurGridCtrl();
		foreach (TearlessGateGridInfo revealedGridInfo in tearlessGatePerfectExplorationEventResultInfo.RevealedGridInfos)
		{
			if (revealedGridInfo.GridState == TearlessGateGridState.Reveal)
			{
				FlopGameGridItemUIBaseController itemCtrlByGrid = curGridCtrl.GetItemCtrlByGrid(revealedGridInfo.Pos);
				m_ctrlLst.Add(itemCtrlByGrid);
			}
		}
		ShowAni();
	}

	private void ShowAni()
	{
		if (m_ctrlLst.Count == 0)
		{
			SetEnd();
			return;
		}
		foreach (FlopGameGridItemUIBaseController item in m_ctrlLst)
		{
			item.ShowOpenAni();
		}
		Singleton<TimerManager>.Instance.Start(0.5f, SetEnd);
	}

	private void SetEnd()
	{
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask != null)
		{
			flopGameUITask.ShowClearAni(End, m_bagItems);
		}
		else
		{
			End();
		}
	}

	protected override void OnEnd()
	{
		Debug.LogWarning("FlopGamePerfectRevealAction end ");
		base.OnEnd();
	}
}
