using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_NewPlayer : UIComponentBase
{
	[Header("已购买")]
	public Transform trans_active;

	private int _limit = -1;

	private bool _isLock;

	private bool _isSellOut;

	private int _boughtCount;

	public GameData_Item CItem { get; private set; }

	public CSV_shop Data { get; private set; }

	public override void DoClick()
	{
		base.DoClick();
		if (_isLock)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_PlayerLevel_NotEnough"),
				string.Empty
			});
		}
		else if (_isSellOut)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText165"),
				string.Empty
			});
		}
		else
		{
			BuyClick();
		}
	}

	public void RefreshData(CSV_shop protoData, int boughtCount)
	{
		Data = protoData;
		if (protoData == null)
		{
			GLMisc.SetActive(transform, in_enable: false);
			return;
		}
		_boughtCount = boughtCount;
		if (Data.ArrItems != null && Data.ArrItems.Length != 0)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(Data.ArrItems[0].cItemId);
			CItem = data;
			_isSellOut = _boughtCount >= 1;
			GLMisc.SetActive(trans_active, _isSellOut);
		}
	}

	private void BuyClick()
	{
		CommonUI.OpenMallItemBuyGiftPack(Data, null, _limit, _boughtCount);
	}

	public override void Reset()
	{
	}
}
