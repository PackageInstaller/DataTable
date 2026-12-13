using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationParallaxMapPathPointUIController : UIControllerBase
{
	private int m_entryId;

	private bool m_isPlayingUnlockAni;

	private Action m_unlockAniEndAction;

	private const string PathPointState_Pass = "Pass";

	private const string PathPointState_Lock = "Lock";

	private const string PathPointState_Unlock = "Unlock";

	private const string PathPointState_UnlockAni = "UnlockAni";

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./Root/NameGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	public int ConfigId { get; private set; }

	public event Action<int> EventOnButtonClick;

	public void Init(int _1)
	{
		ConfigId = _1;
	}

	public void UpdateItem(int _1, int _1, bool _1)
	{
		m_entryId = _1;
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			StopUnlockAni(_1: true);
			gameObject.SetActiveSafely(_1: false);
			UpdateSelectState(_1: false);
			return;
		}
		bool flag = IsLevelPass(_1);
		bool flag2 = IsLevelUnlock(_1);
		gameObject.SetActiveSafely(_1: true);
		UpdateSelectState(_1);
		SyncPathPointState(_1, _1, flag, flag2);
		UpdateName();
	}

	public bool HasPendingUnlockAni(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			return false;
		}
		bool flag = IsLevelPass(_1);
		bool flag2 = IsLevelUnlock(_1);
		if (ShouldPlayUnlockAni(_1, _1, flag, flag2))
		{
			return CanPlayUnlockAni();
		}
		return false;
	}

	public void PlayProcessState(int _1, int _1, Action _1)
	{
		m_entryId = _1;
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			StopUnlockAni(_1: true);
			gameObject.SetActiveSafely(_1: false);
			_1?.Invoke();
			return;
		}
		bool flag = IsLevelPass(_1);
		bool flag2 = IsLevelUnlock(_1);
		if (!CanPlayUnlockAni() || !ShouldPlayUnlockAni(_1, _1, flag, flag2))
		{
			StopUnlockAni(_1: true);
			SetFinalPathPointState(flag, flag2);
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(_1, ConfigId);
			_1?.Invoke();
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
			PlayUnlockAni(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			SetButtonClickListener("m_button", delegate
			{
				OnButtonClick();
			});
		}
	}

	private void SyncPathPointState(int _1, int _1, bool _1, bool _1)
	{
		StopUnlockAni(_1: true);
		if (ShouldPlayUnlockAni(_1, _1, _1, _1))
		{
			if (CanPlayUnlockAni())
			{
				SetPathPointState("Lock");
				return;
			}
			SetFinalPathPointState(_1, _1);
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(_1, ConfigId);
		}
		else
		{
			SetFinalPathPointState(_1, _1);
		}
	}

	private void PlayUnlockAni(Action _1)
	{
		if (m_isPlayingUnlockAni)
		{
			m_unlockAniEndAction = (Action)Delegate.Combine(m_unlockAniEndAction, _1);
			return;
		}
		m_isPlayingUnlockAni = true;
		m_unlockAniEndAction = _1;
		m_stateCtrl.SetToUIStateExtra("UnlockAni", _1: false, _1: false, OnUnlockAniEnd);
	}

	private void SetFinalPathPointState(bool _1, bool _1)
	{
		if (_1)
		{
			SetPathPointState("Pass");
		}
		else
		{
			SetPathPointState(_1 ? "Unlock" : "Lock");
		}
	}

	private void SetPathPointState(string _1)
	{
		if (m_stateCtrl != null && HasUIState(_1))
		{
			m_stateCtrl.SetToUIStateExtra(_1);
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
		}
	}

	private bool CanPlayUnlockAni()
	{
		return HasUIState("UnlockAni");
	}

	private bool HasUIState(string _1)
	{
		if (m_stateCtrl != null)
		{
			return m_stateCtrl.GetUIStateDescByName(_1) != null;
		}
		return false;
	}

	private bool ShouldPlayUnlockAni(int _1, int _1, bool _1, bool _1)
	{
		if (_1 || !_1 || GDTribulationMainUtil.HasPathPointUnlockAni(_1, ConfigId))
		{
			return false;
		}
		return ConfigId == _1;
	}

	private void OnUnlockAniEnd(bool _1)
	{
		if (m_isPlayingUnlockAni)
		{
			m_isPlayingUnlockAni = false;
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(m_entryId, ConfigId);
			SetPathPointState("Unlock");
			InvokeUnlockAniEndAction();
		}
	}

	private void StopUnlockAni(bool _1)
	{
		if (!m_isPlayingUnlockAni)
		{
			m_unlockAniEndAction = null;
			return;
		}
		m_isPlayingUnlockAni = false;
		if (_1)
		{
			InvokeUnlockAniEndAction();
		}
		else
		{
			m_unlockAniEndAction = null;
		}
	}

	private void InvokeUnlockAniEndAction()
	{
		Action unlockAniEndAction = m_unlockAniEndAction;
		m_unlockAniEndAction = null;
		unlockAniEndAction?.Invoke();
	}

	private void UpdateName()
	{
		ConfigDataGDTribulationNormalBattleInfo configDataGDTribulationNormalBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationNormalBattleInfo(ConfigId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((configDataGDTribulationNormalBattleInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationNormalBattleInfo.BattleSceneID));
		m_nameText.SetTextSafely((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.SceneName : string.Empty);
	}

	private bool IsLevelPass(int _1)
	{
		if (!GDTribulationMainUtil.IsLevelUnlock(_1, ConfigId))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId).LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(ConfigId);
			if (configDataGDTribulationDialogInfo == null)
			{
				return false;
			}
			int _2 = 0;
			if (configDataGDTribulationDialogInfo.HideCond != null && configDataGDTribulationDialogInfo.HideCond.Count != 0)
			{
				return GameStaticVar.gamePlayer._0024aPD(configDataGDTribulationDialogInfo.HideCond, out _2);
			}
			return false;
		}
		return GDTribulationMainUtil.IsLevelPass(_1, ConfigId);
	}

	private bool IsLevelUnlock(int _1)
	{
		if (!GDTribulationMainUtil.IsLevelUnlock(_1, ConfigId))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId).LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(ConfigId);
			if (configDataGDTribulationDialogInfo == null)
			{
				return false;
			}
			int _2 = 0;
			return GameStaticVar.gamePlayer._0024aPD(configDataGDTribulationDialogInfo.ShowCond, out _2);
		}
		return GDTribulationMainUtil.IsLevelUnlock(_1, ConfigId);
	}

	private void UpdateSelectState(bool _1)
	{
		if (m_selectStateCtrl != null)
		{
			m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "UnSelect");
		}
	}

	private void OnButtonClick()
	{
		if (ConfigId > 0)
		{
			EventOnButtonClick?.Invoke(ConfigId);
		}
	}
}
