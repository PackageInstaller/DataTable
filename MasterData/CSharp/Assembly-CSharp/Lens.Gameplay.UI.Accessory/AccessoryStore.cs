using System.Collections.Generic;
using Lens.Gameplay.UI.Accessory.Data;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Accessory;

public class AccessoryStore : BaseStore, IStoreData<SCUpdateOrnament>
{
	private Dictionary<int, Lens.Gameplay.UI.Accessory.Data.Accessory> m_AccessoryDict;

	public void Populate(SCUpdateOrnament data)
	{
	}

	public override void Initialize()
	{
		m_AccessoryDict = new Dictionary<int, Lens.Gameplay.UI.Accessory.Data.Accessory>();
	}

	public override void Clear()
	{
		m_AccessoryDict.Clear();
	}
}
