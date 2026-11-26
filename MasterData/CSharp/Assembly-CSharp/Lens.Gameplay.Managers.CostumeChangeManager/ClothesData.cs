using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ClothesData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public Vector3 posOffset { get; set; }

	public Vector3 rotOffset { get; set; }

	public Vector3 scale { get; set; }

	public ClothesControl.EClothesRegion regionName { get; set; }

	public string regionPath { get; set; }

	public string prefabPath { get; set; }

	public GameObject prefab { get; set; }

	public bool needCache { get; set; }

	public void OnReset()
	{
		posOffset = Vector3.zero;
		rotOffset = Vector3.zero;
		regionName = ClothesControl.EClothesRegion.None;
		regionPath = null;
		prefab = null;
	}

	public void Init()
	{
		posOffset = Vector3.zero;
		rotOffset = Vector3.zero;
		scale = Vector3.one;
		regionName = ClothesControl.EClothesRegion.None;
	}
}
