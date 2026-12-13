using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaItemUICtrl_V2 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<UnRealSeaItemUICtrl_V2> onSelect;

	private bool m_bIsLock;

	public int m_energyCost;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCostEnergy;

	[AutoBind("./Locked/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtlocktime;

	[AutoBind("./FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwd;

	[AutoBind("./FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRwd;

	[AutoBind("./FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtgRwdCount;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBattle;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReview;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBattle.onClick.AddListener(OnClick);
		m_btnReview.onClick.AddListener(OnClick);
	}

	public void SetCollapse(bool _1)
	{
		_ = m_bIsLock;
	}

	public void Show(ConfigDataUnrealSeaInfo _1, bool _1 = false, int _1 = 0, int _1 = 0, bool _1 = false)
	{
		if (_1)
		{
			m_uiShowState.SetToUIStateExtra("Locked", true);
			if (_1 > 0)
			{
				m_txtlocktime.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossUnlock2), _1 + ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day)));
			}
			else if (_1 > 0)
			{
				m_txtlocktime.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossUnlock2), _1 + ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour)));
			}
			else
			{
				m_txtlocktime.SetTextSafely("");
			}
		}
		else
		{
			if (_1)
			{
				m_uiShowState.SetToUIStateExtra("Normal", true);
			}
			else
			{
				m_uiShowState.SetToUIStateExtra("BG", true);
			}
			m_txtlocktime.SetTextSafely("");
		}
		m_Cfg = _1;
		m_bIsLock = _1;
		m_goRwd.SetActiveSafely(_1: false);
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
		m_goRwd.SetActiveSafely(_1: true);
		m_txtgRwdCount.text = _2.get_Item(0).m_count.ToString();
		m_imgRwd.SetSpriteSafely(AssetUtility.GetSprite(_2.get_Item(0).ItemConfig.ItemIcon));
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
