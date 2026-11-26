using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontagePlayer : MonoBehaviour, IItemPlayer, IItemCtrl, IItemUpdate
{
	public List<MontageSubPlayer> subPlayers = new List<MontageSubPlayer>();

	[SerializeField]
	private EMontageAnimationUpdateMode m_updateMode;

	[SerializeField]
	private float m_speed = 1f;

	private List<MontageSubPlayer> m_playingSubPlayers = new List<MontageSubPlayer>();

	private Dictionary<string, MontageSubPlayer> m_name2SubPlayers = new Dictionary<string, MontageSubPlayer>();

	private Dictionary<(UnityEngine.Object, Type), MontageMixer> m_binding2Mixer = new Dictionary<(UnityEngine.Object, Type), MontageMixer>();

	private List<MontageMixer> m_mixerList = new List<MontageMixer>();

	private bool m_forceTickDirty;

	public List<MontageSubPlayer> PlayingSubPlayers => m_playingSubPlayers;

	public bool CanAutoUpdate { get; set; } = true;

	public float Speed => m_speed;

	public void Init()
	{
		m_playingSubPlayers.Clear();
		foreach (MontageSubPlayer subPlayer in subPlayers)
		{
			m_name2SubPlayers.set_Item(subPlayer.playerName, subPlayer);
			subPlayer.Init(this);
			if (subPlayer.defaultPlay)
			{
				subPlayer.Start();
				m_playingSubPlayers.Add(subPlayer);
			}
		}
	}

	public void Reset()
	{
		foreach (MontageSubPlayer subPlayer in subPlayers)
		{
			subPlayer.Recycle();
		}
		m_playingSubPlayers.Clear();
	}

	public void Tick(float deltaTime)
	{
		bool forceTickDirty = m_forceTickDirty;
		m_forceTickDirty = false;
		Tick(deltaTime, forceTickDirty);
	}

	public bool CheckDirty()
	{
		if (m_forceTickDirty)
		{
			return true;
		}
		if (m_playingSubPlayers.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < m_playingSubPlayers.Count; i++)
		{
			if (m_playingSubPlayers.get_Item(i).State == EMontagePlayerState.Playing)
			{
				return true;
			}
		}
		return false;
	}

	public void Tick(float deltaTime, bool forceTick)
	{
		if (m_playingSubPlayers.Count == 0 && !forceTick)
		{
			return;
		}
		if (!forceTick)
		{
			bool flag = true;
			for (int i = 0; i < m_playingSubPlayers.Count; i++)
			{
				if (m_playingSubPlayers.get_Item(i).State == EMontagePlayerState.Playing)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		CleanAllMixer();
		for (int j = 0; j < m_playingSubPlayers.Count; j++)
		{
			m_playingSubPlayers.get_Item(j).Update(deltaTime);
		}
		for (int k = 0; k < m_playingSubPlayers.Count; k++)
		{
			m_playingSubPlayers.get_Item(k).UpdateContext.ExecuteEnter();
		}
		for (int l = 0; l < m_playingSubPlayers.Count; l++)
		{
			m_playingSubPlayers.get_Item(l).UpdateContext.ExecuteUpdate();
		}
		for (int m = 0; m < m_mixerList.Count; m++)
		{
			MontageMixer montageMixer = m_mixerList.get_Item(m);
			if (montageMixer is MontageAnimationMixer montageAnimationMixer)
			{
				montageAnimationMixer.SetSpeed(m_speed);
				montageAnimationMixer.SetUpdateMode(m_updateMode);
			}
			montageMixer.ProcessFrame();
		}
		for (int n = 0; n < m_playingSubPlayers.Count; n++)
		{
			m_playingSubPlayers.get_Item(n).UpdateContext.ExecuteLateUpdate();
		}
		for (int num = 0; num < m_playingSubPlayers.Count; num++)
		{
			m_playingSubPlayers.get_Item(num).UpdateContext.ExecuteLeave();
		}
		for (int num2 = m_playingSubPlayers.Count - 1; num2 >= 0; num2--)
		{
			if (m_playingSubPlayers.get_Item(num2).State == EMontagePlayerState.Stop)
			{
				m_playingSubPlayers.RemoveAt(num2);
			}
		}
	}

	public void Resume()
	{
		for (int i = 0; i < m_playingSubPlayers.Count; i++)
		{
			m_playingSubPlayers.get_Item(i).Resume();
		}
		Tick(0f, forceTick: true);
	}

	public void Pause()
	{
		for (int i = 0; i < m_playingSubPlayers.Count; i++)
		{
			m_playingSubPlayers.get_Item(i).Pause();
		}
		Tick(0f, forceTick: true);
	}

	public void Play(string playerName)
	{
		MontageSubPlayer subPlayer = GetSubPlayer(playerName);
		Play(subPlayer);
	}

	public void Play(string playerName, bool stopAll)
	{
		MontageSubPlayer subPlayer = GetSubPlayer(playerName);
		Play(subPlayer, stopAll);
	}

	public void Play(MontageSubPlayer subPlayer, bool stopAll = false)
	{
		if (stopAll)
		{
			StopAll();
		}
		m_forceTickDirty = true;
		if (subPlayer != null)
		{
			subPlayer.Start();
			if (!m_playingSubPlayers.Contains(subPlayer))
			{
				m_playingSubPlayers.Add(subPlayer);
			}
		}
	}

	public void Stop(string stateName)
	{
		GetSubPlayer(stateName)?.Stop();
	}

	public void StopAll()
	{
		foreach (MontageSubPlayer playingSubPlayer in m_playingSubPlayers)
		{
			playingSubPlayer.Stop();
		}
		m_playingSubPlayers.Clear();
	}

	public bool HasState(string stateName)
	{
		return m_name2SubPlayers.ContainsKey(stateName);
	}

	public string GetCurrentState()
	{
		if (m_playingSubPlayers.Count > 0)
		{
			return m_playingSubPlayers.get_Item(0).playerName;
		}
		return null;
	}

	public void SetSpeed(float speed)
	{
		m_speed = speed;
		for (int i = 0; i < subPlayers.Count; i++)
		{
			subPlayers.get_Item(i).SetSpeed(speed);
		}
	}

	public void SetTimeByRatio(string playerName, float ratio)
	{
		MontageSubPlayer subPlayer = GetSubPlayer(playerName);
		if (subPlayer != null)
		{
			subPlayer.SetTimeByRatio(ratio);
			Tick(0f);
		}
	}

	public void RegisterItemPlayerEvent(string playerName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callBack)
	{
		GetSubPlayer(playerName)?.RegisterItemPlayerEvent(eventType, callBack);
	}

	public void UnRegisterItemPlayerEvent(string playerName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callBack)
	{
		GetSubPlayer(playerName)?.UnRegisterItemPlayerEvent(eventType, callBack);
	}

	public void ClearItemPlayerEvent(string playerName)
	{
		GetSubPlayer(playerName)?.ClearItemPlayerEvent(playerName);
	}

	public MontageSubPlayer GetSubPlayer(string playerName)
	{
		if (string.IsNullOrEmpty(playerName))
		{
			if (m_playingSubPlayers.Count <= 0)
			{
				return null;
			}
			return m_playingSubPlayers.get_Item(0);
		}
		if (m_name2SubPlayers.TryGetValue(playerName, out var value))
		{
			return value;
		}
		return null;
	}

	public MontageMixer GenMixer(MontageTrack track)
	{
		if (!track.Binding)
		{
			return null;
		}
		(UnityEngine.Object, Type) key = (track.Binding, track.GetType());
		if (!m_binding2Mixer.TryGetValue(key, out var value))
		{
			value = MontageManager.Instance.GetMixer(track.GetType());
			if (value != null)
			{
				value.SetBinding(track.Binding);
				m_binding2Mixer.set_Item(key, value);
				m_mixerList.Add(value);
			}
			else
			{
				m_binding2Mixer.set_Item(key, (MontageMixer)null);
			}
		}
		return value;
	}

	public void CleanAllMixer()
	{
		for (int i = 0; i < m_mixerList.Count; i++)
		{
			m_mixerList.get_Item(i).ClearTrackList();
		}
	}

	public void SetForceTickDirty()
	{
		m_forceTickDirty = true;
	}

	public string GetPlayerName()
	{
		return "Montage";
	}

	public IEnumerable<string> GetAllStateName()
	{
		for (int i = 0; i < subPlayers.Count; i++)
		{
			yield return subPlayers.get_Item(i).playerName;
		}
	}
}
