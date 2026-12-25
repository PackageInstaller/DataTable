using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSelectTrailItemUIController : UIControllerBase
{
	private enum EState
	{
		Normal,
		Locked,
		Selected
	}

	public Action<CaveRaidInfo> actionOnClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_rootBtn;

	[AutoBind("./Detail/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Explore", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tipStateCtrl;

	[AutoBind("./SweepTipGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_sweepStateCtrl;

	[AutoBind("./SweepTipGroup/RaidWaitUnlockGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_sweepLockBtn;

	private CaveRaidInfo m_info;

	private bool m_isLocked;

	private bool m_isSelected;

	public CaveRaidInfo info => m_info;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rootBtn.onClick.AddListener(OnClicked);
		m_sweepLockBtn.OnClick.AddListener(OnSweepLockClicked);
	}

	public void UpdateView(CaveRaidInfo p1)
	{
		m_info = p1;
		m_levelText.text = m_info.level.ToString();
	}

	public void RefreshCtrlState(bool p1, bool p2)
	{
		m_isLocked = p1;
		m_isSelected = p2;
		if (m_isLocked)
		{
			SetState(EState.Locked);
		}
		else if (m_isSelected)
		{
			SetState(EState.Selected);
		}
		else
		{
			SetState(EState.Normal);
		}
	}

	public void Lock(bool p1)
	{
		m_isLocked = p1;
		RefreshCtrlState(m_isLocked, m_isSelected);
	}

	public void Select(bool p1)
	{
		m_isSelected = p1;
		RefreshCtrlState(m_isLocked, m_isSelected);
	}

	public void RefreshRunningState(MountainSeasonState p1, bool p2)
	{
		m_tipStateCtrl.SetActiveSafely(p2);
		m_sweepStateCtrl.SetActiveSafely(p2);
		if (p2)
		{
			if (p1 == MountainSeasonState.NotStart)
			{
				m_tipStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_tipStateCtrl.SetActiveSafely(p2: true);
				m_tipStateCtrl.SetToUIStateExtra((p1 == MountainSeasonState.Working) ? "Explore" : "Complete");
			}
			bool flag = CaveRaidSweepTipUITask.CanSweepLevel(m_info.level);
			bool flag2 = flag && p1 != MountainSeasonState.NotStart;
			m_sweepStateCtrl.SetActiveSafely(!flag2);
			if (!flag2)
			{
				m_sweepStateCtrl.SetToUIStateExtra(flag ? "Unlock" : "Lock");
			}
		}
	}

	private void OnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_info);
		}
	}

	private void OnSweepLockClicked()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SanTuChuanUnlock);
	}

	private void SetState(EState p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1));
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Unselect", 
			EState.Locked => "Lock", 
			EState.Selected => "Select", 
			_ => string.Empty, 
		};
	}
}
