using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoRewardUIController : UIControllerBase
{
	private List<BagItem> m_rewards;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ItemGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_listView;

	[AutoBind("./ItemGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnItemCreate;
		m_objPool.CreatePools();
	}

	public override void Clear()
	{
		base.Clear();
		m_rewards = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "ShowNormal" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<BagItem> p1)
	{
		m_rewards = p1;
		if (m_rewards != null)
		{
			m_listView.totalCount = m_rewards.Count;
			m_listView.RefillCells();
		}
	}

	private void OnItemCreate(string p1, GameObject p2)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = GameObjectUtility.AddControllerToGameObject<FaBaoSlotIconUIController>(p2);
		faBaoSlotIconUIController.Init();
		faBaoSlotIconUIController.RegisterItemClickEvent(OnBagItemClick);
		faBaoSlotIconUIController.RegisterItemNeedFillEvent(OnItemUpdate);
	}

	private void OnItemUpdate(UIControllerBase p1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = p1 as FaBaoSlotIconUIController;
		if (!(faBaoSlotIconUIController == null) && m_rewards != null)
		{
			int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_rewards.Count)
			{
				BagItem bagItem = m_rewards.get_Item(itemIndex);
				faBaoSlotIconUIController.SetActiveSafely(p2: true);
				faBaoSlotIconUIController.ShowItem(bagItem.m_itemId);
				faBaoSlotIconUIController.ShowFrame(p1: false);
				faBaoSlotIconUIController.ShowNewImage(FaBaoUtility.m_newLinBaoIds.Contains(bagItem.m_itemId));
			}
			else
			{
				faBaoSlotIconUIController.ShowNorState();
			}
		}
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = p1 as FaBaoSlotIconUIController;
		if (!(faBaoSlotIconUIController == null) && m_rewards != null)
		{
			int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_rewards.Count)
			{
				BagItem bagItem = m_rewards.get_Item(itemIndex);
				FaBaoLingBaoTipUITask.StartTask(null, bagItem.m_itemId, p1.gameObject);
			}
		}
	}
}
