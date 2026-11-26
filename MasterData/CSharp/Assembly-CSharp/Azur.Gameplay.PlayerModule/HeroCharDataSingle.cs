using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class HeroCharDataSingle : IStoreData<CharDataSingle>
{
	public uint typeId;

	public List<uint> recordIds = new List<uint>();

	public void Populate(CharDataSingle data)
	{
		if (data.ShouldSerializeTypeId())
		{
			typeId = data.typeId;
		}
		if (data.recordIds != null)
		{
			for (int i = 0; i < data.recordIds?.Length; i++)
			{
				recordIds.Add(data.recordIds[i]);
			}
		}
	}
}
