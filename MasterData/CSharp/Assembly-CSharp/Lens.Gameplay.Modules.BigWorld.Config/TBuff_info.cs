using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBuff_info
{
	public int id { get; private set; }

	public string note { get; private set; }

	public LangString name { get; private set; }

	public LangString desc { get; private set; }

	public int type { get; private set; }

	public string unitId { get; private set; }

	public string SpecialIcon { get; private set; }

	public int stages { get; private set; }

	public int times { get; private set; }

	public int displaypriority { get; private set; }
}
