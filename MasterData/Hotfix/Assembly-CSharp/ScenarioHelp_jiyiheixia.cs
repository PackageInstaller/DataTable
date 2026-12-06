using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class ScenarioHelp_jiyiheixia : MonoBehaviour
{
	private CommonModel _cm;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__commonMsg>(sig__commonMsg);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__commonMsg>(sig__commonMsg);
	}

	private void Start()
	{
		int id = 4200301;
		if (!MonoSingleton<ModelMgr>.Valid())
		{
			return;
		}
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(id);
		if (data != null)
		{
			_cm = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Show, playStage: true, data.stageAction);
			if (_cm != null)
			{
				Misc.SetParent(_cm.transform, transform);
				_cm.PlayAnimation("ready", loop: true);
			}
		}
	}

	private void sig__commonMsg(string in_param)
	{
		if (!string.IsNullOrEmpty(in_param) && !(_cm == null))
		{
			List<string> list = in_param.ParseCommonStrFromStr_noCache();
			if (list.Count == 2 && list.get_Item(0) == "PlayAction")
			{
				_cm.PlayAnimation(list.get_Item(1), loop: false, 0.3f);
			}
		}
	}
}
