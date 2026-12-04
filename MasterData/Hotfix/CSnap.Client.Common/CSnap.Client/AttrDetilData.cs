namespace CSnap.Client;

public struct AttrDetilData
{
	public int roleId;

	public int type;

	public AttrDetilData SetUserData(int roleId, int type)
	{
		this.roleId = roleId;
		this.type = type;
		return this;
	}
}
