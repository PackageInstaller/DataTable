namespace VGame.Battle.Model
{
	public struct CharacterTransientGroundingReport
	{
		public bool FoundAnyGround;

		public bool IsStableOnGround;

		public bool SnappingPrevented;

		public TSVector GroundNormal;

		public TSVector InnerGroundNormal;

		public TSVector OuterGroundNormal;

		public void CopyFrom(CharacterGroundingReport groundingReport)
		{
			FoundAnyGround = groundingReport.FoundAnyGround;
			IsStableOnGround = groundingReport.IsStableOnGround;
			SnappingPrevented = groundingReport.SnappingPrevented;
			GroundNormal = groundingReport.GroundNormal;
			InnerGroundNormal = groundingReport.InnerGroundNormal;
			OuterGroundNormal = groundingReport.OuterGroundNormal;
		}
	}
}
