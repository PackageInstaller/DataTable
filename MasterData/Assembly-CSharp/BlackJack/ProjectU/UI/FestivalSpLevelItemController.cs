using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalSpLevelItemController : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<FestivalSpLevelItemController> onSelect;

	private BagItem m_dropItem;

	public int m_energyCost;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chapterButton;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./ChapterButton/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCostEnergy;

	[AutoBind("./ChapterButton/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwd;

	[AutoBind("./ChapterButton/FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRwd;

	[AutoBind("./ChapterButton/FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtgRwdCount;

	[AutoBind("./ChapterButton/WriteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBattle;

	[AutoBind("./ChapterButton/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReview;

	[AutoBind("./ChapterButton/WriteButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_redMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBattle.onClick.AddListener(OnClick);
		m_btnReview.onClick.AddListener(OnClick);
		Button component = m_imgRwd.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnRewardCb);
		}
	}

	public void Show(ConfigDataUnrealSeaInfo _1, bool _1 = false, int _1 = 0, int _1 = 0, bool _1 = false)
	{
		if (_1)
		{
			m_uiShowState.SetToUIStateExtra("Locked", true);
		}
		else if (_1)
		{
			m_uiShowState.SetToUIStateExtra("Normal", true);
		}
		else
		{
			m_uiShowState.SetToUIStateExtra("Alpha", true);
		}
		m_Cfg = _1;
		m_goRwd.SetActiveSafely(_1: false);
		m_redMark.SetActiveSafely(!_1 && !_1);
		m_dropItem = null;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		if (_1)
		{
			m_energyCost = configDataUnrealSeaLevelInfo.EnergySuccess;
			m_txtCostEnergy.text = m_energyCost.ToString();
			return;
		}
		m_energyCost = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		m_txtCostEnergy.text = m_energyCost.ToString();
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataUnrealSeaLevelInfo.FirstRewardDropId, out var _2);
		if (_2.Count == 0)
		{
			m_goRwd.SetActiveSafely(_1: false);
			return;
		}
		m_dropItem = _2.get_Item(0);
		m_goRwd.SetActiveSafely(!_1);
		m_txtgRwdCount.text = _2.get_Item(0).m_count.ToString();
		m_imgRwd.SetSpriteSafely(AssetUtility.GetSprite(_2.get_Item(0).ItemConfig.ItemIcon));
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(this);
		}
	}

	private void OnRewardCb()
	{
		if (m_dropItem != null)
		{
			CommonUITask.Instance.ShowItemDescView(m_dropItem.m_type, m_dropItem.m_itemId, m_goRwd);
		}
	}
}
