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

internal class GamePlotSubEntrance2UIController : GamePlotSubEntranceUIControllerBase
{
	private Tuple<CatalogRewardInfo, string> m_rewardPair;

	private GameObjectPool<Image> m_splitBarPool = new GameObjectPool<Image>();

	[AutoBind("./Bar/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressSlide;

	[AutoBind("./Bar/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValue;

	[AutoBind("./Bar/Slider/Fill Area", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_fillArea;

	[AutoBind("./Bar", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_splitBarRoot;

	[AutoBind("./Bar/BgImage (2)", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_splitBarImg;

	[AutoBind("./Bar", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_progressBtn;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardState;

	[AutoBind("./Icon/Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_splitBarPool.Setup(m_splitBarImg.gameObject, m_fillArea.gameObject);
		m_progressBtn.AddClickListener(OnProgressOrIconClicked);
		m_rewardBtn.AddClickListener(OnProgressOrIconClicked);
	}

	public override void FillEntryInfo(int p1)
	{
		base.FillEntryInfo(p1);
		m_rewardPair = null;
		m_splitBarPool.Deactive();
		if (m_catalogInfo.CataLogRewards == null || m_catalogInfo.CataLogRewards.Count <= 0)
		{
			return;
		}
		CatalogRewardInfo catalogRewardInfo = null;
		foreach (CatalogRewardInfo cataLogReward in m_catalogInfo.CataLogRewards)
		{
			if (cataLogReward.Percent > 100)
			{
				continue;
			}
			Image p2 = m_splitBarPool.Allocate();
			float num = Mathf.Clamp01((float)cataLogReward.Percent / 100f);
			UpdateSplitBarPosition(p2, num);
			CommonLogicUtil.ConvertDropIdToBagItemBase(cataLogReward.DropId, out var _);
			bool flag = GameStaticVar.gamePlayer._0024ZdD(p1) >= cataLogReward.Percent;
			if (CurrentProgress >= num)
			{
				if (!flag && (catalogRewardInfo == null || cataLogReward.Percent > catalogRewardInfo.Percent))
				{
					catalogRewardInfo = cataLogReward;
				}
			}
			else if (m_rewardPair == null)
			{
				m_rewardPair = new Tuple<CatalogRewardInfo, string>(cataLogReward, "UnSelect");
			}
		}
		if (catalogRewardInfo != null)
		{
			m_rewardPair = new Tuple<CatalogRewardInfo, string>(catalogRewardInfo, "Glow");
		}
		if (m_rewardPair == null)
		{
			m_rewardPair = new Tuple<CatalogRewardInfo, string>(m_catalogInfo.CataLogRewards.Last(), "Select");
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_rewardPair.Item1.DropId, out var p4);
		if (p4 != null && p4.Count > 0)
		{
			BagItem bagItem = p4.get_Item(0);
			m_rewardImage.SetSpriteSafely(AssetUtility.GetSprite(bagItem.ItemConfig.ItemIcon));
			m_rewardState.SetToUIStateExtra(m_rewardPair.Item2);
		}
	}

	public override void UpdateProgress()
	{
		m_progressSlide.value = CurrentProgress;
		m_progressValue.SetTextSafely($"{Mathf.FloorToInt(CurrentProgress * 100f)}%");
	}

	private void UpdateSplitBarPosition(Image p1, float p2)
	{
		if (!(p1 == null) && !(m_fillArea == null))
		{
			Rect rect = m_fillArea.rect;
			float x = Mathf.Lerp(rect.xMin, rect.xMax, p2);
			RectTransform rectTransform = p1.rectTransform;
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = x;
			anchoredPosition.y = rect.center.y;
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private void OnProgressOrIconClicked()
	{
		switch (m_rewardPair?.Item2)
		{
		case "Glow":
			new GamePlotCataLogRewardGetNetTask(CatalogInfoId, m_rewardPair.Item1.Percent).Send((GamePlotCataLogRewardGetNetTask p1) =>
			{
				if (p1 != null && p1.Result == 0)
				{
					ShowRewardUITask.StartUITask(p1.Rewards, p2: false, () =>
					{
						PreviewRewardWithCondUITask.StartUITask(RefreshRewardCondListGotState());
						FillEntryInfo(CatalogInfoId);
					});
				}
			});
			break;
		case "Select":
			PreviewRewardWithCondUITask.StartUITask(RefreshRewardCondListGotState());
			break;
		case "UnSelect":
			PreviewRewardWithCondUITask.StartUITask(RefreshRewardCondListGotState());
			break;
		}
	}

	private List<(BagItemWithGotState, string)> RefreshRewardCondListGotState()
	{
		if (m_catalogInfo?.CataLogRewards == null || m_catalogInfo.CataLogRewards.Count == 0)
		{
			return new List<(BagItemWithGotState, string)>(0);
		}
		int num = GameStaticVar.gamePlayer._0024ZdD(CatalogInfoId);
		List<(BagItemWithGotState, string)> list = new List<(BagItemWithGotState, string)>();
		foreach (CatalogRewardInfo cataLogReward in m_catalogInfo.CataLogRewards)
		{
			if (cataLogReward.Percent > 100)
			{
				continue;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(cataLogReward.DropId, out var p);
			bool p2 = num >= cataLogReward.Percent;
			foreach (BagItem item2 in p)
			{
				string item = string.Format(StringTableId.StringTableId_GamePlotRewardCondTip.GetString(), cataLogReward.Percent + "%");
				list.Add((new BagItemWithGotState(item2, p2), item));
			}
		}
		return list;
	}
}
