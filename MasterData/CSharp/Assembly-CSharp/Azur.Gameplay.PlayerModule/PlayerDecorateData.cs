using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerDecorateData : IStoreData<ClothesInfo>
{
	public List<int> decorates = new List<int>();

	public void Populate(ClothesInfo data)
	{
		if (data.parts == null)
		{
			return;
		}
		decorates.Clear();
		foreach (PartInfo part in data.parts)
		{
			decorates.Add((int)part.id);
		}
	}

	public void Clear()
	{
		decorates.Clear();
	}
}
