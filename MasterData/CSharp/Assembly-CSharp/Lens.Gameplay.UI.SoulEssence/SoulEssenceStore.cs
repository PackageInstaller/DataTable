using System.Collections.Generic;
using Lens.Gameplay.UI.SoulEssence.Data;

namespace Lens.Gameplay.UI.SoulEssence;

public class SoulEssenceStore : BaseStore
{
	private Dictionary<int, SoulEssenceItem> m_soulEssenceItemsDict;

	public override void Initialize()
	{
		m_soulEssenceItemsDict = new Dictionary<int, SoulEssenceItem>();
	}

	public override void Clear()
	{
		m_soulEssenceItemsDict.Clear();
	}

	public SoulEssenceItem GetSoulEssence(int guid)
	{
		return m_soulEssenceItemsDict.get_Item(guid);
	}
}
