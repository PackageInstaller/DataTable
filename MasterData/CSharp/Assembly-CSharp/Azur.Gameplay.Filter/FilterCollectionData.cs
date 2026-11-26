using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterCollectionData
{
	public EFilterCollectionType collectionType = EFilterCollectionType.NumIndividuals;

	public int quantity = 1;

	public void Deserialize(string str)
	{
		List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
		resultList.Clear();
		str.ToListInt(ref resultList);
		if (resultList.Count == 0)
		{
			collectionType = EFilterCollectionType.None;
		}
		else
		{
			collectionType = (EFilterCollectionType)resultList.get_Item(0);
			if (collectionType == EFilterCollectionType.NumIndividuals && resultList.Count > 1)
			{
				quantity = resultList.get_Item(1);
			}
		}
		resultList.Clear();
		AzurCollectionPool<List<int>, int>.Release(resultList);
	}

	public string Serialize()
	{
		return collectionType switch
		{
			EFilterCollectionType.NumIndividuals => $"{(int)collectionType};{quantity}", 
			EFilterCollectionType.EnemyGroup => $"{(int)collectionType}", 
			EFilterCollectionType.All => $"{(int)collectionType}", 
			_ => "", 
		};
	}

	public FilterCollectionData()
	{
		collectionType = EFilterCollectionType.None;
	}

	public FilterCollectionData(bool isTemplate)
	{
		if (isTemplate)
		{
			collectionType = EFilterCollectionType.NumIndividuals;
		}
		else
		{
			collectionType = EFilterCollectionType.None;
		}
	}
}
