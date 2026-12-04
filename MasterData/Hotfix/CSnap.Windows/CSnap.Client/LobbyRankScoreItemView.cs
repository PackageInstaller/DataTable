using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class LobbyRankScoreItemView : AUIItemView
{
	[SerializeField]
	public Image imgRank;

	[SerializeField]
	public UITextMeshPro txtRank;

	[SerializeField]
	public UIButton btnRankDetail;

	[SerializeField]
	public UIImageSlider sliderRankProgress;

	[SerializeField]
	public UITextMeshPro txtLevel;

	private ModelBattleSeason _modelBS;

	protected override void OnInit()
	{
		btnRankDetail.onClick.AddListener(OnButtonRankDetailClick);
	}

	protected override void OnOpen()
	{
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		Refresh();
	}

	protected override void OnClose()
	{
		_modelBS = null;
	}

	private void OnButtonRankDetailClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonRewardPanelController");
	}

	public void Refresh()
	{
		if (_modelBS == null)
		{
			return;
		}
		LadderTier curDanTb = _modelBS.GetCurDanTb();
		TierRes tbTierRes = curDanTb.GetTbTierRes();
		if (tbTierRes == null)
		{
			return;
		}
		bool flag = curDanTb.ID == _modelBS.MaxDanId;
		UIUtils.SetImageAsync(tbTierRes.TierIcon, imgRank);
		if (txtRank != null)
		{
			txtRank.SetTBText(tbTierRes.TierName);
		}
		long rankModeScore = _modelBS.GetRankModeScore();
		if (curDanTb.ScoreRange != null && curDanTb.ScoreRange.Count > 1)
		{
			if (flag)
			{
				txtLevel.SetText(LongToStringCache.ToStringCached(_modelBS.GetRankModeScore()));
				sliderRankProgress.Value = 1f;
				return;
			}
			txtLevel.SetText($"{LongToStringCache.ToStringCached(_modelBS.GetRankModeScore())}/{curDanTb.ScoreRange.get_Item(1) + 1}");
			float num = curDanTb.ScoreRange.get_Item(1) - curDanTb.ScoreRange.get_Item(0);
			float value = ((num == 0f) ? 1f : ((float)((rankModeScore - curDanTb.ScoreRange.get_Item(0)) * 100) / num * 0.01f));
			sliderRankProgress.Value = value;
		}
	}
}
