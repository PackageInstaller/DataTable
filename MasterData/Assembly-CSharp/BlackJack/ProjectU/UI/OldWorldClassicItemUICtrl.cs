using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicItemUICtrl : UIControllerBase
{
	public Action<GameFunctionType> ActionOnClick;

	public Action<GameFunctionType, GameObject> ActionOnRewardClick;

	private OldWorldClassicItemConfig m_itemConfig;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./CompleteGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_completeGroup;

	[AutoBind("./CompleteGroup/VauleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_completeText;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_rewardButton;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rewardButtonState;

	[AutoBind("./HuaJingXianLingButton", AutoBindAttribute.InitState.NotInit, true)]
	private ButtonEx m_huaJingXianLianButton;

	[AutoBind("./HuaJingXianLingButton/FullState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_huaJingXianLianCtrl;

	[AutoBind("./HuaJingXianLingButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_huaJingXianRedMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnClick);
		if (m_rewardButton != null)
		{
			m_rewardButton.OnClick.AddListener(OnRewardClick);
		}
		if (m_huaJingXianLianButton != null)
		{
			m_huaJingXianLianButton.onClick.AddListener(OnHomeXianLinCb);
		}
	}

	public void Init(OldWorldClassicItemConfig p1)
	{
		m_itemConfig = p1;
	}

	public void UpdateView()
	{
		if (!GameStaticVar.gamePlayer._0024dVD(m_itemConfig.m_functionType, out var _))
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		UpdateCompleteInfo();
		UpdateRewardInfo();
		UpdateXianLianInfo();
	}

	private void UpdateCompleteInfo()
	{
		m_completeGroup.SetActiveSafely(p2: true);
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		int p = 0;
		int p2 = 0;
		switch (m_itemConfig.m_functionType)
		{
		case GameFunctionType.GameFunctionType_SpiritLight:
			gamePlayer._0024GzD(out p, out p2);
			break;
		case GameFunctionType.GameFunctionType_ExpInstance:
			gamePlayer._0024hzD(out p, out p2);
			break;
		case GameFunctionType.GameFunctionType_OldRegionBattle:
		{
			int? num = gamePlayer._0024Qzd();
			if (num.HasValue)
			{
				gamePlayer._0024Sbe(num.Value, out p, out p2);
			}
			break;
		}
		case GameFunctionType.GameFunctionType_JiuruTower:
			p2 = ConfigDataLoader.Instance.GetTotalJiuruTowerLevelCount();
			p = gamePlayer._0024kBe();
			break;
		default:
			m_completeGroup.SetActiveSafely(p2: false);
			break;
		}
		if (p2 > 0)
		{
			p2 = Math.Max(p2, 1);
			float f = (float)p * 100f / (float)p2;
			f = Mathf.Min(100f, Mathf.Floor(f));
			m_completeText.SetTextSafely($"{f:F0}%");
		}
	}

	private void UpdateRewardInfo()
	{
		if (!(m_rewardButton == null))
		{
			bool flag = GameStaticVar.gamePlayer._0024tDe(m_itemConfig.m_functionType, out var p);
			if (p == 2005 && m_itemConfig.m_functionType == GameFunctionType.GameFunctionType_Mountain)
			{
				flag = true;
			}
			m_rewardButton.SetActiveSafely(p2: true);
			if (m_rewardButtonState != null)
			{
				m_rewardButtonState.SetToUIStateExtra(flag ? "Normal" : "Empty");
			}
		}
	}

	private void UpdateXianLianInfo()
	{
		if (m_itemConfig.m_functionType != GameFunctionType.GameFunctionType_Home)
		{
			return;
		}
		int homeSettingIndex = LocalUserConfig.Instance.Data.m_homeSettingIndex;
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeAuto, p2: false) && homeSettingIndex != 2 && GameStaticVar.gamePlayer._0024oce();
		m_huaJingXianLianButton.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024nce();
		if (homeAutoData != null && homeAutoData.IsAutoDataFull())
		{
			if (m_huaJingXianLianCtrl != null)
			{
				m_huaJingXianLianCtrl.SetToUIStateExtra("Full");
			}
			m_huaJingXianRedMark.SetActive(value: false);
			return;
		}
		int num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_Home);
		m_huaJingXianRedMark.SetActive(num > 0);
		if (homeSettingIndex == 0)
		{
			if (m_huaJingXianLianCtrl != null)
			{
				m_huaJingXianLianCtrl.SetToUIStateExtra("Normal");
			}
			return;
		}
		if (homeAutoData == null || homeAutoData.StartTime == DateTime.MinValue || homeAutoData.StartTime == DateTime.MaxValue || !homeAutoData.IsAuto)
		{
			m_huaJingXianLianButton.SetActiveSafely(p2: true);
			return;
		}
		DateTime startTime = homeAutoData.StartTime;
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours) / 2;
		DateTime dateTime = startTime.AddHours(num2);
		bool flag2 = homeAutoData.IsAuto && dateTime < GameStaticVar.playerContext.GetCurrServerTime();
		m_huaJingXianLianButton.SetActiveSafely(flag2);
		if (homeAutoData.IsAuto & flag2)
		{
			m_huaJingXianLianCtrl.SetToUIStateExtra("Normal");
		}
	}

	private void OnHomeXianLinCb()
	{
		if (ActionOnClick != null)
		{
			ActionOnClick(GameFunctionType.GameFunctionType_HomeAuto);
		}
	}

	private void OnClick()
	{
		if (ActionOnClick != null)
		{
			ActionOnClick(m_itemConfig.m_functionType);
		}
	}

	private void OnRewardClick()
	{
		if (ActionOnRewardClick != null)
		{
			ActionOnRewardClick(m_itemConfig.m_functionType, m_rewardButton.gameObject);
		}
	}
}
