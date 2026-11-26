using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellGroupTaskData
{
	public int tabId;

	public string txtNameOn;

	public string txtNameOff;

	public string txtMapOn;

	public string txtMapOff;

	public bool tacking;

	public bool activeRed;

	public Vector2 anchoredPosNameOn;

	public Vector2 anchoredPosNameOff;

	public bool activeLimitIcon;

	public double endTime;

	public bool showLimit;

	public string txtLimit;

	public int typeId;

	public Action<double> refreshRightPage;
}
