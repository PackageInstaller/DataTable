using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPage_MallRecharge : MonoBehaviour
{
	public GameObject uiObj_totalRechage;

	public Transform trans_totalRecharge;

	public NewCommonLoopScrollList loopScrollList;

	private List<CSV_shopPay> _shopItemList;

	private List<int> _firstPayList;

	public void Awake()
	{
		loopScrollList.refreshFunc = RefreshShopItem;
		GLMisc.SetActive(uiObj_totalRechage, in_enable: true);
	}

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
	}

	public void RefreshPage(List<CSV_shopPay> rechargeList, List<int> firstPayList)
	{
		if (rechargeList != null)
		{
			_shopItemList = rechargeList;
			_firstPayList = firstPayList;
			loopScrollList.InitList(_shopItemList.Count);
		}
	}

	public void RefreshShopItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _shopItemList.Count)
		{
			CSV_shopPay cSV_shopPay = _shopItemList.get_Item(dataIndex);
			UIComponent_MallRecharge component = trans.GetComponent<UIComponent_MallRecharge>();
			if (component != null && cSV_shopPay != null)
			{
				component.RefreshData(cSV_shopPay, IsFirstPayed(cSV_shopPay.id));
			}
		}
	}

	public void RefreshRedPoint()
	{
		bool active = Singleton<RedManager>.Get().CheckHasTotalRechargeRed();
		GLMisc.SetRedPoint(trans_totalRecharge, active, 155, 75);
	}

	public void CB_ClickAddUpBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AddUpRecharge });
	}

	private bool IsFirstPayed(int id)
	{
		if (_firstPayList != null)
		{
			return _firstPayList.Contains(id);
		}
		return false;
	}
}
