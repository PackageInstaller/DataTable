using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryRotBehaviour : PlayableBehaviour
{
	private Quaternion _startRot = Quaternion.identity;

	private Quaternion _targetRot;

	public float targetRot;

	public bool rotNow;

	private GameObject _gameObject;

	public static ScriptPlayable<StoryRotBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<StoryRotBehaviour>.Null;
		}
		ScriptPlayable<StoryRotBehaviour> result = ScriptPlayable<StoryRotBehaviour>.Create(graph);
		result.GetBehaviour();
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (playerData is GameObject gameObject)
		{
			if (_startRot == Quaternion.identity)
			{
				StartRot(gameObject);
			}
			if (rotNow)
			{
				gameObject.transform.localRotation = _targetRot;
				return;
			}
			float num = (float)playable.GetTime();
			float num2 = (float)playable.GetDuration();
			float t = num / num2;
			gameObject.transform.localRotation = Quaternion.Lerp(_startRot, _targetRot, t);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if ((bool)_gameObject)
		{
			_gameObject.transform.localRotation = _targetRot;
		}
	}

	private void StartRot(GameObject gameObject)
	{
		_startRot = gameObject.transform.localRotation;
		_targetRot = Quaternion.Euler(0f, targetRot, 0f);
	}
}
