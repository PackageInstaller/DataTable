using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class HomeShowPetData : WorldEntityData
{
	public TDPet PetConfig { get; private set; }

	public EntityManager.CreateHomePetData createHomePetData { get; private set; }

	public int StarColorId => createHomePetData.starColorId;

	public void SetCreateHomeShowPetData(EntityManager.CreateHomePetData data)
	{
		createHomePetData = data;
		PetConfig = TDBaseTable<TDPetTable, TDPet, int>.GetData(createHomePetData.configID);
		if (PetConfig != null && PetConfig.element != null)
		{
			for (int i = 0; i < PetConfig.element.Count; i++)
			{
				elementProperty.SetElementType(PetConfig.element.get_Item(i));
			}
		}
	}

	public string GetModelPath()
	{
		return unitConfig.GetModelPath(createHomePetData.specialParam, createHomePetData.wearPetSkinId);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
