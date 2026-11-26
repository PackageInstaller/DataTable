using UnityEngine;

namespace Lens.Gameplay.UI;

public class ChildToParentAnimation : MonoBehaviour
{
	[Tooltip("当自身（子节点A）显示时，父节点播放的动画索引")]
	public int showAnimationIndex = 1;

	[Tooltip("当自身（子节点A）隐藏时，父节点播放的动画索引")]
	public int hideAnimationIndex;

	public Animation _parentAnimation;

	private void Awake()
	{
		CheckAnimationIndex(showAnimationIndex, "显示");
		CheckAnimationIndex(hideAnimationIndex, "隐藏");
	}

	private void OnEnable()
	{
		PlayParentAnimation(showAnimationIndex, "显示");
	}

	private void OnDisable()
	{
		PlayParentAnimation(hideAnimationIndex, "隐藏");
	}

	private void PlayParentAnimation(int index, string state)
	{
		if (_parentAnimation == null)
		{
			Debug.LogError("[ChildToParentAnimation] _parentAnimation is null.", this);
			return;
		}
		AnimationClip animationClipByIndex = GetAnimationClipByIndex(index);
		if (!(animationClipByIndex == null))
		{
			_parentAnimation.Play(animationClipByIndex.name);
		}
	}

	private AnimationClip GetAnimationClipByIndex(int index)
	{
		if (_parentAnimation == null)
		{
			return null;
		}
		if (index < 0 || index >= _parentAnimation.GetClipCount())
		{
			return null;
		}
		int num = 0;
		foreach (AnimationState item in _parentAnimation)
		{
			if (num == index)
			{
				return item.clip;
			}
			num++;
		}
		return null;
	}

	private void CheckAnimationIndex(int index, string state)
	{
		if (!(_parentAnimation == null) && (index < 0 || index >= _parentAnimation.GetClipCount()))
		{
			Debug.LogWarning($"ChildToParentAnimation: 子节点A{state}时，动画索引{index}超出范围！父节点共有{_parentAnimation.GetClipCount()}个动画", this);
		}
	}
}
