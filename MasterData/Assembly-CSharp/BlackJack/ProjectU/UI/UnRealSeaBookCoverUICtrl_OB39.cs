using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaBookCoverUICtrl_OB39 : UIControllerBase
{
	private float m_timer;

	public int m_activityId;

	public bool m_isLock;

	public bool m_isPerfect;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<ConfigDataUnrealSeaInfo> onSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Openstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./MoonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moonStateCtrl;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleImgStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./TextGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scriptTxt;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./TextGroup/TimeMask/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTipTxt;

	[AutoBind("./TextGroup/TimeMask", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_lockTipGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.onClick.AddListener(OnClick);
	}

	public void Show(int p1, ConfigDataUnrealSeaInfo p2, int p3, bool p4 = false, bool p5 = false, bool p6 = false, bool p7 = false)
	{
		m_Cfg = p2;
		m_activityId = p1;
		if (p2 != null)
		{
			m_numTxt.text = p2.Name;
			ConfigDataUnrealSeaInfoUIComplement configDataUnrealSeaInfoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfoUIComplement(p2.ID);
			if (configDataUnrealSeaInfoUIComplement != null)
			{
				m_nameTxt.text = configDataUnrealSeaInfoUIComplement.CoverTitle1;
				m_scriptTxt.text = configDataUnrealSeaInfoUIComplement.CoverTitle2;
			}
			else
			{
				m_nameTxt.text = "";
				m_scriptTxt.text = "";
			}
		}
		switch (p3)
		{
		default:
			m_moonStateCtrl.SetToUIStateExtra("1", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("1", p2: true);
			break;
		case 1:
			m_moonStateCtrl.SetToUIStateExtra("2", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("2", p2: true);
			break;
		case 2:
			m_moonStateCtrl.SetToUIStateExtra("3", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("3", p2: true);
			break;
		case 3:
			m_moonStateCtrl.SetToUIStateExtra("4", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("4", p2: true);
			break;
		case 4:
			m_moonStateCtrl.SetToUIStateExtra("5", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("5", p2: true);
			break;
		case 5:
			m_moonStateCtrl.SetToUIStateExtra("6", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("6", p2: true);
			break;
		case 6:
			m_moonStateCtrl.SetToUIStateExtra("7", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("7", p2: true);
			break;
		case 7:
			m_moonStateCtrl.SetToUIStateExtra("8", p2: true);
			m_middleImgStateCtrl.SetToUIStateExtra("8", p2: true);
			break;
		}
		m_isLock = p4;
		m_isPerfect = p5;
		if (p4)
		{
			m_uiState.SetToUIStateExtra("Grey", p2: true);
		}
		else if (p5)
		{
			m_uiState.SetToUIStateExtra("Alpha", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
		}
		RefreshLockTime();
	}

	private void RefreshLockTime()
	{
		if (m_isLock && m_Cfg != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024Rae(m_activityId, m_Cfg.ID, out var _);
			m_isLock = !flag;
			if (m_isLock)
			{
				m_uiState.SetToUIStateExtra("Grey", p2: true, p3: false);
			}
			else if (m_isPerfect)
			{
				m_uiState.SetToUIStateExtra("Alpha", p2: true, p3: false);
			}
			else
			{
				m_uiState.SetToUIStateExtra("Normal", p2: true, p3: false);
			}
			if (!flag && m_Cfg.DaysSinceFuncOpen > 0)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(m_activityId);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
					int days = (iLBOperationalActivityBase._0024Gke().AddDays(m_Cfg.DaysSinceFuncOpen).Date - currServerTime.Date).Days;
					if (days > 0)
					{
						SetLockTipGroupActive(p1: true);
						m_lockTipTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
						return;
					}
				}
			}
		}
		SetLockTipGroupActive(p1: false);
	}

	private void Update()
	{
		if (m_isLock && m_activityId != 0 && m_Cfg != null)
		{
			if (m_timer < 2f)
			{
				m_timer += Time.unscaledDeltaTime;
				return;
			}
			m_timer = 0f;
			RefreshLockTime();
		}
	}

	private void SetLockTipGroupActive(bool p1)
	{
		m_lockTipGroup.SetActiveSafely(p1);
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(m_Cfg);
		}
	}
}
