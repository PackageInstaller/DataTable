using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CFightAttrOne : IStoreData<FightAttrOne>
{
	public int attrId;

	public long attrValue;

	public void Populate(FightAttrOne data)
	{
		attrId = data.attrId;
		attrValue = data.attrVal;
	}
}
