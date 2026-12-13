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

	public void UpdateView(GamePlotSubEntryYiWenDisplayItem _1)
	{
		if (_1 == null || _1.ItemInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		m_itemInfo = _1.ItemInfo;
		m_catalogId = _1.CatalogInfoId;
		UpdateTexts(_1.ItemInfo);
		UpdateProgress(_1.CatalogInfoId);
		RefreshRedPoint(_1.TabId);
	}

	private void UpdateTexts(ConfigDataStorySumItemInfo _1)
	{
		m_titleTagText.SetTextSafely(_1.SubBorderTag);
		m_bottomTagText.SetTextSafely(_1.SubBottomTag);
		int p = _1.JumpGameFunType.get_Item(0).P1;
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
		if (configDataCardPoolInfo != null && configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(p, out var _))
		{
			m_borderGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_borderGroup.SetActiveSafely(!string.IsNullOrEmpty(_1.SubBorderTag) && GameStaticVar.gamePlayer._0024zWD(p) > GameStaticVar.playerContext.GetCurrServerTime());
		}
		if (m_bannerImage != null && !string.IsNullOrEmpty(_1.SubSmallBGImage))
		{
			m_bannerImage.SetSpriteSafely(AssetUtility.GetSprite(_1.SubSmallBGImage));
		}
		if (m_greyImage != null && !string.IsNullOrEmpty(_1.SubSmallBGImage))
		{
			m_greyImage.SetSpriteSafely(AssetUtility.GetSprite(_1.SubSmallBGImage));
		}
	}

	private void UpdateProgress(int _1)
	{
		int _2 = 0;
		int _3 = 0;
		GameStaticVar.gamePlayer._0024WcD(_1, out _2, out _3);
		float num = ((_2 == 0) ? 0f : ((float)_3 / (float)_2));
		m_progress.value = num;
		m_progressText.SetTextSafely($"{Mathf.FloorToInt(num * 100f)}%");
	}

	private void RefreshRedPoint(int _1)
	{
		if (m_redPoint != null)
		{
			m_redPoint._0024hpb(0, _1, _1: false);
			m_redPoint._0024hpb(1, ItemInfoId, _1: false);
			m_redPoint._0024Fpb();
		}
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(ItemInfoId, m_catalogId);
	}
}
