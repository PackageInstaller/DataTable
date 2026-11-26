using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Story;

public class BranchFragment : StoryFragment
{
	public DialogUIStyle DialogUIStyle;

	public float delayShowTime;

	public List<DialogData> listDialogData = new List<DialogData>();

	private DialogData m_CurrentPlayDialog;

	private bool m_CurrentDialogNoOption;

	private int m_CurrentIdx = -1;

	private Dictionary<int, HashSet<int>> m_SelectedOptionsByDialogId = new Dictionary<int, HashSet<int>>();

	private bool m_WaitingOpenBranch;

	private bool m_TextDone;

	private bool m_VoiceDone;

	private double m_VoiceClipStart;

	private double m_VoiceClipDuration;

	public override string FragmentTypeName => "选项";

	public override StoryFragmentType FragmentType => StoryFragmentType.kBranch;

	public int selectIndex { get; private set; }

	public int selectFragId { get; private set; }

	public override void Play()
	{
		base.Play();
		if (!IsPlayAborted)
		{
			NextDialogAction();
			if (m_CurrentPlayDialog == null)
			{
				StoryManager.StoryOnSkipChanged(IsCanSkip());
			}
		}
	}

	public override void Stop()
	{
		base.Stop();
		StoryManager.StoryCloseBranchWindow();
	}

	public override void OnStop()
	{
		base.OnStop();
		m_CurrentIdx = -1;
		ResetPendingBranchState();
	}

	public override void PlayNextDialog()
	{
		if (m_WaitingOpenBranch)
		{
			TryOpenBranch(force: true);
		}
		else if (IsCanSkip())
		{
			NextDialogAction();
		}
	}

	private void NextDialogAction()
	{
		if (!IsAutoSkipNext() && m_CurrentIdx == -1 && m_PlayTime < delayShowTime && m_fragmentState != FragmentState.kTimeLineEnd)
		{
			return;
		}
		m_CurrentIdx++;
		if (m_CurrentIdx >= listDialogData.Count)
		{
			if (m_CurrentDialogNoOption)
			{
				AzurWorld.StoryMgr.Section.Skip();
			}
		}
		else
		{
			m_CurrentPlayDialog = listDialogData.get_Item(m_CurrentIdx);
			UpdateUIInfo();
		}
	}

	public void UpdateUIInfo()
	{
		ResetPendingBranchState();
		int dialogID = m_CurrentPlayDialog.DialogID;
		TDStoryText data = TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetData(dialogID);
		if (data == null)
		{
			MJLog.LogError("StoryText表里找不到对应的文本，文本id：{0}", dialogID, ELogModule.Story);
			return;
		}
		m_SelectedOptionsByDialogId.TryGetValue(dialogID, out var value);
		List<StoryBranchOption> storyBranchOptions = StoryRuntimeHelper.GetStoryBranchOptions(data, m_CurrentPlayDialog.OptionNextIDList, m_CurrentPlayDialog.Options, value);
		DialogUpdateExtParams extParams = BuildDialogExtParams(DialogUIStyle);
		if (storyBranchOptions.Count == 0)
		{
			m_CurrentDialogNoOption = true;
			StoryManager.StoryDialogWindowUpdateInfo(GetSpeaker(data), GetContent(data), IsCanSkip(), DialogUIStyle, 0, null, extParams);
			AzurWorld.StoryMgr.CollectPlayedDialog(dialogID, GetSpeaker(data), GetContent(data), GetVoiceEventId(data), isBranch: true);
			return;
		}
		m_CurrentDialogNoOption = false;
		m_WaitingOpenBranch = true;
		m_TextDone = false;
		RefreshCurrentVoiceClip(data);
		m_VoiceDone = m_VoiceClipDuration <= 0.0;
		StoryManager.StoryDialogWindowUpdateInfo(GetSpeaker(data), GetContent(data), IsCanSkip(), DialogUIStyle, 0, OnWriterEnd, extParams);
		AzurWorld.StoryMgr.CollectPlayedDialog(dialogID, GetSpeaker(data), GetContent(data), GetVoiceEventId(data));
	}

	public override void OnUpdate(float delta)
	{
		base.OnUpdate(delta);
		CheckPendingVoiceEnd();
		if (!IsAutoSkipNext() && m_CurrentIdx == -1)
		{
			if ((m_PlayTime >= delayShowTime && m_fragmentState != FragmentState.kDone) || m_fragmentState == FragmentState.kTimeLineEnd)
			{
				NextDialogAction();
			}
		}
		else
		{
			if (m_fragmentState != FragmentState.kPlaying || IsCanSkip() || m_CurrentIdx == listDialogData.Count - 1)
			{
				return;
			}
			if (m_CurrentPlayDialog != null && m_PlayTime >= m_CurrentPlayDialog.EndTime)
			{
				m_CurrentPlayDialog = null;
				m_CurrentDialogNoOption = false;
			}
			using List<DialogData>.Enumerator enumerator = listDialogData.GetEnumerator();
			if (enumerator.MoveNext())
			{
				DialogData current = enumerator.Current;
				if (m_CurrentPlayDialog != current)
				{
					m_CurrentPlayDialog = current;
					m_CurrentIdx++;
					UpdateUIInfo();
				}
			}
		}
	}

	public void SetRuntimeEndNumWithDialogOption(int optionIndex, int nextFragId)
	{
		selectIndex = optionIndex;
		selectFragId = nextFragId;
		if (optionIndex < 0)
		{
			return;
		}
		List<int> list = m_CurrentPlayDialog?.endingNums;
		if (list != null && optionIndex < list.Count)
		{
			int num = list.get_Item(optionIndex);
			if (num > 0)
			{
				optionalEndNum = num;
			}
		}
	}

	public void RecordSelectedOption(int dialogID, int optionIndex)
	{
		if (!m_SelectedOptionsByDialogId.TryGetValue(dialogID, out var value))
		{
			value = new HashSet<int>();
			m_SelectedOptionsByDialogId.set_Item(dialogID, value);
		}
		value.Add(optionIndex);
	}

	private void OnWriterEnd()
	{
		if (m_WaitingOpenBranch)
		{
			m_TextDone = true;
			TryOpenBranch();
		}
	}

	private void CheckPendingVoiceEnd()
	{
		if (m_WaitingOpenBranch && !m_VoiceDone && !(m_VoiceClipDuration <= 0.0) && IsTimelinePassed(m_VoiceClipStart + m_VoiceClipDuration))
		{
			m_VoiceDone = true;
			TryOpenBranch();
		}
	}

	private void RefreshCurrentVoiceClip(TDStoryText textData)
	{
		m_VoiceClipStart = 0.0;
		m_VoiceClipDuration = 0.0;
		string voiceEventId = GetVoiceEventId(textData);
		if (!string.IsNullOrEmpty(voiceEventId))
		{
			string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(AzurWorld.StoryMgr.IsMale, voiceEventId);
			(m_VoiceClipStart, m_VoiceClipDuration) = StoryRuntimeHelper.FindVoiceClipTime(director, voiceEventIdBySex);
		}
	}

	private void TryOpenBranch(bool force = false)
	{
		if (!m_WaitingOpenBranch || (!force && !IsReadyToOpenBranch()))
		{
			return;
		}
		m_WaitingOpenBranch = false;
		if (m_CurrentPlayDialog != null)
		{
			int dialogID = m_CurrentPlayDialog.DialogID;
			TDStoryText data = TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetData(dialogID);
			if (!(data == null))
			{
				m_SelectedOptionsByDialogId.TryGetValue(dialogID, out var value);
				List<StoryBranchOption> storyBranchOptions = StoryRuntimeHelper.GetStoryBranchOptions(data, m_CurrentPlayDialog.OptionNextIDList, m_CurrentPlayDialog.Options, value);
				StoryManager.StoryOpenBranchWindow(GetSpeaker(data), GetContent(data), IsCanSkip(), DialogUIStyle, 0, dialogID, storyBranchOptions);
			}
		}
	}

	private bool IsReadyToOpenBranch()
	{
		if (m_VoiceClipDuration > 0.0)
		{
			return m_VoiceDone;
		}
		return m_TextDone;
	}

	private void ResetPendingBranchState()
	{
		m_WaitingOpenBranch = false;
		m_TextDone = false;
		m_VoiceDone = false;
		m_VoiceClipStart = 0.0;
		m_VoiceClipDuration = 0.0;
	}
}
