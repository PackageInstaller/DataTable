using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainBattlePanelUIController : UIControllerBase
{
	public Action<TaiWuXiShuaiCricketInfo, GameObject> ActionOnCricketClick;

	private const int RewardSlotCount = 3;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string StateNormal = "Normal";

	private const string StateGot = "Got";

	private const string StateEmpty = "Empty";

	private readonly TaiWuXiShuaiCricketItemUIController[] m_cricketItemCtrls = new TaiWuXiShuaiCricketItemUIController[3];

	private readonly CommonItemIconUIController[] m_rewardIconCtrls = new CommonItemIconUIController[3];

	private readonly CommonUIStateController[] m_rewardItemStates = new CommonUIStateController[3];

	private readonly Transform[] m_rewardDummies = new Transform[3];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_state;

	[AutoBind("./Root/Detail/NameGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./Root/DialogChar0", AutoBindAttribute.InitState.NotInit, true)]
	public FlatActorWrap m_actorWrap;

	[AutoBind("./Root/Detail/BagGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_cricketItem1;

	[AutoBind("./Root/Detail/BagGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_cricketItem2;

	[AutoBind("./Root/Detail/BagGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_cricketItem3;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rewardItem1;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item1/ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_rewardDummy1;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rewardItem2;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item2/ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_rewardDummy2;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rewardItem3;

	[AutoBind("./Root/Detail/RewardGroup/ItemGroup/Item3/ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_rewardDummy3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitCricketItems();
		InitRewardItems();
		Hide();
	}

	public override void Clear()
	{
		TaiWuXiShuaiCricketItemUIController[] cricketItemCtrls = m_cricketItemCtrls;
		foreach (TaiWuXiShuaiCricketItemUIController taiWuXiShuaiCricketItemUIController in cricketItemCtrls)
		{
			if (taiWuXiShuaiCricketItemUIController != null)
			{
				taiWuXiShuaiCricketItemUIController.ActionOnClick = null;
			}
		}
		ActionOnCricketClick = null;
		m_actorWrap?.ClearCachedRes();
		base.Clear();
	}

	public void Refresh(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (p1 == null || p1.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			Hide();
			return;
		}
		ConfigDataTaiWuXiShuaiMasterNodeInfo masterConfig = p1.GetMasterConfig();
		if (masterConfig == null)
		{
			Hide();
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		SetState("Show");
		RefreshMasterInfo(masterConfig);
		RefreshCrickets(p1.GetBattleCricketDisplayInfos(), masterConfig.DisplayCricketIndex);
		RefreshRewards(masterConfig.FirstRewardDropId, p1.IsMasterPassed());
	}

	public void Hide()
	{
		if (!SetState("Close"))
		{
			gameObject.SetActiveSafely(p2: false);
		}
	}

	private void InitCricketItems()
	{
		m_cricketItemCtrls[0] = CreateCricketItemCtrl(m_cricketItem1);
		m_cricketItemCtrls[1] = CreateCricketItemCtrl(m_cricketItem2);
		m_cricketItemCtrls[2] = CreateCricketItemCtrl(m_cricketItem3);
	}

	private TaiWuXiShuaiCricketItemUIController CreateCricketItemCtrl(GameObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiCricketItemUIController taiWuXiShuaiCricketItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(p1);
		if (taiWuXiShuaiCricketItemUIController != null)
		{
			taiWuXiShuaiCricketItemUIController.ActionOnClick = OnCricketClick;
		}
		return taiWuXiShuaiCricketItemUIController;
	}

	private void InitRewardItems()
	{
		m_rewardItemStates[0] = m_rewardItem1;
		m_rewardItemStates[1] = m_rewardItem2;
		m_rewardItemStates[2] = m_rewardItem3;
		m_rewardDummies[0] = m_rewardDummy1;
		m_rewardDummies[1] = m_rewardDummy2;
		m_rewardDummies[2] = m_rewardDummy3;
		for (int i = 0; i < 3; i++)
		{
			if (!(m_rewardDummies[i] == null))
			{
				m_rewardIconCtrls[i] = CommonItemIconUIController.CreateItemIcon(m_rewardDummies[i], null, p3: true, p4: true);
			}
		}
	}

	private void RefreshMasterInfo(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		if (m_nameText != null)
		{
			m_nameText.text = p1.MasterName;
		}
		if (!(m_actorWrap == null))
		{
			if (p1.CharSpine <= 0)
			{
				m_actorWrap.ClearCachedRes();
			}
			else
			{
				m_actorWrap.SetActor(p1.CharSpine, EFlatActorRootType.DialogLarge, EFlatActorResourceType.Character, EFlatActorType.Spine);
			}
		}
	}

	private void RefreshCrickets(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, int p2)
	{
		for (int i = 0; i < m_cricketItemCtrls.Length; i++)
		{
			TaiWuXiShuaiCricketItemUIController taiWuXiShuaiCricketItemUIController = m_cricketItemCtrls[i];
			if (!(taiWuXiShuaiCricketItemUIController == null))
			{
				TaiWuXiShuaiCricketInfo p3 = null;
				if (i == p2 && p1 != null && i < p1.Count)
				{
					p3 = p1.get_Item(i);
				}
				taiWuXiShuaiCricketItemUIController.Refresh(p3);
			}
		}
	}

	private void RefreshRewards(int p1, bool p2)
	{
		List<BagItem> p3 = null;
		if (p1 > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out p3);
		}
		for (int i = 0; i < 3; i++)
		{
			BagItem bagItem = ((p3 != null && i < p3.Count) ? p3.get_Item(i) : null);
			CommonUIStateController p4 = m_rewardItemStates[i];
			string p5;
			if (bagItem == null)
			{
				p5 = "Empty";
			}
			else
			{
				p5 = (p2 ? "Got" : "Normal");
			}
			SetRewardItemState(p4, p5);
			if (m_rewardIconCtrls[i] != null && bagItem != null)
			{
				m_rewardIconCtrls[i].SetItemInfo(bagItem);
			}
		}
	}

	private static void SetRewardItemState(CommonUIStateController p1, string p2)
	{
		if (!(p1 == null) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2);
		}
	}

	private bool SetState(string p1)
	{
		if (m_state == null || m_state.GetUIStateDescByName(p1) == null)
		{
			return false;
		}
		m_state.SetToUIStateExtra(p1);
		return true;
	}

	private void OnCricketClick(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		ActionOnCricketClick?.Invoke(p1, p2);
	}
}
