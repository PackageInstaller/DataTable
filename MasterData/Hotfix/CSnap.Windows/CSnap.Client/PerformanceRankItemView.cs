using System.Collections.Generic;
using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class PerformanceRankItemView : AUIItemView
{
	[SerializeField]
	public Image imgRank;

	[SerializeField]
	public UITextMeshPro txtRank;

	[SerializeField]
	public UITextMeshPro txtRankScore;

	[SerializeField]
	public UITextMeshPro txtRankScoreChange;

	[SerializeField]
	public Image imgRankUp;

	[SerializeField]
	public Image imgRankDown;

	[SerializeField]
	public IconTipItemView iconTipItemView;

	public void Refresh(Dictionary<int, long> data)
	{
		data.TryGetValue(5, out var _);
		data.TryGetValue(6, out var value2);
		data.TryGetValue(7, out var value3);
		data.TryGetValue(8, out var value4);
		data.TryGetValue(10, out var value5);
		iconTipItemView.gameObject.SetActive(value5 > 0);
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get((int)value2);
		if (ladderTier != null)
		{
			TierRes tbTierRes = ladderTier.GetTbTierRes();
			if (tbTierRes != null)
			{
				txtRank.SetTBText(tbTierRes.TierName);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, imgRank);
			}
		}
		txtRankScore.SetText(LongToStringCache.ToStringCached(value4));
		if (value4 > value3)
		{
			imgRankUp.gameObject.SetActive(value: true);
			imgRankDown.gameObject.SetActive(value: false);
			txtRankScoreChange.gameObject.SetActive(value: true);
			txtRankScoreChange.SetText("+" + LongToStringCache.ToStringCached(value4 - value3));
			UIUtils.SetTextColor(txtRankScoreChange, "03B59C");
		}
		else if (value4 == value3)
		{
			imgRankUp.gameObject.SetActive(value: false);
			imgRankDown.gameObject.SetActive(value: false);
			txtRankScoreChange.gameObject.SetActive(value: false);
		}
		else if (value4 < value3)
		{
			imgRankUp.gameObject.SetActive(value: false);
			imgRankDown.gameObject.SetActive(value: true);
			txtRankScoreChange.gameObject.SetActive(value: true);
			txtRankScoreChange.SetText(LongToStringCache.ToStringCached(value4 - value3));
			UIUtils.SetTextColor(txtRankScoreChange, "F74F23");
		}
	}
}
