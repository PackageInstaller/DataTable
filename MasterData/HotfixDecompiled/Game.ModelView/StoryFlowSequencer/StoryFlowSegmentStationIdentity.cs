namespace StoryFlowSequencer
{
	public readonly struct StoryFlowSegmentStationIdentity : IEquatable<StoryFlowSegmentStationIdentity>
	{
		public readonly StoryFlowPlacementPreset placementPreset;

		public readonly string sceneAnchorName;

		public readonly bool hasAnchorWorldPose;

		public readonly string anchorSceneName;

		public readonly long anchorWorldPosXMm;

		public readonly long anchorWorldPosYMm;

		public readonly long anchorWorldPosZMm;

		public bool isValid => (UnityEngine.Object)(placementPreset) != (UnityEngine.Object)(null);

		public StoryFlowSegmentStationIdentity(StoryFlowPlacementPreset placementPreset, string sceneAnchorName, bool hasAnchorWorldPose, string anchorSceneName, Vector3 anchorWorldPosition)
		{
			this.placementPreset = placementPreset;
			this.sceneAnchorName = sceneAnchorName;
			this.hasAnchorWorldPose = hasAnchorWorldPose;
			this.anchorSceneName = anchorSceneName;
			anchorWorldPosXMm = StoryFlowQuantizeUtility.ToThousandths((anchorWorldPosition.x));
			anchorWorldPosYMm = StoryFlowQuantizeUtility.ToThousandths((anchorWorldPosition.y));
			anchorWorldPosZMm = StoryFlowQuantizeUtility.ToThousandths((anchorWorldPosition.z));
		}

		public bool Equals(StoryFlowSegmentStationIdentity other)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if ((object)placementPreset == other.placementPreset)
					{
						num = 0;
						break;
					}
					goto IL_014c;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((!hasAnchorWorldPose) ? 8 : 4);
					break;
				case 1:
					if (anchorWorldPosXMm == other.anchorWorldPosXMm)
					{
						num = 10;
						break;
					}
					goto IL_012c;
				case 10:
					if (anchorWorldPosYMm == other.anchorWorldPosYMm)
					{
						num = 5;
						break;
					}
					goto IL_012c;
				case 0:
					if (string.Equals(sceneAnchorName, other.sceneAnchorName, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 3;
						break;
					}
					goto IL_014c;
				case 5:
					return anchorWorldPosZMm == other.anchorWorldPosZMm;
				case 3:
					if (hasAnchorWorldPose == other.hasAnchorWorldPose)
					{
						num = 7;
						break;
					}
					goto IL_014c;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if (string.Equals(anchorSceneName, other.anchorSceneName, (StringComparison)(4)))
					{
						num = 1;
						break;
					}
					goto IL_012c;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_012c:
					num = 6;
					break;
					IL_014c:
					num = 9;
					break;
				}
			}
		}

		public unsafe override bool Equals(object obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					StoryFlowSegmentStationIdentity storyFlowSegmentStationIdentity = (StoryFlowSegmentStationIdentity)obj;
					return ((StoryFlowSegmentStationIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowSegmentStationIdentity));
				}
				default:
					num = ((obj is StoryFlowSegmentStationIdentity) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return HashCode.Combine(placementPreset, sceneAnchorName, hasAnchorWorldPose);
				case 2:
					return HashCode.Combine(placementPreset, sceneAnchorName, hasAnchorWorldPose, anchorSceneName, anchorWorldPosXMm, anchorWorldPosYMm, anchorWorldPosZMm);
				}
				num = (hasAnchorWorldPose ? 2 : 0);
			}
		}
	}
}
