using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using UnityEngine;

[Serializable]
[HideInConfigSelector]
public class RailLineMultiCollectionConfig : RailLineEditorConfigBase
{
	private Dictionary<int, float> _radiusList = new Dictionary<int, float>();

	public string name;

	public int startPos;

	public int endPos;

	public int count;

	public Vector3 offset;

	public ControlPointOffsetMode offsetMode;

	public string id;

	public string description;

	private void OpenSpawnerSelectionWindow()
	{
	}
}
