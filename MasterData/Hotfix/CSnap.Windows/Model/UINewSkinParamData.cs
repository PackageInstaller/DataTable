namespace Model;

public struct UINewSkinParamData(int id, bool isNew, bool isRole)
{
	public int id = id;

	public bool isNew = isNew;

	public bool isRole = isRole;

	public int variantId = 0;

	public int variantIdx = 0;
}
