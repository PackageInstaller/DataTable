using System;
using Azur.Gameplay.Core.Misc;
using AzurEngine.Streaming.BRG;
using Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

[Serializable]
public class BreakableItemData : BRGRenderData
{
	public float fracture = 1f;

	public float explodeTime;

	public float explosionTranslateEnergy = 4f;

	public float explosionRotationalEnergy = 1f;

	public float explosionMassInfluence = 0.5f;

	public float shrinkSpeed;

	public Vector3 explosionCenter = Vector3.zero;

	public Vector3 extraVelocity = Vector3.zero;

	public Vector3 acceleration = Vector3.zero;

	private Vector3 _explosionPoint;

	public override AoiPrototype Convert2BRGNativeData(int id, InstObj instObj)
	{
		AoiPrototype result = base.Convert2BRGNativeData(id, instObj);
		result.fracture = fracture;
		result.explodeTime = explodeTime;
		result.explosionCenter = explosionCenter;
		result.explosionTranslateEnergy = explosionTranslateEnergy;
		result.explosionRotationalEnergy = explosionRotationalEnergy;
		result.explosionMassInfluence = explosionMassInfluence;
		result.extraVelocity = extraVelocity;
		result.acceleration = acceleration;
		result.shrinkSpeed = shrinkSpeed;
		return result;
	}

	public override void OnGenerateDataStart(GameObject go)
	{
		if (go.TryGetComponent<FractureComponent>(out var component))
		{
			_explosionPoint = component.explosionPoint;
			explosionTranslateEnergy = component.explosionTranslateEnergy;
			explosionRotationalEnergy = component.explosionRotationalEnergy;
			explosionMassInfluence = component.explosionMassInfluence;
			shrinkSpeed = component.shrinkSpeed;
			extraVelocity = component.extraVelocity;
			acceleration = component.acceleration;
		}
	}

	public override void OnHandlePerRender(int lodIndex, int renderIndex, Renderer renderer)
	{
		if (lodIndex == 0 && renderIndex == 0)
		{
			explosionCenter = renderer.transform.InverseTransformPoint(_explosionPoint);
		}
	}

	public override void OnSaveMaterial(int lodIndex, int materialIndex, Material mat, ref string newMatName)
	{
		if (lodIndex == 0)
		{
			newMatName = StringTool.Concat(newMatName, "_lod0");
			mat.EnableKeyword("_FRACTURE_ON");
		}
	}
}
