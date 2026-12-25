using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallUIController : UIControllerBase
{
	private ConfigDataSouShenConstInfo m_shenConstInfo;

	private SouShenGuildHallInfo m_souShenGuildHallInfo;

	private SouShenDateTimeUIController m_timeCtrl;

	public EasyObjectPool m_hudObjPool;

	public List<HallSceneBaseItemController> m_titleCtrls = new List<HallSceneBaseItemController>();

	public HallBossItemController m_bossItemCtrl;

	public HallRestItemController m_resetTitleCtrl;

	public HallDrawCardItemController m_drawCardTitleCtrl;

	public CommonCurrencyItemsUIController m_currencyCtrl;

	private HallUITask m_uiTask;

	private HallFunDescUIController m_descCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/TopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyGroup;

	[AutoBind("./Root/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Root/ButtonGroup/EditCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_editCardButton;

	[AutoBind("./Root/ButtonGroup/EditCardButton/Tips", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_editorTips;

	[AutoBind("./Root/ButtonGroup/CatStoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_catStoreButton;

	[AutoBind("./Root/ButtonGroup/CatStoreButton/NewTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_catStoreNewTip;

	[AutoBind("./Root/ButtonGroup/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./Root/ButtonGroup/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reviewButton;

	[AutoBind("./Root/ChuXingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chuXingButton;

	[AutoBind("./Root/PvPButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pvpButton;

	[AutoBind("./Root/TitleDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleDummy;

	[AutoBind("./Root/Prefab/OrdinarySpiritualMaster", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ordinarySpiritualMaster;

	[AutoBind("./Root/Prefab/SuperSpiritualMaster", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_superSpiritualMaster;

	[AutoBind("./Root/Prefab/Npc", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_npc;

	[AutoBind("./Root/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_perfab;

	[AutoBind("./Root/Prefab/Rest", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rest;

	[AutoBind("./Root/Prefab/Qinling", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_qinling;

	[AutoBind("./Root/BookButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bookButton;

	[AutoBind("./Root/TopGroup/Currency2", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_currency2;

	[AutoBind("./Root/RightTimeDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightTimeDummy;

	[AutoBind("./Root/DescDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descDummy;

	[AutoBind("./Root/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tipsButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(SouShenGuildHallInfo p1)
	{
		m_souShenGuildHallInfo = p1;
		m_shenConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenConstInfo(1);
		ShowCurrency();
		UpdateBtn();
		m_timeCtrl.UpdateView();
	}

	protected void LateUpdate()
	{
		if (m_uiTask != null && !(m_uiTask.SceneController() == null) && !(m_uiTask.SceneController().CampCamera == null))
		{
			UpdateTitle(Time.deltaTime, m_uiTask.SceneController().CampCamera);
		}
	}

	public void UpdateTitle(float p1, Camera p2)
	{
		foreach (HallSceneBaseItemController titleCtrl in m_titleCtrls)
		{
			if (!(titleCtrl.m_slot == null))
			{
				titleCtrl.UpdateItemPos(p1, p2, titleCtrl.m_slot.HallChrActor.HudRoot(), 0f);
			}
		}
		HallBossItemController bossItemCtrl = m_bossItemCtrl;
		if (bossItemCtrl != null && bossItemCtrl.m_slot != null)
		{
			bossItemCtrl.UpdateItemPos(p1, p2, bossItemCtrl.m_slot.HudRoot(), 0f);
		}
		HallRestItemController resetTitleCtrl = m_resetTitleCtrl;
		if (resetTitleCtrl != null && resetTitleCtrl.m_slot != null && resetTitleCtrl.gameObject.activeSelf)
		{
			resetTitleCtrl.UpdateItemPos(p1, p2, resetTitleCtrl.m_slot.HudRoot(), 0f);
		}
		HallDrawCardItemController drawCardTitleCtrl = m_drawCardTitleCtrl;
		if (drawCardTitleCtrl != null && drawCardTitleCtrl.m_slot != null && drawCardTitleCtrl.gameObject.activeSelf)
		{
			drawCardTitleCtrl.UpdateItemPos(p1, p2, drawCardTitleCtrl.m_slot.HudRoot(), 0f);
		}
	}

	public void SetBelongTask(HallUITask p1)
	{
		m_uiTask = p1;
	}

	public void CleanCache()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyGroup);
		m_currencyCtrl.Init(2, null);
		m_currencyCtrl.RegisterItemClick(OnCurrencyItemClick);
		GameObject p = GameObjectUtility.CloneGameObject(m_superSpiritualMaster.gameObject, m_titleDummy.transform);
		m_bossItemCtrl = GameObjectUtility.AddControllerToGameObject<HallBossItemController>(p);
		p = GameObjectUtility.CloneGameObject(m_rest.gameObject, m_titleDummy.transform);
		m_resetTitleCtrl = GameObjectUtility.AddControllerToGameObject<HallRestItemController>(p);
		p = GameObjectUtility.CloneGameObject(m_qinling.gameObject, m_titleDummy.transform);
		m_drawCardTitleCtrl = GameObjectUtility.AddControllerToGameObject<HallDrawCardItemController>(p);
		m_hudObjPool = m_titleDummy.GetOrAddComponent<EasyObjectPool>();
		m_hudObjPool.poolInfo = new PoolInfo[2]
		{
			new PoolInfo
			{
				fixedSize = false,
				poolSize = 10,
				poolName = "Normal",
				prefab = m_ordinarySpiritualMaster.gameObject
			},
			new PoolInfo
			{
				fixedSize = false,
				poolSize = 5,
				poolName = "Npc",
				prefab = m_npc.gameObject
			}
		};
		m_hudObjPool.CreatePools();
		m_timeCtrl = SouShenDateTimeUIController.CreateUIController(m_rightTimeDummy.transform);
		GameObject p2 = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodDescUIPrefab.prefab"), m_descDummy.transform);
		m_descCtrl = GameObjectUtility.AddControllerToGameObject<HallFunDescUIController>(p2);
		m_descCtrl.SetActiveSafely(p2: false);
		m_tipsButton.onClick.AddListener(() =>
		{
			if (m_descCtrl != null)
			{
				m_descCtrl.Show();
			}
		});
	}

	public void ClearTitle()
	{
		for (int i = 0; i < m_titleCtrls.Count; i++)
		{
			m_hudObjPool.ReturnObjectToPool(m_titleCtrls.get_Item(i).gameObject);
			m_titleCtrls.get_Item(i).Clear();
		}
		m_titleCtrls.Clear();
	}

	public void UpdateBtn()
	{
		int p = 0;
		bool p2 = GameStaticVar.gamePlayer._0024CFe(out p);
		SetBtnEnable(m_editCardButton, p2);
		SetBtnEnable(m_achievementButton, UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenAchievement, p2: false));
		SetBtnEnable(m_reviewButton, SouShenReviewUITask.IsReviewOpen());
		ConfigDataLoader.Instance.GetConfigDataStoreInfo(114);
		SetBtnEnable(m_catStoreButton, HallUtils.IsStoreOpen());
		if (m_catStoreNewTip != null)
		{
			m_catStoreNewTip.SetActiveSafely(HallUtils.IsNewStore());
		}
		SetBtnEnable(m_pvpButton, p2: false);
		m_bookButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenMentorVolume, p2: false));
		bool p3 = GameStaticVar.gamePlayer._0024AFe(out p);
		SetBtnEnable(m_chuXingButton, p3);
	}

	public void SetBtnEnable(Button p1, bool p2)
	{
		p1.SetActiveSafely(p2);
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
		if ((component != null) & p2)
		{
			component.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateTitle()
	{
		ClearTitle();
		foreach (HallCharActor refineActor in m_uiTask.SceneController().RefineActors)
		{
			GameObject objectFromPool = m_hudObjPool.GetObjectFromPool("Normal");
			HallSceneItemController hallSceneItemController = objectFromPool.GetComponent<HallSceneItemController>();
			if (hallSceneItemController == null)
			{
				hallSceneItemController = GameObjectUtility.AddControllerToGameObject<HallSceneItemController>(objectFromPool);
			}
			hallSceneItemController.ShowItem(refineActor.m_refinerInfo, refineActor.HallCharSlotSetting);
			m_titleCtrls.Add(hallSceneItemController);
		}
		foreach (HallNpcCharActor npcActor in m_uiTask.SceneController().NpcActors)
		{
			if (!(npcActor == null))
			{
				GameObject objectFromPool2 = m_hudObjPool.GetObjectFromPool("Npc");
				HallNpcItemController hallNpcItemController = objectFromPool2.GetComponent<HallNpcItemController>();
				if (hallNpcItemController == null)
				{
					hallNpcItemController = GameObjectUtility.AddControllerToGameObject<HallNpcItemController>(objectFromPool2);
				}
				hallNpcItemController.ShowItem(npcActor.HallCharSlotSetting, npcActor.m_npcInfo);
				m_titleCtrls.Add(hallNpcItemController);
			}
		}
		UpdateOtherTitle();
	}

	public void RefreshTitle()
	{
		foreach (HallSceneBaseItemController titleCtrl in m_titleCtrls)
		{
			titleCtrl.RefreshUI();
		}
		UpdateOtherTitle();
	}

	public void UpdateOtherTitle()
	{
		int p = 0;
		bool flag = GameStaticVar.gamePlayer._0024BFe(out p);
		m_resetTitleCtrl.SetActiveSafely(flag);
		if (flag)
		{
			m_resetTitleCtrl.ShowItem(m_uiTask.SceneController().RestSlotSetting);
		}
		bool flag2 = GameStaticVar.gamePlayer._0024cFe(out p);
		m_drawCardTitleCtrl.SetActiveSafely(flag2);
		if (flag2)
		{
			m_drawCardTitleCtrl.ShowItem(m_uiTask.SceneController().DrawCardSlotSetting);
		}
		bool flag3 = HallBossUITask.IsHallBossOpen() && HallUtils.IsHallOpen(p1: false);
		m_bossItemCtrl.SetActiveSafely(flag3);
		if (flag3)
		{
			m_bossItemCtrl.ShowItem(m_uiTask.SceneController().BossSlotSetting);
		}
		m_editorTips.SetActiveSafely(!HallUtils.CanFormationCardGroup());
	}

	private void ShowCurrency()
	{
		List<int> p = new List<int> { m_shenConstInfo.YaoChenItemId, m_shenConstInfo.StoreItem };
		m_currencyCtrl.RefreshItems(p);
		m_currency2.SetActiveSafely(HallUtils.IsStoreOpen());
	}

	private void OnCurrencyItemClick(int p1, ItemType p2)
	{
		ItemGetApproachUITask.StartUITask(p2, p1, m_uiTask.CurrentIntent);
	}
}
