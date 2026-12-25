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

public class XuanYuanSwordTalentTreeUIController : UIControllerBase
{
	private List<XuanYuanSwordTalentLayerUIController> m_talentLayerCtrlList = new List<XuanYuanSwordTalentLayerUIController>();

	private GameObjectPool<XuanYuanSwordTalentLayerUIController> m_singularLayerItemPool = new GameObjectPool<XuanYuanSwordTalentLayerUIController>();

	private GameObjectPool<XuanYuanSwordTalentLayerUIController> m_pluralLayerItemPool = new GameObjectPool<XuanYuanSwordTalentLayerUIController>();

	public XuanYuanSwordTalentDescItemUIController m_curTalentDescCtrl;

	public XuanYuanSwordTalentDescItemUIController m_nextTalentDescCtrl;

	public XuanYuanSwordTalentItemUIController m_curIconCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./StarDetaillPanel/DownButton/StarButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelUpButton;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curTalentItemRoot;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curTalentNameText;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curTalentLevelText;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level/LevelGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curTalentMaxLevelText;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_talentLevelStateCtrl;

	[AutoBind("./StarDetaillPanel/GiftGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descStateCtrl;

	[AutoBind("./StarDetaillPanel/DownButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./TitleImage/Food/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_talentPointText;

	[AutoBind("./StarDetaillPanel/DownButton/Food/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_talentNeedPointText;

	[AutoBind("./StarDetaillPanel/GiftGroup/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curTalentDescObj;

	[AutoBind("./StarDetaillPanel/GiftGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nextTalentDescObj;

	[AutoBind("./Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_talentNodeObj;

	[AutoBind("./Scroll/Viewport/StarGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_talentLayerRoot;

	[AutoBind("./Scroll/Viewport/StarGroupNew/Itemsingular", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerSingularItemRoot;

	[AutoBind("./Scroll/Viewport/StarGroupNew/Itemplural", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerPluralItemRoot;

	[AutoBind("./TitleImage/Food/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentItemImage1;

	[AutoBind("./StarDetaillPanel/DownButton/Food/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentItemImage2;

	[AutoBind("./TitleImage/Food", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentItemButton1;

	[AutoBind("./StarDetaillPanel/DownButton/Food", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentItemButton2;

	[AutoBind("./StarDetaillPanel/DownButton/Lock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelUpText;

	public event Action<int> EventOnTalentNodeItemClick;

	public event Action<GameObject> EventOnTalentIconClick;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentLayerUIController>(m_layerPluralItemRoot);
		GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentLayerUIController>(m_layerSingularItemRoot);
		m_singularLayerItemPool.Setup(m_layerSingularItemRoot, m_talentLayerRoot);
		m_pluralLayerItemPool.Setup(m_layerPluralItemRoot, m_talentLayerRoot);
		m_layerPluralItemRoot.SetActiveSafely(p2: false);
		m_layerSingularItemRoot.SetActiveSafely(p2: false);
		m_curTalentDescCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentDescItemUIController>(m_curTalentDescObj);
		m_nextTalentDescCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentDescItemUIController>(m_nextTalentDescObj);
		m_curIconCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTalentItemUIController>(m_curTalentItemRoot);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerTalentItemID));
		m_talentItemImage1.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_talentItemImage2.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		SetButtonClickListener("m_talentItemButton1", OnTalentIcon1Click);
		SetButtonClickListener("m_talentItemButton2", OnTalentIcon2Click);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateTalentTree(Dictionary<int, List<int>> p1)
	{
		List<int> list = new List<int>(p1.Keys);
		list.Sort();
		for (int i = 0; i < m_talentLayerCtrlList.Count; i++)
		{
			if (i < list.Count)
			{
				m_talentLayerCtrlList.get_Item(i).UpdateLayer(i, list.get_Item(i), p1.get_Item(list.get_Item(i)));
				m_talentLayerCtrlList.get_Item(i).SetActiveSafely(p2: true);
			}
			else
			{
				m_talentLayerCtrlList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public void InitTalentTree(Dictionary<int, List<int>> p1)
	{
		m_talentLayerCtrlList.Clear();
		m_singularLayerItemPool.Deactive();
		m_pluralLayerItemPool.Deactive();
		List<int> list = new List<int>(p1.Keys);
		list.Sort();
		foreach (int item in list)
		{
			XuanYuanSwordTalentLayerUIController xuanYuanSwordTalentLayerUIController = ((p1.get_Item(item) != null && p1.get_Item(item).Count % 2 != 0) ? m_singularLayerItemPool : m_pluralLayerItemPool).Allocate();
			xuanYuanSwordTalentLayerUIController.Init((p1.get_Item(item) != null) ? p1.get_Item(item).Count : 0, m_talentNodeObj, OnTalentNodeItemClick);
			m_talentLayerCtrlList.Add(xuanYuanSwordTalentLayerUIController);
			xuanYuanSwordTalentLayerUIController.transform.SetAsLastSibling();
		}
		m_talentLayerRoot.transform.localPosition = Vector3.zero;
	}

	public void UpdateTalentPanel(int p1, int p2, int p3)
	{
		m_talentPointText.text = GameStaticVar.gamePlayer._0024SVd().ToString();
		ConfigDataClimbTowerTalentTreeNodeInfo configDataClimbTowerTalentTreeNodeInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentTreeNodeInfo(p1);
		m_curIconCtrl.UpdateItem(p1);
		m_curTalentNameText.text = ConfigDataUtils._0024Shb((configDataClimbTowerTalentTreeNodeInfo != null) ? configDataClimbTowerTalentTreeNodeInfo.NameStrKey : string.Empty);
		m_curTalentLevelText.text = m_curIconCtrl.Level.ToString();
		m_curTalentMaxLevelText.text = ((configDataClimbTowerTalentTreeNodeInfo != null) ? configDataClimbTowerTalentTreeNodeInfo.TalentIDList.Count.ToString() : "0");
		m_talentLevelStateCtrl.SetToUIStateExtra(m_curIconCtrl.IsAllUnlock ? "Max" : "Normal");
		if (p3 == 0)
		{
			m_descStateCtrl.SetToUIStateExtra("MaxLevel");
			m_curTalentDescCtrl.UpdateItem(p2);
		}
		else
		{
			m_descStateCtrl.SetToUIStateExtra("Normal");
			m_curTalentDescCtrl.UpdateItem(p2);
			m_nextTalentDescCtrl.UpdateItem(p3);
		}
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(p3);
		if (m_curIconCtrl.IsAllUnlock || configDataClimbTowerTalentInfo == null)
		{
			m_buttonStateCtrl.SetToUIStateExtra("MaxLevel");
		}
		else
		{
			CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
			string p4;
			if (configDataClimbTowerTalentTreeNodeInfo.UsedTalentPoints > GameStaticVar.gamePlayer._0024tVd())
			{
				p4 = "Lock";
			}
			else
			{
				p4 = ((GameStaticVar.gamePlayer._0024SVd() < configDataClimbTowerTalentInfo.NeedTalentPoints) ? "CanNotBuy" : "Normal");
			}
			buttonStateCtrl.SetToUIStateExtra(p4);
			m_talentNeedPointText.text = $"{GameStaticVar.gamePlayer._0024SVd()}/{configDataClimbTowerTalentInfo.NeedTalentPoints}";
			m_levelUpText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordTalentUnlockTip), configDataClimbTowerTalentInfo.UsedTalentPoints);
		}
		foreach (XuanYuanSwordTalentLayerUIController talentLayerCtrl in m_talentLayerCtrlList)
		{
			talentLayerCtrl.SetTalentNodeSelected(p1);
		}
	}

	public void ShowItemLevelUpAni(int p1)
	{
		for (int i = 0; i < m_talentLayerCtrlList.Count; i++)
		{
			m_talentLayerCtrlList.get_Item(i).ShowLevelUpAni(p1);
		}
	}

	private void OnTalentNodeItemClick(int p1)
	{
		if (EventOnTalentNodeItemClick != null)
		{
			EventOnTalentNodeItemClick(p1);
		}
	}

	private void OnTalentIcon1Click(UIControllerBase p1)
	{
		if (EventOnTalentIconClick != null)
		{
			EventOnTalentIconClick(m_talentItemButton1.gameObject);
		}
	}

	private void OnTalentIcon2Click(UIControllerBase p1)
	{
		if (EventOnTalentIconClick != null)
		{
			EventOnTalentIconClick(m_talentItemButton2.gameObject);
		}
	}
}
