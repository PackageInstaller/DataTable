using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameEnterLevelRwdUIController : UIControllerBase
{
	public Action<FlopGameEnterLevelRwdUIController> EventOnClick;

	public BagItem m_item;

	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Carried", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_carried;

	public void ShowView(BagItem _1)
	{
		m_item = _1;
		m_itemCtrl.SetItemInfo(_1, _1: false, CharacterDetailDataType.Normal);
	}

	public void ShowCheckFrame(bool _1)
	{
		m_carried.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnClick);
	}

	private void OnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
