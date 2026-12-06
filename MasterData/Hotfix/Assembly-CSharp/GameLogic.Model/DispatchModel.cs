using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class DispatchModel : IDataModel
{
	private List<CompDispatch> _listDispatchEntry = new List<CompDispatch>();

	private GameData_DispatchArea _area;

	public List<CompDispatch> Entrys => _listDispatchEntry;

	public GameData_DispatchArea Area => _area;

	public void RefreshLocalData(int areaId)
	{
		_area = Singleton<DataHub>.Get().GetData<GameData_DispatchArea>(areaId);
	}

	public void RefreshProtoData(Action finish)
	{
		Singleton<DispatchManager>.Get().Proto_RefreshAllDispatchEntrys(() =>
		{
			RefreshDispatchArea();
			finish?.Invoke();
		}, (Proto_Dispatch_getEntrys proto, string errorOrText) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
		});
	}

	public void RefreshDispatchArea()
	{
		_listDispatchEntry.Clear();
		if (_area == null)
		{
			return;
		}
		List<ProtoData_Dispatch_fullData> entryList = Singleton<DispatchManager>.Get().GetEntryList(_area.ID);
		if (entryList != null)
		{
			for (int i = 0; i < entryList.Count; i++)
			{
				_listDispatchEntry.Add(new CompDispatch(entryList.get_Item(i)));
			}
		}
	}

	public void Reset()
	{
		_listDispatchEntry.Clear();
	}

	public void Dispose()
	{
		_listDispatchEntry.Clear();
		_listDispatchEntry = null;
		_area = null;
	}
}
