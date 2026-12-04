using CSnap.Core;

namespace CustomGamePlay;

public class CombatPlayerSpawnParameters : BasePlayerPawnSpawnParameters
{
	public string PlayerName;

	public VersionList<RoleInfo> RoleDatas = new VersionList<RoleInfo>();

	public PlayerEquipBags EquipBags = new PlayerEquipBags();

	public bool IsVip;

	public int MainRoleIndex;

	public int NameplateId;

	public int AFKCheck;

	protected override void OnReset()
	{
		base.OnReset();
		MainRoleIndex = 0;
		PlayerName = string.Empty;
		RoleDatas.Clear();
		EquipBags.ItemBag.Clear();
		IsVip = false;
		NameplateId = 0;
		AFKCheck = 0;
	}
}
