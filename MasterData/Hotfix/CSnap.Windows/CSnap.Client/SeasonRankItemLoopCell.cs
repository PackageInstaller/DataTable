using System.Collections;
using System.Collections.Generic;
using CSnap.Gameplay;
using Model;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SeasonRankItemLoopCell : AUISelectLoopCell
{
	private MonoSeasonRankItem monoData;

	private ModelBattleSeason _modelBattleSeason => ModelFacade4All.GetModel<ModelBattleSeason>();

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRankItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		long rankModeScore = _modelBattleSeason.GetRankModeScore();
		SeasonRankItemData seasonRankItemData = dataList.get_Item(index) as SeasonRankItemData;
		LadderTier tbLTier = seasonRankItemData.tbLTier;
		TierRes tbTierRes = tbLTier.GetTbTierRes();
		bool flag = tbLTier.ScoreRange.Count >= 1 && rankModeScore >= tbLTier.ScoreRange.get_Item(0);
		bool flag2 = flag && rankModeScore < tbLTier.ScoreRange.get_Item(1) && tbLTier.ID != _modelBattleSeason.MaxDanId;
		monoData.goProgressSel.SetActive(flag);
		monoData.goStateSel.SetActive(!seasonRankItemData.bRankGroup && tbLTier.ScoreRange.Count >= 2 && rankModeScore >= tbLTier.ScoreRange.get_Item(0) && rankModeScore < tbLTier.ScoreRange.get_Item(1));
		if (seasonRankItemData.bRankGroup)
		{
			UIUtils.SetImageAsync(tbTierRes.TierGIcon, monoData.imgRankIcon);
			monoData.txtRankDesc.SetText((ulong)tbTierRes.TierGName);
			monoData.listItem.IdleAll();
			monoData.goRankPoints.gameObject.SetActive(value: false);
			monoData.imgProgressSel.fillAmount = (flag ? 1f : 0f);
		}
		else
		{
			UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.imgRankIcon);
			monoData.txtRankDesc.SetTBText(tbTierRes.TierName);
			monoData.goRankPoints.gameObject.SetActive(value: true);
			monoData.txtRankPoints.SetText(IntToStringCache.ToStringCached((tbLTier.ScoreRange.Count > 0) ? tbLTier.ScoreRange.get_Item(0) : 0));
			Image imgProgressSel = monoData.imgProgressSel;
			float fillAmount;
			if (flag2)
			{
				fillAmount = 0.5f;
			}
			else
			{
				fillAmount = (flag ? 1f : 0f);
			}
			imgProgressSel.fillAmount = fillAmount;
			monoData.listItem.IdleAll();
			foreach (KeyValuePair<int, int> item in tbLTier.SeasonReward)
			{
				monoData.listItem.AddListItem().GetComponent<ComItem>().ShowItemView(item.Key, item.Value);
			}
		}
		if (SeasonRankItemData.bPlayAudio)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_grading_awardpoint");
		}
	}
}
