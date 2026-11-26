using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAudioBehavior : WorldItemBehaviorBase
{
	private AudioSourceWrap m_Wrap;

	private WorldItemAudioState m_RunningState;

	private Dictionary<string, WorldItemAudioState> m_StateDict = new Dictionary<string, WorldItemAudioState>();

	public List<WorldItemAudioState> m_States = new List<WorldItemAudioState>();

	public override void Init()
	{
		base.Init();
		foreach (WorldItemAudioState state in m_States)
		{
			m_StateDict.set_Item(state.stateName, state);
		}
	}

	public override void Reset()
	{
		Stop();
		base.Reset();
		m_StateDict.Clear();
	}

	public override void Play(string stateName)
	{
		base.Play(stateName);
		WorldItemAudioState state = GetState(stateName);
		if (state == null || m_RunningState == state)
		{
			return;
		}
		m_RunningState = state;
		Stop();
		if (!string.IsNullOrEmpty(state.audioEventName))
		{
			if (!m_Wrap.IsValid())
			{
				m_Wrap = AudioManager.CreateSource(state.audioEventName);
				m_Wrap.SetAutoRelease(isAutoRelease: false);
				m_Wrap.SetAudioGameObject(gameObject);
				m_Wrap.SetPositionTransform(gameObject.transform);
			}
			m_Wrap.Play();
		}
	}

	public override IEnumerable<string> GetAllStateName()
	{
		for (int i = 0; i < m_States.Count; i++)
		{
			yield return m_States.get_Item(i).stateName;
		}
	}

	private WorldItemAudioState GetState(string stateName)
	{
		if (!m_StateDict.TryGetValue(stateName, out var value))
		{
			return null;
		}
		return value;
	}

	private void Stop()
	{
		if (m_Wrap.IsValid())
		{
			AudioManager.FreeSource(m_Wrap);
		}
	}
}
