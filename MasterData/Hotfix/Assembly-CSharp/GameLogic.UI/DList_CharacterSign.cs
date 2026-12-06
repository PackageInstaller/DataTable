using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_CharacterSign : DynamicListBase
{
	private CharacterSignModel _model;

	private Ctrl_CharacterSign _ctrl;

	private List<(GameData_Item, int)> _listReward;

	public override void InitList()
	{
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CharacterSign>();
		_model = Singleton<DataModelManager>.Get().GetModel<CharacterSignModel>();
		_listReward = new List<(GameData_Item, int)>();
		for (int i = 0; i < _model.SignRewards.Count; i++)
		{
			string[] array = _model.SignRewards.get_Item(i).items.Split(';');
			if (array.Length >= 2)
			{
				int.TryParse(array[0], out var result);
				int.TryParse(array[1], out var result2);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data != null)
				{
					_listReward.Add((data, result2));
				}
			}
		}
		InitList(_listReward.Count);
	}

	public void ResetDList()
	{
		ResetList();
	}

	public void RefreshRewardState(int day)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			componentPool.get_Item(i).GetComponent<UIComponent_characterSign>().RefreshState(day, RewardGet.Got);
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		bool extraSigned = Singleton<SignRewardManager>.Get().ExtraSigned;
		int extraSignCount = Singleton<SignRewardManager>.Get().ExtraSignCount;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_characterSign uIComponent_characterSign = gameObject.GetComponent<UIComponent_characterSign>();
			if (uIComponent_characterSign == null)
			{
				uIComponent_characterSign = gameObject.AddComponent<UIComponent_characterSign>();
			}
			if (startData >= 0 && startData + i < _listReward.Count)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				int num = startData + i + 1;
				GameData_Item item = _listReward.get_Item(startData + i).Item1;
				int item2 = _listReward.get_Item(startData + i).Item2;
				RewardGet rewardGet = RewardGet.None;
				rewardGet = ((num <= extraSignCount) ? RewardGet.Got : ((num == extraSignCount + 1 && !extraSigned) ? RewardGet.CanGet : RewardGet.None));
				uIComponent_characterSign.RefreshData(item, item2, num, startData + i == _listReward.Count - 1, rewardGet, _ctrl.Proto_RequestSign);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
