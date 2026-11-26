using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class Painter
{
	public LayerMask layer = -1;

	public bool snapToGrid = true;

	public bool showPoint = true;

	[Range(0f, 5f)]
	public float heightCheck = 1f;

	[Header("Brush")]
	[Range(0f, 30f)]
	public float brushRadius = 1f;

	[Range(0f, 90f)]
	public float brushSlopeLimt = 90f;

	public bool randomRotate = true;

	[Space(8f)]
	public bool brushIntensityOn = true;

	[Range(0f, 1f)]
	public float brushIntensity = 0.5f;

	[Space(8f)]
	public bool brushYOffsetOn;

	[Range(-1f, 1f)]
	public float brushYOffset;

	[Space(8f)]
	public bool modelScaleOn = true;

	[Space(8f)]
	public bool alginToGround;

	public Vector2 modelScale = new Vector2(1f, 1f);

	public bool erase { get; set; }

	public float minSpace { get; set; }

	public LayerData curLayer { get; set; }

	private List<Vector3> tempPoints { get; set; }

	public string outPath { get; set; }

	public Vector3 mousePos { get; set; }
}
