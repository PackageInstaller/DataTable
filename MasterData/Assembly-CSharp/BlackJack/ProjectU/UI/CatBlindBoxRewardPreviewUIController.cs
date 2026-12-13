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

public class CatBlindBoxRewardPreviewUIController : UIControllerBase
{
	public Action ActionOnRewardPreviewClose;

	public Action<int, NavigateType> ActionOnRewardPreviewNavigate;

	private PrizePoolInfo m_showPoolInfo;

	private GameObjectPool<PartGroupRewardUIController> m_rewardGroupPools = new GameObjectPool<PartGroupRewardUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBackBtn;

	[AutoBind("./Detail/Title/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poolTitleText;

	[AutoBind("./Detail/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroupRoot;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroupPrefab;

	[AutoBind("./ArrowGroup/ImageLeft", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_prevBtn;

	[AutoBind("./ArrowGroup/ImageRight", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardGroupPools.Setup(m_rewardGroupPrefab, m_rewardGroupRoot);
		m_rewardGroupPrefab.SetActiveSafely(_1: false);
		m_bgBackBtn.AddClickListener(OnCloseBtnClick);
		m_prevBtn.AddClickListener(() =>
		{
			OnNavigate(NavigateType.Prev);
		});
		m_nextBtn.AddClickListener(() =>
		{
			OnNavigate(NavigateType.Next);
		});
	}

	public void Show(PrizePoolInfo _1)
	{
		m_showPoolInfo = _1;
		FillContent(_1);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void Switch(PrizePoolInfo _1)
	{
		m_showPoolInfo = _1;
		FillContent(_1);
		m_switchStateCtrl.SetToUIStateExtra("Show");
	}

	public void Close(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void FillContent(PrizePoolInfo _1)
	{
		m_rewardGroupPools.Deactive();
		IEnumerable<CatBoxRewardItem> enumerable = _1.RewardItems.Where((CatBoxRewardItem catBoxRewardItem) => catBoxRewardItem.IsGrandPrize);
		m_rewardGroupPools.Allocate().FillItems(enumerable, StringTableId.StringTableId_CatBoxGrandPrize.GetString());
		IEnumerable<CatBoxRewardItem> enumerable2 = _1.RewardItems.Where((CatBoxRewardItem catBoxRewardItem) => catBoxRewardItem.IsSecondPrize);
		m_rewardGroupPools.Allocate().FillItems(enumerable2, StringTableId.StringTableId_CatBoxSecondPrize.GetString());
		IEnumerable<CatBoxRewardItem> enumerable3 = _1.RewardItems.Where((CatBoxRewardItem catBoxRewardItem) => !catBoxRewardItem.IsGrandPrize && !catBoxRewardItem.IsSecondPrize);
		m_rewardGroupPools.Allocate().FillItems(enumerable3, StringTableId.StringTableId_CatBoxSmallPrize.GetString());
		m_poolTitleText.SetTextSafely(ConfigDataUtils._0024MGb(_1.ConfigDataPrizePoolInfo.RemarkStrKey));
		m_prevBtn.SetActiveSafely(_1.Prev != null);
		m_nextBtn.SetActiveSafely(_1.Next != null);
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnRewardPreviewClose != null)
		{
			ActionOnRewardPreviewClose();
		}
	}

	private void OnNavigate(NavigateType _1)
	{
		if (ActionOnRewardPreviewNavigate != null)
		{
			ActionOnRewardPreviewNavigate(m_showPoolInfo.PoolId, _1);
		}
	}
}
