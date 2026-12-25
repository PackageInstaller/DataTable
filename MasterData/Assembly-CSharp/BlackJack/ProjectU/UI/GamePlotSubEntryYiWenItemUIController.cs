using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryYiWenItemUIController : UIControllerBase
{
	private ConfigDataStorySumItemInfo m_itemInfo;

	private int m_catalogId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	[AutoBind("./StateCtrl", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Bar/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_progressText;

	[AutoBind("./Bar/Slider", AutoBindAttribute.InitState.NotInit, true)]
	public Slider m_progress;

	[AutoBind("./RewardCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomText;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeText;

	[AutoBind("./BorderGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_borderGroup;

	[AutoBind("./BorderGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleTagText;

	[AutoBind("./LockImage", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_lockImage;

	[AutoBind("./BannerImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_bannerImage;

	[AutoBind("./GreyImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_greyImage;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_bottomTagText;

	public int ItemInfoId => m_itemInfo?.ID ?? 0;

	public Action<int, int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemBtn != null)
		{
			m_itemBtn.onClick.AddListener(OnItemClick);
		}
	}

	public void UpdateView(GamePlotSubEntryYiWenDisplayItem p1)
	{
		if (p1 == null || p1.ItemInfo == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_itemInfo = p1.ItemInfo;
		m_catalogId = p1.CatalogInfoId;
		UpdateTexts(p1.ItemInfo);
		UpdateProgress(p1.CatalogInfoId);
		RefreshRedPoint(p1.TabId);
	}

	private void UpdateTexts(ConfigDataStorySumItemInfo p1)
	{
		m_titleTagText.SetTextSafely(p1.SubBorderTag);
		m_bottomTagText.SetTextSafely(p1.SubBottomTag);
		int p2 = p1.JumpGameFunType.get_Item(0).P1;
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p2);
		if (configDataCardPoolInfo != null && configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024fyD(p2, out var _))
		{
			m_borderGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_borderGroup.SetActiveSafely(!string.IsNullOrEmpty(p1.SubBorderTag) && GameStaticVar.gamePlayer._0024byD(p2) > GameStaticVar.playerContext.GetCurrServerTime());
		}
		if (m_bannerImage != null && !string.IsNullOrEmpty(p1.SubSmallBGImage))
		{
			m_bannerImage.SetSpriteSafely(AssetUtility.GetSprite(p1.SubSmallBGImage));
		}
		if (m_greyImage != null && !string.IsNullOrEmpty(p1.SubSmallBGImage))
		{
			m_greyImage.SetSpriteSafely(AssetUtility.GetSprite(p1.SubSmallBGImage));
		}
	}

	private void UpdateProgress(int p1)
	{
		int p2 = 0;
		int p3 = 0;
		GameStaticVar.gamePlayer._0024YdD(p1, out p2, out p3);
		float num = ((p2 == 0) ? 0f : ((float)p3 / (float)p2));
		m_progress.value = num;
		m_progressText.SetTextSafely($"{Mathf.FloorToInt(num * 100f)}%");
	}

	private void RefreshRedPoint(int p1)
	{
		if (m_redPoint != null)
		{
			m_redPoint._0024OPb(0, p1, p3: false);
			m_redPoint._0024OPb(1, ItemInfoId, p3: false);
			m_redPoint._0024nPb();
		}
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(ItemInfoId, m_catalogId);
	}
}
