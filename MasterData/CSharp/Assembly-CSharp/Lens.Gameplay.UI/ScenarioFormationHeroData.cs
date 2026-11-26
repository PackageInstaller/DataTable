namespace Lens.Gameplay.UI;

public struct ScenarioFormationHeroData(ulong hGuid, int hConfigId, ulong pGuid, int pConfigId, bool pisMainCtrl = false)
{
	public ulong heroGuid = hGuid;

	public bool isMainCtrl = pisMainCtrl;

	public int lv = 1;

	public int heroConfigId = hConfigId;

	public ulong petGuid = pGuid;

	public int petLv = 1;

	public int petConfigId = pConfigId;
}
