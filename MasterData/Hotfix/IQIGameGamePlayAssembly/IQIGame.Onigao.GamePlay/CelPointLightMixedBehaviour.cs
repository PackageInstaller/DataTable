using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class CelPointLightMixedBehaviour : PlayableBehaviour
{
	private CelPointLightBinding _binding;

	public void Initialize(PlayableGraph graph, PlayableDirector director, CelPointLightTrack track)
	{
		_binding = new CelPointLightBinding(graph, director, track);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (_binding == null)
		{
			return;
		}
		Color clear = Color.clear;
		Color clear2 = Color.clear;
		float num = 0f;
		float num2 = 0f;
		Vector2 zero = Vector2.zero;
		Vector3 vector = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		for (int i = 0; i < playable.GetInputCount(); i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			if (!(inputWeight <= 0f))
			{
				CelPointLightBehaviour behaviour = ((ScriptPlayable<CelPointLightBehaviour>)playable.GetInput(i)).GetBehaviour();
				if (!behaviour.HasValidParameters() || float.IsNaN(inputWeight) || float.IsInfinity(inputWeight))
				{
					_binding.Release();
					_binding.ReportError("Clip 参数非法：颜色、强度、范围、衰减及启用的位置/旋转必须为有限值，强度/范围不能为负，衰减需满足 0 <= x <= y <= 1");
					return;
				}
				clear += behaviour.nearColor * inputWeight;
				clear2 += behaviour.farColor * inputWeight;
				num += behaviour.intensity * inputWeight;
				num2 += behaviour.range * inputWeight;
				zero += behaviour.smoothRange * inputWeight;
				num3 += inputWeight;
				if (behaviour.animatePosition)
				{
					vector += behaviour.position * inputWeight;
					num4 += inputWeight;
				}
				if (behaviour.animateRotation)
				{
					zero2 += behaviour.rotate * inputWeight;
					num5 += inputWeight;
				}
			}
		}
		if (num3 <= 0f)
		{
			_binding.Release();
		}
		else if (_binding.TryBind(playerData))
		{
			CelPointLightBinding.LightState original = _binding.Original;
			float num6 = Mathf.Max(0f, 1f - num3);
			float num7 = Mathf.Max(1f, num3);
			clear = (clear + original.NearColor * num6) / num7;
			clear2 = (clear2 + original.FarColor * num6) / num7;
			num = (num + original.Intensity * num6) / num7;
			num2 = (num2 + original.Range * num6) / num7;
			zero = (zero + original.SmoothRange * num6) / num7;
			if (num4 > 0f)
			{
				vector = (vector + original.Position * Mathf.Max(0f, 1f - num4)) / Mathf.Max(1f, num4);
			}
			Quaternion rotation = original.LocalRotation;
			if (num5 > 0f)
			{
				rotation = Quaternion.Slerp(original.LocalRotation, Quaternion.Euler(zero2 / num5), Mathf.Clamp01(num5));
			}
			_binding.Apply(clear, clear2, num, num2, zero, vector, num4 > 0f, rotation, num5 > 0f);
			_binding.ClearError();
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		CelPointLightBinding binding = _binding;
		_binding = null;
		binding?.Dispose();
	}
}
