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

	public static uint PlaySoundIndependently(string _1)
	{
		if (IsEmpty() || string.IsNullOrEmpty(_1))
		{
			return 0u;
		}
		return WwiseAudioManager.PlaySound(_1, (GameObject)null, 0, 0u, (Action)null);
	}

	public static uint PlayUISound(string _1, GameObject _1 = null)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		return WwiseAudioManager.PlayUISound(_1, _1);
	}

	public static uint PlaySpeechSound(string _1, Action _1 = null)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		return WwiseAudioManager.PlayVoice(_1, null, _1);
	}

	public static void PlayBackGroundMusic(string _1, bool _1 = true, bool _1 = true)
	{
		if (string.IsNullOrEmpty(_1) || IsEmpty() || _1 == GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName)
		{
			return;
		}
		if (_1 && m_backgroundMusicStack.Count > 0)
		{
			m_backgroundMusicStack.Pop();
		}
		if (_1)
		{
			if (m_backgroundMusicStack.Count > 0)
			{
				if (_1 != m_backgroundMusicStack.Peek())
				{
					m_backgroundMusicStack.Push(_1);
				}
			}
			else
			{
				m_backgroundMusicStack.Push(_1);
			}
		}
		WwiseAudioManager.PlayBackGroundMusic(_1);
		Debug.Log("Audio: PlayMusic: " + _1 + "; MusicStack: " + string.Join("; ", m_backgroundMusicStack.ToArray()));
	}

	public static void PlayUIMusic(string _1)
	{
		if (!(_1 == GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName))
		{
			m_backgroundMusicStack.Push(_1);
			PlayBackGroundMusic(_1, false, false);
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

	public static void PlayDialogMusic(string _1)
	{
		PlayBackGroundMusic(_1, false, false);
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

	public static void Play3DSound(string _1, GameObject _1, List<AudioState> _1 = null)
	{
		if (IsEmpty())
		{
			return;
		}
		if (_1 == null)
		{
			PlaySoundIndependently(_1);
			return;
		}
		WwiseAudioHelper orAddComponent = _1.GetOrAddComponent<WwiseAudioHelper>();
		if (_1 != null)
		{
			foreach (AudioState item in _1)
			{
				if (item.IsValid)
				{
					orAddComponent.SetSwitch(item.Group, item.Name);
				}
			}
		}
		orAddComponent.PlaySoundEvent(_1);
	}

	public static void StopAudio(BlackJack.BJFramework.Runtime.AudioType _1, string _1 = "")
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.StopAudio(_1, _1);
		}
	}

	public static void Stop3DSound(string _1 = "", GameObject _1 = null, int _1 = 0)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.StopSound(_1, _1, _1);
		}
	}

	public static uint PlayMusicGameMusic(string _1, AkCallbackManager.EventCallback _1)
	{
		if (IsEmpty())
		{
			return 0u;
		}
		if (m_musicGameMusicPlayingID != 0)
		{
			WwiseAudioManager.StopPlayingID(m_musicGameMusicPlayingID);
		}
		AkCallbackManager.EventCallback eventCallback = (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo akCallbackInfo) =>
		{
			switch (akCallbackType)
			{
			case AkCallbackType.AK_Marker:
				if (akCallbackInfo is AkMarkerCallbackInfo in_info && _1 != null)
				{
					_1(in_cookie, AkCallbackType.AK_Marker, in_info);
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
		m_musicGameMusicPlayingID = WwiseAudioManager.PlaySound(_1, null, 0, 5u, eventCallback);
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

	public static void SetMuteState(bool _1, bool _1, bool _1, bool _1)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.SetMuteState(_1, _1, _1, _1);
		}
	}

	public static void SetVolume(BlackJack.BJFramework.Runtime.AudioType _1, float _1)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.SetVolume(_1, _1);
		}
	}

	public static void SetRTPC(string _1, float _1, GameObject _1 = null)
	{
		if (AudioManager4Wwise.Instance != null)
		{
			AudioManager4Wwise.Instance.SetSoundParameter(_1, _1, _1);
		}
	}

	public static bool ExecuteActionOnPlayingID(AkActionOnEventType _1, uint _1, int _1 = 0)
	{
		if (IsEmpty())
		{
			return false;
		}
		WwiseAudioManager.ExecuteActionOnPlayingID(_1, _1, _1);
		return true;
	}

	public static void Set3DListener(Vector3 _1, Quaternion _1)
	{
		if (!IsEmpty())
		{
			WwiseAudioManager.UpdateAudioListenerLocation(_1, _1);
		}
	}

	public static float GetEventLength(string _1)
	{
		if (IsEmpty())
		{
			return 0f;
		}
		return WwiseAudioManager.GetEventLength(_1);
	}

	public static AudioState GetAudioState4ActorSign(ActorSign _1)
	{
		AudioState result = default;
		switch (_1)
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

	public static AudioState GetAudioState4ActorBody(CharBodyType _1)
	{
		AudioState result = default;
		switch (_1)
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

	public static AudioState GetAudioState4ActorFoot(CharFootType _1)
	{
		AudioState result = default;
		switch (_1)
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

	public static AudioState GetAudioState4ActorAction(int _1)
	{
		AudioState result = default;
		switch (_1)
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

	public static AudioState GetAudioState4GridType(GridType _1)
	{
		AudioState result = default;
		if (_1 == GridType.GridType_Grass)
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

	public static AudioState GetAudioState4ActorSignRelation(int _1)
	{
		AudioState result = new AudioState
		{
			Group = "atk_status",
			Name = "draw"
		};
		if (_1 > 0)
		{
			result.Name = "suppress";
		}
		else if (_1 < 0)
		{
			result.Name = "block";
		}
		return result;
	}

	public static AudioState GetAudioState4ActorAttackAngle(AttackAngleType _1)
	{
		AudioState result = new AudioState
		{
			Group = "atk_angle"
		};
		switch (_1)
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

	public static AudioState GetAudioState4ActorAttackStrength(AttackStrengthType _1)
	{
		AudioState result = new AudioState
		{
			Group = "strength"
		};
		switch (_1)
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

	public static AudioState GetAudioState4ActorWeapon(WeaponType _1)
	{
		string text = _1.ToString().ToLower();
		return new AudioState
		{
			Group = "type_weapon",
			Name = text.Substring(text.IndexOf('_') + 1)
		};
	}
}
