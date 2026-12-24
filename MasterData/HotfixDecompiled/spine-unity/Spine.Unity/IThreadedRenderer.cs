namespace Spine.Unity
{
	public interface IThreadedRenderer
	{
		bool IsUpdatedExternally { get; set; }

		bool RequiresMeshBufferAssignmentMainThread { get; }

		void UpdateMeshAndMaterialsToBuffers();

		void MainThreadPrepareLateUpdateInternal();

		void LateUpdateImplementation(bool calledFromMainThread);
	}
}
