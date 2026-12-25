using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaUICtrl_ZhongQiuOB33 : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2023AutumnUIPrefab.prefab";

	public UnRealSeaUITask_ZhongQiuOB33 m_belongTask;

	public UnRealSeaCatalogUICtrl_ZhongQiuOB33 m_catalogUICtrl;

	public PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailGroup;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_detailAnimator;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyGroup;

	[AutoBind("./PlayerCurrency/SweepTicket", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSweepTickect;

	[AutoBind("./PlayerCurrency/SweepTicket/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSweepTickets;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	[AutoBind("./BottomGorup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomGroup;

	[AutoBind("./BottomGorup/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeGroup;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityTime;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_catalogUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogUICtrl_ZhongQiuOB33>(m_detailGroup);
		m_catalogUICtrl.SetRootControl(this);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currencyGroup);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		SetButtonClickListener("m_btnSweepTickect", OnSweepTicketClick);
	}

	public override void Clear()
	{
		if ((bool)m_currencyCtrl)
		{
			m_currencyCtrl.Clear();
		}
		base.Clear();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void SetBelongUITask(UnRealSeaUITask_ZhongQiuOB33 p1)
	{
		m_belongTask = p1;
		if ((bool)m_currencyCtrl)
		{
			m_currencyCtrl.m_belongTask = p1;
		}
	}

	public void Show(int p1 = 0)
	{
		RefreshCurrencyGroup();
		RefreshTimeGroup();
		m_catalogUICtrl.Show(p1);
		m_catalogUICtrl.PlayFadeInAnim();
	}

	public void Refresh()
	{
		RefreshCurrencyGroup();
		RefreshTimeGroup();
		m_catalogUICtrl.Refresh();
	}

	public void RefreshCurrencyGroup()
	{
		RefreshSweepTicket();
		m_currencyCtrl.UpdatePlayerResource();
	}

	public void RefreshSweepTicket()
	{
		if (m_belongTask.m_SettingCfg != null)
		{
			int sweepItem = m_belongTask.m_SettingCfg.SweepItem;
			if (sweepItem == 0)
			{
				m_txtSweepTickets.SetTextSafely("--");
				LogWarning($"RefreshSweepTicket: UnrealSeaSetting '{m_belongTask.m_SettingCfg.ID}' SweepItem is 0!");
			}
			else
			{
				int p = PlayerContext.GamePlayer._0024Sud(sweepItem, ItemType.ItemType_Item);
				m_txtSweepTickets.SetTextSafely(p);
			}
		}
		else
		{
			m_txtSweepTickets.SetTextSafely("--");
		}
	}

	public void RefreshTimeGroup()
	{
		string text = string.Empty;
		ConfigDataUnrealSeaSetting settingCfg = m_belongTask.m_SettingCfg;
		if (settingCfg != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(settingCfg.ActivityID);
			if (activityInfo != null)
			{
				if (activityInfo._0024Fke().IsResident)
				{
					m_timeGroup.SetActiveSafely(p2: false);
				}
				else
				{
					m_timeGroup.SetActiveSafely(p2: true);
					text = GetFormatDateTime(activityInfo._0024Gke(), activityInfo._0024hke());
				}
			}
		}
		m_txtActivityTime.text = text;
		m_txtActivityTime.gameObject.SetActiveSafely(!string.IsNullOrEmpty(text));
	}

	private string GetFormatDateTime(DateTime p1, DateTime p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return p1.ToString(text) + "-" + p2.ToString(text);
	}

	private void OnSweepTicketClick(UIControllerBase p1)
	{
		if (m_belongTask.m_SettingCfg != null)
		{
			CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Item, m_belongTask.m_SettingCfg.SweepItem, m_btnSweepTickect.gameObject);
		}
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[UnRealSeaUICtrl_ZhongQiuOB33] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[UnRealSeaUICtrl_ZhongQiuOB33] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[UnRealSeaUICtrl_ZhongQiuOB33] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[UnRealSeaUICtrl_ZhongQiuOB33] {p1}");
	}
}
