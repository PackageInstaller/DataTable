using System;

namespace UnityEngine.Rendering.Azur;

public class CubemapCloud
{
	[Serializable]
	public class Layer_Input
	{
		[Curve(0f, 0f, 1f, 1f)]
		public AnimationCurve alpha = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		[Curve(0f, -7f, 1f, 14f)]
		public AnimationCurve horizontalShift = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, -7f, 1f, 14f)]
		public AnimationCurve horizontalSpeed = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, -0.5f, 1f, 0.75f)]
		public AnimationCurve verticalShift = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, -0.1f, 1f, 0.2f)]
		public AnimationCurve verticalMotion = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		public void Evaluate(Layer_Output output, float animTime)
		{
			output.alpha = alpha.Evaluate(animTime);
			output.horizontalShift = horizontalShift.Evaluate(animTime);
			output.horizontalSpeed = horizontalSpeed.Evaluate(animTime);
			output.verticalShift = verticalShift.Evaluate(animTime);
			output.verticalMotion = verticalMotion.Evaluate(animTime);
		}
	}

	[Serializable]
	public class Layer_Output
	{
		public float alpha;

		public float horizontalShift;

		public float horizontalSpeed;

		public float verticalShift;

		public float verticalMotion;

		public void Mul(float mul)
		{
			alpha *= mul;
			horizontalShift *= mul;
			horizontalSpeed *= mul;
			verticalShift *= mul;
			verticalMotion *= mul;
		}

		public void Mix(Layer_Output output, float weight)
		{
			alpha += output.alpha * weight;
			horizontalShift += output.horizontalShift * weight;
			horizontalSpeed += output.horizontalSpeed * weight;
			verticalShift += output.verticalShift * weight;
			verticalMotion += output.verticalMotion * weight;
		}
	}
}
