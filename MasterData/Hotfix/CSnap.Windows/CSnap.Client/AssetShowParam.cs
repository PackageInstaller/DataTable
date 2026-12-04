using cfg.common;

namespace CSnap.Client;

public struct AssetShowParam(int id, FormationCamera tbCamera, FormationCamera tbAvatarData, TableUtils.WeaponSkinsLocationType eLocation, TableUtils.WeaponSkinsLocationType eRotary, FormationCamera tbTrailingData, bool isTimeLineShow = true)
{
	public int id = id;

	public FormationCamera tbCamera = tbCamera;

	public FormationCamera tbAvatarData = tbAvatarData;

	public TableUtils.WeaponSkinsLocationType eLocation = eLocation;

	public TableUtils.WeaponSkinsLocationType eRotary = eRotary;

	public FormationCamera tbTrailingData = tbTrailingData;

	public bool isTimeLineShow = isTimeLineShow;
}
