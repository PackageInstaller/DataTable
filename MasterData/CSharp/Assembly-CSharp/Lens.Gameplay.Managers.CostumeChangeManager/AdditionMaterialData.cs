using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AdditionMaterialData
{
	public string rendererName;

	public List<MaterialInfo> materials = new List<MaterialInfo>();
}
