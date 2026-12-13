using UnityEngine;
using UnityEngine.Playables;

namespace Cinemachine.Timeline;

internal sealed class CinemachineMixer : PlayableBehaviour
{
	private struct ClipInfo
	{
		public ICinemachineCamera vcam;

		public float weight;

		public double localTime;

		public double duration;
	}

	private CinemachineBrain mBrain;

	private int mBrainOverrideId = -1;

	private bool mPlaying;

	private float mLastOverrideFrame;

	public override void OnPlayableDestroy(Playable _1)
	{
		if (mBrain != null)
		{
			mBrain.ReleaseCameraOverride(mBrainOverrideId);
		}
		mBrainOverrideId = -1;
	}

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		mPlaying = _1.evaluationType == FrameData.EvaluationType.Playback;
	}

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		base.ProcessFrame(_1, _1, _1);
		GameObject gameObject = _1 as GameObject;
		if (gameObject == null)
		{
			mBrain = (CinemachineBrain)_1;
		}
		else
		{
			mBrain = gameObject.GetComponent<CinemachineBrain>();
		}
		if (mBrain == null)
		{
			return;
		}
		int num = 0;
		ClipInfo clipInfo = default;
		ClipInfo clipInfo2 = default;
		for (int i = 0; i < _1.GetInputCount(); i++)
		{
			float inputWeight = _1.GetInputWeight(i);
			ScriptPlayable<CinemachineShotPlayable> playable = (ScriptPlayable<CinemachineShotPlayable>)_1.GetInput(i);
			CinemachineShotPlayable behaviour = playable.GetBehaviour();
			if (behaviour != null && behaviour.IsValid && _1.GetPlayState() == PlayState.Playing && inputWeight > 0f)
			{
				clipInfo = clipInfo2;
				clipInfo2.vcam = behaviour.VirtualCamera;
				clipInfo2.weight = inputWeight;
				clipInfo2.localTime = playable.GetTime();
				clipInfo2.duration = playable.GetDuration();
				if (++num == 2)
				{
					break;
				}
			}
		}
		bool flag = clipInfo2.weight >= 1f || clipInfo2.localTime < clipInfo2.duration / 2.0;
		if (num == 2)
		{
			flag = clipInfo2.localTime < clipInfo.localTime || (!(clipInfo2.localTime > clipInfo.localTime) && clipInfo2.duration >= clipInfo.duration);
		}
		ICinemachineCamera camA = (flag ? clipInfo.vcam : clipInfo2.vcam);
		ICinemachineCamera camB = (flag ? clipInfo2.vcam : clipInfo.vcam);
		float weightB = (flag ? clipInfo2.weight : (1f - clipInfo2.weight));
		mBrainOverrideId = mBrain.SetCameraOverride(mBrainOverrideId, camA, camB, weightB, GetDeltaTime(_1.deltaTime));
	}

	private float GetDeltaTime(float _1)
	{
		if (!mPlaying)
		{
			if (mBrainOverrideId < 0)
			{
				mLastOverrideFrame = -1f;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			_1 = Time.unscaledDeltaTime;
			if (!Application.isPlaying && (mLastOverrideFrame < 0f || realtimeSinceStartup - mLastOverrideFrame > Time.maximumDeltaTime))
			{
				_1 = -1f;
			}
			mLastOverrideFrame = realtimeSinceStartup;
		}
		return _1;
	}
}
