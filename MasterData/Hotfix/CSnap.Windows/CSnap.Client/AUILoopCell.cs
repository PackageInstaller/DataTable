using System.Collections;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public abstract class AUILoopCell : AUIItemView, ILoopCell
{
	private AudioUIExtend _audio;

	protected int _index = -1;

	private RectTransform _rectTransform;

	private AudioUIExtend _audioHandler;

	[SerializeField]
	private string _animName_update;

	[SerializeField]
	protected bool _ResetItemName;

	[SerializeField]
	[Tooltip("注意！勾选则会在界面Open的时候播FadeIn，不播Update，每次刷新播Update。否则有Update播Update，没有就在界面开启的时候播FadeIn。")]
	private bool _playFadeInAndUpdate;

	protected AudioUIExtend audio
	{
		get
		{
			if (_audio == null)
			{
				TryGetComponent<AudioUIExtend>(out _audio);
			}
			return _audio;
		}
	}

	protected virtual string AnimName_update
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_update))
			{
				_animName_update = $"Ani_{transform.name}_Update";
			}
			return _animName_update;
		}
		set
		{
			_animName_update = value;
		}
	}

	public int Index => _index;

	public virtual void OnInitCell()
	{
	}

	public virtual void OnReleaseCell()
	{
	}

	public virtual void OnUpdateCell(IList dataList, int index)
	{
	}

	public virtual void OnRecycleCell()
	{
	}

	public virtual void InitCell(ISelectScrollHandler handlder)
	{
		_rectTransform = transform as RectTransform;
		TryGetComponent<AudioUIExtend>(out _audioHandler);
		OnInitCell();
	}

	public virtual void ReleaseCell()
	{
		OnReleaseCell();
	}

	public virtual void UpdateCell(IList dataList, int index, bool playUpdateAnim = true)
	{
		if (_index == -1)
		{
			PlayAudio();
		}
		_index = index;
		OnUpdateCell(dataList, index);
		if (playUpdateAnim)
		{
			PlayUpdateAnim();
		}
		else
		{
			PlayIdleAnim();
		}
	}

	public virtual void RecycleCell()
	{
		_index = -1;
		StopAllCoroutines();
		OnRecycleCell();
	}

	public void PlayAudio()
	{
		if (_audioHandler != null && _audioHandler.clickAudio)
		{
			_audioHandler.PlayScrollItemAudio();
		}
	}

	public Vector2 GetItemSize()
	{
		if (_rectTransform != null)
		{
			return _rectTransform.sizeDelta;
		}
		return Vector2.zero;
	}

	public override void PlayFadeInAnim()
	{
	}

	protected void PlayUpdateAnim()
	{
		if (Anim == null || !gameObject.activeInHierarchy)
		{
			return;
		}
		if (_playFadeInAndUpdate)
		{
			if (_window.IsFadeing)
			{
				if (Anim.get_Item(AnimName_fadeIn) != null)
				{
					base.PlayFadeInAnim();
				}
				else
				{
					PlayIdleAnim();
				}
			}
			else
			{
				StartCoroutine(DoPlayUpdateAnim());
			}
		}
		else if (_window.IsFadeing && Anim.get_Item(AnimName_update) == null)
		{
			base.PlayFadeInAnim();
		}
		else
		{
			StartCoroutine(DoPlayUpdateAnim());
		}
	}

	private IEnumerator DoPlayUpdateAnim()
	{
		AnimationState state = Anim.get_Item(AnimName_update);
		if (state != null && Anim.Play(AnimName_update, PlayMode.StopAll))
		{
			state.enabled = true;
			state.time = 0f;
			Anim.Sample();
			state.enabled = false;
			yield return null;
			state.enabled = true;
			yield return new WaitForSeconds(state.length);
			PlayIdleAnim();
		}
	}
}
