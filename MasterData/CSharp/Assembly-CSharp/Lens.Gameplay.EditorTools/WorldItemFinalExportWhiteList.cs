using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.EditorTools;

[CreateAssetMenu(fileName = "WorldItemFinalExportWhiteList", menuName = "大世界/物件导出白名单")]
public class WorldItemFinalExportWhiteList : ScriptableObject
{
	public List<int> lodGroupWhiteList = new List<int>();

	public List<int> effectControlWhiteList = new List<int>();
}
