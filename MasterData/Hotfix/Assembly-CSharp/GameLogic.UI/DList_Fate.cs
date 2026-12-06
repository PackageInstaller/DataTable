using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_Fate : DynamicListBase
{
	private Ctrl_Fate _ctrl;

	private FateModel _model;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().ReferModel<FateModel>();
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Fate>();
		InitList(_model.FateDataList.Count);
	}

	public void ResetDList()
	{
		ResetList();
	}

	public void RefreshUnlockedState()
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_fate component = componentPool.get_Item(i).GetComponent<UIComponent_fate>();
			component.RefreshAttr();
			component.RefreshState();
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_fate uIComponent_fate = gameObject.GetComponent<UIComponent_fate>();
			if (uIComponent_fate == null)
			{
				uIComponent_fate = gameObject.AddComponent<UIComponent_fate>();
			}
			CompFate compFate = CompFate.Default;
			int num = startData + i;
			if (num >= 0 && num < _model.FateDataList.Count)
			{
				compFate = _model.FateDataList.get_Item(num);
			}
			if (compFate.Valid())
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_fate.RefreshData(compFate, (int id) =>
				{
					_ctrl.Proto_UnlockFate(id);
				});
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
