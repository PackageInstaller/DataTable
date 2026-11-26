namespace Lens.Gameplay.UI;

public struct CellTaskTabData
{
	public int tabId;

	public int order;

	public string txtNameOn;

	public string txtNameOff;

	public string txtNameSubOn;

	public string txtNameSubOff;

	public string txtIconOn;

	public string txtIconOff;

	public bool activeLine;

	public bool activeTraceOn;

	public bool activeTraceOff;

	public void SetActiveLine(bool isActive)
	{
		activeLine = isActive;
	}
}
