namespace CSnap.Client;

public class SkinData
{
	public int Id;

	public bool IsRoleSkin;

	public int roleId;

	public int type;

	public SkinData(int Id, bool isRoleSkin, int roleId, int type = 0)
	{
		this.Id = Id;
		IsRoleSkin = isRoleSkin;
		this.roleId = roleId;
		this.type = type;
	}
}
