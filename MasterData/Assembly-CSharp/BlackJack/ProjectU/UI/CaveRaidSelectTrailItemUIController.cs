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

	public void UpdateView(CaveRaidInfo _1)
	{
		m_info = _1;
		m_levelText.text = m_info.level.ToString();
	}

	public void RefreshCtrlState(bool _1, bool _1)
	{
		m_isLocked = _1;
		m_isSelected = _1;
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

	public void Lock(bool _1)
	{
		m_isLocked = _1;
		RefreshCtrlState(m_isLocked, m_isSelected);
	}

	public void Select(bool _1)
	{
		m_isSelected = _1;
		RefreshCtrlState(m_isLocked, m_isSelected);
	}

	public void RefreshRunningState(MountainSeasonState _1, bool _1)
	{
		m_tipStateCtrl.SetActiveSafely(_1);
		m_sweepStateCtrl.SetActiveSafely(_1);
		if (_1)
		{
			if (_1 == MountainSeasonState.NotStart)
			{
				m_tipStateCtrl.SetActiveSafely(_1: false);
			}
			else
			{
				m_tipStateCtrl.SetActiveSafely(_1: true);
				m_tipStateCtrl.SetToUIStateExtra((_1 == MountainSeasonState.Working) ? "Explore" : "Complete");
			}
			bool flag = CaveRaidSweepTipUITask.CanSweepLevel(m_info.level);
			bool flag2 = flag && _1 != MountainSeasonState.NotStart;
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

	private void SetState(EState _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Unselect", 
			EState.Locked => "Lock", 
			EState.Selected => "Select", 
			_ => string.Empty, 
		};
	}
}
