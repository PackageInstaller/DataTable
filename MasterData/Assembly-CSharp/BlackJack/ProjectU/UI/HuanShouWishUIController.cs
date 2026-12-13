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
		m_rewardPreviewItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<HuanShouPrayPointItemUIController>(m_prayItemObj);
		m_prayItemPool.Setup(m_prayItemObj, m_prayItemRoot);
		m_prayItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetSweepResultUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, "OutGold", false, true));
	}

	public void ClearPanel()
	{
		m_rewardItemStateCtrl.SetToUIStateExtra("Normal");
		m_prayButton.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(_1);
		m_rewardItemStateCtrl.SetToUIStateExtra((configDataSBSectHuanShouPrayPointInfo == null) ? "Normal" : "GoldAni+Stay", false, false);
		m_prayItemPool.Deactive();
		foreach (int item in _1)
		{
			bool _2 = false;
			HuanShouPrayPointItemUIController huanShouPrayPointItemUIController = m_prayItemPool.Allocate(out _2);
			if (_2)
			{
				huanShouPrayPointItemUIController.Init();
				huanShouPrayPointItemUIController.EventOnButtonClick += OnPrayPointItemClick;
			}
			huanShouPrayPointItemUIController.UpdateItem(item, _1);
		}
		List<ItemInfo> list = new List<ItemInfo>();
		if (configDataSBSectHuanShouPrayPointInfo != null)
		{
			list.AddRange(configDataSBSectHuanShouPrayPointInfo.ProduceItems);
		}
		m_rewardPreviewItemPool.Deactive();
		foreach (ItemInfo item2 in list)
		{
			bool _3 = false;
			HuanShouPrayPointPreviewItemUIController huanShouPrayPointPreviewItemUIController = m_rewardPreviewItemPool.Allocate(out _3);
			if (_3)
			{
				huanShouPrayPointPreviewItemUIController.Init();
				huanShouPrayPointPreviewItemUIController.EventOnButtonClick += OnPrayPointPreviewItemClick;
			}
			huanShouPrayPointPreviewItemUIController.UpdateItem(item2);
		}
		m_prayButton.SetActiveSafely(configDataSBSectHuanShouPrayPointInfo != null);
		m_timeText.text = $"{GameStaticVar.gamePlayer._0024dde()}/{ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SBSectHuanShouDailyPrayTime)}";
	}

	private void OnPrayPointItemClick(int _1)
	{
		if (EventOnPrayItemClick != null)
		{
			EventOnPrayItemClick(_1);
		}
	}

	private void OnPrayPointPreviewItemClick(ItemInfo _1, GameObject _1)
	{
		if (EventOnPrayPreviewItemClick != null)
		{
			EventOnPrayPreviewItemClick(_1, _1);
		}
	}
}
