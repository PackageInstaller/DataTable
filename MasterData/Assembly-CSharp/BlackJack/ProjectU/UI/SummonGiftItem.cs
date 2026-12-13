using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SummonGiftItem : UIControllerBase
{
	public Action AvtionOnSummonGiftBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_summonGiftState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summonGiftBtn;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_giftIcon;

	[AutoBind("./ImageIcon/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_giftCount;

	[AutoBind("./TextTimes", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timesText;

	[AutoBind("./LocationState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_locationStateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_normalTipText;

	[AutoBind("./TextCollection", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shareTipText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_summonGiftBtn.AddClickListener(OnSummonGiftBtnClick);
	}

	public void UpdateSummonGiftState(int _1)
	{
		List<SummonDropItem> summonDropRewards = SummonGiftUITask.GetSummonDropRewards(_1);
		if (summonDropRewards == null || summonDropRewards.Count == 0)
		{
			m_summonGiftBtn.SetActiveSafely(_1: false);
			return;
		}
		m_summonGiftBtn.SetActiveSafely(_1: true);
		SummonDropItem summonDropItem = summonDropRewards.FirstOrDefault((SummonDropItem summonDropItem2) => !summonDropItem2.Achieved);
		if (summonDropItem.bagItem == null)
		{
			summonDropItem = summonDropRewards.Last();
			m_summonGiftState.SetToUIStateExtra("Completed");
		}
		else
		{
			m_summonGiftState.SetToUIStateExtra("Normal");
		}
		Sprite sprite = AssetUtility.GetSprite(summonDropItem.bagItem.ItemConfig.ItemIcon);
		m_giftIcon.SetSpriteSafely(sprite);
		m_giftCount.SetTextSafely(summonDropItem.bagItem.m_count);
		string format = StringTableId.StringTableId_SummonGiftDrawTimes.GetString();
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024IRD(_1);
		int num = Math.Max(0, summonDropItem.TargetDrawTimes - SelectCardUIUtil.GetAllSelectedCountWithShare(_1));
		m_timesText.SetTextSafely(string.Format(format, num));
		m_locationStateCtrl.SetToUIStateExtra((cardPoolInfo.Config.PoolUpType == CardPoolUpType.CardPoolUpType_GuaranteeSP) ? "Collection" : "Normal");
		m_normalTipText.SetActiveSafely(cardPoolInfo.Config.PresentShareGroupId == 0);
		m_shareTipText.SetActiveSafely(cardPoolInfo.Config.PresentShareGroupId != 0);
		if (cardPoolInfo.Config.PresentShareGroupId != 0)
		{
			ConfigDataPresentFormShareGroupInfo configDataPresentFormShareGroupInfo = ConfigDataLoader.Instance.GetConfigDataPresentFormShareGroupInfo(cardPoolInfo.Config.PresentShareGroupId);
			if (configDataPresentFormShareGroupInfo != null && !string.IsNullOrEmpty(configDataPresentFormShareGroupInfo.AdditionDesc))
			{
				m_shareTipText.SetTextSafely(configDataPresentFormShareGroupInfo.AdditionDesc);
			}
			else
			{
				m_shareTipText.SetTextSafely(m_normalTipText.text);
			}
		}
	}

	public void FillInfo(SummonDropItem _1)
	{
		m_summonGiftState.SetToUIStateExtra(_1.Achieved ? "Selected" : "Normal");
		Sprite sprite = AssetUtility.GetSprite(_1.bagItem.ItemConfig.ItemIcon);
		m_giftIcon.SetSpriteSafely(sprite);
		m_giftCount.SetTextSafely(_1.bagItem.m_count);
		m_timesText.SetTextSafely(_1.TargetDrawTimes);
	}

	private void OnSummonGiftBtnClick()
	{
		if (AvtionOnSummonGiftBtnClick != null)
		{
			AvtionOnSummonGiftBtnClick();
		}
	}
}
