using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.Filter;

public static class FilterCollectionCreateDataFactory
{
	public static BaseFilterCollectionCreateData MakeCreateData(FilterCollectionData instanceData, FilterCollectionData templateData)
	{
		if (instanceData == null || instanceData.collectionType == EFilterCollectionType.None)
		{
			return MakeCreateData(templateData);
		}
		return MakeCreateData(instanceData);
	}

	public static BaseFilterCollectionCreateData MakeCreateData(FilterCollectionData data)
	{
		if (data == null)
		{
			MJLog.LogError("Make FilterCollectionCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		switch (data.collectionType)
		{
		case EFilterCollectionType.NumIndividuals:
		{
			NumIndividualsFilterCollectionCreateData numIndividualsFilterCollectionCreateData = ClassManager.Get<NumIndividualsFilterCollectionCreateData>();
			numIndividualsFilterCollectionCreateData.quantity = data.quantity;
			return numIndividualsFilterCollectionCreateData;
		}
		case EFilterCollectionType.EnemyGroup:
			return ClassManager.Get<EnemyGroupFilterCollectionCreateData>();
		case EFilterCollectionType.All:
			return ClassManager.Get<AllFilterCollectionCreateData>();
		default:
			MJLog.LogError("Make FilterCollectionCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
	}
}
