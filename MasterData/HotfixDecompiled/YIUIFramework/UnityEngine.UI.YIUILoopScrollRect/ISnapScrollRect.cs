namespace UnityEngine.UI.YIUILoopScrollRect
{
	public interface ISnapScrollRect
	{
		SnapScrollController SnapController { get; }

		SnapScrollSettings SnapSettings { get; }

		int SnapItemStart { get; }

		int SnapItemEnd { get; }

		int SnapTotalCount { get; }

		int SnapChildCount { get; }

		bool SnapDragging { get; }

		bool SnapIsHorizontal { get; }

		float CurrentVelocityAlongAxis { get; }

		float ContentMainPos { get; }

		float ComputeCenterOffset(int childIndex);

		float GetItemMainSize(int childIndex);

		float GetViewMainSize();

		void MoveContentScalar(float scalar);

		void StopInertia();
	}
}
