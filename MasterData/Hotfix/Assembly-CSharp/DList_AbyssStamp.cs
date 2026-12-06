using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class DList_AbyssStamp : DynamicListBase
{
	private AbyssStampModel _model;

	[Header("无道具")]
	public GameObject uiObj_none;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<AbyssStampModel>();
		if (_model.ListCompStamp.Count > 0)
		{
			GLMisc.SetActive(uiObj_none, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_none, in_enable: true);
		}
		InitList(_model.ListCompStamp.Count);
	}

	public void ResetData()
	{
		InitList(_model.ListCompStamp.Count);
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			gameObject.name = "UIComponent_Stamp_" + i + "(Clone)";
			UIComponent_item item = gameObject.GetComponent<UIComponent_item>();
			if (item == null)
			{
				item = gameObject.AddComponent<UIComponent_item>();
			}
			int num2 = Mathf.CeilToInt(uiPanel.GetViewSize().y / rowSpace) * column;
			if (num < 0 || (_model.ListCompStamp.Count <= num2 && num >= num2))
			{
				GLMisc.SetActive(gameObject, in_enable: false);
				continue;
			}
			GLMisc.SetActive(gameObject, in_enable: true);
			item.Reset();
			CompStampData stampData = new CompStampData(null);
			if (num < _model.ListCompStamp.Count)
			{
				stampData = _model.ListCompStamp.get_Item(num);
			}
			if (stampData.Proto != null)
			{
				item.ShowBlank(isShow: false);
				item.RefreshData(stampData, (GameObject o) =>
				{
					ClickEvent(stampData, item, o);
				});
			}
			else
			{
				item.ShowBlank(isShow: true);
			}
		}
	}

	private void ClickEvent(CompStampData data, UIComponent_item item, GameObject c)
	{
		CommonUI.ShowCommonItemTips(data.Proto, null, TipsType.Package);
	}
}
