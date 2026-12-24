namespace VGame.Battle.Model
{
	public struct HitStabilityReport
	{
		public bool IsStable;

		public bool FoundInnerNormal;

		public TSVector InnerNormal;

		public bool FoundOuterNormal;

		public TSVector OuterNormal;

		public bool ValidStepDetected;

		public bool LedgeDetected;

		public bool IsOnEmptySideOfLedge;

		public FP DistanceFromLedge;

		public bool IsMovingTowardsEmptySideOfLedge;

		public TSVector LedgeGroundNormal;

		public TSVector LedgeRightDirection;

		public TSVector LedgeFacingDirection;
	}
}
