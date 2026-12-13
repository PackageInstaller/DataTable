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

	public void Show(int _1, ConfigDataUnrealSeaInfo _1, int _1, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		m_Cfg = _1;
		m_activityId = _1;
		if (_1 != null)
		{
			m_numTxt.text = _1.Name;
			ConfigDataUnrealSeaInfoUIComplement configDataUnrealSeaInfoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfoUIComplement(_1.ID);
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
		switch (_1)
		{
		default:
			m_moonStateCtrl.SetToUIStateExtra("1", true);
			m_middleImgStateCtrl.SetToUIStateExtra("1", true);
			break;
		case 1:
			m_moonStateCtrl.SetToUIStateExtra("2", true);
			m_middleImgStateCtrl.SetToUIStateExtra("2", true);
			break;
		case 2:
			m_moonStateCtrl.SetToUIStateExtra("3", true);
			m_middleImgStateCtrl.SetToUIStateExtra("3", true);
			break;
		case 3:
			m_moonStateCtrl.SetToUIStateExtra("4", true);
			m_middleImgStateCtrl.SetToUIStateExtra("4", true);
			break;
		case 4:
			m_moonStateCtrl.SetToUIStateExtra("5", true);
			m_middleImgStateCtrl.SetToUIStateExtra("5", true);
			break;
		case 5:
			m_moonStateCtrl.SetToUIStateExtra("6", true);
			m_middleImgStateCtrl.SetToUIStateExtra("6", true);
			break;
		case 6:
			m_moonStateCtrl.SetToUIStateExtra("7", true);
			m_middleImgStateCtrl.SetToUIStateExtra("7", true);
			break;
		case 7:
			m_moonStateCtrl.SetToUIStateExtra("8", true);
			m_middleImgStateCtrl.SetToUIStateExtra("8", true);
			break;
		}
		m_isLock = _1;
		m_isPerfect = _1;
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Grey", true);
		}
		else if (_1)
		{
			m_uiState.SetToUIStateExtra("Alpha", true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", true);
		}
		RefreshLockTime();
	}

	private void RefreshLockTime()
	{
		if (m_isLock && m_Cfg != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024yTD(m_activityId, m_Cfg.ID, out var _);
			m_isLock = !flag;
			if (m_isLock)
			{
				m_uiState.SetToUIStateExtra("Grey", true, false);
			}
			else if (m_isPerfect)
			{
				m_uiState.SetToUIStateExtra("Alpha", true, false);
			}
			else
			{
				m_uiState.SetToUIStateExtra("Normal", true, false);
			}
			if (!flag && m_Cfg.DaysSinceFuncOpen > 0)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(m_activityId);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
					int days = (iLBOperationalActivityBase._0024FCe().AddDays(m_Cfg.DaysSinceFuncOpen).Date - currServerTime.Date).Days;
					if (days > 0)
					{
						SetLockTipGroupActive(_1: true);
						m_lockTipTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
						return;
					}
				}
			}
		}
		SetLockTipGroupActive(_1: false);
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

	private void SetLockTipGroupActive(bool _1)
	{
		m_lockTipGroup.SetActiveSafely(_1);
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(m_Cfg);
		}
	}
}
