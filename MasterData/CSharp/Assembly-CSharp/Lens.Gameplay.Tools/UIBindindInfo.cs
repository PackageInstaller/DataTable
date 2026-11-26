using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Tools;

[Serializable]
public class UIBindindInfo
{
	public PathData pData;

	public List<BindingData> list = new List<BindingData>();
}
