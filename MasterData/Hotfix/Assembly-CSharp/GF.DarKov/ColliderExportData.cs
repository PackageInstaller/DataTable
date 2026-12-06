using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public class ColliderExportData
{
	public string sceneName;

	public string exportTime;

	public float cellSize;

	public int cellCountX;

	public int cellCountY;

	public int cellCountZ;

	public float[] originOffset;

	public int totalObjectCount;

	public int totalBoxCount;

	public ExportObjectData[] objects;

	public Vector3 OriginOffset => new Vector3(originOffset[0], originOffset[1], originOffset[2]);

	public ColliderExportData()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
