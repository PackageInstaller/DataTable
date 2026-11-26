using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessController : IClass
{
	private List<DormProcessProcess> m_ProcessList = new List<DormProcessProcess>();

	private List<DormProcessProcess> m_ProcessCompleteList = new List<DormProcessProcess>();

	private DormProcessSection m_Section;

	private bool m_IsEndStory;

	private bool m_IsSkipStory;

	private int m_UIClickCount;

	private int m_EndNum;

	private DormProcessReturnParam m_EndParam;

	private EStoryUIState m_HideStoryUI;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public DormProcessDynaParam DynaParam { get; private set; }

	public int storyId => DynaParam.StoryId;

	public int storyTypeInt => (int)storyType;

	public EDormProcessType storyType { get; private set; }

	public EDormProcessState storyState { get; private set; }

	public GameObject mainPlayerGo { get; private set; }

	public string pageName { get; private set; } = "";

	public DormProcessSection section => m_Section;

	public float sectionPlayTime { get; private set; }

	public bool isForceDispose { get; private set; }

	public EDormProcessStopReason stopReason { get; private set; }

	public void OnReset()
	{
		if (DynaParam != null)
		{
			if (DynaParam.StoryId != 0)
			{
				ClassManager.Free(DynaParam);
			}
			DynaParam = null;
		}
		storyType = EDormProcessType.NormalStory;
		storyState = EDormProcessState.None;
		foreach (DormProcessProcess process in m_ProcessList)
		{
			ClassManager.Free(process);
		}
		m_ProcessList.Clear();
		m_ProcessCompleteList.Clear();
		pageName = "";
		m_Section = null;
		m_IsEndStory = false;
		m_IsSkipStory = false;
		m_UIClickCount = 0;
		m_EndNum = 0;
		m_EndParam = null;
		sectionPlayTime = 0f;
		isForceDispose = false;
		m_HideStoryUI = EStoryUIState.AllShow;
		stopReason = EDormProcessStopReason.Normal;
	}

	public void SetDynaParam(DormProcessDynaParam dynaParam)
	{
		DynaParam = dynaParam;
	}

	private void OnBindTrackActor()
	{
		if (DynaParam == null || DynaParam.TrackParamList == null)
		{
			return;
		}
		foreach (IDormProcessTrackParam trackParam in DynaParam.TrackParamList)
		{
			switch (trackParam.TrackType)
			{
			case EDormProcessTrackType.Character:
			{
				DormProcessCharacterTrackParam dormProcessCharacterTrackParam = (DormProcessCharacterTrackParam)(object)trackParam;
				List<DormProcessCharacterActor> characterActors = m_Section.layout.characterActors;
				if (characterActors != null && characterActors.Count > 0)
				{
					m_Section.layout.characterActors.get_Item(0).OnDynaBindTrackPara(dormProcessCharacterTrackParam);
				}
				break;
			}
			case EDormProcessTrackType.DormFurniture:
			{
				DormProcessDormFurnitureTrackParam dormProcessDormFurnitureTrackParam = (DormProcessDormFurnitureTrackParam)(object)trackParam;
				List<DormProcessFurnitureActor> dormFurnitureActors = m_Section.layout.dormFurnitureActors;
				if (dormFurnitureActors != null && dormFurnitureActors.Count > 0)
				{
					m_Section.layout.dormFurnitureActors.get_Item(0).OnDynaBindTrackPara(dormProcessDormFurnitureTrackParam);
				}
				break;
			}
			case EDormProcessTrackType.DormCamera:
			{
				DormProcessDormCameraTrackParam dormProcessDormCameraTrackParam = (DormProcessDormCameraTrackParam)(object)trackParam;
				List<DormProcessDormCameraActor> dormCameraActors = m_Section.layout.dormCameraActors;
				if (dormCameraActors != null && dormCameraActors.Count > 0)
				{
					m_Section.layout.dormCameraActors.get_Item(0).OnDynaBindTrackPara(dormProcessDormCameraTrackParam);
				}
				break;
			}
			}
		}
	}

	public bool SetStoryState(EDormProcessState state)
	{
		if (state == storyState)
		{
			DormProcessLog.LogWarning($"OnStoryStateChanged: {state}重复设置");
			return false;
		}
		storyState = state;
		OnStoryStateChanged(storyState);
		return true;
	}

	private void OnStoryStateChanged(EDormProcessState state)
	{
		AzurWorld.DormProcessMgr.DoStoryStateChanged(state);
		switch (state)
		{
		case EDormProcessState.CallPlayStory:
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayStory);
			pageName = "dialogWindow_NewStory";
			break;
		case EDormProcessState.PlaySectionStart:
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayStory);
			break;
		case EDormProcessState.PlaySectionEnd:
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayStory);
			break;
		case EDormProcessState.EndProcessStart:
			m_Section?.Stop();
			m_Section?.RuntimeStoryEnd(isForceDispose);
			DoDestroySection();
			break;
		case EDormProcessState.StoryRealEnd:
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayStory);
			break;
		default:
			_ = 19;
			break;
		case EDormProcessState.LoadPrefabStart:
			break;
		}
	}

	public void Play()
	{
		SetStoryState(EDormProcessState.CallPlayStory);
		AddStoryProcess<DormProcessEnvProcess>();
		if (SetStoryState(EDormProcessState.PrepareProcessStart))
		{
			AddStoryProcess<DormProcessSwitchMountProcess>();
		}
	}

	public bool Stop(EDormProcessStopReason reason = EDormProcessStopReason.Normal)
	{
		if (m_Section == null)
		{
			return false;
		}
		stopReason = reason;
		if (SetStoryState(EDormProcessState.PlaySectionEnd))
		{
			DoEndStory();
			return true;
		}
		return false;
	}

	public void ForceDispose()
	{
		isForceDispose = true;
		Stop(EDormProcessStopReason.Force);
	}

	public void OnSectionEnd()
	{
		if (!(m_Section == null) && SetStoryState(EDormProcessState.PlaySectionEnd))
		{
			DoEndStory();
		}
	}

	public void OnFragEndEvent(int fragId)
	{
		AzurWorld.DormProcessMgr.Dispatch(EDormProcessEvents.InteractionTimelineFragChange, VarList.Get() < storyId < fragId);
		DynaParam?.OnFragEndEvent?.Invoke(fragId);
	}

	public int OnGetCurFragId()
	{
		return m_Section?.CurrentFragment.id ?? 0;
	}

	public void ForceCloseEndMask()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (storyState == EDormProcessState.PlaySectionStart)
		{
			sectionPlayTime += deltaTime;
		}
		m_ProcessCompleteList.Clear();
		bool flag = false;
		int count = m_ProcessList.Count;
		for (int i = 0; i < count; i++)
		{
			DormProcessProcess dormProcessProcess = m_ProcessList.get_Item(i);
			dormProcessProcess.Update(deltaTime);
			if (dormProcessProcess.isComplete)
			{
				m_ProcessCompleteList.Add(dormProcessProcess);
			}
			if (dormProcessProcess.hasError)
			{
				flag = true;
				m_ProcessCompleteList.Add(dormProcessProcess);
			}
		}
		foreach (DormProcessProcess processComplete in m_ProcessCompleteList)
		{
			m_ProcessList.Remove(processComplete);
			ClassManager.Free(processComplete);
		}
		m_ProcessCompleteList.Clear();
		if (flag && !m_IsEndStory)
		{
			if (m_Section != null)
			{
				Stop();
			}
			else
			{
				DoEndStory();
			}
		}
	}

	public bool IsAllProcessComplete()
	{
		foreach (DormProcessProcess process in m_ProcessList)
		{
			if (process.waitComplete && !process.isComplete)
			{
				return false;
			}
		}
		return true;
	}

	private T GetStoryProcess<T>() where T : DormProcessProcess
	{
		foreach (DormProcessProcess process in m_ProcessList)
		{
			if (process is T result)
			{
				return result;
			}
		}
		return null;
	}

	public T AddStoryProcess<T>(VarList args = null, bool autoStart = true) where T : DormProcessProcess
	{
		foreach (DormProcessProcess process in m_ProcessList)
		{
			if (process is T result)
			{
				return result;
			}
		}
		T val = ClassManager.Get<T>();
		m_ProcessList.Add(val);
		val.Initialize(this, OnStoryProcessStateChanged);
		if (autoStart)
		{
			val.Start(args);
		}
		return val;
	}

	private void OnStoryProcessStateChanged(DormProcessProcess process, EDormProcessProcessState state)
	{
		if (process is DormProcessSwitchMountProcess)
		{
			switch (state)
			{
			case EDormProcessProcessState.Ready:
				if (SetStoryState(EDormProcessState.StoryStartMask))
				{
					AddStoryProcess<DormProcessStartMaskProcess>();
				}
				break;
			case EDormProcessProcessState.Complete:
				if (SetStoryState(EDormProcessState.StoryRealEnd))
				{
					DoStoryRealEnd();
				}
				break;
			}
		}
		else if (process is DormProcessStartMaskProcess)
		{
			if (state == EDormProcessProcessState.Ready && SetStoryState(EDormProcessState.LoadPrefabStart))
			{
				AddStoryProcess<DormProcessLoadPrefabProcess>();
			}
		}
		else if (process is DormProcessLoadPrefabProcess)
		{
			if (state != EDormProcessProcessState.Ready)
			{
				return;
			}
			if (m_HideStoryUI == EStoryUIState.AllShow || m_HideStoryUI == EStoryUIState.AllShowExceptUI)
			{
				if (SetStoryState(EDormProcessState.OpenStoryUI))
				{
					AddStoryProcess<DormProcessOpenUIProcess>();
				}
			}
			else if (m_HideStoryUI == EStoryUIState.AllHide && SetStoryState(EDormProcessState.InitNoUIEnv))
			{
				AddStoryProcess<DormProcessNoUIEnvProcess>();
			}
		}
		else if (process is DormProcessOpenUIProcess)
		{
			if (state == EDormProcessProcessState.Ready && SetStoryState(EDormProcessState.StoryCameraSwitch))
			{
				AddStoryProcess<DormProcessSwitchCameraProcess>();
			}
		}
		else if (process is DormProcessNoUIEnvProcess)
		{
			if (state == EDormProcessProcessState.Ready && SetStoryState(EDormProcessState.StoryCameraSwitch))
			{
				AddStoryProcess<DormProcessSwitchCameraProcess>();
			}
		}
		else if (process is DormProcessSwitchCameraProcess)
		{
			switch (state)
			{
			case EDormProcessProcessState.Ready:
				if (SetStoryState(EDormProcessState.PlaySectionStart))
				{
					PlaySection();
					GetStoryProcess<DormProcessStartMaskProcess>()?.FadeOut();
				}
				break;
			case EDormProcessProcessState.Complete:
				SetStoryState(EDormProcessState.EndProcessStart);
				if (SetStoryState(EDormProcessState.RecoverProcessStart))
				{
					AddStoryProcess<DormProcessSwitchMountProcess>().Revert();
				}
				break;
			}
		}
		else
		{
			if (!(process is DormProcessEndMaskProcess) || state != EDormProcessProcessState.Ready)
			{
				return;
			}
			AudioManager.Play("Stop_Narrative_All", null, null, loadAsync: false);
			if (m_HideStoryUI != EStoryUIState.AllShow && m_HideStoryUI != EStoryUIState.AllShowExceptUI)
			{
				if (SetStoryState(EDormProcessState.CloseStoryUI))
				{
					GetStoryProcess<DormProcessOpenUIProcess>()?.CloseUI();
				}
			}
			else if (m_HideStoryUI == EStoryUIState.AllHide && SetStoryState(EDormProcessState.CleanupNoUIEnv))
			{
				GetStoryProcess<DormProcessNoUIEnvProcess>().Cleanup();
			}
			if (SetStoryState(EDormProcessState.StoryCameraRevert))
			{
				AddStoryProcess<DormProcessSwitchCameraProcess>().Revert();
			}
		}
	}

	public void SetDataAnalysisContent(bool isSkip, int clickCount)
	{
		m_IsSkipStory = isSkip;
		m_UIClickCount = clickCount;
	}

	public void SetSection(DormProcessSection section)
	{
		m_Section = section;
		if (Application.isPlaying)
		{
			OnBindTrackActor();
		}
		GetStoryProcess<DormProcessEnvProcess>()?.OnSectionLoaded();
	}

	private void PlaySection()
	{
		m_Section?.Play();
		sectionPlayTime = 0f;
	}

	private void DoDestroySection()
	{
		if (!(m_Section == null))
		{
			GetStoryProcess<DormProcessEnvProcess>()?.Revert();
			m_Section.Destroy();
			Object.Destroy(m_Section.gameObject);
			GetStoryProcess<DormProcessLoadPrefabProcess>()?.ReleaseHandle();
			DormProcessRuntimeHelper.Dispose();
			m_Section = null;
		}
	}

	private void DoEndStory()
	{
		if (!m_IsEndStory)
		{
			m_IsEndStory = true;
			if (SetStoryState(EDormProcessState.StoryEndMask))
			{
				AddStoryProcess<DormProcessEndMaskProcess>();
			}
		}
	}

	private void DoStoryRealEnd()
	{
		AzurWorld.DormProcessMgr.Dispatch(EDormProcessEvents.TimelineEnd, VarList.Get() < storyId);
		DynaParam?.OnStoryEndEvent?.Invoke(storyId);
		AzurWorld.DormProcessMgr?.OnStoryRealEnd(this);
	}
}
