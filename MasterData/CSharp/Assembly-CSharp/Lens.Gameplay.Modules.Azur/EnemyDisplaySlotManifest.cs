using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[CreateAssetMenu(fileName = "ast_display_slots_manifest.asset", menuName = "大世界/怪物槽位清单")]
public class EnemyDisplaySlotManifest : ScriptableObject
{
	public List<string> displaySlotNames = new List<string>();
}
