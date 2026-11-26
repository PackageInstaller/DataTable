using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceTreeItemData : IClass
{
	public int techTreeId;

	public int gridX;

	public int gridY;

	public PageHomeScienceMain.TechTreeNodeType type;

	public Vector2 anchoredPosition;

	public int level;

	public bool isOpened;

	public bool IsNode1Lock;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		techTreeId = 0;
		gridX = 0;
		gridY = 0;
		type = PageHomeScienceMain.TechTreeNodeType.None;
		level = 0;
		isOpened = false;
		IsNode1Lock = false;
	}
}
