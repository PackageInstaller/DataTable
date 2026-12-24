namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationClipDebugSnapshot
	{
		public readonly string poseName;

		public readonly int transitionIndex;

		public readonly int slotPort;

		public readonly AnimationClip clip;

		public readonly string clipName;

		public readonly float sampleTime;

		public readonly float inputWeight;

		public readonly StoryFlowAnimationSampleClock sampleClock;

		public readonly bool mirror;

		public StoryFlowAnimationClipDebugSnapshot(string poseName, int transitionIndex, int slotPort, AnimationClip clip, float sampleTime, float inputWeight, StoryFlowAnimationSampleClock sampleClock, bool mirror = false)
		{
			int num = 3;
			ref StoryFlowAnimationClipDebugSnapshot reference3 = default;
			ref StoryFlowAnimationClipDebugSnapshot reference = default;
			object obj = default;
			while (true)
			{
				ref StoryFlowAnimationClipDebugSnapshot reference2;
				string text;
				switch (num)
				{
				case 0:
					reference2 = ref reference3;
					text = ((UnityEngine.Object)(clip)).name;
					goto IL_007e;
				case 1:
					reference2 = ref reference3;
					text = "<none>";
					goto IL_007e;
				case 2:
					{
						reference.clipName = (string)obj;
						this.sampleTime = sampleTime;
						this.inputWeight = inputWeight;
						this.sampleClock = sampleClock;
						this.mirror = mirror;
						return;
					}
					IL_007e:
					obj = text;
					reference = ref reference2;
					num = 2;
					continue;
				}
				this.poseName = poseName;
				this.transitionIndex = transitionIndex;
				this.slotPort = slotPort;
				this.clip = clip;
				if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
				{
					reference3 = ref this;
					num = 1;
				}
				else
				{
					reference3 = ref this;
					num = 0;
				}
			}
		}
	}
}
