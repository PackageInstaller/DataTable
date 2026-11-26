using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class UIRestoreManager : BasePlay
{
	private List<UIRestoreData> m_UIRestoreList = new List<UIRestoreData>();

	private List<bool> m_DirectionList = new List<bool>();

	private Dictionary<int, int> m_DirectonCountMap = new Dictionary<int, int>();

	private HashSet<EWorldType> m_NotRestoreTypeList = new HashSet<EWorldType> { EWorldType.MultiDungeon };

	public bool IsRestoring { get; private set; }

	protected override void OnCreate()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	protected override void OnDispose()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		bool force = HasEntranceRestoreForLog();
		LogEntranceRestoreState("Reconnect.Before");
		for (int num = m_UIRestoreList.Count - 1; num >= 0; num--)
		{
			if (m_UIRestoreList.get_Item(num).ClearOnReconnect)
			{
				m_UIRestoreList.RemoveAt(num);
			}
		}
		LogEntranceRestoreState("Reconnect.After", force);
	}

	public void TagUIRestoreData(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiName, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.Name", uiName == "pageDungeonEntrustEntrance");
	}

	public void TagUIRestoreData(string uiName, UIOptions uiData)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiName, uiData, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.Options", uiName == "pageDungeonEntrustEntrance");
	}

	public void TagUIRestoreData(List<string> uiNames)
	{
		if (uiNames == null)
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiNames, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.Names");
	}

	public void TagUIRestoreData(List<UIRestoreData> uiOptions)
	{
		if (uiOptions == null)
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiOptions, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.List");
	}

	public void AddTagCount()
	{
		LogEntranceRestoreState("AddTagCount.Before");
		if (m_DirectonCountMap.ContainsKey(AzurWorld.Instance.CurWorldId))
		{
			m_DirectonCountMap.get_Item(AzurWorld.Instance.CurWorldId)++;
		}
		LogEntranceRestoreState("AddTagCount.After");
	}

	public void ClearOriginByWordId(int worldId)
	{
		bool force = HasEntranceRestoreForLog();
		LogEntranceRestoreState("ClearOrigin.Before");
		if (m_DirectonCountMap.ContainsKey(worldId))
		{
			m_DirectonCountMap.set_Item(worldId, 0);
		}
		List<UIRestoreData> value;
		using (AzurCollectionPool<List<UIRestoreData>, UIRestoreData>.Get(out value))
		{
			foreach (UIRestoreData uIRestore in m_UIRestoreList)
			{
				if (uIRestore.OriginWorldId == worldId)
				{
					value.Add(uIRestore);
				}
			}
			foreach (UIRestoreData item in value)
			{
				m_UIRestoreList.Remove(item);
			}
			LogEntranceRestoreState("ClearOrigin.After", force);
		}
	}

	public void TagUIRestoreDataByWorldId(string uiName, int originWorldId)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiName, originWorldId, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.World", uiName == "pageDungeonEntrustEntrance");
	}

	public void TagUIRestoreDataByWorldId(string uiName, int originWorldId, UIOptions uiData)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			MJLog.LogError("UIRestoreManager::TagUIRestoreData::UIName is null");
			return;
		}
		AddUIRestoreData(uiName, originWorldId, uiData, ref m_UIRestoreList);
		LogEntranceRestoreState("Tag.WorldOptions", uiName == "pageDungeonEntrustEntrance");
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		OpenUIAndRemoveData(onlyDungeonEntrust: true);
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		_ = AzurWorld.Instance.CurWorldId;
		OpenUIAndRemoveData();
		ChangeDirection(isOpen: true);
	}

	private void OnTransferSceneComplete(EGameFlowEvent id, VarList args)
	{
		OpenUIAndRemoveData();
		ChangeDirection(isOpen: true);
	}

	private void AddUIRestoreData(string name, ref List<UIRestoreData> list)
	{
		if (!string.IsNullOrEmpty(name))
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(curWorldId);
			if (!m_NotRestoreTypeList.Contains(data.WorldType))
			{
				UIRestoreData item = new UIRestoreData
				{
					UIName = name,
					OriginWorldId = curWorldId
				};
				list.Add(item);
				m_DirectonCountMap.set_Item(item.OriginWorldId, 1);
			}
		}
	}

	private void AddUIRestoreData(string name, int OriginWorldId, ref List<UIRestoreData> list)
	{
		if (!string.IsNullOrEmpty(name))
		{
			UIRestoreData item = new UIRestoreData
			{
				UIName = name,
				OriginWorldId = OriginWorldId
			};
			list.Add(item);
			m_DirectonCountMap.set_Item(item.OriginWorldId, 0);
		}
	}

	private void AddUIRestoreData(string name, int OriginWorldId, UIOptions data, ref List<UIRestoreData> list)
	{
		UIRestoreData item = new UIRestoreData
		{
			UIName = name,
			UIdata = data,
			OriginWorldId = OriginWorldId
		};
		list.Add(item);
		m_DirectonCountMap.set_Item(item.OriginWorldId, 0);
	}

	private void AddUIRestoreData(string name, UIOptions data, ref List<UIRestoreData> list)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(curWorldId);
		if (!m_NotRestoreTypeList.Contains(data2.WorldType))
		{
			UIRestoreData item = new UIRestoreData
			{
				UIName = name,
				UIdata = data,
				OriginWorldId = curWorldId
			};
			list.Add(item);
			m_DirectonCountMap.set_Item(item.OriginWorldId, 1);
		}
	}

	private void AddUIRestoreData(List<string> names, ref List<UIRestoreData> list)
	{
		foreach (string name in names)
		{
			AddUIRestoreData(name, ref list);
		}
	}

	private void AddUIRestoreData(List<UIRestoreData> dataList, ref List<UIRestoreData> list)
	{
		foreach (UIRestoreData data in dataList)
		{
			AddUIRestoreData(data.UIName, data.UIdata, ref list);
		}
	}

	private void GetCurrWorldId(ref int Id)
	{
		Id = AzurWorld.Instance.CurWorldId;
	}

	private void ChangeDirection(bool isOpen)
	{
		LogEntranceRestoreState("ChangeDirection.Before");
		if (isOpen)
		{
			List<int> value;
			using (AzurCollectionPool<List<int>, int>.Get(out value))
			{
				List<int> value2;
				using (AzurCollectionPool<List<int>, int>.Get(out value2))
				{
					foreach (KeyValuePair<int, int> item in m_DirectonCountMap)
					{
						value.Add(item.Key);
					}
					foreach (int item2 in value)
					{
						if (m_DirectonCountMap.ContainsKey(item2))
						{
							m_DirectonCountMap.get_Item(item2)--;
							if (m_DirectonCountMap.get_Item(item2) < 0)
							{
								m_DirectonCountMap.set_Item(item2, 0);
							}
							if (m_DirectonCountMap.get_Item(item2) < 0)
							{
								value2.Add(item2);
							}
						}
					}
				}
			}
		}
		LogEntranceRestoreState("ChangeDirection.After");
	}

	private bool HasEntranceRestoreForLog()
	{
		foreach (UIRestoreData uIRestore in m_UIRestoreList)
		{
			if (uIRestore.UIName == "pageDungeonEntrustEntrance")
			{
				return true;
			}
		}
		return false;
	}

	private void LogEntranceRestoreState(string phase, bool force = false)
	{
		if (!force && !HasEntranceRestoreForLog())
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		m_DirectonCountMap.TryGetValue(curWorldId, out var _);
		for (int i = 0; i < m_UIRestoreList.Count; i++)
		{
			UIRestoreData uIRestoreData = m_UIRestoreList.get_Item(i);
			if (!(uIRestoreData.UIName != "pageDungeonEntrustEntrance"))
			{
				m_DirectonCountMap.TryGetValue(uIRestoreData.OriginWorldId, out var _);
				_ = uIRestoreData.UIdata is PageDungeonEntrustEntranceParam;
			}
		}
	}

	private void OpenUIAndRemoveData(bool onlyDungeonEntrust = false)
	{
		LogEntranceRestoreState("Restore.Begin");
		int num = -1;
		for (int i = 0; i < m_UIRestoreList.Count; i++)
		{
			UIRestoreData uIRestoreData = m_UIRestoreList.get_Item(i);
			if (m_DirectonCountMap.TryGetValue(AzurWorld.Instance.CurWorldId, out var value) && value == 0 && uIRestoreData.OriginWorldId == AzurWorld.Instance.CurWorldId)
			{
				num = i;
				break;
			}
		}
		if (m_UIRestoreList.Count > 0)
		{
			IsRestoring = true;
		}
		for (int num2 = m_UIRestoreList.Count - 1; num2 >= 0; num2--)
		{
			UIRestoreData dataToRestore = m_UIRestoreList.get_Item(num2);
			bool flag = m_DirectonCountMap.TryGetValue(AzurWorld.Instance.CurWorldId, out var value2);
			if (dataToRestore.UIName == "pageDungeonEntrustEntrance")
			{
				if (!onlyDungeonEntrust)
				{
					continue;
				}
			}
			else if (onlyDungeonEntrust)
			{
				continue;
			}
			if (!flag || value2 != 0 || dataToRestore.OriginWorldId != AzurWorld.Instance.CurWorldId)
			{
				continue;
			}
			bool logCallback = HasEntranceRestoreForLog();
			_ = AzurWorld.Instance.CurWorldId;
			_ = dataToRestore.UIdata?.objIndex;
			_ = dataToRestore.UIdata?.version;
			Action<bool> callback = (bool success) =>
			{
				_ = logCallback;
				if (success)
				{
					m_UIRestoreList.Remove(dataToRestore);
					m_DirectonCountMap.Remove(AzurWorld.Instance.CurWorldId);
					_ = logCallback;
				}
				LogEntranceRestoreState("OpenCallback.After", logCallback);
			};
			if (num2 == num)
			{
				IsRestoring = false;
			}
			if (dataToRestore.UIdata != null)
			{
				UIManager.Open(dataToRestore.UIName, dataToRestore.UIdata, callback);
			}
			else
			{
				UIManager.Open(dataToRestore.UIName, null, callback);
			}
		}
		if (num < 0 && IsRestoring)
		{
			IsRestoring = false;
		}
		LogEntranceRestoreState("Restore.End");
	}

	public bool HasRestoreUI()
	{
		return m_UIRestoreList.Count > 0;
	}

	public UIRestoreData GetUIRestoreData(string uiName)
	{
		LogEntranceRestoreState("Get", uiName == "pageDungeonEntrustEntrance");
		foreach (UIRestoreData uIRestore in m_UIRestoreList)
		{
			if (uIRestore.UIName == uiName)
			{
				return uIRestore;
			}
		}
		return default;
	}

	public bool UpdateUIRestoreData(UIRestoreData uiRestoreData, bool clearOnReconnect = false)
	{
		LogEntranceRestoreState("Update.Before", uiRestoreData.UIName == "pageDungeonEntrustEntrance");
		for (int i = 0; i < m_UIRestoreList.Count; i++)
		{
			UIRestoreData value = m_UIRestoreList.get_Item(i);
			if (value.UIName == uiRestoreData.UIName)
			{
				value.UIdata = uiRestoreData.UIdata;
				value.ClearOnReconnect = clearOnReconnect;
				m_UIRestoreList.set_Item(i, value);
				LogEntranceRestoreState("Update.After", uiRestoreData.UIName == "pageDungeonEntrustEntrance");
				return true;
			}
		}
		return false;
	}

	public void RemoveUIRestoreData(string uiName)
	{
		bool force = HasEntranceRestoreForLog() || uiName == "pageDungeonEntrustEntrance";
		LogEntranceRestoreState("Remove.Before", force);
		m_UIRestoreList.RemoveAll((UIRestoreData x) => x.UIName == uiName);
		LogEntranceRestoreState("Remove.After", force);
	}
}
