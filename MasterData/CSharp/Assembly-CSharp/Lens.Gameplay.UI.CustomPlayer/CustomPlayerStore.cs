using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI.CustomPlayer;

public class CustomPlayerStore : BaseStore
{
	public Dictionary<int, TDWardrobeTab> dic_WardrobeTabDic = new Dictionary<int, TDWardrobeTab>();

	public override void Clear()
	{
	}

	public override void Initialize()
	{
	}

	public void InitCustomPlaterData()
	{
		foreach (KeyValuePair<int, TDWardrobeTab> item in TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>.GetInstance())
		{
			TDWardrobeTab value = item.Value;
			switch (value.id)
			{
			case 1:
				dic_WardrobeTabDic.Add(6, value);
				break;
			case 2:
				dic_WardrobeTabDic.Add(3, value);
				break;
			case 3:
				dic_WardrobeTabDic.Add(2, value);
				break;
			case 4:
				dic_WardrobeTabDic.Add(12, value);
				break;
			case 5:
				dic_WardrobeTabDic.Add(1, value);
				break;
			}
		}
	}

	public TDWardrobeTab GetDataByType(int type)
	{
		dic_WardrobeTabDic.TryGetValue(type, out var value);
		return value;
	}

	public void DestroyCustomPlaterData()
	{
		dic_WardrobeTabDic.Clear();
	}

	public int GetIdBase(EPlayerModType type)
	{
		return type switch
		{
			EPlayerModType.Hair => 100, 
			EPlayerModType.Eye => 200, 
			EPlayerModType.Ear => 300, 
			EPlayerModType.Skin => 400, 
			EPlayerModType.Cloth => 500, 
			_ => 0, 
		};
	}
}
