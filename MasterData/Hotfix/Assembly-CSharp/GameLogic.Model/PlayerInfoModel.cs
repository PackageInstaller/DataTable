using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class PlayerInfoModel : IDataModel
{
	private List<GameData_Portrait> _listAllPortrait = new List<GameData_Portrait>();

	private List<GameData_Portrait> _listAllBox = new List<GameData_Portrait>();

	public List<GameData_Portrait> ListAllPortrait => _listAllPortrait;

	public List<GameData_Portrait> ListAllBox => _listAllBox;

	public Player Current { get; set; }

	public GameData_Portrait GetCurrentPortrait()
	{
		GameData_Portrait result = null;
		if (_listAllPortrait != null)
		{
			for (int i = 0; i < _listAllPortrait.Count; i++)
			{
				if (_listAllPortrait.get_Item(i).ID == Current.Portrait_headId)
				{
					result = _listAllPortrait.get_Item(i);
				}
			}
		}
		return result;
	}

	public GameData_Portrait GetCurrentBox()
	{
		GameData_Portrait result = null;
		if (_listAllBox != null)
		{
			for (int i = 0; i < _listAllBox.Count; i++)
			{
				if (_listAllBox.get_Item(i).ID == Current.Portrait_boxId)
				{
					result = _listAllBox.get_Item(i);
				}
			}
		}
		return result;
	}

	public void Reset()
	{
		_listAllPortrait.Clear();
		_listAllBox.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Portrait> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i) != null)
				{
					if (dataList.get_Item(i).type == 0)
					{
						_listAllPortrait.Add(dataList.get_Item(i));
					}
					else
					{
						_listAllBox.Add(dataList.get_Item(i));
					}
				}
			}
		}
		Current = Singleton<PlayerManager>.Get().Master;
	}

	public void Dispose()
	{
		_listAllPortrait.Clear();
		_listAllBox.Clear();
		Current = null;
	}
}
