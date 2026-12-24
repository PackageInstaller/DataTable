namespace VGame.Mono.RigConstraint
{
	internal interface IRigCollisionIKProvider
	{
		void OnCollisionIKToggleChanged(bool enabled);

		void ResetCollisionState();
	}
}
