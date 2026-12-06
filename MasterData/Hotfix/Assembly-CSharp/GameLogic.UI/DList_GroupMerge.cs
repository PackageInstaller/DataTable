using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_GroupMerge : DynamicListBase
{
	private SuitMergeModel _suitModel;

	public override void InitList()
	{
		_suitModel = Singleton<DataModelManager>.Get().ReferModel<SuitMergeModel>();
		if (_suitModel != null)
		{
			InitList(_suitModel.GroupDataList.Count);
		}
	}

	public void ResetDList()
	{
		ResetList();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_suitGroup uIComponent_suitGroup = gameObject.GetComponent<UIComponent_suitGroup>();
			if (uIComponent_suitGroup == null)
			{
				uIComponent_suitGroup = gameObject.AddComponent<UIComponent_suitGroup>();
			}
			int num = startData + i;
			if (num >= 0 && num < _suitModel.GroupDataList.Count)
			{
				CompSuitGroupData comData = _suitModel.GroupDataList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_suitGroup.RefreshData(comData, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitMerge_ClickSuitGroup>()?.Invoke(dataIndex);
					}
				});
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
