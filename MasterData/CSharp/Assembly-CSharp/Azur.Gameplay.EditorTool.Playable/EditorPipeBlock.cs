using System;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.EditorTool.Playable;

public class EditorPipeBlock
{
	public EditorPipeBlockType type;

	public bool canRotate;

	public bool lightened;

	public int originalRotate;

	public short currentRotate;

	public short connect => Rotate(originalRotate + currentRotate);

	public EditorPipeBlock(EditorPipeBlockType type, bool canRotate, short originalRotate, short currentRotate, bool lightened)
	{
		this.type = type;
		this.canRotate = canRotate;
		this.originalRotate = originalRotate;
		this.currentRotate = currentRotate;
		this.lightened = lightened;
	}

	public EditorPipeBlock(int data, bool canRotate)
	{
		type = (EditorPipeBlockType)((data >> 2) & 0xF);
		originalRotate = data & 3;
		currentRotate = 0;
		this.canRotate = canRotate;
		lightened = false;
	}

	private short Rotate(int direction)
	{
		short num = (short)type;
		int num2 = direction % 4;
		return (short)(((num >> num2) | (num << 4 - num2)) & 0xF);
	}

	private int GetReverseDirection(int direction)
	{
		return direction switch
		{
			0 => 2, 
			1 => 3, 
			2 => 0, 
			3 => 1, 
			_ => 0, 
		};
	}

	public bool IsConnected(EditorPipeBlock other, int direction)
	{
		if ((connect & (1 << direction)) != 0)
		{
			return (other.connect & (1 << GetReverseDirection(direction))) != 0;
		}
		return false;
	}

	public void Instantiate(Transform parent, Transform prefabList = null)
	{
		GameObject gameObject = new GameObject(Enum.GetName(typeof(EditorPipeBlockType), type));
		gameObject.GetOrAddComponent<RectTransform>();
		gameObject.GetOrAddComponent<HorizontalLayoutGroup>();
		gameObject.transform.SetParent(parent);
		gameObject.gameObject.GetOrAddComponent<PlayablePipeBlockEditor>().SetData((int)type, originalRotate, canRotate, prefabList);
	}
}
