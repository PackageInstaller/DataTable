using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using HttpProto;

public static class OneKeyExp
{
	public static List<VecLongIntInt> GetOneKeyChooseAdd(List<ProtoData_Item> in_list, int in_expNeed, int in_maxNeedNumber)
	{
		List<VecLongIntInt> list = new List<VecLongIntInt>();
		if (in_list != null && in_expNeed > 0 && in_maxNeedNumber > 0)
		{
			List<VecLongIntInt> list2 = new List<VecLongIntInt>();
			List<VecLongIntInt> list3 = new List<VecLongIntInt>();
			for (int i = 0; i < in_list.Count; i++)
			{
				ProtoData_Item protoData_Item = in_list.get_Item(i);
				if (protoData_Item == null || protoData_Item.itemNum <= 0)
				{
					continue;
				}
				GameData_Item gameData_Item = protoData_Item.CsvData();
				if (gameData_Item == null)
				{
					continue;
				}
				List<VecLongIntInt> list4 = list2;
				int num = 0;
				if (gameData_Item.itemType == 22 || gameData_Item.itemType == 24)
				{
					list4 = list3;
					GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(gameData_Item.ID);
					if (data != null)
					{
						num = data.value;
					}
				}
				else if (gameData_Item.itemType == 5)
				{
					GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(gameData_Item.ID);
					if (data2 != null)
					{
						num = data2.value;
					}
				}
				if (num > 0)
				{
					VecLongIntInt vecLongIntInt = new VecLongIntInt(protoData_Item.itemId, num, protoData_Item.itemNum);
					int num2 = 0;
					for (int j = 0; j < list4.Count && list4.get_Item(j).y <= vecLongIntInt.y; j++)
					{
						num2++;
					}
					list4.Insert(num2, vecLongIntInt);
				}
			}
			List<VecLongIntInt> chooseMatchExpNeed = getChooseMatchExpNeed(list3, in_expNeed, in_maxNeedNumber);
			List<VecLongIntInt> chooseMatchExpNeed2 = getChooseMatchExpNeed(list2, in_expNeed, in_maxNeedNumber);
			int chooseExp = getChooseExp(chooseMatchExpNeed);
			int chooseExp2 = getChooseExp(chooseMatchExpNeed2);
			if (chooseExp >= in_expNeed)
			{
				list = chooseMatchExpNeed;
			}
			else if (chooseExp + chooseExp2 < in_expNeed)
			{
				list = chooseMatchExpNeed;
				if (list.Count < in_maxNeedNumber)
				{
					for (int num3 = list2.Count - 1; num3 >= 0; num3--)
					{
						list.Add(list2.get_Item(num3));
						if (list.Count == in_maxNeedNumber)
						{
							break;
						}
					}
				}
			}
			else
			{
				while (chooseMatchExpNeed.Count > 0)
				{
					chooseMatchExpNeed.RemoveAt(0);
					int chooseExp3 = getChooseExp(chooseMatchExpNeed);
					int in_expNeed2 = in_expNeed - chooseExp3;
					int in_maxNeedNumber2 = in_maxNeedNumber - chooseMatchExpNeed.Count;
					chooseMatchExpNeed2 = getChooseMatchExpNeed(list2, in_expNeed2, in_maxNeedNumber2);
					if (getChooseExp(chooseMatchExpNeed2) + chooseExp3 >= in_expNeed)
					{
						break;
					}
				}
				for (int k = 0; k < chooseMatchExpNeed.Count; k++)
				{
					list.Add(chooseMatchExpNeed.get_Item(k));
				}
				for (int l = 0; l < chooseMatchExpNeed2.Count; l++)
				{
					list.Add(chooseMatchExpNeed2.get_Item(l));
				}
			}
		}
		return list;
	}

	private static List<VecLongIntInt> getChooseMatchExpNeed(List<VecLongIntInt> in_listSorted, int in_expNeed, int in_maxNeedNumber)
	{
		List<VecLongIntInt> list = new List<VecLongIntInt>();
		if (in_listSorted != null && in_expNeed > 0 && in_maxNeedNumber > 0)
		{
			for (int i = 0; i < in_listSorted.Count; i++)
			{
				VecLongIntInt vecLongIntInt = in_listSorted.get_Item(i);
				int y = vecLongIntInt.y;
				int num = y * vecLongIntInt.z;
				if (num <= 0 || y <= 0)
				{
					continue;
				}
				if (list.Count < in_maxNeedNumber)
				{
					int chooseExp = getChooseExp(list);
					if (chooseExp + num >= in_expNeed)
					{
						VecLongIntInt vecLongIntInt2 = new VecLongIntInt(vecLongIntInt.x, vecLongIntInt.y, vecLongIntInt.z);
						while (num > 0)
						{
							num -= y;
							if (chooseExp + num < in_expNeed)
							{
								break;
							}
							vecLongIntInt2.z--;
						}
						list.Add(vecLongIntInt2);
						break;
					}
					list.Add(vecLongIntInt);
					continue;
				}
				list.RemoveAt(0);
				int chooseExp2 = getChooseExp(list);
				if (chooseExp2 + num >= in_expNeed)
				{
					VecLongIntInt vecLongIntInt3 = new VecLongIntInt(vecLongIntInt.x, vecLongIntInt.y, vecLongIntInt.z);
					while (num > 0)
					{
						num -= y;
						if (chooseExp2 + num < in_expNeed)
						{
							break;
						}
						vecLongIntInt3.z--;
					}
					list.Add(vecLongIntInt3);
					break;
				}
				list.Add(vecLongIntInt);
			}
		}
		return list;
	}

	private static int getChooseExp(List<VecLongIntInt> in_list)
	{
		int num = 0;
		if (in_list != null)
		{
			for (int i = 0; i < in_list.Count; i++)
			{
				num += in_list.get_Item(i).y * in_list.get_Item(i).z;
			}
		}
		return num;
	}
}
