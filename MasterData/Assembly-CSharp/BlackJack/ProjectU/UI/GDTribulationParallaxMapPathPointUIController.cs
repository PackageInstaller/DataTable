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

	public void Init(int p1)
	{
		ConfigId = p1;
	}

	public void UpdateItem(int p1, int p2, bool p3)
	{
		m_entryId = p1;
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			StopUnlockAni(p1: true);
			gameObject.SetActiveSafely(p2: false);
			UpdateSelectState(p1: false);
			return;
		}
		bool p4 = IsLevelPass(p1);
		bool p5 = IsLevelUnlock(p1);
		gameObject.SetActiveSafely(p2: true);
		UpdateSelectState(p3);
		SyncPathPointState(p1, p2, p4, p5);
		UpdateName();
	}

	public bool HasPendingUnlockAni(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			return false;
		}
		bool p3 = IsLevelPass(p1);
		bool p4 = IsLevelUnlock(p1);
		if (ShouldPlayUnlockAni(p1, p2, p3, p4))
		{
			return CanPlayUnlockAni();
		}
		return false;
	}

	public void PlayProcessState(int p1, int p2, Action p3)
	{
		m_entryId = p1;
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId) == null)
		{
			StopUnlockAni(p1: true);
			gameObject.SetActiveSafely(p2: false);
			p3?.Invoke();
			return;
		}
		bool flag = IsLevelPass(p1);
		bool flag2 = IsLevelUnlock(p1);
		if (!CanPlayUnlockAni() || !ShouldPlayUnlockAni(p1, p2, flag, flag2))
		{
			StopUnlockAni(p1: true);
			SetFinalPathPointState(flag, flag2);
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(p1, ConfigId);
			p3?.Invoke();
		}
		else
		{
			gameObject.SetActiveSafely(p2: true);
			PlayUnlockAni(p3);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			SetButtonClickListener("m_button", (UIControllerBase p1) =>
			{
				OnButtonClick();
			});
		}
	}

	private void SyncPathPointState(int p1, int p2, bool p3, bool p4)
	{
		StopUnlockAni(p1: true);
		if (ShouldPlayUnlockAni(p1, p2, p3, p4))
		{
			if (CanPlayUnlockAni())
			{
				SetPathPointState("Lock");
				return;
			}
			SetFinalPathPointState(p3, p4);
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(p1, ConfigId);
		}
		else
		{
			SetFinalPathPointState(p3, p4);
		}
	}

	private void PlayUnlockAni(Action p1)
	{
		if (m_isPlayingUnlockAni)
		{
			m_unlockAniEndAction = (Action)Delegate.Combine(m_unlockAniEndAction, p1);
			return;
		}
		m_isPlayingUnlockAni = true;
		m_unlockAniEndAction = p1;
		m_stateCtrl.SetToUIStateExtra("UnlockAni", p2: false, p3: false, OnUnlockAniEnd);
	}

	private void SetFinalPathPointState(bool p1, bool p2)
	{
		if (p1)
		{
			SetPathPointState("Pass");
		}
		else
		{
			SetPathPointState(p2 ? "Unlock" : "Lock");
		}
	}

	private void SetPathPointState(string p1)
	{
		if (m_stateCtrl != null && HasUIState(p1))
		{
			m_stateCtrl.SetToUIStateExtra(p1);
		}
		else
		{
			gameObject.SetActiveSafely(p2: true);
		}
	}

	private bool CanPlayUnlockAni()
	{
		return HasUIState("UnlockAni");
	}

	private bool HasUIState(string p1)
	{
		if (m_stateCtrl != null)
		{
			return m_stateCtrl.GetUIStateDescByName(p1) != null;
		}
		return false;
	}

	private bool ShouldPlayUnlockAni(int p1, int p2, bool p3, bool p4)
	{
		if (p3 || !p4 || GDTribulationMainUtil.HasPathPointUnlockAni(p1, ConfigId))
		{
			return false;
		}
		return ConfigId == p2;
	}

	private void OnUnlockAniEnd(bool p1)
	{
		if (m_isPlayingUnlockAni)
		{
			m_isPlayingUnlockAni = false;
			GDTribulationMainUtil.SetPathPointUnlockAniPlayed(m_entryId, ConfigId);
			SetPathPointState("Unlock");
			InvokeUnlockAniEndAction();
		}
	}

	private void StopUnlockAni(bool p1)
	{
		if (!m_isPlayingUnlockAni)
		{
			m_unlockAniEndAction = null;
			return;
		}
		m_isPlayingUnlockAni = false;
		if (p1)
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

	private bool IsLevelPass(int p1)
	{
		if (!GDTribulationMainUtil.IsLevelUnlock(p1, ConfigId))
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
			int p2 = 0;
			if (configDataGDTribulationDialogInfo.HideCond != null && configDataGDTribulationDialogInfo.HideCond.Count != 0)
			{
				return GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationDialogInfo.HideCond, out p2);
			}
			return false;
		}
		return GDTribulationMainUtil.IsLevelPass(p1, ConfigId);
	}

	private bool IsLevelUnlock(int p1)
	{
		if (!GDTribulationMainUtil.IsLevelUnlock(p1, ConfigId))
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
			int p2 = 0;
			return GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationDialogInfo.ShowCond, out p2);
		}
		return GDTribulationMainUtil.IsLevelUnlock(p1, ConfigId);
	}

	private void UpdateSelectState(bool p1)
	{
		if (m_selectStateCtrl != null)
		{
			m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "UnSelect");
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
