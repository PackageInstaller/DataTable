using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_obj : ITable
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public string tip { get; private set; }

	public int type { get; private set; }

	public string objName { get; private set; }

	public int unitId { get; private set; }

	public int weight { get; private set; }

	public string icon { get; private set; }

	public int sievingType { get; private set; }

	public int objTemplate { get; private set; }

	public int worldDifficultyObjLevel { get; private set; }

	public int battleObjectType { get; private set; }

	public List<float> objHeight { get; private set; }

	public int funcNpcType { get; private set; }

	public LangString funcNpcTitle { get; private set; }

	public int battleFieldItemId { get; private set; }

	public float disappearTime { get; private set; }

	public int lookOrder { get; private set; }

	public int objKind { get; private set; }

	public float nameScale { get; private set; }

	public int nameHiden { get; private set; }

	public int tag { get; private set; }
}
