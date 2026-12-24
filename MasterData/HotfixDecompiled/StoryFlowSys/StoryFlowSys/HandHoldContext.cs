namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class HandHoldContext
	{
		public GameObject clipRelevanceHandHoldObject;

		public GameObject clipRelevanceHandHanging;

		public HandHoldState clipRelevanceHandheldState;

		public HandHoldState prevClipRelevanceHandheldState;

		public GameObject bodyRelevanceHandHoldObject;

		public GameObject bodyRelevanceHandHanging;

		public HandHoldState bodyRelevanceHandheldState;

		public HandHoldState prevBodyRelevanceHandheldState;

		[NonSerialized]
		public object clipRelevanceOwner;

		[NonSerialized]
		public bool clipRelevancePendingRelease;

		[NonSerialized]
		public int clipRelevancePendingSequence;

		[NonSerialized]
		public List<Renderer> clipRelevanceHiddenRenderers;
	}
}
