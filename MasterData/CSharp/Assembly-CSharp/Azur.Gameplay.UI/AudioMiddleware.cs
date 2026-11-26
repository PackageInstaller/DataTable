using AK.Wwise;
using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class AudioMiddleware : IMiddleware
{
	public void Initialize()
	{
		LButton.playAudioProvider = PlayAudio;
		LToggle.playAudioProvider = PlayAudio;
		LTabItem.playAudioProvider = PlayAudio;
		LSlider.playAudioProvider = PlayAudio;
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
		if (p == null)
		{
			return;
		}
		PageAudioConfig audio = p.config.audio;
		switch (eve)
		{
		case EUIStatus.PreOpen:
			PlayPanelOpenAudio(p);
			break;
		case EUIStatus.Opened:
			PlayState(p);
			break;
		case EUIStatus.Showed:
			PlayAudio("panelBgmAudio", audio.bgm);
			break;
		case EUIStatus.Closed:
			if (!string.IsNullOrEmpty(audio.bgm))
			{
				AudioManager.BackToLast();
			}
			else
			{
				PlayAudio("panelCloseAudio", audio.closeAudio);
			}
			RemoveState(p);
			break;
		case EUIStatus.Hide:
			break;
		}
	}

	public void OnPageBackToTop(Page p)
	{
		if (p != null && p.lastTopLv > 0 && p.topLv == 0)
		{
			PlayPanelOpenAudio(p);
		}
	}

	private void PlayPanelOpenAudio(Page p)
	{
		if (p != null && !IsIgnorePanelAudioPage(p))
		{
			PageAudioConfig audio = p.config.audio;
			PlayAudio("panelOpenAudio", audio.openAudio);
		}
	}

	private bool IsIgnorePanelAudioPage(Page p)
	{
		if (!(p.config.name == "pageCommonCutIn"))
		{
			return p.config.name == "pageBottomGamepadCuts";
		}
		return true;
	}

	public bool PlayState(Page p)
	{
		return GameAudioManager.SetPlayerState(GetAudioState(p), p);
	}

	public bool RemoveState(Page p)
	{
		return GameAudioManager.RemovePlayerState(GetAudioState(p), p);
	}

	public void PlayAudio(string trigger, string audioEvent)
	{
		if (string.IsNullOrEmpty(audioEvent))
		{
			audioEvent = STriggerType.GetDefault(trigger);
		}
		if (trigger == "panelBgmAudio")
		{
			GameAudioManager.PlayBgm(audioEvent, 0L);
		}
		else
		{
			GameAudioManager.PlaySound(audioEvent);
		}
	}

	public string GetAudioState(Page p)
	{
		PageConfig config = p.config;
		string text = config.audio.state;
		if (string.IsNullOrEmpty(text))
		{
			if (config.control.controlMove)
			{
				text = "Ingame";
			}
			else
			{
				text = ((config.displayMode != EUIDisplay.Normal && config.displayMode != EUIDisplay.SceneUI) ? "Interface_HalfScreen" : "Interface_FullScreen");
			}
		}
		return text;
	}
}
