using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddyBreakItem : UIComponentBase
{
	public UIComponent_item uiScript_item;

	public UILabel uiLabel_count;

	public int CsvId;

	private int _have;

	private int _need = 1;

	public override void Reset()
	{
		_have = 0;
		_need = 1;
		uiScript_item.Reset();
		uiLabel_count.text = string.Empty;
	}

	public override void DoClick()
	{
		base.DoClick();
	}

	public void Init(int in_itemCsvId, int in_need)
	{
		CsvId = in_itemCsvId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(in_itemCsvId);
		if (data != null)
		{
			_have = DataMisc.GetMyItemNumber(in_itemCsvId);
			_need = in_need;
			if (_have != 0)
			{
				ProtoData_Item myItem = DataMisc.GetMyItem(in_itemCsvId);
				CompItemData comData = new CompItemData(myItem);
				uiScript_item.RefreshData(comData);
			}
			else
			{
				uiScript_item.RefreshData(data);
			}
			uiScript_item.HiddenCount();
			uiScript_item.HiddenStars();
			uiLabel_count.text = _have + "/" + _need;
			uiLabel_count.color = ((_have >= _need) ? Color.green : Color.red);
			if (_have == 0)
			{
				uiScript_item.SetDisable();
			}
		}
	}

	public bool IsNeedFullfilled()
	{
		return _have >= _need;
	}
}
