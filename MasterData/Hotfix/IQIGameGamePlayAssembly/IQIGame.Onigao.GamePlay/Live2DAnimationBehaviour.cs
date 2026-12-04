using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class Live2DAnimationBehaviour : PlayableBehaviour
{
	public string animationName;

	private bool _played;

	public static ScriptPlayable<Live2DAnimationBehaviour> Create(PlayableGraph graph, GameObject owner)
	{
		if (owner == null)
		{
			return ScriptPlayable<Live2DAnimationBehaviour>.Null;
		}
		return ScriptPlayable<Live2DAnimationBehaviour>.Create(graph);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		_played = false;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!_played && !string.IsNullOrEmpty(animationName))
		{
			Animator animator = playerData as Animator;
			if ((bool)animator)
			{
				animator.CrossFade(animationName, 0f, 0);
				_played = true;
			}
		}
	}
}
