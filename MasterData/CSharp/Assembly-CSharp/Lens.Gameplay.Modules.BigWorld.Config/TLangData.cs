using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TLangData
{
	private Dictionary<string, string> m_array;

	public Dictionary<string, string> Value => m_array;
}
