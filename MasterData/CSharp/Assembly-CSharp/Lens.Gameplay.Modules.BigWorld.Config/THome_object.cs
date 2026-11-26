using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class THome_object : ITable
{
	public int id { get; private set; }

	public string objName { get; private set; }

	public string objResouce { get; private set; }

	public string objIcon { get; private set; }

	public string objDesc { get; private set; }

	public List<int> homeItemSize { get; private set; }

	public List<float> objOffset { get; private set; }

	public List<float> objSize { get; private set; }

	public List<int> petAreaSize { get; private set; }

	public List<float> objNameOffset { get; private set; }

	public List<float> buildingLens { get; private set; }
}
