using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Runtime;

[Serializable]
public class FsmRecordFile
{
	public int version = 1;

	public List<NewFsmRecordData> records = new List<NewFsmRecordData>();
}
