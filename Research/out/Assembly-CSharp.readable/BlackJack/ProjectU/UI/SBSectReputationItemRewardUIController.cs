using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationItemRewardUIController : UIControllerBase
{
	public Action<SBSectReputationItemRewardUIController> EventOnItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	public BagItem RewardItem { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(OnClick);
	}

	public void UpdateView(BagItem p1)
	{
		RewardItem = p1;
		m_stateCtrl.SetToUIStateExtra("Common");
		if (m_itemParent.childCount < 1)
		{
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemParent));
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(OnRewardItemClick);
		}
		m_itemParent.GetChild(0).GetComponent<CommonItemIconUIController>().SetItemInfo(p1);
	}

	public void UpdateView()
	{
		RewardItem = null;
		m_stateCtrl.SetToUIStateExtra("Lock");
	}

	private void OnClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnRewardItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
