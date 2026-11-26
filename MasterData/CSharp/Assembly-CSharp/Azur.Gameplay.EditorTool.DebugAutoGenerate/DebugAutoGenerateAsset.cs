using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.DebugAutoGenerate;

[CreateAssetMenu(fileName = "DebugAutoGenerateAsset", menuName = "大世界/自动生成Debug物件配置文件", order = 51)]
public class DebugAutoGenerateAsset : ScriptableObject
{
	public List<DebugAutoGenerateItem> items = new List<DebugAutoGenerateItem>();
}
