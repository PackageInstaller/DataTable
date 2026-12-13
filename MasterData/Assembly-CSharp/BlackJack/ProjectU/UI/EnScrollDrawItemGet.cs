using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawItemGet : UIControllerBase
{
	public Action OnGetAction;

	public int miGetState;

	public CommonItemIconUIController m_ItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_ItemShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGet;

	[AutoBind("./Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_count;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void OnGet(UIControllerBase _1)
	{
		if (miGetState == 2)
		{
			if (m_ItemCtrl != null)
			{
				m_ItemCtrl.OnDefaultItemIconClickEvent(_1);
			}
		}
		else if (OnGetAction != null)
		{
			OnGetAction();
		}
	}

	public void Show(int _1, int _1)
	{
		miGetState = _1;
		List<BagItem> _2 = new List<BagItem>(3);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
		if (_2.Count > 0)
		{
			if (m_ItemCtrl == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				gameObject.transform.SetParent(m_ItemShow, worldPositionStays: false);
				m_ItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			}
			if (m_ItemCtrl != null)
			{
				m_ItemCtrl.SetItemInfo(_2.get_Item(0), _2.Count > 0);
				m_ItemCtrl.Init();
				m_ItemCtrl.RegisterItemClickEvent(OnGet);
			}
		}
		switch (_1)
		{
		case 0:
			m_uiStateCtrl.SetToUIStateExtra("CanGet");
			break;
		case 1:
			m_uiStateCtrl.SetToUIStateExtra("Got1");
			break;
		case 2:
			m_uiStateCtrl.SetToUIStateExtra("CanNotGet");
			break;
		}
	}
}
