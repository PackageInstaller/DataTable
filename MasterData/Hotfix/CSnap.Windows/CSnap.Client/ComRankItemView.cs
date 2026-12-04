using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ComRankItemView : AUIItemView
{
	[SerializeField]
	public Image imgRank;

	private int _rank;

	public void Refresh(int rank)
	{
		if (_rank != rank)
		{
			TierRes tierRes = PbConfigManager.GetTables().TbLadderTier.Get(rank)?.GetTbTierRes();
			if (tierRes != null)
			{
				UIUtils.SetImageAsync(tierRes.TierIcon, imgRank);
			}
		}
	}
}
