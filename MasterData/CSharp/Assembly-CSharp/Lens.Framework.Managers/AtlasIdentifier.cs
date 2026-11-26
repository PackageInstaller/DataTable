using UnityEngine;

namespace Lens.Framework.Managers;

public class AtlasIdentifier
{
	public int padding;

	public EAtlasGear gear;

	public EAtlasLogicType logicType;

	public FilterMode filterMode;

	public bool isLinear;

	public Vector2Int GetSize()
	{
		Vector2Int result = Vector2Int.zero;
		switch (gear)
		{
		case EAtlasGear.Size_512:
			result = new Vector2Int(512, 512);
			break;
		case EAtlasGear.Size_1024:
			result = new Vector2Int(1024, 1024);
			break;
		case EAtlasGear.Size_2048:
			result = new Vector2Int(2048, 2048);
			break;
		case EAtlasGear.Size_4096:
			result = new Vector2Int(4096, 4096);
			break;
		}
		return result;
	}
}
