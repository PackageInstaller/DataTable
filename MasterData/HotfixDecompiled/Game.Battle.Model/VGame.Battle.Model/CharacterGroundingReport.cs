namespace VGame.Battle.Model
{
	public struct CharacterGroundingReport
	{
		public bool FoundAnyGround;

		public bool IsStableOnGround;

		public bool SnappingPrevented;

		public TSVector GroundNormal;

		public TSVector InnerGroundNormal;

		public TSVector OuterGroundNormal;

		public TSVector GroundPoint;

		public void CopyFrom(CharacterTransientGroundingReport transientGroundingReport)
		{
			FoundAnyGround = transientGroundingReport.FoundAnyGround;
			IsStableOnGround = transientGroundingReport.IsStableOnGround;
			SnappingPrevented = transientGroundingReport.SnappingPrevented;
			GroundNormal = transientGroundingReport.GroundNormal;
			InnerGroundNormal = transientGroundingReport.InnerGroundNormal;
			OuterGroundNormal = transientGroundingReport.OuterGroundNormal;
			GroundPoint = TSVector.zero;
		}
	}
}
