namespace StoryFlowSequencer
{
	public struct StoryFlowRootMotionTrackDebugSnapshot
	{
		public StoryFlowRootMotionTrack track;

		public GameObject actor;

		public float rootTime;

		public float previousEvaluatedRootTime;

		public float lastEvaluatedRootTime;

		public float evaluationDeltaTime;

		public bool detectedTimelineRewind;

		public int activeClipCount;

		public int runtimeStateCount;

		public bool hasLastSample;

		public string clipName;

		public bool clipMirror;

		public float clipStartTime;

		public float clipLength;

		public float localTime;

		public float weight;

		public float clipProgress;

		public float sampleTime;

		public float expectedSampleTime;

		public float sampleTimeError;

		public float assetCurveDuration;

		public float sourceStartTime;

		public float sourceEndTime;

		public bool hasAnchorSample;

		public float anchorSampleTime;

		public Vector3 anchorDeltaPosition;

		public Quaternion anchorDeltaRotation;

		public Vector3 sampleDeltaPosition;

		public Quaternion sampleDeltaRotation;

		public Vector3 relativeDeltaPosition;

		public Quaternion relativeDeltaRotation;

		public Vector3 originPosition;

		public Quaternion originRotation;

		public bool hasTargetState;

		public Vector3 targetPosition;

		public Quaternion targetRotation;

		public Vector3 actorPositionAtEvaluate;

		public Quaternion actorRotationAtEvaluate;

		public bool submittedTransform;

		public bool hasLastDeltaQuery;

		public bool lastDeltaQuerySucceeded;

		public float lastDeltaQueryFromTime;

		public float lastDeltaQueryToTime;

		public Vector3 lastDeltaQueryPosition;

		public Quaternion lastDeltaQueryRotation;
	}
}
