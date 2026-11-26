using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class CinemachineCustomShake : CinemachineExtension
{
	private class ValueShake
	{
		public float max;

		public float min;

		public float freq;

		public bool random;

		public float intensity = 1f;

		private float lastValue;

		private float lastSetTime;

		private float nextValue;

		private bool moveSign;

		public void SetStrength(float _strength, float _fraq, float _fade, bool _random)
		{
			max = Mathf.Abs(_strength);
			min = 0f - max;
			freq = _fraq;
			random = _random;
			intensity = Mathf.Clamp01(_fade);
		}

		public bool isActive()
		{
			if (max != min)
			{
				return freq != 0f;
			}
			return false;
		}

		public float GetValue(float deltaTime)
		{
			if (!isActive())
			{
				return 0f;
			}
			if (deltaTime <= 0f)
			{
				return lastValue;
			}
			float num = 1f / freq;
			float num2 = Mathf.Floor((lastSetTime + deltaTime) / num);
			if (num2 < 1f)
			{
				float num3 = lastSetTime;
				lastSetTime += deltaTime;
				lastValue = Mathf.Lerp(lastValue, nextValue, (lastSetTime - num3) / (num - num3));
			}
			else
			{
				moveSign = ((num2 % 2f == 0f) ? moveSign : (!moveSign));
				lastSetTime = lastSetTime + deltaTime - num * num2;
				float minMaxValue = GetMinMaxValue(!moveSign);
				nextValue = GetMinMaxValue(moveSign);
				lastValue = Mathf.Lerp(minMaxValue, nextValue, lastSetTime / num);
			}
			return lastValue * intensity;
		}

		private float GetMinMaxValue(bool moveSign)
		{
			if (moveSign)
			{
				if (random)
				{
					return Random.Range(0f, max);
				}
				return max;
			}
			if (random)
			{
				return Random.Range(min, 0f);
			}
			return min;
		}

		public void Clear()
		{
			max = (min = 0f);
			freq = 0f;
			intensity = 0f;
			lastValue = 0f;
		}
	}

	private bool isTimelineModel;

	private float timelineLastTime = -1f;

	private float timelineSetTime;

	private ValueShake xShake = new ValueShake();

	private ValueShake yShake = new ValueShake();

	private ValueShake zShake = new ValueShake();

	private ValueShake pitchShake = new ValueShake();

	private ValueShake yawShake = new ValueShake();

	private ValueShake rollShake = new ValueShake();

	private ValueShake fovShake = new ValueShake();

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		float deltaTime2 = GetDeltaTime();
		if (xShake.isActive() || yShake.isActive() || zShake.isActive())
		{
			Vector3 vector = new Vector3
			{
				x = xShake.GetValue(deltaTime2),
				y = yShake.GetValue(deltaTime2),
				z = zShake.GetValue(deltaTime2)
			};
			state.PositionCorrection += vector;
		}
		if (pitchShake.isActive() || yawShake.isActive() || rollShake.isActive())
		{
			state.OrientationCorrection *= Quaternion.Euler(new Vector3
			{
				x = pitchShake.GetValue(deltaTime2),
				y = yawShake.GetValue(deltaTime2),
				z = rollShake.GetValue(deltaTime2)
			});
		}
		if (fovShake.isActive())
		{
			LensSettings lens = state.Lens;
			lens.FieldOfView += fovShake.GetValue(deltaTime2);
			state.Lens = lens;
		}
		timelineLastTime = timelineSetTime;
	}

	private float GetDeltaTime()
	{
		if (isTimelineModel)
		{
			return timelineSetTime - timelineLastTime;
		}
		return Time.deltaTime;
	}

	public void BeginTime(float beginTime)
	{
		isTimelineModel = true;
		timelineSetTime = beginTime;
	}

	public void Set(TimelineShakeData data)
	{
		xShake.SetStrength(data.strength, data.vibrato, data.fadeValue, _random: true);
		yShake.SetStrength(data.strength, data.vibrato, data.fadeValue, _random: true);
		zShake.SetStrength(data.strength, data.vibrato, data.fadeValue, _random: true);
		pitchShake.SetStrength(data.pitchStrength, data.pitchVibrato, data.fadeValue, data.pitchRandom);
		yawShake.SetStrength(data.yawStrength, data.yawVibarto, data.fadeValue, data.yawRandom);
		rollShake.SetStrength(data.rollStrength, data.rollVibarto, data.fadeValue, data.rollRandom);
		fovShake.SetStrength(data.fovStrength, data.fovVibarto, data.fadeValue, data.fovRandom);
	}

	public void Clear()
	{
		isTimelineModel = false;
		xShake.Clear();
		yShake.Clear();
		zShake.Clear();
		pitchShake.Clear();
		yawShake.Clear();
		rollShake.Clear();
		fovShake.Clear();
	}
}
