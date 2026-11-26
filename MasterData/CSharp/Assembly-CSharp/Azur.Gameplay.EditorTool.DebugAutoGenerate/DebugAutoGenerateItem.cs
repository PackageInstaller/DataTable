using System;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.DebugAutoGenerate;

[Serializable]
public class DebugAutoGenerateItem
{
	public int spawnerID;

	public int extendID;

	public int numX = 1;

	public int numY = 1;

	public int numZ = 1;

	public Vector3 startPosition;

	public Vector3 endPosition;
}
