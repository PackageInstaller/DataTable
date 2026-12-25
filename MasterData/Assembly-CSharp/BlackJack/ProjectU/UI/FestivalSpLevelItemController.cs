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

	public void Show(ConfigDataUnrealSeaInfo p1, bool p2 = false, int p3 = 0, int p4 = 0, bool p5 = false)
	{
		if (p2)
		{
			m_uiShowState.SetToUIStateExtra("Locked", p2: true);
		}
		else if (p5)
		{
			m_uiShowState.SetToUIStateExtra("Normal", p2: true);
		}
		else
		{
			m_uiShowState.SetToUIStateExtra("Alpha", p2: true);
		}
		m_Cfg = p1;
		m_goRwd.SetActiveSafely(p2: false);
		m_redMark.SetActiveSafely(!p2 && !p5);
		m_dropItem = null;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		if (p5)
		{
			m_energyCost = configDataUnrealSeaLevelInfo.EnergySuccess;
			m_txtCostEnergy.text = m_energyCost.ToString();
			return;
		}
		m_energyCost = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		m_txtCostEnergy.text = m_energyCost.ToString();
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataUnrealSeaLevelInfo.FirstRewardDropId, out var p6);
		if (p6.Count == 0)
		{
			m_goRwd.SetActiveSafely(p2: false);
			return;
		}
		m_dropItem = p6.get_Item(0);
		m_goRwd.SetActiveSafely(!p2);
		m_txtgRwdCount.text = p6.get_Item(0).m_count.ToString();
		m_imgRwd.SetSpriteSafely(AssetUtility.GetSprite(p6.get_Item(0).ItemConfig.ItemIcon));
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
