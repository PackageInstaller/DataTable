using System.Collections;
using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;

namespace CSnap.Client;

public class BattleSettleUserStatistic : AUILoopCell
{
	[SerializeField]
	private UITextMeshPro txt_name;

	[SerializeField]
	private UITextMeshPro txt_value;

	[SerializeField]
	private UITextMeshPro txt_score;

	public override void OnInitCell()
	{
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		SettleStatisticData settleStatisticData = (dataList as List<SettleStatisticData>).get_Item(index);
		txt_name.SetText(settleStatisticData.statisticName);
		if (settleStatisticData.statisticValue > 0)
		{
			txt_value.SetText("+" + LongToStringCache.ToStringCached(settleStatisticData.statisticValue));
		}
		else
		{
			txt_value.SetText(LongToStringCache.ToStringCached(settleStatisticData.statisticValue));
		}
		if (settleStatisticData.useColor)
		{
			txt_name.color = settleStatisticData.color;
			txt_value.color = settleStatisticData.color;
		}
		else
		{
			txt_name.color = UIUtils.Color_00ffd9;
			txt_value.color = UIUtils.Color_00ffd9;
		}
	}
}
