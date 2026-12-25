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

	public void ShowItem(ItemType p1, int p2, int p3, Action<UIControllerBase> p4 = null)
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
		mItemCtrl.SetActiveSafely(p2: true);
		mItemCtrl.SetItemInfo(p1, p2, p3.ToString(), p3 > 0);
		if (p4 == null)
		{
			mItemCtrl.RegisterDefaultItemClick();
		}
		else
		{
			mItemCtrl.RegisterItemClickEvent(p4);
		}
	}

	public void ShowEmpty()
	{
		if (mItemCtrl != null)
		{
			mItemCtrl.SetActiveSafely(p2: false);
		}
	}

	public void SetSelect(bool p1)
	{
		if (mItemCtrl != null)
		{
			mItemCtrl.ShowFrame(p1);
		}
	}
}
