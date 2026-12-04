using CSnap.UIFramework;

namespace Model;

public class SkinShowData : IParameterData
{
	public NormalSkinType SkinType;

	public int id;

	public int variantId;

	public int variantIdx;

	public bool isGet;

	public SkinShowData(NormalSkinType skinType, int id, bool isGet = false)
	{
		SkinType = skinType;
		this.id = id;
		this.isGet = isGet;
	}
}
