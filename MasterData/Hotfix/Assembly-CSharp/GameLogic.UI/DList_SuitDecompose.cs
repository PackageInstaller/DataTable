using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_SuitDecompose : DynamicListBase
{
	public UILabel uiLabel_total;

	public UI2DSprite uiSprite_showWear;

	public UI2DSprite uiSprite_hideWear;

	private SuitDecomposeModel _suitModel;

	public override void InitList()
	{
		_suitModel = Singleton<DataModelManager>.Get().GetModel<SuitDecomposeModel>();
		InitList(_suitModel.SuitDataList.Count);
		uiLabel_total.text = _suitModel.SuitDataList.Count.ToString();
	}

	public void CB_HideWear()
	{
		_suitModel.HideWear = !_suitModel.HideWear;
		ResetDList();
	}

	public void ResetDList()
	{
		ResetList();
		uiLabel_total.text = _suitModel.SuitDataList.Count.ToString();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_suit suit = gameObject.GetComponent<UIComponent_suit>();
			if (suit == null)
			{
				suit = gameObject.AddComponent<UIComponent_suit>();
			}
			if (startData + i >= 0 && startData + i < _suitModel.SuitDataList.Count)
			{
				CompSuitData data = _suitModel.SuitDataList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				suit.RefreshData(data, (UIComponent_suit c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitDecompose_ClickItem>()?.Invoke(dataIndex);
					}
					if (_suitModel.GetSelectItemCount(data.Proto.itemId) > 0)
					{
						suit.RefreshSelect(enable: true);
					}
					else
					{
						suit.RefreshSelect(enable: false);
					}
				});
				if (_suitModel.GetSelectItemCount(data.Proto.itemId) > 0)
				{
					suit.RefreshSelect(enable: true);
				}
				else
				{
					suit.RefreshSelect(enable: false);
				}
				suit.RefreshWear(data.Owner?.Avatar?.Data.icon);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
