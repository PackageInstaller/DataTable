using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.WorldElapse;

public class WorldElapseManager : BasePlay<WorldElapseEvent>
{
	private TimeManager m_TimeManager;

	private SlotBox m_SlotBox;

	private ElapseBox m_ElapseBox;

	private ElapseSlotBase m_ElapseSlot;

	private Dictionary<ETimePauseTypeFlag, ElapseSlotBase> m_ElapseSlotDic;

	private ElapseSlotDefault m_ElapseSlotDefault = new ElapseSlotDefault();

	private List<ETimePauseTypeFlag> m_PauseStack = new List<ETimePauseTypeFlag>();

	private HashSet<EElapseControlsFlag> m_ControlsFlag = new HashSet<EElapseControlsFlag>();

	private List<ElapseTypeBox> m_TranslateFlagList = new List<ElapseTypeBox>();

	private long m_LastPauseBeginTimeMS;

	private long m_PauseAccumulatedMS;

	private ulong m_LastPauseOrResumeMS;

	private HashSet<ETimePauseTypeFlag> s_PauseFlagSet = new HashSet<ETimePauseTypeFlag>();

	private ETimePauseFlag s_CurrentPauseFlag;

	private ETimePauseTypeFlag m_Flag;

	public double GlobalTime => TimeManager.globalTime;

	public double GlobalTimeScale => TimeManager.globalTimeScale;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_SlotBox = new SlotBox();
		m_ElapseBox = new ElapseBox();
		m_ElapseSlotDic = new Dictionary<ETimePauseTypeFlag, ElapseSlotBase>();
		m_ElapseBox.OnCreate();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		NetManager.AddListener<CSGamePauseRsp>(CSProtoIDType.CSProtoGamePause, OnPauseGame);
		NetManager.AddListener<ProtoNullRsp>(CSProtoIDType.SCProtoMultiCampaignComboStart, OnJointStrikeStart);
		NetManager.AddListener<ProtoNullRsp>(CSProtoIDType.SCProtoMultiCampaignComboStop, OnJointStrikeEnd);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryRealEnd, OnStoryEnd);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		foreach (KeyValuePair<ETimePauseTypeFlag, ElapseSlotBase> item in m_ElapseSlotDic)
		{
			item.Value.Destroy();
		}
		m_ElapseSlot = null;
		m_SlotBox.Dispose();
		m_ElapseBox.OnDestroy();
		m_ElapseSlotDic.Clear();
		ClearTimePauseData();
		m_PauseStack.Clear();
		m_ControlsFlag.Clear();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		NetManager.RemoveListener<CSGamePauseRsp>(CSProtoIDType.CSProtoGamePause, OnPauseGame);
		NetManager.RemoveListener<ProtoNullRsp>(CSProtoIDType.SCProtoMultiCampaignComboStart, OnJointStrikeStart);
		NetManager.RemoveListener<ProtoNullRsp>(CSProtoIDType.SCProtoMultiCampaignComboStop, OnJointStrikeEnd);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryRealEnd, OnStoryEnd);
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		if (data != null && data.unlockTime == 0)
		{
			PauseWorld(ETimePauseTypeFlag.Story);
		}
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		if (data != null && data.unlockTime == 0)
		{
			ResumeWorld(ETimePauseTypeFlag.Story);
		}
	}

	public EWorldElapseState GetWorldState()
	{
		if (m_ElapseSlot == null)
		{
			return EWorldElapseState.None;
		}
		return m_ElapseSlot.GetState();
	}

	public bool IsPauseState()
	{
		return GetWorldState() == EWorldElapseState.Pause;
	}

	public long GetPauseAccumulatedMS()
	{
		long num = m_PauseAccumulatedMS;
		if (IsPauseState() && m_LastPauseBeginTimeMS > 0)
		{
			num += (long)TimeUtility.NowMillisecond - m_LastPauseBeginTimeMS;
		}
		return num;
	}

	public void PauseWorld(ETimePauseTypeFlag flag = ETimePauseTypeFlag.All)
	{
		if (!IgnoreSceneElapseLimit(flag) && !CheckCanTranceElapse())
		{
			return;
		}
		if (!IgnoreElapseControlHold(flag) && CheckElapseRegisterControl())
		{
			if (m_PauseStack.Contains(flag))
			{
				m_PauseStack.Remove(flag);
			}
			m_PauseStack.Add(flag);
			return;
		}
		if (EqualsTranslateFlag(flag, EWorldElapseState.Pause, out var _index))
		{
			if (_index == 0)
			{
				return;
			}
			m_TranslateFlagList.RemoveAt(_index);
		}
		if (!m_TranslateFlagList.IndexOutOfList(0))
		{
			ElapseTypeBox elapseTypeBox = m_TranslateFlagList.SafeGetDataSlient(0);
			if (m_ElapseSlotDic.TryGetValue(elapseTypeBox.flag, out var value))
			{
				if (elapseTypeBox.type == EWorldElapseState.Pause)
				{
					value.Resume();
				}
				else
				{
					value.OutScale();
				}
			}
		}
		m_TranslateFlagList.Insert(0, new ElapseTypeBox
		{
			flag = flag,
			type = EWorldElapseState.Pause
		});
		if (!m_ElapseSlotDic.TryGetValue(flag, out var value2))
		{
			value2 = m_SlotBox.CreateSlot(flag);
			m_ElapseSlotDic.set_Item(flag, value2);
		}
		m_ElapseSlot = value2;
		m_LastPauseBeginTimeMS = (long)TimeUtility.NowMillisecond;
		m_ElapseSlot.Pause();
	}

	public void ResumeWorld(ETimePauseTypeFlag flag = ETimePauseTypeFlag.All)
	{
		m_PauseStack.Remove(flag);
		if (!EqualsTranslateFlag(flag, EWorldElapseState.Pause, out var _index))
		{
			return;
		}
		m_TranslateFlagList.RemoveAt(_index);
		bool flag2 = false;
		if (m_ElapseSlotDic.TryGetValue(flag, out var value))
		{
			value.Resume();
			m_ElapseSlot = null;
			if (m_LastPauseBeginTimeMS > 0)
			{
				m_PauseAccumulatedMS += (long)TimeUtility.NowMillisecond - m_LastPauseBeginTimeMS;
				m_LastPauseBeginTimeMS = 0L;
			}
			flag2 = true;
		}
		if (m_TranslateFlagList.IndexOutOfList(0))
		{
			if (!flag2)
			{
				m_ElapseSlotDefault.Resume();
				flag2 = true;
			}
			return;
		}
		ElapseTypeBox elapseTypeBox = m_TranslateFlagList.SafeGetDataSlient(0);
		if (m_ElapseSlotDic.TryGetValue(elapseTypeBox.flag, out var value2))
		{
			m_ElapseSlot = value2;
			if (elapseTypeBox.type == EWorldElapseState.Pause)
			{
				value2.Pause();
			}
			else if (elapseTypeBox.type == EWorldElapseState.Scale)
			{
				value2.InRemScale();
			}
		}
	}

	public void ForceResumeWorld(ETimePauseTypeFlag flag = ETimePauseTypeFlag.All)
	{
		TranslateResume();
	}

	public void RequestWorldToPause(ulong nowTime, bool isPause)
	{
		CSGamePauseReq cSGamePauseReq = ProtoFactory.Get<CSGamePauseReq>();
		m_LastPauseOrResumeMS = Math.Max(m_LastPauseOrResumeMS, nowTime);
		cSGamePauseReq.gameTime = m_LastPauseOrResumeMS;
		m_LastPauseOrResumeMS++;
		cSGamePauseReq.operate = isPause;
		NetManager.SendMessage(CSProtoIDType.CSProtoGamePause, cSGamePauseReq, null, isMask: false);
	}

	private void OnPauseGame(int code, CSGamePauseRsp rsp)
	{
		if (code == 0)
		{
			Dispatch(WorldElapseEvent.ServerPause, VarList.Get() < rsp.operate);
		}
	}

	private void OnJointStrikeStart(int code, ProtoNullRsp ntf)
	{
		PauseWorld(ETimePauseTypeFlag.JointStrike);
	}

	private void OnJointStrikeEnd(int code, ProtoNullRsp ntf)
	{
		ResumeWorld(ETimePauseTypeFlag.JointStrike);
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		TranslateResume();
	}

	private void TranslateResume()
	{
		m_TranslateFlagList.Clear();
		m_LastPauseBeginTimeMS = 0L;
		m_PauseAccumulatedMS = 0L;
		foreach (KeyValuePair<ETimePauseTypeFlag, ElapseSlotBase> item in m_ElapseSlotDic)
		{
			item.Value.RestoreDefault();
		}
	}

	private bool EqualsTranslateFlag(ETimePauseTypeFlag _flag, EWorldElapseState _type, out int _index)
	{
		_index = -1;
		for (int i = 0; i < m_TranslateFlagList.Count; i++)
		{
			if (m_TranslateFlagList.get_Item(i).Equals(_flag, _type))
			{
				_index = i;
				return true;
			}
		}
		return false;
	}

	private bool CheckCanTranceElapse()
	{
		TDSceneMode data = TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetData((int)AzurWorld.Instance.OnlineMode);
		if (data == null)
		{
			MJLog.LogError("sceneMode不存在id为{0}的配置", (int)AzurWorld.Instance.OnlineMode, ELogModule.Config);
			return false;
		}
		return data.isTimeStop == 1;
	}

	private bool CheckElapseRegisterControl()
	{
		return m_ControlsFlag.Count > 0;
	}

	private static bool IgnoreSceneElapseLimit(ETimePauseTypeFlag flag)
	{
		return flag == ETimePauseTypeFlag.JointStrike;
	}

	private static bool IgnoreElapseControlHold(ETimePauseTypeFlag flag)
	{
		if (flag != ETimePauseTypeFlag.UltimateCutin)
		{
			return flag == ETimePauseTypeFlag.JointStrike;
		}
		return true;
	}

	public bool IsPaused(ETimePauseFlag flag = ETimePauseFlag.AzurWorld)
	{
		if (m_ElapseSlot == null || m_ElapseSlot.GetState() != EWorldElapseState.Pause)
		{
			return false;
		}
		return (m_ElapseSlot.GetTimeStateFlag() & flag) > ETimePauseFlag.None;
	}

	public bool IsScaled(ETimePauseFlag flag = ETimePauseFlag.AzurWorld)
	{
		if (m_ElapseSlot == null || m_ElapseSlot.GetState() != EWorldElapseState.Scale)
		{
			return false;
		}
		return (m_ElapseSlot.GetTimeStateFlag() & flag) > ETimePauseFlag.None;
	}

	public bool CanChangeTimeOfDay()
	{
		return !HasPauseRequestWithTimeFlag(ETimePauseFlag.TimeChange);
	}

	private bool HasPauseRequestWithTimeFlag(ETimePauseFlag flag)
	{
		if (m_TranslateFlagList == null || m_ElapseSlotDic == null)
		{
			return false;
		}
		for (int i = 0; i < m_TranslateFlagList.Count; i++)
		{
			ElapseTypeBox elapseTypeBox = m_TranslateFlagList.get_Item(i);
			if (elapseTypeBox.type == EWorldElapseState.Pause && m_ElapseSlotDic.TryGetValue(elapseTypeBox.flag, out var value) && value != null && (value.GetTimeStateFlag() & flag) > ETimePauseFlag.None)
			{
				return true;
			}
		}
		return false;
	}

	private void ClearTimePauseData()
	{
		s_CurrentPauseFlag = ETimePauseFlag.None;
		s_PauseFlagSet.Clear();
		m_TimeManager.OnWorldResetCriticalTime();
	}

	public bool CheckHasElapseBase(ETimePauseTypeFlag flag, EWorldElapseState state)
	{
		if (m_TranslateFlagList.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < m_TranslateFlagList.Count; i++)
		{
			ElapseTypeBox elapseTypeBox = m_TranslateFlagList.SafeGetData(i);
			if (elapseTypeBox.flag == flag && elapseTypeBox.type == state)
			{
				return true;
			}
		}
		return false;
	}

	public void GetHasElapseList(List<ElapseTypeBox> result)
	{
		if (result != null && m_TranslateFlagList != null && m_TranslateFlagList.Count > 0)
		{
			result.Clear();
			result.AddRange(m_TranslateFlagList);
		}
	}

	public void GetControlsFlagList(List<EElapseControlsFlag> result)
	{
		if (result == null || m_ControlsFlag == null || m_ControlsFlag.Count <= 0)
		{
			return;
		}
		result.Clear();
		foreach (EElapseControlsFlag item in m_ControlsFlag)
		{
			result.Add(item);
		}
	}

	public void GetPauseStackList(List<ETimePauseTypeFlag> result)
	{
		if (result != null && m_PauseStack != null && m_PauseStack.Count > 0)
		{
			result.Clear();
			result.AddRange(m_PauseStack);
		}
	}

	public void SetTimeManager(TimeManager timeManager)
	{
		m_SlotBox.Create(m_ElapseBox, timeManager);
		m_TimeManager = timeManager;
	}

	public void SetGlobalTimeScale(float timeScale, ETimePauseTypeFlag flag = ETimePauseTypeFlag.All, bool isForce = false)
	{
		if (!CheckCanTranceElapse() || (!CanSetScale(flag, timeScale) && !isForce))
		{
			return;
		}
		if (EqualsTranslateFlag(flag, EWorldElapseState.Pause, out var _index))
		{
			m_TranslateFlagList.RemoveAt(_index);
		}
		if (!m_TranslateFlagList.IndexOutOfList(0))
		{
			ElapseTypeBox elapseTypeBox = m_TranslateFlagList.SafeGetDataSlient(0);
			if (m_ElapseSlotDic.TryGetValue(elapseTypeBox.flag, out var value))
			{
				if (elapseTypeBox.type == EWorldElapseState.Pause)
				{
					value.Resume();
				}
				else
				{
					value.OutScale();
				}
			}
		}
		m_TranslateFlagList.Insert(0, new ElapseTypeBox
		{
			flag = flag,
			type = EWorldElapseState.Scale
		});
		if (m_ElapseSlotDic.TryGetValue(flag, out var value2))
		{
			value2.InScale(timeScale);
			return;
		}
		value2 = m_SlotBox.CreateSlot(flag);
		value2.InScale(timeScale);
		m_ElapseSlotDic.set_Item(flag, value2);
	}

	public void CancelGlobalTimeScale(ETimePauseTypeFlag flag = ETimePauseTypeFlag.All)
	{
		if (!EqualsTranslateFlag(flag, EWorldElapseState.Scale, out var _index))
		{
			return;
		}
		m_TranslateFlagList.RemoveAt(_index);
		bool flag2 = false;
		if (m_ElapseSlotDic.TryGetValue(flag, out var value))
		{
			value.OutScale();
			flag2 = true;
		}
		if (m_TranslateFlagList.IndexOutOfList(0))
		{
			if (!flag2)
			{
				m_ElapseSlotDefault.OutScale();
				flag2 = true;
			}
			return;
		}
		ElapseTypeBox elapseTypeBox = m_TranslateFlagList.SafeGetDataSlient(0);
		if (m_ElapseSlotDic.TryGetValue(elapseTypeBox.flag, out var value2))
		{
			if (elapseTypeBox.type == EWorldElapseState.Pause)
			{
				value2.Pause();
			}
			else
			{
				value2.InRemScale();
			}
		}
	}

	public void SetGlobalDeltaTime(float deltaTime, ETimePauseTypeFlag mode)
	{
		m_TimeManager.SetGlobalDeltaTime(deltaTime);
	}

	public void CommonCameraScale(bool cameraScale, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldCommonCameraScale(cameraScale);
	}

	public void CommonJointStrike(bool strike, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldJointStrike(strike);
	}

	public void LocalTimeScale(float scale, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldLocalTimeScale(scale);
	}

	public void CameraTimeScale(float scale, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldCameraTimeScale(scale);
	}

	public void CameraTimeFactor(float factor, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldCameraTimeFactor(factor);
	}

	public void StartBattleTime(float time, ETimePauseTypeFlag mode)
	{
		m_TimeManager.OnWorldStartBattleTime(time);
	}

	public void SetControlsFlag(EElapseControlsFlag flag)
	{
		m_ControlsFlag.Add(flag);
	}

	public void RemoveControlsFlag(EElapseControlsFlag flag)
	{
		m_ControlsFlag.Remove(flag);
		if (m_ControlsFlag.Count <= 0 && m_PauseStack.Count > 0)
		{
			for (int i = 0; i < m_PauseStack.Count; i++)
			{
				PauseWorld(m_PauseStack.get_Item(i));
			}
			m_PauseStack.Clear();
		}
	}

	public bool CheckControlsFlag(EElapseControlsFlag flag)
	{
		return m_ControlsFlag.Contains(flag);
	}

	private bool CanSetScale(ETimePauseTypeFlag flag, float timeScale)
	{
		if (EqualsTranslateFlag(flag, EWorldElapseState.Scale, out var _) && m_ElapseSlotDic.ContainsKey(flag))
		{
			WorldHelper.SingleEquals(m_ElapseSlotDic.get_Item(flag).GetScaleNumber(), timeScale);
			return false;
		}
		return true;
	}
}
