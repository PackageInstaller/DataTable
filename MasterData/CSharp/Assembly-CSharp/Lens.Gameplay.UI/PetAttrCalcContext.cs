using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class PetAttrCalcContext
{
	public ulong guid;

	public int lv;

	public int configId;

	public ulong heroId;

	public bool isKiboArena;

	internal Dictionary<int, double> comprehensionFactorOverride;

	public PetData petData;

	public bool isPreview;

	public void SetComprehensionFactorOverride(int attrId, double factor)
	{
		if (comprehensionFactorOverride == null)
		{
			comprehensionFactorOverride = new Dictionary<int, double>();
		}
		comprehensionFactorOverride.set_Item(attrId, factor);
	}

	public void Resolve(PetData data)
	{
		petData = data;
		isPreview = lv != data.lv || configId != data.configId || heroId != data.heroId || isKiboArena || comprehensionFactorOverride != null;
	}

	public static PetAttrCalcContext Create(PetData data)
	{
		PetAttrCalcContext petAttrCalcContext = new PetAttrCalcContext();
		petAttrCalcContext.guid = data.guid;
		petAttrCalcContext.lv = data.lv;
		petAttrCalcContext.configId = data.configId;
		petAttrCalcContext.heroId = data.heroId;
		petAttrCalcContext.isKiboArena = false;
		petAttrCalcContext.Resolve(data);
		return petAttrCalcContext;
	}
}
