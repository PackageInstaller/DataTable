using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueEventItemUICtrl : UIControllerBase
{
	private ConfigDataCliqueMission m_Cfg;

	private CliqueMissionInfo m_missionInfo;

	private List<GameObject> m_rwdItemObjs = new List<GameObject>();

	public CampSectManualUIController MainCtrl;

	public ButtonEx m_CliqueEventTipBtn;

	public ButtonEx m_CliqueEventLockCantReachBtn;

	public ButtonEx m_CliqueEventLockCanReachBtn;

	public ButtonEx m_CliqueEventCanGetBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ItemGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueEventRewardItem1;

	[AutoBind("./ItemGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueEventRewardItem2;

	[AutoBind("./ItemGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueEventRewardItem3;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainBtn;

	[AutoBind("./ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_GetRwdBtn;

	[AutoBind("./ReceiveButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./LabelImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiIconState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rwdItemObjs.Add(m_CliqueEventRewardItem1);
		m_rwdItemObjs.Add(m_CliqueEventRewardItem2);
		m_rwdItemObjs.Add(m_CliqueEventRewardItem3);
		m_ExplainBtn.onClick.AddListener(OnTip);
		m_GetRwdBtn.OnClick.AddListener(OnGetRwd);
	}

	public void ShowEvent(int p1, CliqueMissionInfo p2)
	{
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(p1);
		ShowState(p2);
		if (configDataCliqueMission != null)
		{
			if (configDataCliqueMission.ShowType == 1)
			{
				if (p2 == null)
				{
					m_uiIconState.SetToUIStateExtra("BranchLock");
				}
				else
				{
					m_uiIconState.SetToUIStateExtra("Branch");
				}
			}
			else if (configDataCliqueMission.ShowType == 2)
			{
				if (p2 == null)
				{
					m_uiIconState.SetToUIStateExtra("QiLock");
				}
				else
				{
					m_uiIconState.SetToUIStateExtra("Qi");
				}
			}
			else if (p2 == null)
			{
				m_uiIconState.SetToUIStateExtra("YiLock");
			}
			else
			{
				m_uiIconState.SetToUIStateExtra("Yi");
			}
			if (p2 != null)
			{
				string text = ConfigDataUtils._0024Shb(configDataCliqueMission.NameStrKey);
				if (string.IsNullOrEmpty(text))
				{
					text = ConfigDataUtils._0024Shb(configDataCliqueMission.NameStrKey);
				}
				m_txtName.text = text;
			}
			else
			{
				m_txtName.text = "------";
			}
		}
		m_Cfg = configDataCliqueMission;
	}

	public void ShowState(CliqueMissionInfo p1)
	{
		m_redMark.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			switch (p1.State)
			{
			case CliqueMissionState.Accept:
				m_uiState.SetToUIStateExtra("CompleteNoReceive");
				break;
			case CliqueMissionState.Completed:
				m_uiState.SetToUIStateExtra("CompleteNoReceive");
				m_redMark.SetActiveSafely(p2: true);
				break;
			case CliqueMissionState.GainReward:
				m_uiState.SetToUIStateExtra("CompleteReceived");
				break;
			}
		}
		else
		{
			m_uiState.SetToUIStateExtra("UnFinished");
		}
		m_missionInfo = p1;
	}

	private void OnTip()
	{
		if (m_Cfg != null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Shb(m_Cfg.ClueStrKey));
		}
	}

	private void OnGetRwd()
	{
		if (m_Cfg != null && m_missionInfo != null)
		{
			MainCtrl.m_RwdUICtrl.ShowMission(m_Cfg, m_missionInfo.State == CliqueMissionState.Completed);
		}
	}
}
