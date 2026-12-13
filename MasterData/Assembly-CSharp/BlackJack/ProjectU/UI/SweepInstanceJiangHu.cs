using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceJiangHu : SweepInstanceBase
{
	private readonly int m_itemId;

	private readonly JianghuSweepItemInfo m_sweepItemInfo;

	public SweepInstanceJiangHu(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_itemId = _1;
		List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(m_itemId);
		m_sweepItemInfo = sweepItemInfoList.get_Item(0);
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		JianghuPracticeUtil.SweepJiangHu(m_sweepItemInfo, _1: false, _1, _1);
	}

	public override bool ShowBatchSweep()
	{
		return true;
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		return m_sweepItemInfo.Energy * _1;
	}
}
