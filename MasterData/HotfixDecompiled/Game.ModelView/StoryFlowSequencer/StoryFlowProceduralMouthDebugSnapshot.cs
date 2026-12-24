namespace StoryFlowSequencer
{
	public readonly struct StoryFlowProceduralMouthDebugSnapshot(int submissionCount, bool channelActive, int winnerDialogueId, float outputWeight, float faceMouthYieldWeight, string closeBsName, float closeMaxWeight, float outputVolume, bool transitionActive, float transitionNormalizedTime, float smoothVolume, float smoothRatioA)
	{
		public readonly int submissionCount = submissionCount;

		public readonly bool channelActive = channelActive;

		public readonly int winnerDialogueId = winnerDialogueId;

		public readonly float outputWeight = outputWeight;

		public readonly float faceMouthYieldWeight = faceMouthYieldWeight;

		public readonly string closeBsName = closeBsName;

		public readonly float closeMaxWeight = closeMaxWeight;

		public readonly float outputVolume = outputVolume;

		public readonly bool transitionActive = transitionActive;

		public readonly float transitionNormalizedTime = transitionNormalizedTime;

		public readonly float smoothVolume = smoothVolume;

		public readonly float smoothRatioA = smoothRatioA;
	}
}
