using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryBookItem : MonoBehaviour
{
	[Serializable]
	public class SoundWave
	{
		public Animator animator;
	}

	public int cvId;

	public ExText txt;

	public ExButton btn;

	public AnimationClip commonAnimationClip;

	public List<Emoji> emojiAnimations = new List<Emoji>();

	public List<Animation> rotationAnimations = new List<Animation>();

	public List<SoundWave> soundWaves = new List<SoundWave>();

	private Action _onClick;

	private CfgCV _cvConfig;

	private void Awake()
	{
		if (emojiAnimations == null)
		{
			emojiAnimations = new List<Emoji>();
		}
		if (rotationAnimations == null)
		{
			rotationAnimations = new List<Animation>();
		}
		if (soundWaves == null)
		{
			soundWaves = new List<SoundWave>();
		}
		PrepareItemEmojis(emojiAnimations);
		PrepareItemAnimations(rotationAnimations);
		if ((bool)btn)
		{
			btn.onClick.AddListener(OnClick);
		}
		if (cvId > 0)
		{
			_cvConfig = TableCenter.cv.Get(cvId);
		}
		if ((bool)txt && _cvConfig != null)
		{
			txt.text = _cvConfig.Text;
		}
	}

	public void RegisterOnClick(Action onClick)
	{
		_onClick = (Action)Delegate.Combine(_onClick, onClick);
	}

	public void ClearRegister()
	{
		_onClick = null;
	}

	public bool IsItemPlaybackAnimation(Animation animation)
	{
		if (animation != null)
		{
			return rotationAnimations.Contains(animation);
		}
		return false;
	}

	public void PlayItemEffects(bool hasCvAudio)
	{
		PlayEmojis(emojiAnimations);
		PlayAnimations(rotationAnimations);
		SetSoundWaveActive(hasCvAudio);
	}

	public void RestartItemEffects(bool hasCvAudio)
	{
		ResetEmojis(emojiAnimations);
		ResetAnimations(rotationAnimations);
		PlayEmojis(emojiAnimations);
		PlayAnimations(rotationAnimations);
		SetSoundWaveActive(hasCvAudio);
	}

	public void StopItemEffects(bool completed)
	{
		SetSoundWaveActive(active: false);
		if (completed)
		{
			StopEmojisAtEnd(emojiAnimations);
			StopAnimations(rotationAnimations);
		}
		else
		{
			ResetEmojis(emojiAnimations);
			ResetAnimations(rotationAnimations);
		}
	}

	public void ResetItemEffects()
	{
		SetSoundWaveActive(active: false);
		ResetEmojis(emojiAnimations);
		ResetAnimations(rotationAnimations);
	}

	private void SetSoundWaveActive(bool active)
	{
		string stateName = (active ? "Active" : "DeActive");
		for (int i = 0; i < soundWaves.Count; i++)
		{
			SoundWave soundWave = soundWaves.get_Item(i);
			if (soundWave != null && (bool)soundWave.animator && soundWave.animator.isActiveAndEnabled && !(soundWave.animator.runtimeAnimatorController == null))
			{
				soundWave.animator.Play(stateName, 0, 0f);
				soundWave.animator.Update(0f);
			}
		}
	}

	private void OnClick()
	{
		_onClick?.Invoke();
	}

	private void PrepareItemEmojis(List<Emoji> emojis)
	{
		for (int i = 0; i < emojis.Count; i++)
		{
			Emoji emoji = emojis.get_Item(i);
			if ((bool)emoji)
			{
				emoji.PlayOnEnable = false;
				emoji.ResetToFirstFrame();
			}
		}
	}

	private void PlayEmojis(List<Emoji> emojis)
	{
		for (int i = 0; i < emojis.Count; i++)
		{
			Emoji emoji = emojis.get_Item(i);
			if ((bool)emoji)
			{
				emoji.PlayFromStart();
			}
		}
	}

	private void StopEmojisAtEnd(List<Emoji> emojis)
	{
		for (int i = 0; i < emojis.Count; i++)
		{
			Emoji emoji = emojis.get_Item(i);
			if ((bool)emoji)
			{
				emoji.StopAtLastFrame();
			}
		}
	}

	private void ResetEmojis(List<Emoji> emojis)
	{
		for (int i = 0; i < emojis.Count; i++)
		{
			Emoji emoji = emojis.get_Item(i);
			if ((bool)emoji)
			{
				emoji.ResetToFirstFrame();
			}
		}
	}

	private void PrepareItemAnimations(List<Animation> animations)
	{
		for (int i = 0; i < animations.Count; i++)
		{
			Animation animation = animations.get_Item(i);
			if ((bool)animation)
			{
				animation.playAutomatically = false;
				animation.wrapMode = WrapMode.Loop;
				ResetAnimation(animation);
			}
		}
	}

	private void PlayAnimations(List<Animation> animations)
	{
		for (int i = 0; i < animations.Count; i++)
		{
			Animation animation = animations.get_Item(i);
			if ((bool)animation && !(animation.clip == null))
			{
				animation.Stop();
				animation.clip.SampleAnimation(animation.gameObject, 0f);
				animation.Play();
			}
		}
	}

	private void StopAnimationsAtEnd(List<Animation> animations)
	{
		for (int i = 0; i < animations.Count; i++)
		{
			Animation animation = animations.get_Item(i);
			if ((bool)animation && !(animation.clip == null))
			{
				animation.Stop();
				animation.clip.SampleAnimation(animation.gameObject, animation.clip.length);
			}
		}
	}

	private void StopAnimations(List<Animation> animations)
	{
		for (int i = 0; i < animations.Count; i++)
		{
			Animation animation = animations.get_Item(i);
			if ((bool)animation)
			{
				animation.Stop();
			}
		}
	}

	private void ResetAnimations(List<Animation> animations)
	{
		for (int i = 0; i < animations.Count; i++)
		{
			Animation animation = animations.get_Item(i);
			if ((bool)animation)
			{
				ResetAnimation(animation);
			}
		}
	}

	private void ResetAnimation(Animation animation)
	{
		animation.Stop();
		if (animation.clip != null)
		{
			animation.clip.SampleAnimation(animation.gameObject, 0f);
		}
	}
}
