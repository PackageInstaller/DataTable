using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CusGiftChooseItemCtrl : UIControllerBase
{
	public CommonItemIconUIController mItemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowItem(ItemType _1, int _1, int _1, Action<UIControllerBase> _1 = null)
	{
		if (mItemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			if (m_itemRoot != null)
			{
				gameObject.transform.SetParent(m_itemRoot.transform, worldPositionStays: false);
			}
			else
			{
				gameObject.transform.SetParent(transform, worldPositionStays: false);
			}
			mItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			mItemCtrl.Init();
		}
		mItemCtrl.SetActiveSafely(_1: true);
		mItemCtrl.SetItemInfo(_1, _1, _1.ToString(), _1 > 0);
		if (_1 == null)
		{
			mItemCtrl.RegisterDefaultItemClick();
		}
		else
		{
			mItemCtrl.RegisterItemClickEvent(_1);
		}
	}

	public void ShowEmpty()
	{
		if (mItemCtrl != null)
		{
			mItemCtrl.SetActiveSafely(_1: false);
		}
	}

	public void SetSelect(bool _1)
	{
		if (mItemCtrl != null)
		{
			mItemCtrl.ShowFrame(_1);
		}
	}
}
