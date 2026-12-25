using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class AudioPlayUtility
{
	public struct AudioState
	{
		public bool IsValid
		{
			get
			{
				if (!string.IsNullOrEmpty(Group))
				{
					return !string.IsNullOrEmpty(Name);
				}
				return false;
			}
		}

		public string Group { get; set; }

		public string Name { get; set; }
	}

	private static uint m_musicGameMusicPlayingID;

	private static readonly Stack<string> m_backgroundMusicStack = new Stack<string>();

	private static bool m_envMute;

	private static bool m_backgroundDialogMute;

	private static bool m_envLower;

	private static string WwiseBGMInitializeEvent => GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName;

	public static string WwiseBGMNoneEvent => GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEmptyEventName;

	private static IWwiseAudioManager WwiseAudioManager
	{
		get
		{
			if (!IsEmpty())
			{
				return AudioManager4Wwise.Instance;
			}
			return null;
		}
	}

	private static bool IsEmpty()
	{
		return GameManager.Instance == null || GameManager.Instance.AudioManager == null;
	}

	public static uint PlaySoundIndependently(string p1)
	{
		if (IsEmpty() || string.IsNullOrEmpty(p1))
		{
			return 0u;
		}
		return WwiseAudioManager.PlaySound(p1, (GameObject)null, 0, 0u, (Action)null);
	}

	public static uint PlayUISound(string p1, GameObject p2 = null)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		return WwiseAudioManager.PlayUISound(p1, p2);
	}

	public static uint PlaySpeechSound(string p1, Action p2 = null)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		return WwiseAudioManager.PlayVoice(p1, null, p2);
	}

	public static void PlayBackGroundMusic(string p1, bool p2 = true, bool p3 = true)
	{
		if (string.IsNullOrEmpty(p1) || IsEmpty() || p1 == GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName)
		{
			return;
		}
		if (p2 && m_backgroundMusicStack.Count > 0)
		{
			m_backgroundMusicStack.Pop();
		}
		if (p3)
		{
			if (m_backgroundMusicStack.Count > 0)
			{
				if (p1 != m_backgroundMusicStack.Peek())
				{
					m_backgroundMusicStack.Push(p1);
				}
			}
			else
			{
				m_backgroundMusicStack.Push(p1);
			}
		}
		WwiseAudioManager.PlayBackGroundMusic(p1);
		Debug.Log("Audio: PlayMusic: " + p1 + "; MusicStack: " + string.Join("; ", m_backgroundMusicStack.ToArray()));
	}

	public static void PlayUIMusic(string p1)
	{
		if (!(p1 == GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName))
		{
			m_backgroundMusicStack.Push(p1);
			PlayBackGroundMusic(p1, p2: false, p3: false);
		}
	}

	public static void ExitCurrentUIAndPlayLastMusic()
	{
		if (m_backgroundMusicStack.Count > 1)
		{
			m_backgroundMusicStack.Pop();
			string text = m_backgroundMusicStack.Peek();
			Debug.Log("Audio: ExitCurrentUIAndPlayLastMusic.");
			if (!string.IsNullOrEmpty(text))
			{
				PlayBackGroundMusic(text);
			}
		}
	}

	public static void PlayDialogMusic(string p1)
	{
		PlayBackGroundMusic(p1, p2: false, p3: false);
	}

	public static void ExitCurrentDialogAndPlayLastMusic()
	{
		if (m_backgroundMusicStack.Count > 0)
		{
			string text = m_backgroundMusicStack.Peek();
			if (!string.IsNullOrEmpty(text))
			{
				PlayBackGroundMusic(text);
			}
		}
	}

	public static void ClearMusicStack()
	{
		m_backgroundMusicStack.Clear();
	}

	public static void ExitCurrentUIAndUnmuteEnvSound()
	{
		if (m_envMute)
		{
			PlaySoundIndependently("ENV_UnmuteENV");
			m_envMute = false;
		}
	}

	public static void EnterCurrentUIAndMuteEnvSound()
	{
		PlaySoundIndependently("ENV_MuteENV");
		if (!m_envMute)
		{
			m_envMute = true;
		}
	}

	public static void EnterBackgroundDialogAndMuteEnvSound()
	{
		if (!m_backgroundDialogMute)
		{
			if (!m_envMute)
			{
				PlaySoundIndependently("ENV_MuteENV");
			}
			m_backgroundDialogMute = true;
		}
	}

	public static void ExitBackgroundDialogAndUnmuteEnvSound()
	{
		if (m_backgroundDialogMute)
		{
			m_backgroundDialogMute = false;
			if (!m_envMute)
			{
				PlaySoundIndependently("ENV_UnmuteENV");
			}
		}
	}

	public static void ExitCurrentUIAndResetEnvSound()
	{
		if (m_envLower)
		{
			PlaySoundIndependently("ENV_ResetENV");
			m_envLower = false;
		}
	}

	public static void EnterCurrentUIAndLowerEnvSound()
	{
		if (!m_envLower)
		{
			PlaySoundIndependently("ENV_LowerENV");
			m_envLower = true;
		}
	}

	public static void Play3DSound(string p1, GameObject p2, List<AudioState> p3 = null)
	{
		if (IsEmpty())
		{
			return;
		}
		if (p2 == null)
		{
			PlaySoundIndependently(p1);
			return;
		}
		WwiseAudioHelper orAddComponent = p2.GetOrAddComponent<WwiseAudioHelper>();
		if (p3 != null)
		{
			foreach (AudioState item in p3)
			{
				if (item.IsValid)
				{
					orAddComponent.SetSwitch(item.Group, item.Name);
				}
			}
		}
		orAddComponent.PlaySoundEvent(p1);
	}

	public static void StopAudio(BlackJack.BJFramework.Runtime.AudioType p1, string p2 = "")
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.StopAudio(p1, p2);
		}
	}

	public static void Stop3DSound(string p1 = "", GameObject p2 = null, int p3 = 0)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.StopSound(p1, p2, p3);
		}
	}

	public static uint PlayMusicGameMusic(string p1, AkCallbackManager.EventCallback p2)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		if (m_musicGameMusicPlayingID != 0)
		{
			WwiseAudioManager.StopPlayingID(m_musicGameMusicPlayingID);
		}
		AkCallbackManager.EventCallback p3 = (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo akCallbackInfo) =>
		{
			switch (akCallbackType)
			{
			case AkCallbackType.AK_Marker:
				if (akCallbackInfo is AkMarkerCallbackInfo in_info && p2 != null)
				{
					p2(in_cookie, AkCallbackType.AK_Marker, in_info);
				}
				break;
			case AkCallbackType.AK_EndOfEvent:
				if (akCallbackInfo is AkEventCallbackInfo akEventCallbackInfo && akEventCallbackInfo.playingID == m_musicGameMusicPlayingID)
				{
					m_musicGameMusicPlayingID = 0u;
				}
				break;
			}
		};
		PlayBackGroundMusic(WwiseBGMNoneEvent);
		m_musicGameMusicPlayingID = WwiseAudioManager.PlaySound(p1, null, 0, 5u, p3);
		return m_musicGameMusicPlayingID;
	}

	public static void PauseMusicGameMusic()
	{
		if (!IsEmpty() && m_musicGameMusicPlayingID != 0)
		{
			ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Pause, m_musicGameMusicPlayingID);
		}
	}

	public static void ResumeMusicGameMusic()
	{
		if (!IsEmpty() && m_musicGameMusicPlayingID != 0)
		{
			ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Resume, m_musicGameMusicPlayingID);
		}
	}

	public static void StopMusicGameMusic()
	{
		if (!IsEmpty() && m_musicGameMusicPlayingID != 0)
		{
			WwiseAudioManager.StopPlayingID(m_musicGameMusicPlayingID);
		}
	}

	public static void SetMuteState(bool p1, bool p2, bool p3, bool p4)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.SetMuteState(p1, p2, p3, p4);
		}
	}

	public static void SetVolume(BlackJack.BJFramework.Runtime.AudioType p1, float p2)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.SetVolume(p1, p2);
		}
	}

	public static void SetRTPC(string p1, float p2, GameObject p3 = null)
	{
		if (AudioManager4Wwise.Instance != null)
		{
			AudioManager4Wwise.Instance.SetSoundParameter(p1, p2, p3);
		}
	}

	public static bool ExecuteActionOnPlayingID(AkActionOnEventType p1, uint p2, int p3 = 0)
	{
		if (IsEmpty())
		{
			return false;
		}
		WwiseAudioManager.ExecuteActionOnPlayingID(p1, p2, p3);
		return true;
	}

	public static void Set3DListener(Vector3 p1, Quaternion p2)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.UpdateAudioListenerLocation(p1, p2);
		}
	}

	public static float GetEventLength(string p1)
	{
		if (IsEmpty())
		{
			return 0f;
		}
		return WwiseAudioManager.GetEventLength(p1);
	}

	public static AudioState GetAudioState4ActorSign(ActorSign p1)
	{
		AudioState result = default;
		switch (p1)
		{
		case ActorSign.ActorSign_Fire:
			result.Group = "attribute";
			result.Name = "fire";
			break;
		case ActorSign.ActorSign_Ice:
			result.Group = "attribute";
			result.Name = "ice";
			break;
		case ActorSign.ActorSign_Electricity:
			result.Group = "attribute";
			result.Name = "elec";
			break;
		case ActorSign.ActorSign_Shadow:
			result.Group = "attribute";
			result.Name = "dark";
			break;
		case ActorSign.ActorSign_Light:
			result.Group = "attribute";
			result.Name = "bright";
			break;
		case ActorSign.ActorSign_Dusk:
			result.Group = "attribute";
			result.Name = "dusk";
			break;
		case ActorSign.ActorSign_None:
			result.Group = "attribute";
			result.Name = "fire";
			break;
		}
		return result;
	}

	public static AudioState GetAudioState4ActorBody(CharBodyType p1)
	{
		AudioState result = default;
		switch (p1)
		{
		case CharBodyType.CharBodyType_Light:
			result.Group = "strength";
			result.Name = "lit";
			break;
		case CharBodyType.CharBodyType_Medium:
			result.Group = "strength";
			result.Name = "med";
			break;
		case CharBodyType.CharBodyType_Heavy:
			result.Group = "strength";
			result.Name = "hvy";
			break;
		default:
			result.Name = string.Empty;
			result.Group = string.Empty;
			break;
		}
		return result;
	}

	public static AudioState GetAudioState4ActorFoot(CharFootType p1)
	{
		AudioState result = default;
		switch (p1)
		{
		case CharFootType.CharFootType_Fabric:
			result.Group = "shoes";
			result.Name = "fabric";
			break;
		case CharFootType.CharFootType_Boots:
			result.Group = "shoes";
			result.Name = "boots";
			break;
		default:
			result.Name = string.Empty;
			result.Group = string.Empty;
			break;
		}
		result.Group = "shoes";
		result.Name = "creature";
		return result;
	}

	public static AudioState GetAudioState4ActorAction(int p1)
	{
		AudioState result = default;
		switch (p1)
		{
		case 1:
			result.Group = "action";
			result.Name = "walk";
			break;
		case 2:
			result.Group = "action";
			result.Name = "run";
			break;
		case 3:
			result.Group = "action";
			result.Name = "jump";
			break;
		case 4:
			result.Group = "action";
			result.Name = "land";
			break;
		case 5:
			result.Group = "action";
			result.Name = "stomp";
			break;
		default:
			result.Group = "action";
			result.Name = "run";
			break;
		}
		return result;
	}

	public static AudioState GetAudioState4GridType(GridType p1)
	{
		AudioState result = default;
		if (p1 == GridType.GridType_Grass)
		{
			result.Name = "grass";
			result.Group = "texture";
		}
		else
		{
			result.Name = "dirt";
			result.Group = "texture";
		}
		return result;
	}

	public static AudioState GetAudioState4ActorSignRelation(int p1)
	{
		AudioState result = new AudioState
		{
			Group = "atk_status",
			Name = "draw"
		};
		if (p1 > 0)
		{
			result.Name = "suppress";
		}
		else if (p1 < 0)
		{
			result.Name = "block";
		}
		return result;
	}

	public static AudioState GetAudioState4ActorAttackAngle(AttackAngleType p1)
	{
		AudioState result = new AudioState
		{
			Group = "atk_angle"
		};
		switch (p1)
		{
		case AttackAngleType.AttackAngleType_Slash:
			result.Name = "slash";
			break;
		case AttackAngleType.AttackAngleType_Stab:
			result.Name = "stab";
			break;
		}
		return result;
	}

	public static AudioState GetAudioState4ActorAttackStrength(AttackStrengthType p1)
	{
		AudioState result = new AudioState
		{
			Group = "strength"
		};
		switch (p1)
		{
		case AttackStrengthType.AttackStrengthType_Lit:
			result.Name = "lit";
			break;
		case AttackStrengthType.AttackStrengthType_Med:
			result.Name = "med";
			break;
		case AttackStrengthType.AttackStrengthType_Hvy:
			result.Name = "hvy";
			break;
		}
		return result;
	}

	public static AudioState GetAudioState4ActorWeapon(WeaponType p1)
	{
		string text = p1.ToString().ToLower();
		return new AudioState
		{
			Group = "type_weapon",
			Name = text.Substring(text.IndexOf('_') + 1)
		};
	}
}
