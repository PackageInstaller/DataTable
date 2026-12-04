using System;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BattleResultStageInfoItem : AUIItemView
{
	[SerializeField]
	private UITextMeshPro txt_title;

	[SerializeField]
	private UITextMeshPro txt_value;

	[SerializeField]
	private GameObject go_deco;

	public void SetData(BattleStageData stageData)
	{
		UIUtils.SetActive(go_deco, flag: true);
		txt_title.SetText(33513uL, stageData.stageId.ToString());
		if (stageData.isPass)
		{
			SetTime(stageData.passTime);
		}
		else
		{
			SetTime(-1);
		}
	}

	public void SetTotalData(int time)
	{
		UIUtils.SetActive(go_deco, flag: false);
		txt_title.SetText(33514uL);
		SetTime(time);
	}

	private void SetTime(int time)
	{
		if (time < 0)
		{
			txt_value.text = "—";
		}
		else
		{
			txt_value.text = UIUtils.TimeSpan2StringNoUnit(TimeSpan.FromMilliseconds(time));
		}
	}
}
