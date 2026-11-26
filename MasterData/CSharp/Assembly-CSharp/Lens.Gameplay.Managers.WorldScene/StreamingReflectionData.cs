using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class StreamingReflectionData : ScriptableObject
{
	[SerializeField]
	public List<ushort> blockAllIds;
}
