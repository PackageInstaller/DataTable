using System;
using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PageQTELineData : UIOptions
{
	public bool isVertical = true;

	public float length;

	public float speedNormal;

	public float speedEnd;

	public float uiCloseTimeSec;

	public float keyStarPos;

	public List<float> blockWidth = new List<float>();

	public List<float> blockPos = new List<float>();

	public List<string> blockNames = new List<string>();

	public Action onSuccess;

	public Action onFail;
}
