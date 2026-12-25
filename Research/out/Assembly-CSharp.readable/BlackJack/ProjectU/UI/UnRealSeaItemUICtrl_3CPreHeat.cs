using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaItemUICtrl_3CPreHeat : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<UnRealSeaItemUICtrl_3CPreHeat> onSelect;

	public int m_energyCost;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./ChapterButton/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCostEnergy;

	[AutoBind("./None/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_txtLockTimeHeader;

	[AutoBind("./None/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLockTime;

	[AutoBind("./ChapterButton/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwd;

	[AutoBind("./ChapterButton/FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRwd;

	[AutoBind("./ChapterButton/FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtgRwdCount;

	[AutoBind("./ChapterButton/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBattle;

	[AutoBind("./ChapterButton/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReview;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBattle.onClick.AddListener(OnClick);
		m_btnReview.onClick.AddListener(OnClick);
	}

	public void Show(ConfigDataUnrealSeaInfo p1, bool p2 = false, int p3 = 0, int p4 = 0, bool p5 = false)
	{
		if (p2)
		{
			m_txtLockTimeHeader.SetActiveSafely(p2: true);
			m_uiShowState.SetToUIStateExtra("None", p2: true);
			if (p3 > 0)
			{
				m_txtLockTime.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), p3 + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day)));
			}
			else if (p4 > 0)
			{
				m_txtLockTime.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), p4 + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour)));
			}
			else
			{
				m_txtLockTimeHeader.SetActiveSafely(p2: false);
				m_txtLockTime.SetTextSafely("");
			}
		}
		else
		{
			if (p5)
			{
				m_uiShowState.SetToUIStateExtra("Review", p2: true);
			}
			else
			{
				m_uiShowState.SetToUIStateExtra("Battle", p2: true);
			}
			m_txtLockTimeHeader.SetActiveSafely(p2: false);
			m_txtLockTime.SetTextSafely("");
		}
		m_Cfg = p1;
		m_goRwd.SetActiveSafely(p2: false);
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
		m_goRwd.SetActiveSafely(p2: true);
		m_txtgRwdCount.text = p6.get_Item(0).m_count.ToString();
		m_imgRwd.SetSpriteSafely(AssetUtility.GetSprite(p6.get_Item(0).ItemConfig.ItemIcon));
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(this);
		}
	}
}
