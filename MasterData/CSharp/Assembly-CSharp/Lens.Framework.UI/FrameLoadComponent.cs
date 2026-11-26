using System;
using DG.Tweening;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class FrameLoadComponent
{
	public enum AnimMode
	{
		None,
		PlayAnim,
		CustomDOTween
	}

	[SerializeField]
	public bool enabled;

	[SerializeField]
	public int perCount;

	[SerializeField]
	public bool syncInstantiate;

	[SerializeField]
	public int intervalType;

	[SerializeField]
	public float delay;

	[SerializeField]
	public float perInterval;

	[SerializeField]
	public float allInterval;

	[SerializeField]
	public string showAnim;

	[SerializeField]
	private int animMode;

	[SerializeField]
	private bool hasAnimMode;

	[SerializeField]
	private bool hasDOTweenConfig;

	[SerializeField]
	public FrameLoadDOTweenFloatChannel tweenAlpha = new FrameLoadDOTweenFloatChannel();

	[SerializeField]
	public FrameLoadDOTweenVectorChannel tweenScale = new FrameLoadDOTweenVectorChannel();

	[SerializeField]
	public FrameLoadDOTweenVectorChannel tweenPosition = new FrameLoadDOTweenVectorChannel();

	public WaitForSeconds waitForDelay;

	public WaitForSeconds waitForInterval;

	public Action<int> LoadItem;

	public Action OnLoadComplete;

	private bool bUpdate;

	private float lastTime;

	private int loadedCount;

	private int totalCount;

	public bool Enabled
	{
		get
		{
			if (enabled)
			{
				return perCount > 0;
			}
			return false;
		}
	}

	public AnimMode GetAnimMode()
	{
		if (hasAnimMode)
		{
			return (AnimMode)animMode;
		}
		if (!string.IsNullOrEmpty(showAnim))
		{
			return AnimMode.PlayAnim;
		}
		return AnimMode.None;
	}

	public bool CheckAndInitial(int totalCount, bool useCorutine)
	{
		if (!enabled)
		{
			return false;
		}
		if (perCount < 1)
		{
			return false;
		}
		if (perCount > totalCount)
		{
			return false;
		}
		if (intervalType == 1)
		{
			perInterval = allInterval / (float)(totalCount / perCount);
		}
		if (useCorutine)
		{
			if (waitForDelay == null)
			{
				waitForDelay = new WaitForSeconds(delay);
			}
			if (waitForInterval == null)
			{
				waitForInterval = new WaitForSeconds(intervalType);
			}
		}
		return true;
	}

	public void LoadAsync(int totalCount, Action<int> LoadAction, Action OnLoadComplete)
	{
		loadedCount = 0;
		this.totalCount = totalCount;
		LoadItem = LoadAction;
		this.OnLoadComplete = OnLoadComplete;
		lastTime = Time.realtimeSinceStartup;
		if (!bUpdate)
		{
			UpdateSource.AddUpdateEventHandler(LUpdate, "FrameLoader");
			bUpdate = true;
		}
	}

	public void LUpdate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = ((loadedCount == 0) ? delay : perInterval);
		if (realtimeSinceStartup - lastTime < num)
		{
			return;
		}
		for (int i = 0; i < perCount; i++)
		{
			LoadItem?.Invoke(loadedCount);
			loadedCount++;
			if (loadedCount >= totalCount)
			{
				if (bUpdate)
				{
					UpdateSource.RemoveUpdateEventHandler(LUpdate);
					bUpdate = false;
					OnLoadComplete?.Invoke();
				}
				break;
			}
		}
		lastTime = realtimeSinceStartup;
	}

	public void Destroy()
	{
		if (bUpdate)
		{
			UpdateSource.RemoveUpdateEventHandler(LUpdate);
			bUpdate = false;
		}
		LoadItem = null;
		OnLoadComplete = null;
	}

	public void PlayItemAnim(GameObject obj, Action<float> onAnimDuration = null)
	{
		if (!(obj == null))
		{
			switch (GetAnimMode())
			{
			case AnimMode.PlayAnim:
				PlayAnimationClip(obj, onAnimDuration);
				break;
			case AnimMode.CustomDOTween:
				PlayCustomDOTween(obj, onAnimDuration);
				break;
			}
		}
	}

	public static void CompleteItemTweens(GameObject obj)
	{
		if (!(obj == null))
		{
			DOTween.Kill(GetTweenId(obj), complete: true);
		}
	}

	private void PlayAnimationClip(GameObject obj, Action<float> onAnimDuration)
	{
		if (string.IsNullOrEmpty(showAnim))
		{
			return;
		}
		Animation component = obj.GetComponent<Animation>();
		if (!(component == null))
		{
			AnimationClip clip = component.GetClip(showAnim);
			if (!(clip == null))
			{
				onAnimDuration?.Invoke(clip.length);
				component.Stop();
				component.Play(showAnim);
				component.Sample();
			}
		}
	}

	private void PlayCustomDOTween(GameObject obj, Action<float> onAnimDuration)
	{
		EnsureDOTweenConfig();
		CompleteItemTweens(obj);
		string tweenId = GetTweenId(obj);
		float num = 0f;
		bool flag = false;
		if (tweenAlpha.enabled)
		{
			CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = obj.AddComponent<CanvasGroup>();
			}
			float alpha = canvasGroup.alpha;
			canvasGroup.alpha = tweenAlpha.from;
			BindTween(canvasGroup.DOFade(alpha, Mathf.Max(0f, tweenAlpha.duration)).SetEase(GetSafeCurve(tweenAlpha.curve)), obj, tweenId);
			num = Mathf.Max(num, tweenAlpha.duration);
			flag = true;
		}
		if (tweenScale.enabled)
		{
			Transform transform = obj.transform;
			Vector3 localScale = transform.localScale;
			transform.localScale = tweenScale.from;
			BindTween(transform.DOScale(localScale, Mathf.Max(0f, tweenScale.duration)).SetEase(GetSafeCurve(tweenScale.curve)), obj, tweenId);
			num = Mathf.Max(num, tweenScale.duration);
			flag = true;
		}
		if (flag)
		{
			onAnimDuration?.Invoke(num);
		}
	}

	private static Tween BindTween(Tween tween, GameObject obj, string tweenId)
	{
		return tween.SetId(tweenId).SetLink(obj, LinkBehaviour.KillOnDestroy);
	}

	private static string GetTweenId(GameObject obj)
	{
		return "FrameLoadDOTween_" + obj.GetInstanceID();
	}

	private void EnsureDOTweenConfig()
	{
		if (tweenAlpha == null)
		{
			tweenAlpha = new FrameLoadDOTweenFloatChannel();
		}
		if (tweenScale == null)
		{
			tweenScale = new FrameLoadDOTweenVectorChannel();
		}
		if (tweenPosition == null)
		{
			tweenPosition = new FrameLoadDOTweenVectorChannel();
		}
	}

	private static AnimationCurve GetSafeCurve(AnimationCurve curve)
	{
		return CopyWithLockedEndpoints(curve);
	}

	private static AnimationCurve CopyWithLockedEndpoints(AnimationCurve source)
	{
		if (source == null || source.length == 0)
		{
			return AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		}
		Keyframe[] keys = source.keys;
		if (keys.Length == 1)
		{
			return new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f))
			{
				preWrapMode = source.preWrapMode,
				postWrapMode = source.postWrapMode
			};
		}
		Keyframe keyframe = keys[0];
		keyframe.time = 0f;
		keyframe.value = 0f;
		keys[0] = keyframe;
		Keyframe keyframe2 = keys[^1];
		keyframe2.time = 1f;
		keyframe2.value = 1f;
		keys[^1] = keyframe2;
		return new AnimationCurve(keys)
		{
			preWrapMode = source.preWrapMode,
			postWrapMode = source.postWrapMode
		};
	}
}
