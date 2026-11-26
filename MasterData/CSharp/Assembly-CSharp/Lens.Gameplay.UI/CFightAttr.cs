using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CFightAttr : IStoreData<FightAttr>
{
	private Dictionary<int, CFightAttrOne> attrList = new Dictionary<int, CFightAttrOne>();

	public void Populate(FightAttr data)
	{
		attrList.Clear();
		List<FightAttrOne> list = data?.attrs;
		if (list == null)
		{
			return;
		}
		foreach (FightAttrOne item in list)
		{
			CFightAttrOne cFightAttrOne = new CFightAttrOne();
			cFightAttrOne.Populate(item);
			attrList.Add(cFightAttrOne.attrId, cFightAttrOne);
		}
	}
}
