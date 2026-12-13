using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacterFood : CampCharacter
{
	private List<BagItem> m_fishMissionRewardLst = new List<BagItem>();

	private int m_fishMissionSendCount;

	public float m_fRefreshTimer;

	public bool m_bLastRefreshHastoEat;

	public float m_fRefreshAppoint;

	public override List<int> PopMsgs => null;

	protected ProjectUPlayerContext m_playerContext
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

	public override void OnInteraction()
	{
		if (!CampMapTask.Instance.IsTimelineEnd() || !CampMapTask.Instance.IsShow || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DailyMission, _1: false))
		{
			return;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (CampMapTask.HasFoodToEat)
		{
			m_fishMissionRewardLst.Clear();
			m_fishMissionSendCount = 0;
			{
				foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024lxD(MissionType.MissionType_DailyMission))
				{
					if ((item._0024SHe() == 1001 || item._0024SHe() == 1002 || item._0024SHe() == 1003) && item._0024tHe())
					{
						MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(item._0024SHe());
						missionCompletedConfirmReqNetTask.EventOnStop += OnFoodNetTaskEnd;
						missionCompletedConfirmReqNetTask.Start();
						m_fishMissionSendCount++;
					}
				}
				return;
			}
		}
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint, _1: false))
		{
			AppointUtils.EnterAppointUI(WorldMapUITask.Instance.CurrentIntent);
		}
	}

	protected override void Initial()
	{
		base.Initial();
		m_fRefreshTimer = 0f;
		RefreshState(_1: true);
		RegisterEvent();
	}

	public override void Destroy()
	{
		base.Destroy();
		UnRegisterEvent();
	}

	private void RegisterEvent()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAppointCompleteNtf += PlayerContextOnEventOnAppointCompleteNtf;
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Appoint_StateChg, OnStateChg);
	}

	private void UnRegisterEvent()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAppointCompleteNtf -= PlayerContextOnEventOnAppointCompleteNtf;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Appoint_StateChg, OnStateChg);
	}

	protected void OnStateChg()
	{
		AppointUtils.UpdateRedPoint();
		RefreshState(_1: true);
	}

	private void PlayerContextOnEventOnAppointCompleteNtf(AppointCompleteInfo _1)
	{
		RefreshState(_1: true);
	}

	protected static int DailyMissionRemainSeconds(DateTime _1, MissionCompleteCondInfo _1)
	{
		int num = UnnaturalTimeCalculator._0024wMb(_1);
		if (_1.P1 <= num && _1.P2 > num)
		{
			return 0;
		}
		if (num < _1.P1)
		{
			return _1.P1 - num;
		}
		return 86400 - num + _1.P1;
	}

	public void OnFoodNetTaskEnd(Task _1)
	{
		m_fishMissionSendCount--;
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("ArenaOpponentAttackReqNetTask == null");
			return;
		}
		if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("ArenaOpponentAttackReqNetTask.IsNetworkError");
			return;
		}
		if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				m_fishMissionRewardLst.AddRange(missionCompletedConfirmReqNetTask.Rewards);
			}
			MissionUITask.UpdateRedPoint();
			RefreshState(_1: true);
		}
		if (m_fishMissionSendCount == 0)
		{
			m_fishMissionRewardLst = BagItemHelper._0024MLB(m_fishMissionRewardLst);
			if (m_fishMissionRewardLst.Count > 0)
			{
				ShowRewardUITask.StartUITask(m_fishMissionRewardLst);
			}
		}
	}

	public void RefreshState(bool _1)
	{
		m_fRefreshTimer = 0f;
		bool hasFoodToEat = CampMapTask.HasFoodToEat;
		if (!_1 && hasFoodToEat == m_bLastRefreshHastoEat)
		{
			return;
		}
		Transform transform = ChrObj.transform.Find("smoke");
		if (transform != null)
		{
			if (hasFoodToEat)
			{
				transform.SetActiveSafely(_1: true);
			}
			else
			{
				transform.SetActiveSafely(_1: false);
			}
		}
		if (Hud != null)
		{
			Hud.UpdateDialogHud();
			Hud.StartShow(_1: false);
			Hud.UpdateFoodHud();
		}
		m_bLastRefreshHastoEat = hasFoodToEat;
	}

	private void ShowTipMsg()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (m_opeConf == null)
		{
			return;
		}
		CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_YiYi);
		if (!(characterSlotSetting != null) || characterSlotSetting.Character == null || !(characterSlotSetting.Character.Hud != null) || Config.DefRandomDialogueID.Count <= 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, Config.DefRandomDialogueID.Count);
		List<ILBGamePlayerProcessingMissionBase> list = playerContext.GamePlayer._0024KxD().ToList();
		if (list == null)
		{
			return;
		}
		DateTime dateTime = playerContext.GamePlayer._0024NTd();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = int.MaxValue;
		bool flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in list)
		{
			if (item == null || (item._0024SHe() != 1002 && item._0024SHe() != 1003 && item._0024SHe() != 1004))
			{
				continue;
			}
			foreach (MissionCompleteCondInfo completeCond in item._0024RHe().CompleteCondList)
			{
				if (completeCond.CondType == MissionCompleteCondType.MissionCompleteCondType_TimeSection)
				{
					int num2 = DailyMissionRemainSeconds(dateTime, completeCond);
					if (num2 < num && num2 > 0)
					{
						num = num2;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			dictionary.Add("#campfoodtime#", UIUtility.TimeSpanToStringDay2(TimeSpan.FromSeconds(num)));
			characterSlotSetting.Character.Hud.ShowCustomPopMsg(Config.DefRandomDialogueID.get_Item(index), dictionary);
		}
	}

	public override void Update(float _1)
	{
		base.Update(_1);
		if (!(ChrObj == null))
		{
			m_fRefreshTimer += _1;
			m_fRefreshAppoint += _1;
			if (m_fRefreshTimer > 5f)
			{
				RefreshState(_1: false);
			}
			if (m_fRefreshAppoint > 1f && Hud != null)
			{
				Hud.UpdateFoodHud();
				m_fRefreshAppoint = 0f;
			}
		}
	}
}
