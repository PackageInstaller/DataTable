namespace Spine.Unity
{
	public interface ISkeletonRenderer : ISkeletonComponent, IHasModifyableSkeletonDataAsset, IHasSkeletonDataAsset, ISpineComponent, ISkeletonRendererEvents, IThreadedRenderer
	{
		ISkeletonAnimation Animation { get; set; }

		Dictionary<Slot, Material> CustomSlotMaterials { get; }

		bool EnableSeparatorSlots { get; set; }

		List<Slot> SeparatorSlots { get; }

		bool Freeze { get; }

		bool HasGenerateMeshOverride { get; }

		string InitialSkinName { get; set; }

		bool IsValid { get; }

		MeshGenerator.Settings MeshSettings { get; set; }

		UpdateMode UpdateMode { get; set; }

		UpdateMode UpdateWhenInvisible { get; set; }

		float MeshScale { get; }

		Vector2 MeshOffset { get; }

		Vector2 PhysicsPositionInheritanceFactor { get; set; }

		float PhysicsRotationInheritanceFactor { get; set; }

		event InstructionDelegate GenerateMeshOverride;

		event MeshGeneratorDelegate OnPostProcessVertices;

		void ClearSkeletonState();

		void ClearState();

		void Initialize(bool overwrite, bool quiet = false);

		void GatherTransformMovementForPhysics();

		void ApplyTransformMovementToPhysics();

		void AfterAnimationApplied(bool calledFromMainThread = true);

		CoroutineIterator AfterAnimationAppliedSplit(CoroutineIterator coroutineIterator);

		void LateUpdate();

		void UpdateMesh(bool calledFromMainThread = true);

		void UpdateMaterials();

		void FindAndApplySeparatorSlots(Func<string, bool> slotNamePredicate, bool clearExistingSeparators = true, bool updateStringArray = false);

		void FindAndApplySeparatorSlots(string startsWith, bool clearExistingSeparators = true, bool updateStringArray = false);

		void ReapplySeparatorSlotNames();
	}
}
