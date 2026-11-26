using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HomePetData : WorldEntityData
{
	private HomePet _petObject;

	public Vector3 birthPos;

	public Vector3 birthRot;

	public EntityManager.CreateHomePetData createHomePetData { get; private set; }

	public int StarColorId => createHomePetData.starColorId;

	public TDPet petConfig { get; private set; }

	public void SetCreateHomePetData(EntityManager.CreateHomePetData data)
	{
		createHomePetData = data;
	}

	public void SetPetObject(HomePet pet)
	{
		_petObject = pet;
	}

	public HomePet GetPetObject()
	{
		return _petObject;
	}

	public string GetModelPath()
	{
		return unitConfig.GetModelPath(createHomePetData.specialParam, createHomePetData.wearPetSkinId);
	}

	public string GetControllerPath(AnimatorControllerType controllerType)
	{
		return unitConfig.GetControllerPath((int)controllerType, createHomePetData.wearPetSkinId);
	}

	public void SetPetConfig(TDPet config)
	{
		petConfig = config;
		if (config != null && config.element != null)
		{
			for (int i = 0; i < config.element.Count; i++)
			{
				elementProperty.SetElementType(config.element.get_Item(i));
			}
		}
	}

	public Vector3 GetNextTarget(HomeGetNextTarget.ETargetKind targetKind, out Vector3 resultPetRotation, out bool hasError)
	{
		return _petObject.GetNextTarget(targetKind, out resultPetRotation, out hasError);
	}

	public Vector3 GetCanteenWalkBlock(out Vector3 resultPetRotation, out bool findPosition)
	{
		return _petObject.GetCanteenWalkBlock(out resultPetRotation, out findPosition);
	}

	public override void OnReset()
	{
		base.OnReset();
		_petObject = null;
	}
}
