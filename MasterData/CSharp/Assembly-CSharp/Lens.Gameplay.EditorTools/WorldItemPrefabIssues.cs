using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.EditorTools;

public class WorldItemPrefabIssues : ScriptableObject
{
	public List<ProgramAssetIssue> issues = new List<ProgramAssetIssue>();
}
