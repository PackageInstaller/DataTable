using System;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

[Serializable]
public class Unit
{
	public GameObject prefab;

	public GameObject cutPrefab;

	public bool usingOffset;

	public Vector3 offset;

	public Vector2 heightShift;

	public Vector3 scaleA;

	public Vector3 scaleB;

	public Vector3 rotationA;

	public Vector3 rotationB;

	public float density = 0.5f;

	public bool densityOpened;

	public string densityGroup;

	public bool tick;

	public float brushIntensity = 1f;

	public float brushSize = 1f;

	public int angleLimit = 90;

	public bool slopAngle = true;

	public bool onlyTransform;

	public bool onlyAlign;

	public PrefabType prefabType;

	public LayerMask layerMask = 20480;

	public bool packed;

	public UnitPresetParam[] presets = new UnitPresetParam[0];

	[HideInInspector]
	public int currentPresetIndex;

	public void Paste(Unit unit)
	{
		usingOffset = unit.usingOffset;
		offset = unit.offset;
		heightShift = unit.heightShift;
		scaleA = unit.scaleA;
		scaleB = unit.scaleB;
		rotationA = unit.rotationA;
		rotationB = unit.rotationB;
		density = unit.density;
		densityOpened = unit.densityOpened;
		densityGroup = unit.densityGroup;
		brushIntensity = unit.brushIntensity;
		brushSize = unit.brushSize;
		angleLimit = unit.angleLimit;
		slopAngle = unit.slopAngle;
		onlyTransform = unit.onlyTransform;
		onlyAlign = unit.onlyAlign;
		prefabType = unit.prefabType;
		layerMask = unit.layerMask;
	}
}
