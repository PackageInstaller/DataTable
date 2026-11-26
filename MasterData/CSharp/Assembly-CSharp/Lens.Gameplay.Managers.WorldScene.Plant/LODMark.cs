using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class LODMark : MonoBehaviour
{
	[Serializable]
	public class Unit
	{
		public EQualityType grade;

		public float[] rates;

		public Renderer[] renderers;
	}

	public Unit[] units;

	private LODGroup lodGroup;

	protected void Start()
	{
		ApplyLod();
	}

	public void ApplyLod()
	{
		if (!lodGroup)
		{
			lodGroup = GetComponent<LODGroup>();
		}
		if (!lodGroup)
		{
			lodGroup = gameObject.AddComponent<LODGroup>();
		}
		EQualityType grade = DeviceGradingManager.PipelineQuality;
		if (Application.platform != RuntimePlatform.Android)
		{
			grade = EQualityType.High;
		}
		Unit unit = GetUnit(grade);
		LOD[] array = new LOD[unit.rates.Length];
		for (int i = 0; i < unit.rates.Length; i++)
		{
			float screenRelativeTransitionHeight = unit.rates[i];
			Renderer renderer = unit.renderers[i];
			array[i] = new LOD(screenRelativeTransitionHeight, new Renderer[1] { renderer });
		}
		lodGroup.SetLODs(array);
		lodGroup.RecalculateBounds();
	}

	public Unit GetUnit(EQualityType grade)
	{
		Unit[] array = units;
		foreach (Unit unit in array)
		{
			if (unit.grade == grade)
			{
				return unit;
			}
		}
		return units[0];
	}
}
