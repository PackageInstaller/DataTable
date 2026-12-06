using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public class CompFate : IDynamicData
{
	public int ID;

	public string name;

	public int attrType;

	public int attrVal;

	public int factor;

	public List<int> listBuddy;

	public int itemId;

	public int itemCount;

	public int stage;

	public static CompFate Default => new CompFate(null);

	public CompFate(GameData_Fate fateData)
	{
		if (fateData != null)
		{
			ID = fateData.ID;
			name = fateData.name;
			attrType = fateData.attr_type;
			attrVal = fateData.attr_val;
			factor = fateData.factor;
			listBuddy = new List<int>();
			stage = 0;
			string[] array = fateData.charas.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result);
				listBuddy.Add(result);
			}
			string[] array2 = fateData.items.Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out itemId);
				int.TryParse(array2[1], out itemCount);
			}
			else
			{
				itemId = 0;
				itemCount = 0;
			}
		}
		else
		{
			ID = 0;
			name = null;
			attrType = 0;
			attrVal = 0;
			factor = 0;
			listBuddy = null;
			itemId = 0;
			itemCount = 0;
			stage = 0;
		}
	}

	public void SetStage(int stage)
	{
		this.stage = stage;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Fate;
	}

	public bool Valid()
	{
		if (ID > 0 && listBuddy != null && listBuddy.Count > 0)
		{
			return attrType >= 0;
		}
		return false;
	}

	public void Dispose()
	{
		listBuddy.Clear();
		listBuddy = null;
	}
}
