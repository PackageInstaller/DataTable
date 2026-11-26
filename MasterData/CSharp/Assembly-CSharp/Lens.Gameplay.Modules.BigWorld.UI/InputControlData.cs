using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[CreateAssetMenu(menuName = "CreateCustomAsset/InputControlData")]
public class InputControlData : ScriptableObject
{
	[NonReorderable]
	public List<Key> keys = new List<Key>();
}
