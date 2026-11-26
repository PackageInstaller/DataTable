using Azur.Gameplay;
using Lens.Framework;

namespace Lens.Gameplay.Story;

public class StoryAudioState : IClass
{
	private string m_InitAudioState;

	private string m_CurAudioState;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(StorySection section)
	{
		string text = "Timeline_Normal";
		if (section.AudioMode == EStoryAudioMode.Battle)
		{
			text = "Timeline_Battle";
		}
		else if (section.AudioMode == EStoryAudioMode.Default && (section.StoryType == StoryType.TimelineStory || section.IsMuteBgAudio))
		{
			text = "Timeline_A";
		}
		m_InitAudioState = text;
		SwitchAudioState(text);
	}

	private void SwitchAudioState(string state)
	{
		if (!(m_CurAudioState == state))
		{
			if (!string.IsNullOrEmpty(m_CurAudioState))
			{
				GameAudioManager.RemovePlayerState(m_CurAudioState, this);
			}
			GameAudioManager.SetPlayerState(state, this);
			m_CurAudioState = state;
		}
	}

	public void SetMuteBg(bool muteBg)
	{
		string state = (muteBg ? "Timeline_A" : m_InitAudioState);
		SwitchAudioState(state);
	}

	public void Dispose()
	{
		if (!string.IsNullOrEmpty(m_CurAudioState))
		{
			GameAudioManager.RemovePlayerState(m_CurAudioState, this);
			m_CurAudioState = null;
		}
	}

	public void OnReset()
	{
		Dispose();
	}
}
