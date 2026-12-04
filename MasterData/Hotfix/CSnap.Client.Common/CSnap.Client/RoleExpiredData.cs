namespace CSnap.Client;

public class RoleExpiredData
{
	public int roleId;

	public int skinId;

	public int weaponSkinId;

	public int weaponVariantId;

	public ulong weaponVariantGuid;

	public RoleExpiredData(int roleId, int skinId = 0, int weaponSkinId = 0, int weaponVariantId = 0, ulong weaponVariantGuid = 0uL)
	{
		this.roleId = roleId;
		this.skinId = skinId;
		this.weaponSkinId = weaponSkinId;
		this.weaponVariantId = weaponVariantId;
		this.weaponVariantGuid = weaponVariantGuid;
	}
}
