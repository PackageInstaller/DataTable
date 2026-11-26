using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public struct UIRestoreData
{
	public string UIName;

	public UIOptions UIdata;

	public int OriginWorldId;

	public bool ClearOnReconnect;
}
