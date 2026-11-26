using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Story;

public class FreedomDialogGroup : IClass
{
	private FreedomDialogGroupData m_Data;

	private List<int> m_PlayOrder = new List<int>();

	private Dictionary<int, int> m_PlayIndexDict = new Dictionary<int, int>();

	private int m_CurrentPlayId;

	private int m_CurrentPlayIndex;

	private FreedomDialog m_CurrentFreedomDialog;

	private FreedomDialogData m_FreedomDialogData;

	private Action<bool> m_endCallback;

	private IExternalCallbackParam m_ExternalCbParam;

	private bool isBattle;

	private bool m_isPlayFinsih;

	private bool m_isStopped = true;

	private bool isOpen;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public DialogUIStyle CurrentUIStyle => m_FreedomDialogData.uiStyle;

	public void Play(int storyId, Action<bool> endCallback, IExternalCallbackParam externalCbParam)
	{
		StopFreedomDialogGroup(skipAnim: true);
		m_isStopped = false;
		m_endCallback = endCallback;
		m_ExternalCbParam = externalCbParam;
		if (TryGetFreedomDialogData(storyId, out m_Data))
		{
			OpenUI();
			m_ExternalCbParam?.OnPlayStart(succeed: true, m_Data.groupId);
			if (!m_Data.invokeExternalEndCbOnPlayEnd)
			{
				InvokeExternalEndCb(succeed: false);
			}
		}
	}

	public void Stop(bool skipAnim)
	{
		StopFreedomDialogGroup(skipAnim);
	}

	private void StopFreedomDialogGroup(bool skipAnim)
	{
		if (m_isStopped)
		{
			return;
		}
		m_isStopped = true;
		ReportStoryWatch();
		StopUI(skipAnim);
		if (m_CurrentFreedomDialog != null)
		{
			ClassManager.Free(m_CurrentFreedomDialog);
			m_CurrentFreedomDialog = null;
		}
		try
		{
			if (m_Data.invokeExternalEndCbOnPlayEnd)
			{
				InvokeExternalEndCb(succeed: false);
			}
		}
		finally
		{
			m_PlayOrder.Clear();
			m_Data = default;
			m_PlayIndexDict.Clear();
			m_CurrentPlayId = 0;
			m_CurrentPlayIndex = 0;
			m_isPlayFinsih = false;
			m_endCallback = null;
		}
	}

	private void PlayNext()
	{
		if (m_FreedomDialogData.nextId == -1)
		{
			PlayFreedomDialog(++m_CurrentPlayIndex);
			return;
		}
		int num = m_PlayOrder.IndexOf(m_FreedomDialogData.nextId);
		if (num != -1)
		{
			PlayFreedomDialog(num);
		}
	}

	private void PlayFreedomDialog(int index)
	{
		m_CurrentPlayIndex = index;
		if (m_CurrentPlayIndex >= m_PlayOrder.Count)
		{
			m_isPlayFinsih = true;
			StopUI(skipAnim: false);
			m_endCallback?.Invoke(obj: true);
			if (m_Data.invokeExternalEndCbOnPlayEnd)
			{
				InvokeExternalEndCb(succeed: true);
			}
		}
		else
		{
			m_CurrentPlayId = m_PlayOrder.get_Item(m_CurrentPlayIndex);
			m_FreedomDialogData = m_Data.GetDataById(m_CurrentPlayId);
			m_CurrentFreedomDialog = ClassManager.Get<FreedomDialog>();
			m_CurrentFreedomDialog.Play(m_FreedomDialogData, FreedomDialogEnd);
		}
	}

	private void FreedomDialogEnd(bool isSuccess)
	{
		if (isSuccess)
		{
			ClassManager.Free(m_CurrentFreedomDialog);
			m_CurrentFreedomDialog = null;
			PlayNext();
		}
	}

	private bool TryGetFreedomDialogData(int groupId, out FreedomDialogGroupData freedomDialogGroupData)
	{
		freedomDialogGroupData = default;
		List<int> idListByStoryId = TDStoryConvenientTable.GetIdListByStoryId(groupId);
		if (idListByStoryId == null || idListByStoryId.Count == 0)
		{
			return false;
		}
		freedomDialogGroupData.groupId = groupId;
		freedomDialogGroupData.freedomDialogDataDict = new Dictionary<int, FreedomDialogData>();
		freedomDialogGroupData.invokeExternalEndCbOnPlayEnd = false;
		for (int i = 0; i < idListByStoryId.Count; i++)
		{
			TDStoryConvenient data = TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetData(idListByStoryId.get_Item(i));
			int result = -1;
			if (!string.IsNullOrEmpty(data.next_ID))
			{
				int.TryParse(data.next_ID, out result);
				if (result == 0)
				{
					result = -1;
				}
			}
			FreedomDialogData value = new FreedomDialogData
			{
				id = data.id,
				groupId = data.story_id,
				uiStyle = TDStoryConvenientTable.ConvertType(data.type),
				nextId = result,
				heroId = TDStoryConvenientTable.ParseHeroId(data.hero_id),
				heroEmotionId = TDStoryConvenientTable.ParseHeroEmotionId(data.hero_id),
				speakerName = data.speaker_Name.value,
				dialogContent = data.dialog_Detail.value,
				soundEventName = data.voiceEventId,
				voiceNpcType = (EVoiceNpcType)data.voiceNpcType,
				voiceNpcId = data.voiceNpcId
			};
			freedomDialogGroupData.freedomDialogDataDict.Add(value.id, value);
			m_PlayOrder.Add(value.id);
			if (data.type_callback == 1)
			{
				freedomDialogGroupData.invokeExternalEndCbOnPlayEnd = true;
			}
		}
		return true;
	}

	private void OpenUI()
	{
		FreedomDialogRuntimeHelper.OpenFreedomDialogWindow(m_Data.groupId, 2, OnLoadComplete);
		FreedomDialogRuntimeHelper.StorySetDragEnabled(enable: false);
	}

	private void StopUI(bool skipAnim)
	{
		FreedomDialogRuntimeHelper.StopFreedomDialogWindow(OnStopCallback, skipAnim);
		FreedomDialogRuntimeHelper.StorySetDragEnabled(enable: true);
	}

	private void InvokeExternalEndCb(bool succeed)
	{
		IExternalCallbackParam externalCbParam = m_ExternalCbParam;
		if (externalCbParam == null)
		{
			return;
		}
		m_ExternalCbParam = null;
		try
		{
			externalCbParam.OnPlayEnd(succeed, m_Data.groupId);
		}
		finally
		{
			ClassManager.Free(externalCbParam);
		}
	}

	private void OnLoadComplete(bool isOpen)
	{
		if (isOpen)
		{
			PlayFreedomDialog(0);
		}
	}

	private void OnStopCallback()
	{
	}

	private void ReportStoryWatch()
	{
		StoreManager.GetStore<StoryStore>()?.ReportStoryWatch(m_Data.groupId, 2, 0, !m_isPlayFinsih);
	}

	public void OnReset()
	{
		Stop(skipAnim: false);
	}

	public bool IsBattle()
	{
		return isBattle;
	}

	public bool IsBlockingUIStyle()
	{
		DialogUIStyle uiStyle = m_FreedomDialogData.uiStyle;
		if (uiStyle != DialogUIStyle.kNormal)
		{
			return uiStyle == DialogUIStyle.kBlackScreen;
		}
		return true;
	}
}
