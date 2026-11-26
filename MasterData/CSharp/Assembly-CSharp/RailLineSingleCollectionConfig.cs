using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using UnityEngine;

[Serializable]
[HideInConfigSelector]
public class RailLineSingleCollectionConfig : RailLineEditorConfigBase
{
	private Dictionary<int, float> _radiusList = new Dictionary<int, float>();

	public string name;

	public int pos;

	public Vector3 offset;

	public ControlPointOffsetMode offsetMode;

	public string id;

	public string description;

	private void OpenSpawnerSelectionWindow()
	{
	}
}
