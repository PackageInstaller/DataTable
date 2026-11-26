using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgPetCatalog_ReportRewardTimes : UIModule
{
	protected const string EXP_PROGRESS = "ExpProgress";

	protected const string CARD = "card";

	protected const string MAX_EXP_VALUE_TEXT = "maxExpValueText ";

	protected const string CUR_EXP_VALUE_TEXT = "curExpValueText ";

	protected const string EXP_SLIDER = "exp_slider";

	protected const string TXT_REWARD_NUM = "txt_rewardNum";

	protected const string IMG_REWARDICON = "img_rewardicon";

	protected GameObjectBinderWrapBool m_expProgress;

	protected LImageBinderWrap<string> m_card;

	protected LTextMeshProUGUIBinderWrap<string> m_maxExpValueText;

	protected LTextMeshProUGUIBinderWrap<string> m_curExpValueText;

	protected LSliderBinderWrapFloat m_expSlider;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	protected LImageBinderWrap<string> m_imgRewardicon;

	private Tween m_sliderTween;

	public bool m_hasReportReward;

	public override void BindComponent()
	{
		base.BindComponent();
		m_expProgress = new GameObjectBinderWrapBool("ExpProgress", bind);
		m_card = new LImageBinderWrap<string>("card", bind);
		m_maxExpValueText = new LTextMeshProUGUIBinderWrap<string>("maxExpValueText ", bind);
		m_curExpValueText = new LTextMeshProUGUIBinderWrap<string>("curExpValueText ", bind);
		m_expSlider = new LSliderBinderWrapFloat("exp_slider", bind);
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_imgRewardicon = new LImageBinderWrap<string>("img_rewardicon", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		m_sliderTween?.Kill();
		m_sliderTween = null;
	}

	public void SetData(PetData petData)
	{
		m_hasReportReward = false;
		if (petData == null)
		{
			m_expProgress.Value = false;
			return;
		}
		int configId = petData.configId;
		uint num = 0u;
		if (AzurWorld.PetCatchManagerMgr.m_PetHandBookInfoDic.TryGetValue(petData.guid, out var value))
		{
			m_hasReportReward = true;
			m_expProgress.Value = true;
			num = value.reportRewardTimes;
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
			int iconographyreporttimes = data.iconographyreporttimes;
			List<RewardData> list = DataUtil.ParseRewardConfig(data.iconographyreportreward);
			m_curExpValueText.Value = num.ToString();
			m_maxExpValueText.Value = $"/{iconographyreporttimes}";
			float to = 1f;
			float num2 = 0f;
			if (iconographyreporttimes > 0)
			{
				to = (float)num / (float)iconographyreporttimes;
				num2 = (float)((num != 0) ? (num - 1) : 0u) / (float)iconographyreporttimes;
			}
			m_sliderTween?.Kill();
			m_expSlider.Value = num2;
			float duration = 1f;
			m_sliderTween = DOVirtual.Float(num2, to, duration, (float x) =>
			{
				if (gameObject != null)
				{
					m_expSlider.Value = x;
				}
			}).SetEase(Ease.OutCubic);
			if (list != null && list.Count > 0)
			{
				int num3 = (int)Mathf.Min(num - 1, list.Count - 1);
				num3 = ((num3 >= 0) ? num3 : 0);
				RewardData rewardData = list.get_Item(num3);
				m_txtRewardNum.Value = $"+{rewardData.itemNum}";
				m_imgRewardicon.Value = AzurWorld.ItemMgr.GetIcon(rewardData.itemType, rewardData.itemId);
			}
		}
		else
		{
			m_expProgress.Value = false;
		}
	}
}
