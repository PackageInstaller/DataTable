namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldConfig(int handheldId, string prefabAssetKey, string handOverrideAssetKey, bool overwriteRightHand, bool overwriteLeftHand, string objectAnimationAssetKey, string anchorName, Vector3 positionOffset, Vector3 rotationOffset, Vector3 localScale, bool isReady)
	{
		public readonly int handheldId = handheldId;

		public readonly string prefabAssetKey = prefabAssetKey;

		public readonly string handOverrideAssetKey = handOverrideAssetKey;

		public readonly bool overwriteRightHand = overwriteRightHand;

		public readonly bool overwriteLeftHand = overwriteLeftHand;

		public readonly string objectAnimationAssetKey = objectAnimationAssetKey;

		public readonly string anchorName = anchorName;

		public readonly Vector3 positionOffset = positionOffset;

		public readonly Vector3 rotationOffset = rotationOffset;

		public readonly Vector3 localScale = localScale;

		public readonly bool isReady = isReady;

		public StoryFlowHandOverrideTargets handOverrideTargets
		{
			get
			{
				int num = 0;
				StoryFlowHandOverrideTargets storyFlowHandOverrideTargets = default;
				while (true)
				{
					switch (num)
					{
					default:
						storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)(0);
						if (overwriteRightHand)
						{
							num = 2;
							continue;
						}
						goto IL_0026;
					case 2:
						storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)((int)storyFlowHandOverrideTargets | ExprUtility.Xor((-2097817526), (-2097817525)));
						goto IL_0026;
					case 3:
						storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)ExprUtility.Or(((int)storyFlowHandOverrideTargets), (2));
						break;
					case 1:
						{
							if (overwriteLeftHand)
							{
								num = 3;
								continue;
							}
							break;
						}
						IL_0026:
						num = 1;
						continue;
					}
					break;
				}
				return storyFlowHandOverrideTargets;
			}
		}
	}
}
