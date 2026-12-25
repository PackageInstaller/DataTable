using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceJiangHu : SweepInstanceBase
{
	private readonly int m_itemId;

	private readonly JianghuSweepItemInfo m_sweepItemInfo;

	public SweepInstanceJiangHu(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_itemId = p1;
		List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(m_itemId);
		m_sweepItemInfo = sweepItemInfoList.get_Item(0);
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		JianghuPracticeUtil.SweepJiangHu(m_sweepItemInfo, p2: false, p1, p2);
	}

	public override bool ShowBatchSweep()
	{
		return true;
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		return m_sweepItemInfo.Energy * p1;
	}
}
