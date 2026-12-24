namespace Animancer
{
	public struct WeightedMaskMixerJob : IAnimationJob
	{
		public NativeArray<TransformStreamHandle> boneTransforms;

		public NativeArray<float> boneWeights;

		readonly void IAnimationJob.ProcessRootMotion(AnimationStream stream)
		{
			AnimationStream inputStream = stream.GetInputStream(0);
			AnimationStream inputStream2 = stream.GetInputStream(1);
			if (inputStream2.isValid)
			{
				float inputWeight = stream.GetInputWeight(1);
				Vector3 velocity = Vector3.LerpUnclamped(inputStream.velocity, inputStream2.velocity, inputWeight);
				Vector3 angularVelocity = Vector3.LerpUnclamped(inputStream.angularVelocity, inputStream2.angularVelocity, inputWeight);
				stream.velocity = velocity;
				stream.angularVelocity = angularVelocity;
			}
			else
			{
				stream.velocity = inputStream.velocity;
				stream.angularVelocity = inputStream.angularVelocity;
			}
		}

		readonly void IAnimationJob.ProcessAnimation(AnimationStream stream)
		{
			AnimationStream inputStream = stream.GetInputStream(0);
			AnimationStream inputStream2 = stream.GetInputStream(1);
			if (inputStream2.isValid)
			{
				float inputWeight = stream.GetInputWeight(1);
				int length = boneTransforms.Length;
				for (int i = 0; i < length; i++)
				{
					TransformStreamHandle transformStreamHandle = boneTransforms[i];
					float t = inputWeight * boneWeights[i];
					Vector3 localPosition = transformStreamHandle.GetLocalPosition(inputStream);
					Vector3 localPosition2 = transformStreamHandle.GetLocalPosition(inputStream2);
					transformStreamHandle.SetLocalPosition(stream, Vector3.LerpUnclamped(localPosition, localPosition2, t));
					Quaternion localRotation = transformStreamHandle.GetLocalRotation(inputStream);
					Quaternion localRotation2 = transformStreamHandle.GetLocalRotation(inputStream2);
					transformStreamHandle.SetLocalRotation(stream, Quaternion.SlerpUnclamped(localRotation, localRotation2, t));
				}
			}
			else
			{
				int length2 = boneTransforms.Length;
				for (int j = 0; j < length2; j++)
				{
					TransformStreamHandle transformStreamHandle2 = boneTransforms[j];
					transformStreamHandle2.SetLocalPosition(stream, transformStreamHandle2.GetLocalPosition(inputStream));
					transformStreamHandle2.SetLocalRotation(stream, transformStreamHandle2.GetLocalRotation(inputStream));
				}
			}
		}
	}
}
