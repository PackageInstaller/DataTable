namespace Lens.Gameplay.UI.Product;

public interface IProduceTargetCell
{
	int GetId();

	void SetSelected(bool selected);

	void MarkNewRedDotAsRead();

	void RefreshTraceTaskNode(int traceTaskId);

	void HideTraceTaskNode();
}
