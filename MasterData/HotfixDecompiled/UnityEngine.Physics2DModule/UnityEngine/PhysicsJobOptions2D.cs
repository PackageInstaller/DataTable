namespace UnityEngine
{
	[NativeClass("PhysicsJobOptions2D", "struct PhysicsJobOptions2D;")]
	[NativeHeader("Modules/Physics2D/Public/Physics2DSettings.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	public struct PhysicsJobOptions2D
	{
		private bool m_UseMultithreading;

		private bool m_UseConsistencySorting;

		private int m_InterpolationPosesPerJob;

		private int m_NewContactsPerJob;

		private int m_CollideContactsPerJob;

		private int m_ClearFlagsPerJob;

		private int m_ClearBodyForcesPerJob;

		private int m_SyncDiscreteFixturesPerJob;

		private int m_SyncContinuousFixturesPerJob;

		private int m_FindNearestContactsPerJob;

		private int m_UpdateTriggerContactsPerJob;

		private int m_IslandSolverCostThreshold;

		private int m_IslandSolverBodyCostScale;

		private int m_IslandSolverContactCostScale;

		private int m_IslandSolverJointCostScale;

		private int m_IslandSolverBodiesPerJob;

		private int m_IslandSolverContactsPerJob;
	}
}
