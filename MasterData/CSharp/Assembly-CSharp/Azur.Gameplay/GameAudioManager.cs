using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay;

public class GameAudioManager : Singleton<GameAudioManager>
{
	private static MutexGroupController m_controller;

	private static HashSet<int> m_weakCount;

	private static HashSet<int> m_bossWeakCount;

	public static string curBgmEventName { get; private set; }

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<AudioConfig>("Config/Audio/audioConfig.asset", EAssetOperationModule.Audio);
		AudioConfig asset = assetOperation.GetAsset<AudioConfig>();
		m_controller = new MutexGroupController();
		m_controller.Initialize(asset);
		assetOperation.Dispose();
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public static bool IsErrorEvent(string eve)
	{
		if (!string.IsNullOrEmpty(eve))
		{
			return eve == "(none)";
		}
		return true;
	}

	public static void PlayBgm(string eventName, long fadeTime = 0L)
	{
		if (!IsErrorEvent(eventName))
		{
			AudioManager.PlayBackground(eventName, fadeTime);
			curBgmEventName = eventName;
		}
	}

	public static void StopBgm()
	{
		AudioManager.StopBackground();
	}

	public static void SetBgmVolume(long volume)
	{
	}

	public static long GetBgmLength(string eventName)
	{
		return 0L;
	}

	public static AudioSourceWrap PlaySound(string eventName, GameObject target = null, EventCallback endCallback = null, bool loadAsync = true, bool autoRelease = true)
	{
		if (IsErrorEvent(eventName))
		{
			return default;
		}
		return AudioManager.Play(eventName, target, endCallback, loadAsync, autoRelease);
	}

	public static AudioSourceWrap PlayVoiceSound(string eventName, GameObject target = null, bool loop = false, bool autoRelease = true)
	{
		return PlaySound(eventName, target, null, loadAsync: true, autoRelease);
	}

	public static void StopSound(AudioSourceWrap source)
	{
		AudioManager.FreeSource(source);
	}

	public static float GetSoundLength(string eventName)
	{
		if (IsErrorEvent(eventName))
		{
			return 0f;
		}
		return AudioManager.GetAudioLengthByPlayEventName(eventName);
	}

	public static void PlaySESound(string soundKey)
	{
		AudioManager.Play(soundKey);
	}

	public static bool SetPlayerState(string state, object token)
	{
		return m_controller.SetState("State_Interface_PlayerStatus", state, token);
	}

	public static AudioState GetPlayerState()
	{
		return m_controller.GetCurState("State_Interface_PlayerStatus");
	}

	public static bool RemovePlayerState(string state, object token)
	{
		return m_controller.RemoveState("State_Interface_PlayerStatus", state, token);
	}

	public static void SetWeakState(bool isWeak, int entityId, bool isBoss)
	{
		if (m_weakCount == null)
		{
			m_weakCount = new HashSet<int>();
		}
		if (m_bossWeakCount == null)
		{
			m_bossWeakCount = new HashSet<int>();
		}
		if (isWeak)
		{
			if (isBoss)
			{
				if (m_bossWeakCount.Add(entityId) && m_bossWeakCount.Count == 1)
				{
					SetWeakAudioState();
				}
			}
			else if (m_weakCount.Add(entityId) && m_weakCount.Count == 1 && m_bossWeakCount.Count < 1)
			{
				SetWeakAudioState();
			}
		}
		else if (isBoss)
		{
			if (m_bossWeakCount.Remove(entityId) && m_bossWeakCount.Count == 0)
			{
				SetWeakAudioState();
			}
		}
		else if (m_weakCount.Remove(entityId) && m_weakCount.Count == 0 && m_bossWeakCount.Count < 1)
		{
			SetWeakAudioState();
		}
	}

	private static void SetWeakAudioState()
	{
		string stateName = "None";
		if (m_bossWeakCount.Count > 0)
		{
			stateName = "BossBreak";
		}
		else if (m_weakCount.Count > 0)
		{
			stateName = "EliteBreak";
		}
		AudioManager.SetState("State_MonsterBreak", stateName);
	}

	public static void ResetWeakState()
	{
		m_weakCount?.Clear();
		m_weakCount = null;
		m_bossWeakCount?.Clear();
		m_bossWeakCount = null;
		AudioManager.SetState("State_MonsterBreak", "None");
	}

	public static long GetCategoryVolume(string categoryName)
	{
		return 0L;
	}

	public static void SetCategoryVolume(string categoryName, long volume)
	{
		AudioManager.SetRTPCValue(categoryName, volume, 0uL);
	}

	public static void PauseCategory(string categoryName, bool isPause)
	{
	}

	public static bool IsCategoryPaused(string categoryName)
	{
		return false;
	}

	public static void SetCategoryVolumeBgm(long volume)
	{
		SetCategoryVolume("RTPC_System_Volume_Music", volume);
	}

	public static void SetCategoryVolumeSound(long volume)
	{
		SetCategoryVolume("RTPC_System_Volume_SFX_Interface", volume);
		SetCategoryVolume("RTPC_System_Volume_SFX_World", volume);
	}

	public static void SetCategoryVolumeVoice(long volume)
	{
		SetCategoryVolume("RTPC_System_Volume_VO", volume);
	}
}
