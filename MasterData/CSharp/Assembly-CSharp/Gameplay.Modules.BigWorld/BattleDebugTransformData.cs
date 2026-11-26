using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld;

public class BattleDebugTransformData
{
	public Vector3 positon;

	public Quaternion rotation;

	public Dictionary<string, object> transformPropertyDic = new Dictionary<string, object>();
}
