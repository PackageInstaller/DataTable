using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceTreeLineData : IClass
{
	public int lineId;

	public Vector2 anchoredPosition;

	public List<PageHomeScienceMain.TechLinkPair> techLinkPairs;

	public int type;

	public float length;

	public bool hasStar;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		lineId = 0;
		techLinkPairs?.Clear();
		hasStar = false;
		type = 0;
		length = 0f;
	}
}
