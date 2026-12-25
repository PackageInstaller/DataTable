using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolTipUIController : UIControllerBase
{
	private int m_nodeId;

	public ConfigDataFlowerPoolNodeInfo m_poolNodeConf;

	private FlowerPoolHomeBuilding m_homeBuilding;

	private List<WeaponItemBtnUIController> m_itemBtnLst = new List<WeaponItemBtnUIController>();

	private GameObjectPool<FlowerPoolTipUnlockUIController> m_unlockPool = new GameObjectPool<FlowerPoolTipUnlockUIController>();

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/IconGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./Detail/IconGroup/Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/RsualtGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_resultGroupNew;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton1;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton2;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton3;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton4;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton5;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton6", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton6;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_completeTimeText;

	[AutoBind("./Detail/RsualtGroupNew/DoneGroup/Text_Time", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_textTime;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/RsualtGroupNew/DoneGroup/RecommendButtonBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recommendButtonBig;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lvGroup;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	public event Action<ItemType, int, int> EventWeaponShowMat;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_nodeId = p1;
		m_poolNodeConf = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(p1);
		m_homeBuilding = GameStaticVar.gamePlayer._0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (m_poolNodeConf == null || m_homeBuilding == null)
		{
			Debug.LogError("in FlowerPoolTipUIController, get conf error !!!");
		}
		else
		{
			ShowInternal();
		}
	}

	public void CleanCache()
	{
		m_nodeId = 0;
	}

	public void ShowTick()
	{
		if (m_homeBuilding != null && m_nodeId == m_homeBuilding.ProcessingUnlockNode && m_nodeId != 0)
		{
			TimeSpan timeSpan = m_homeBuilding.ProcessingUnlockNodeEndTime - GameStaticVar.playerContext.GetCurrServerTime();
			timeSpan = ((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero);
			m_textTime.text = UIUtility.TimeSpanToStringDay2(timeSpan);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Button[] array = new Button[6] { m_itemButton1, m_itemButton2, m_itemButton3, m_itemButton4, m_itemButton5, m_itemButton6 };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = GameObjectUtility.AddControllerToGameObject<WeaponItemBtnUIController>(array[i].gameObject);
			weaponItemBtnUIController.EventOnItemClick += OnMatClick;
			m_itemBtnLst.Add(weaponItemBtnUIController);
		}
		m_unlockPool.Setup(m_item1, m_lvGroup);
		m_item1.SetActiveSafely(p2: false);
	}

	private void ShowInternal()
	{
		m_titleText.text = ConfigDataUtils._0024Shb(m_poolNodeConf.NameStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(m_poolNodeConf.DescStrKey);
		if (!string.IsNullOrEmpty(m_poolNodeConf.Icon))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(m_poolNodeConf.Icon);
		}
		m_redMark.SetActiveSafely(p2: false);
		List<int> list = m_homeBuilding.GetAllUnlockedNodeIds().ToList();
		int processingUnlockNode = m_homeBuilding.ProcessingUnlockNode;
		int p;
		if (list.Contains(m_nodeId))
		{
			m_resultGroupNew.SetToUIStateExtra("Finish");
		}
		else if (m_nodeId == processingUnlockNode)
		{
			m_resultGroupNew.SetToUIStateExtra("Blossoming");
			ShowTick();
		}
		else if (GameStaticVar.gamePlayer._0024cQD(m_poolNodeConf.ConditionInfos, out p))
		{
			m_resultGroupNew.SetToUIStateExtra("CanBlossomy");
			ShowMat();
			if (GameStaticVar.gamePlayer._0024Tce(m_poolNodeConf.ID, out p) && GameStaticVar.gamePlayer._0024UiD(m_poolNodeConf.Materials))
			{
				m_redMark.SetActiveSafely(p2: true);
			}
		}
		else
		{
			ShowUnlockTips();
			m_resultGroupNew.SetToUIStateExtra("Locked");
		}
	}

	private void ShowUnlockTips()
	{
		m_unlockPool.Deactive();
		string[] array = ConfigDataUtils._0024Shb(m_poolNodeConf.NodeUnlockCondDescStrKey).Split('|');
		List<ConditionInfo> conditionInfos = m_poolNodeConf.ConditionInfos;
		for (int i = 0; i < array.Length && i < conditionInfos.Count; i++)
		{
			bool p = false;
			m_unlockPool.Allocate(out p).ShowView(array[i], conditionInfos.get_Item(i));
		}
	}

	private void ShowMat()
	{
		RepeatedField<ItemInfo> materials = m_poolNodeConf.Materials;
		for (int i = 0; i < m_itemBtnLst.Count; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = m_itemBtnLst.get_Item(i);
			if (i < materials.Count)
			{
				weaponItemBtnUIController.ShowView(materials.get_Item(i));
			}
			else
			{
				weaponItemBtnUIController.ShowView(null);
			}
		}
		int needTime = m_poolNodeConf.NeedTime;
		string arg = UIUtility.TimeSpanToString(new TimeSpan(0, 0, needTime));
		m_completeTimeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip5), arg);
	}

	private void OnMatClick(ItemInfo p1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(p1.ItemType, p1.ItemId, p1.Count);
		}
	}
}
