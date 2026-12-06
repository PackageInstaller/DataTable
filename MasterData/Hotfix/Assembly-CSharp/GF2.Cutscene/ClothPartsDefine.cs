using System;
using System.Collections.Generic;

namespace GF2.Cutscene;

[Serializable]
public class ClothPartsDefine
{
	public List<ClothPartElement> ClothPartElements = new List<ClothPartElement>();

	private IEnumerable<ClothPartElement> EKEKAIDDADB()
	{
		yield return new ClothPartElement
		{
			PartGroupId = 1u,
			PartId = 1u
		};
	}
}
