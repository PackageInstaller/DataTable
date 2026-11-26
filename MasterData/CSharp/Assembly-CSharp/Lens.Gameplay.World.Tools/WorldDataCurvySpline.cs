using System;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class WorldDataCurvySpline : WorldDataObject
{
	[SerializeField]
	private CurvySpline curvySpline;

	public CurvySpline GetCurvySpline()
	{
		if (curvySpline == null)
		{
			curvySpline = gameObject.GetOrAddComponent<CurvySpline>();
		}
		return curvySpline;
	}

	public void InitCurvy()
	{
		GetCurvySpline();
		curvySpline.transform.ClearChildren();
		curvySpline.InsertAfter(null, transform.position);
	}
}
