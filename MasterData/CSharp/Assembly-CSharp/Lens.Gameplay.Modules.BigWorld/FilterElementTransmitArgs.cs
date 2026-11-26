namespace Lens.Gameplay.Modules.BigWorld;

public class FilterElementTransmitArgs : BaseTransmitArgs
{
	public enum EFilterStatus
	{
		Add,
		Remove,
		Once
	}

	public int configId;

	public ulong uniqueId;

	public EFilterStatus status;

	public IElement element;

	public int layers;

	public int tag;

	public bool isFiltered;

	public override void OnReset()
	{
		configId = 0;
		uniqueId = 0uL;
		element = null;
		layers = 0;
		tag = 0;
		isFiltered = false;
		base.OnReset();
	}
}
