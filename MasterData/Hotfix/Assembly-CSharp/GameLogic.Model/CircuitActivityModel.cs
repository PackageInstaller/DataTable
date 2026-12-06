using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class CircuitActivityModel : IDataModel
{
	private CommonActivityData _activityData;

	private List<GameData_Circuit> _circuitDataList = new List<GameData_Circuit>();

	public CommonActivityData ActivityData => _activityData;

	public List<GameData_Circuit> CircuitDataList => _circuitDataList;

	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	public void InitData()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		_activityData = controller.GetActivatedData(EnumActivitySubType.Circuit);
		if (_activityData == null || _activityData.csvData == null)
		{
			return;
		}
		int iD = _activityData.csvData.ID;
		_circuitDataList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Circuit> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityId == iD)
			{
				_circuitDataList.Add(dataList.get_Item(i));
			}
		}
	}
}
