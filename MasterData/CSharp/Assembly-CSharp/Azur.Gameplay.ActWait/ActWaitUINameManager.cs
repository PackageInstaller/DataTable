using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.ActWait;

public class ActWaitUINameManager
{
	private static ActWaitUINameManager _instance;

	public List<string> ActWaitNameList = new List<string>();

	private ActWaitUINameManager()
	{
		InitNameList();
	}

	public static ActWaitUINameManager GetInstance()
	{
		if (_instance == null)
		{
			_instance = new ActWaitUINameManager();
		}
		return _instance;
	}

	private void InitNameList()
	{
		for (int i = 0; i < TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>.GetInstance().count; i++)
		{
			TDTaskEndWaitUi data = TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>.GetData(i + 1);
			if (data != null)
			{
				ActWaitNameList.Add(data.uiName);
			}
		}
	}
}
