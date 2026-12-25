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

public class HuanShouWishUIController : UIControllerBase
{
	private GameObjectPool<HuanShouPrayPointPreviewItemUIController> m_rewardPreviewItemPool = new GameObjectPool<HuanShouPrayPointPreviewItemUIController>();

	private GameObjectPool<HuanShouPrayPointItemUIController> m_prayItemPool = new GameObjectPool<HuanShouPrayPointItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItemStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/UnitingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_prayButton;

	[AutoBind("./PlayerCurrency/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addTimeButton;

	[AutoBind("./PlayerCurrency/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Detail/Centre", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardPreviewRoot;

	[AutoBind("./Detail/Centre/ItemGold1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardPreviewItemObj;

	[AutoBind("./Detail/SpiritualWay ", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prayItemRoot;

	[AutoBind("./Detail/SpiritualWay /ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prayItemObj;

	[AutoBind("./Detail/PrayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hangUpButton;

	public event Action<int> EventOnPrayItemClick;

	public event Action<ItemInfo, GameObject> EventOnPrayPreviewItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<HuanShouPrayPointPreviewItemUIController>(m_rewardPreviewItemObj);
		m_rewardPreviewItemPool.Setup(m_rewardPreviewItemObj, m_rewardPreviewRoot);
		m_rewardPreviewItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<HuanShouPrayPointItemUIController>(m_prayItemObj);
		m_prayItemPool.Setup(m_prayItemObj, m_prayItemRoot);
		m_prayItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetSweepResultUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, "OutGold", p3: false, p4: true));
	}

	public void ClearPanel()
	{
		m_rewardItemStateCtrl.SetToUIStateExtra("Normal");
		m_prayButton.SetActiveSafely(p2: false);
	}

	public void UpdatePanel(int p1, List<int> p2)
	{
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(p1);
		m_rewardItemStateCtrl.SetToUIStateExtra((configDataSBSectHuanShouPrayPointInfo == null) ? "Normal" : "GoldAni+Stay", p2: false, p3: false);
		m_prayItemPool.Deactive();
		foreach (int item in p2)
		{
			bool p3 = false;
			HuanShouPrayPointItemUIController huanShouPrayPointItemUIController = m_prayItemPool.Allocate(out p3);
			if (p3)
			{
				huanShouPrayPointItemUIController.Init();
				huanShouPrayPointItemUIController.EventOnButtonClick += OnPrayPointItemClick;
			}
			huanShouPrayPointItemUIController.UpdateItem(item, p1);
		}
		List<ItemInfo> list = new List<ItemInfo>();
		if (configDataSBSectHuanShouPrayPointInfo != null)
		{
			list.AddRange(configDataSBSectHuanShouPrayPointInfo.ProduceItems);
		}
		m_rewardPreviewItemPool.Deactive();
		foreach (ItemInfo item2 in list)
		{
			bool p4 = false;
			HuanShouPrayPointPreviewItemUIController huanShouPrayPointPreviewItemUIController = m_rewardPreviewItemPool.Allocate(out p4);
			if (p4)
			{
				huanShouPrayPointPreviewItemUIController.Init();
				huanShouPrayPointPreviewItemUIController.EventOnButtonClick += OnPrayPointPreviewItemClick;
			}
			huanShouPrayPointPreviewItemUIController.UpdateItem(item2);
		}
		m_prayButton.SetActiveSafely(configDataSBSectHuanShouPrayPointInfo != null);
		m_timeText.text = $"{GameStaticVar.gamePlayer._0024Lee()}/{ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouDailyPrayTime)}";
	}

	private void OnPrayPointItemClick(int p1)
	{
		if (EventOnPrayItemClick != null)
		{
			EventOnPrayItemClick(p1);
		}
	}

	private void OnPrayPointPreviewItemClick(ItemInfo p1, GameObject p2)
	{
		if (EventOnPrayPreviewItemClick != null)
		{
			EventOnPrayPreviewItemClick(p1, p2);
		}
	}
}
