namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowResolvedCameraFrame
	{
		public readonly bool isValid;

		public readonly bool isBlend;

		public readonly IStoryFlowCameraHandle camA;

		public readonly IStoryFlowCameraHandle camB;

		public readonly float weightB;

		public readonly IStoryFlowCameraHandle singleCamera;

		private StoryFlowResolvedCameraFrame(bool isValid, bool isBlend, IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB, IStoryFlowCameraHandle singleCamera)
		{
			this.isValid = isValid;
			this.isBlend = isBlend;
			this.camA = camA;
			this.camB = camB;
			this.weightB = weightB;
			this.singleCamera = singleCamera;
		}

		public static StoryFlowResolvedCameraFrame CreateBlend(IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB)
		{
			int num = ((camA == null) ? 1 : 0);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = 0;
					break;
				default:
					num3 = ((camB != null) ? 1 : 0);
					break;
				case 2:
					return new StoryFlowResolvedCameraFrame((byte)num2 != 0, (byte)(1) != 0, camA, camB, weightB, null);
				}
				num2 = num3;
				num = 2;
			}
		}

		public static StoryFlowResolvedCameraFrame CreateSingle(IStoryFlowCameraHandle camera)
		{
			return new StoryFlowResolvedCameraFrame(camera != null, (byte)(0) != 0, null, null, 1913848805, camera);
		}

		public static StoryFlowResolvedCameraFrame CreateInvalid()
		{
			return default;
		}
	}
}
