using System;
using System.Collections;
using AK.Wwise;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(Animation))]
public class LGridAnimCell : MonoBehaviour
{
	[Header("覆盖Show动画名")]
	public string overrideShowAnim;

	[Header("覆盖Hide动画名")]
	public string overrideHideAnim;

	[Header("覆盖Show音效名")]
	public string overrideShowAudio;

	[Header("覆盖Hide音效名")]
	public string overrideHideAudio;

	private string _showAnim;

	private string _hideAnim;

	private string _showAudio;

	private string _hideAudio;

	public Action onChange;

	private Animation _anim;

	private Coroutine _coroutine;

	public string ShowAnim
	{
		get
		{
			if (!overrideShowAnim.IsNullOrEmpty())
			{
				return overrideShowAnim;
			}
			return _showAnim;
		}
		set
		{
			_showAnim = value;
		}
	}

	public string HideAnim
	{
		get
		{
			if (!overrideHideAnim.IsNullOrEmpty())
			{
				return overrideHideAnim;
			}
			return _hideAnim;
		}
		set
		{
			_hideAnim = value;
		}
	}

	public string ShowAudio
	{
		get
		{
			if (!overrideShowAudio.IsNullOrEmpty())
			{
				return overrideShowAudio;
			}
			return _showAudio;
		}
		set
		{
			_showAudio = value;
		}
	}

	public string HideAudio
	{
		get
		{
			if (!overrideHideAudio.IsNullOrEmpty())
			{
				return overrideHideAudio;
			}
			return _hideAudio;
		}
		set
		{
			_hideAudio = value;
		}
	}

	private Animation Anim
	{
		get
		{
			if (_anim == null)
			{
				_anim = GetComponent<Animation>();
			}
			return _anim;
		}
	}

	private void OnEnable()
	{
		onChange?.Invoke();
	}

	private void OnDisable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		onChange?.Invoke();
	}

	public void SetStatus(bool show)
	{
		string text = (show ? ShowAnim : HideAnim);
		if (!string.IsNullOrEmpty(text) && (bool)Anim && Anim.enabled)
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
				_coroutine = null;
			}
			if (Anim.isPlaying)
			{
				Anim.Stop();
			}
			Anim.Play(text);
			AnimationState animationState = Anim.get_Item(text);
			animationState.time = (show ? animationState.length : 0f);
			Anim.Sample();
			string text2 = (show ? _showAudio : _hideAudio);
			if (!string.IsNullOrEmpty(text2))
			{
				AudioManager.Play(text2);
			}
		}
	}

	public void PlayAnim(float delay, bool show)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		try
		{
			_coroutine = StartCoroutine(WaitPlayAnim(delay, show));
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
	}

	private IEnumerator WaitPlayAnim(float delay, bool show)
	{
		yield return new WaitForSeconds(delay);
		Anim.Stop();
		string text = (show ? ShowAnim : HideAnim);
		if (!string.IsNullOrEmpty(text))
		{
			AnimationState animationState = Anim.get_Item(text);
			if ((bool)animationState)
			{
				animationState.time = 0f;
				float speed = 1f;
				animationState.speed = speed;
				Anim.Play(text);
			}
		}
		string text2 = (show ? _showAudio : _hideAudio);
		if (!string.IsNullOrEmpty(text2))
		{
			AudioManager.Play(text2);
		}
	}
}
