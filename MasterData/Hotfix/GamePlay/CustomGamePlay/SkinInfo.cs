using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class SkinInfo
{
	public int skinId;

	public int skinVariantId;

	public List<int> matList = new List<int>();
}
