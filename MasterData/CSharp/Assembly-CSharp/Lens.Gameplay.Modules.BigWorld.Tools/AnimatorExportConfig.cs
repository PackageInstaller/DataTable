using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools;

[CreateAssetMenu(fileName = "Data", menuName = "CreateCustomAsset/ScriptableObjects/SpawnManger")]
public class AnimatorExportConfig : ScriptableObject
{
	public List<string> blendTreeRelationshipDic = new List<string>();
}
