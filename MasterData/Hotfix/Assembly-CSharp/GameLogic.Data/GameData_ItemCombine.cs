using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_ItemCombine : DataBase
{
	private VecInt2 _item;

	private List<VecInt2> _useItems;

	public int ID;

	public string get_items;

	public int flag;

	public int player_level;

	public string use_item;

	public string use_item_pool;

	public int need_num;

	public int use_gold;

	public int trait;

	public CombineType Flag => (CombineType)flag;

	public VecInt2 Item
	{
		get
		{
			if (_item.x == 0)
			{
				_item = GLMisc.ParseVec2FromStr_noCache(get_items);
			}
			return _item;
		}
	}

	public int ItemId => Item.acquireId;

	public GameData_Item ItemData => Singleton<DataHub>.Get().GetData<GameData_Item>(ItemId);

	public List<VecInt2> UseItems
	{
		get
		{
			if (_useItems == null)
			{
				if (Flag == CombineType.Replace)
				{
					List<int> list = use_item_pool.ParseIntFromStr_noCache();
					_useItems = new List<VecInt2>();
					for (int i = 0; i < list.Count; i++)
					{
						_useItems.Add(new VecInt2(list.get_Item(i), 1));
					}
				}
				else
				{
					_useItems = GLMisc.ParseMultiVec2FromStr_noCache(use_item);
				}
			}
			return _useItems;
		}
	}

	public int GoldNum => Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(GlobalConfig.ITEM_CSV_ID_GOLD);

	public int NeedNum => Math.Max(1, need_num);

	public bool IsCanCombine
	{
		get
		{
			if (!IsLevelEnough)
			{
				return false;
			}
			if (GoldNum < use_gold)
			{
				return false;
			}
			PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
			int num = 0;
			foreach (VecInt2 useItem in UseItems)
			{
				int itemNumber = packageSubSystem.GetItemNumber(useItem.x);
				if (itemNumber >= useItem.y)
				{
					num = itemNumber / useItem.y;
				}
				if (num >= NeedNum)
				{
					break;
				}
			}
			return num >= NeedNum;
		}
	}

	public bool IsLevelEnough => Singleton<PlayerManager>.Get().Master.Level >= player_level;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		get_items = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		flag = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		player_level = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		use_item = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		use_item_pool = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		need_num = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		use_gold = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		trait = BitConverter.ToInt32(array2, 0);
	}
}
