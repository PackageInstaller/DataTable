using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_CatalogWorld : UIController<CatalogWorldMode>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogHistory_OpenDetail>(CallBack_OpenHistoryDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogInfluence_OpenDetail>(CallBack_OpenInfluenceDetail);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogHistory_OpenDetail>(CallBack_OpenHistoryDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogInfluence_OpenDetail>(CallBack_OpenInfluenceDetail);
	}

	public void RP_GotoHistory()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogHistory });
	}

	public void RP_GotoGeonomics()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogMap });
	}

	public void RP_GotoInfluence()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogInfluence });
	}

	public void RP_GotoNouns()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogNouns });
	}

	public void RP_RequestHistory()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogHistory> dataList);
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogHistory_RefreshList>()?.Invoke(dataList);
	}

	public void RP_RequestHistoryDetail()
	{
		if (Model.History != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogHistory_RefreshDetail>()?.Invoke(Model.History);
		}
	}

	public void RP_RequestInfluence()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogInfluence> dataList);
		List<GameData_CatalogInfluence> list = new List<GameData_CatalogInfluence>();
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).show == 1)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogInfluence_RefreshList>()?.Invoke(list);
	}

	public void RP_RequestInfluenceDetail()
	{
		if (Model.Influence == null)
		{
			return;
		}
		List<GameData_CatalogRoles> list = new List<GameData_CatalogRoles>();
		string[] array = Model.Influence.chara.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			GameData_CatalogRoles data = Singleton<DataHub>.Get().GetData<GameData_CatalogRoles>(result);
			if (data != null)
			{
				list.Add(data);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogInfluence_RefreshDetail>()?.Invoke(Model.Influence, list);
	}

	public void RP_GotoGeonomicsDetail(int mapId)
	{
		GameData_CatalogMap data = Singleton<DataHub>.Get().GetData<GameData_CatalogMap>(mapId);
		if (data != null)
		{
			Model.Map = data;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogMapDetail });
		}
	}

	public void RP_RequestGeonomicsDetail()
	{
		if (Model.Map == null)
		{
			return;
		}
		Dictionary<string, List<(int, string, string)>> dictionary = new Dictionary<string, List<(int, string, string)>>();
		for (int i = 0; i < Model.Map.context.Length; i++)
		{
			string[] array = Model.Map.context[i].Split(';');
			if (array.Length < 4)
			{
				continue;
			}
			int.TryParse(array[1], out var result);
			(int, string, string) item = (result, array[2], array[3]);
			if (dictionary.ContainsKey(array[0]))
			{
				if (dictionary.get_Item(array[0]) != null)
				{
					dictionary.set_Item(array[0], new List<(int, string, string)> { item });
				}
				else
				{
					dictionary.get_Item(array[0]).Add(item);
				}
			}
			else
			{
				dictionary.Add(array[0], new List<(int, string, string)> { item });
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogMap_RefreshDetail>()?.Invoke(Model.Map, dictionary);
	}

	public void RP_RequestNouns()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogNouns> dataList);
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogNouns_RefreshList>()?.Invoke(dataList);
	}

	private void CallBack_OpenHistoryDetail(GameData_CatalogHistory historyData)
	{
		if (historyData != null)
		{
			Model.History = historyData;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogHistoryDetail });
		}
	}

	private void CallBack_OpenInfluenceDetail(GameData_CatalogInfluence influenceData)
	{
		if (influenceData != null)
		{
			Model.Influence = influenceData;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogInfluenceDetail });
		}
	}
}
