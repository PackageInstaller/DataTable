using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryPosBehaviour : PlayableBehaviour
{
	public Vector3 startPos;

	public Vector3 endPos;

	public AnimationCurve[] curves;

	private double _startTime = -1.0;

	private Vector3 subPos => endPos - startPos;

	public static ScriptPlayable<StoryPosBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<StoryPosBehaviour>.Null;
		}
		ScriptPlayable<StoryPosBehaviour> result = ScriptPlayable<StoryPosBehaviour>.Create(graph);
		result.GetBehaviour();
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(_startTime <= -0.5) && playerData is GameObject gameObject)
		{
			if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
			{
				gameObject.transform.localPosition = endPos;
				_startTime = -1.0;
			}
			else
			{
				float time = (float)playable.GetTime();
				Vector3 localPosition = new Vector3(startPos.x + subPos.x * curves[0].GetValue(time), startPos.y + subPos.y * curves[1].GetValue(time), startPos.z + subPos.z * curves[2].GetValue(time));
				gameObject.transform.localPosition = localPosition;
			}
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		_startTime = playable.GetTime();
	}
}
