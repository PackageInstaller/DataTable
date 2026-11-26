using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.MainCity;

namespace Lens.Gameplay.UI;

internal static class MainMenuBgPreviewAudio
{
	internal static class EscStoryPreviewMusic
	{
		internal const string PlayMusic = "Play_Music_System_ESC_Story";

		internal const string StopMusic = "Stop_Music_System_ESC_Story";

		internal static bool IsPlaying { get; private set; }

		internal static void EnsurePlaying()
		{
			if (!IsPlaying && !GameAudioManager.IsErrorEvent("Play_Music_System_ESC_Story"))
			{
				GameAudioManager.PlaySound("Play_Music_System_ESC_Story");
				IsPlaying = true;
			}
		}

		internal static void Stop()
		{
			if (IsPlaying)
			{
				IsPlaying = false;
				if (!GameAudioManager.IsErrorEvent("Stop_Music_System_ESC_Story"))
				{
					GameAudioManager.PlaySound("Stop_Music_System_ESC_Story");
				}
			}
		}
	}

	internal static class SoulEssenceBgm
	{
		private const string PlayMusic = "Play_Music_SoulEssence_CommonR_LP_ESC";

		internal static bool IsPlaying { get; private set; }

		internal static void EnsurePlaying()
		{
			if (!IsPlaying && !GameAudioManager.IsErrorEvent("Play_Music_SoulEssence_CommonR_LP_ESC"))
			{
				GameAudioManager.PlaySound("Play_Music_SoulEssence_CommonR_LP_ESC");
				IsPlaying = true;
			}
		}

		internal static void Stop()
		{
			if (IsPlaying)
			{
				IsPlaying = false;
				if (!GameAudioManager.IsErrorEvent("Stop_Music_SoulEssence"))
				{
					GameAudioManager.PlaySound("Stop_Music_SoulEssence");
				}
			}
		}
	}

	internal static class CharacterBgm
	{
		private const string PlayMusic = "Play_Music_System_ESC_CHAR";

		internal const string StopMusic = "Stop_Music_System_ESC_CHAR";

		internal static bool IsPlaying { get; private set; }

		internal static void EnsurePlaying()
		{
			if (!IsPlaying && !GameAudioManager.IsErrorEvent("Play_Music_System_ESC_CHAR"))
			{
				GameAudioManager.PlaySound("Play_Music_System_ESC_CHAR");
				IsPlaying = true;
			}
		}

		internal static void Stop()
		{
			if (IsPlaying)
			{
				IsPlaying = false;
				if (!GameAudioManager.IsErrorEvent("Stop_Music_System_ESC_CHAR"))
				{
					GameAudioManager.PlaySound("Stop_Music_System_ESC_CHAR");
				}
			}
		}
	}

	internal static class CharacterEscPreviewAudio
	{
		internal const string StopGachaTimeline = "Stop_SFX_Timeline_Gacha";

		internal const string GachaVideoSoundPrefix = "Play_SFX_Timeline_Gacha_CHAR_";

		internal static string BuildGachaVideoSound(int heroId)
		{
			if (heroId <= 0)
			{
				return null;
			}
			return "Play_SFX_Timeline_Gacha_CHAR_" + heroId;
		}

		internal static bool IsGachaVideoSound(string eventName)
		{
			if (!string.IsNullOrEmpty(eventName))
			{
				return eventName.StartsWith("Play_SFX_Timeline_Gacha_CHAR_");
			}
			return false;
		}

		internal static void StopGachaTimelineSound()
		{
			if (!GameAudioManager.IsErrorEvent("Stop_SFX_Timeline_Gacha"))
			{
				GameAudioManager.PlaySound("Stop_SFX_Timeline_Gacha");
			}
		}
	}

	internal static class SoulEssenceEscPreviewAudio
	{
		internal const string StopSoulEssence = "Stop_SFX_SoulEssence";

		internal const string StopSoulEssenceIn = "Stop_SFX_SoulEssence_In";

		internal const string StopMusicSoulEssence = "Stop_Music_SoulEssence";

		internal static void PlayVideoSound(ref AudioSourceWrap wrap, string eventName)
		{
			StopVideoSound(ref wrap, eventName);
			if (!string.IsNullOrEmpty(eventName) && !GameAudioManager.IsErrorEvent(eventName))
			{
				wrap = GameAudioManager.PlaySound(eventName);
			}
		}

		internal static void PlayAnimationSound(ref AudioSourceWrap wrap, string eventName)
		{
			StopAnimationSound(ref wrap);
			if (!string.IsNullOrEmpty(eventName) && !GameAudioManager.IsErrorEvent(eventName))
			{
				wrap = GameAudioManager.PlaySound(eventName);
			}
		}

		internal static void OnVideoEndBeforeCg(ref AudioSourceWrap videoWrap, ref AudioSourceWrap animWrap, string animationSound, string videoSoundEventName)
		{
			if (!GameAudioManager.IsErrorEvent("Stop_SFX_SoulEssence_In"))
			{
				GameAudioManager.PlaySound("Stop_SFX_SoulEssence_In");
			}
			PlayAnimationSound(ref animWrap, animationSound);
		}

		internal static void StopVideoSound(ref AudioSourceWrap wrap, string videoSoundEventName = null)
		{
			if (wrap.IsValid())
			{
				GameAudioManager.StopSound(wrap);
				wrap = default;
			}
			if (CharacterEscPreviewAudio.IsGachaVideoSound(videoSoundEventName))
			{
				CharacterEscPreviewAudio.StopGachaTimelineSound();
			}
		}

		internal static void StopAnimationSound(ref AudioSourceWrap wrap)
		{
			if (wrap.IsValid())
			{
				GameAudioManager.StopSound(wrap);
				wrap = default;
			}
		}

		internal static void StopAll(ref AudioSourceWrap videoWrap, ref AudioSourceWrap animWrap, bool playGlobalStops = true, string videoSoundEventName = null)
		{
			StopVideoSound(ref videoWrap, videoSoundEventName);
			StopAnimationSound(ref animWrap);
			if (playGlobalStops)
			{
				if (!GameAudioManager.IsErrorEvent("Stop_SFX_SoulEssence"))
				{
					GameAudioManager.PlaySound("Stop_SFX_SoulEssence");
				}
				if (!GameAudioManager.IsErrorEvent("Stop_SFX_SoulEssence_In"))
				{
					GameAudioManager.PlaySound("Stop_SFX_SoulEssence_In");
				}
			}
		}
	}

	internal sealed class AudioChannel
	{
		private readonly bool m_muteSoulDuringBgChangeSession;

		private AudioSourceWrap m_videoWrap;

		private AudioSourceWrap m_animWrap;

		private string m_videoSound;

		private string m_animSound;

		private string m_playingVideoSound;

		internal bool CanPlaySoulSfx
		{
			get
			{
				if (m_muteSoulDuringBgChangeSession)
				{
					return !MainMenuStore.IsMainMenuBgChangePageSessionActive;
				}
				return true;
			}
		}

		internal AudioChannel(bool muteSoulDuringBgChangeSession)
		{
			m_muteSoulDuringBgChangeSession = muteSoulDuringBgChangeSession;
		}

		internal void SetPaths(string videoSound, string animationSound)
		{
			m_videoSound = videoSound;
			m_animSound = animationSound;
		}

		internal void ClearPaths()
		{
			m_videoSound = null;
			m_animSound = null;
		}

		private void StopVideoSoundInternal()
		{
			SoulEssenceEscPreviewAudio.StopVideoSound(ref m_videoWrap, m_playingVideoSound);
			m_playingVideoSound = null;
		}

		internal void StopSoul(bool playGlobalStops)
		{
			SoulEssenceEscPreviewAudio.StopAll(ref m_videoWrap, ref m_animWrap, playGlobalStops, m_playingVideoSound);
			m_playingVideoSound = null;
		}

		internal void StopFully()
		{
			StopSoul(playGlobalStops: true);
			EscStoryPreviewMusic.Stop();
			SoulEssenceBgm.Stop();
			CharacterBgm.Stop();
		}

		internal void SuspendForBgChangeSession()
		{
			StopSoul(playGlobalStops: true);
			SoulEssenceBgm.Stop();
			CharacterBgm.Stop();
		}

		internal void ApplyStoryBgm(bool isStory)
		{
			if (isStory)
			{
				EscStoryPreviewMusic.EnsurePlaying();
			}
			else
			{
				EscStoryPreviewMusic.Stop();
			}
		}

		internal void ApplySoulEssenceBgm(bool isSoul)
		{
			if (isSoul)
			{
				SoulEssenceBgm.EnsurePlaying();
			}
			else
			{
				SoulEssenceBgm.Stop();
			}
		}

		internal void ApplyCharacterBgm(bool isHero)
		{
			if (isHero)
			{
				CharacterBgm.EnsurePlaying();
			}
			else
			{
				CharacterBgm.Stop();
			}
		}

		internal void PlayVideoSound()
		{
			if (CanPlaySoulSfx)
			{
				StopVideoSoundInternal();
				if (!string.IsNullOrEmpty(m_videoSound) && !GameAudioManager.IsErrorEvent(m_videoSound))
				{
					m_videoWrap = GameAudioManager.PlaySound(m_videoSound);
					m_playingVideoSound = m_videoSound;
				}
			}
		}

		internal void PlayAnimationSound()
		{
			if (CanPlaySoulSfx)
			{
				SoulEssenceEscPreviewAudio.PlayAnimationSound(ref m_animWrap, m_animSound);
			}
		}

		internal void OnVideoEndBeforeCg()
		{
			if (CanPlaySoulSfx)
			{
				SoulEssenceEscPreviewAudio.OnVideoEndBeforeCg(ref m_videoWrap, ref m_animWrap, m_animSound, m_playingVideoSound);
				m_playingVideoSound = null;
			}
		}

		internal void ApplySoulForVisibleLayers(bool videoLayerActive, bool prefabLayerActive)
		{
			if (CanPlaySoulSfx)
			{
				if (videoLayerActive && !string.IsNullOrEmpty(m_videoSound))
				{
					PlayVideoSound();
				}
				else if (prefabLayerActive)
				{
					PlayAnimationSound();
				}
			}
		}

		internal void ApplyForEscRow(TDEscBackground escRow, bool videoLayerActive, bool prefabLayerActive)
		{
			if (escRow.id <= 0)
			{
				EscStoryPreviewMusic.Stop();
				SoulEssenceBgm.Stop();
				CharacterBgm.Stop();
				return;
			}
			if (!ModuleMenuBgChangeCommon.TryResolveEscBackgroundPreview(escRow, out var _, out var paths))
			{
				bool flag = ModuleMenuBgChangeCommon.IsEscStoryEscBackground(escRow);
				ApplyStoryBgm(flag);
				ApplySoulEssenceBgm(!flag && escRow.resType == 2);
				ApplyCharacterBgm(!flag && escRow.resType == 1);
				return;
			}
			SetPaths(paths.VideoSound, paths.AnimationSound);
			if (ModuleMenuBgChangeCommon.IsEscStoryEscBackground(escRow))
			{
				ApplyStoryBgm(isStory: true);
				ApplySoulEssenceBgm(isSoul: false);
				ApplyCharacterBgm(isHero: false);
			}
			else
			{
				ApplyStoryBgm(isStory: false);
				ApplySoulEssenceBgm(escRow.resType == 2);
				ApplyCharacterBgm(escRow.resType == 1);
				ApplySoulForVisibleLayers(videoLayerActive, prefabLayerActive);
			}
		}

		internal void BeginPreviewSwitch(bool nextIsStory, bool keepStoryBgm)
		{
			StopSoul(nextIsStory);
			if (!keepStoryBgm)
			{
				EscStoryPreviewMusic.Stop();
			}
		}
	}

	public static readonly AudioChannel Show = new AudioChannel(muteSoulDuringBgChangeSession: true);

	public static readonly AudioChannel Preview = new AudioChannel(muteSoulDuringBgChangeSession: false);

	private const string StopVoAll = "Stop_VO_System_All";

	internal static void StopLinesVoice()
	{
		if (!GameAudioManager.IsErrorEvent("Stop_VO_System_All"))
		{
			GameAudioManager.PlaySound("Stop_VO_System_All");
		}
	}

	public static void OnBgChangePageOpened()
	{
		Show.SuspendForBgChangeSession();
	}
}
