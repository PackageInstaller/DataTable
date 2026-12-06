using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class GuideModel : IDataModel
{
	private List<GameData_Guide> _listGuideData = new List<GameData_Guide>();

	public int Page { get; private set; } = 1;

	public int Total
	{
		get
		{
			if (_listGuideData == null)
			{
				return 0;
			}
			return _listGuideData.Count;
		}
	}

	public void RefreshGuideData(List<GameData_Guide> data)
	{
		_listGuideData.Clear();
		if (data != null)
		{
			for (int i = 0; i < data.Count; i++)
			{
				_listGuideData.Add(data.get_Item(i));
			}
			Page = 1;
		}
	}

	public void SwitchToPrePage()
	{
		if (Page > 1)
		{
			Page--;
		}
	}

	public void SwitchToNextPage()
	{
		if (Page < _listGuideData.Count)
		{
			Page++;
		}
	}

	public GameData_Guide GetGuideData()
	{
		GameData_Guide result = null;
		int num = Page - 1;
		if (_listGuideData != null && num < _listGuideData.Count && num >= 0)
		{
			result = _listGuideData.get_Item(num);
		}
		return result;
	}

	public void Reset()
	{
		Page = 1;
		_listGuideData.Clear();
	}

	public void Dispose()
	{
		_listGuideData.Clear();
		_listGuideData = null;
	}
}
