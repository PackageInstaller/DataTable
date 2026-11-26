using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class RangeFilterTypeMovePointData
{
	public int id;

	public string templateName;

	public string desc;

	public float range;

	public Vector3 centerPoint;

	[SerializeReference]
	public FilterTypeBase filterType;

	public List<RangeFilterPointData> pointDataList = new List<RangeFilterPointData>();

	private void Clear()
	{
		filterType = null;
	}
}
