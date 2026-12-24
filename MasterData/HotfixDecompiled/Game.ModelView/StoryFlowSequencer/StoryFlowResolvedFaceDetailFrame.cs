namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedFaceDetailFrame
	{
		public readonly bool isValid;

		public readonly int faceDetailId;

		public readonly string assetKey;

		public readonly StoryFlowFaceDetailParams faceDetailParams;

		public bool hasFaceDetail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (string.IsNullOrEmpty(assetKey) ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = (isValid ? 2 : 0);
				}
			}
		}

		private StoryFlowResolvedFaceDetailFrame(bool isValid, int faceDetailId, string assetKey, StoryFlowFaceDetailParams faceDetailParams)
		{
			this.isValid = isValid;
			this.faceDetailId = faceDetailId;
			this.assetKey = assetKey;
			this.faceDetailParams = faceDetailParams;
		}

		public static StoryFlowResolvedFaceDetailFrame CreateSingle(int faceDetailId, string assetKey, in StoryFlowFaceDetailParams faceDetailParams)
		{
			return new StoryFlowResolvedFaceDetailFrame((byte)(1) != 0, faceDetailId, assetKey, faceDetailParams);
		}

		public static StoryFlowResolvedFaceDetailFrame CreateInvalid()
		{
			return new StoryFlowResolvedFaceDetailFrame((byte)(0) != 0, 0, null, default);
		}
	}
}
