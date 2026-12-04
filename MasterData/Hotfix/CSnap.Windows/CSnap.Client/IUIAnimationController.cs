using UnityEngine;

namespace CSnap.Client;

public interface IUIAnimationController
{
	Animation Animation { get; }

	bool PlayerAnimation(string animationClipName);

	float GetAnimationClipLength(string animationClipName);

	void StopAnimation(string animationName);

	void StopAllAnimation();

	bool AnimIsPlaying(string animationName);
}
