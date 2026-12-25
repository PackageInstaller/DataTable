using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotTipUIController : UIControllerBase
{
	public enum UIState
	{
		Locked,
		UnLock,
		Add,
		Change,
		LevelUp,
		Full
	}

	private string m_titleStr;

	private FaBaoSlotLittleIconUIController m_littleIconCtrl;

	private List<ItemInfo> m_matInfos = new List<ItemInfo>();

	private ConfigDataFaBaoSoulSlotInfo m_slotConf;

	private List<FaBalSlotTipItemBtnUICtrl> m_itemBtnLst = new List<FaBalSlotTipItemBtnUICtrl>();

	private int m_slotId;

	private FaBaoActor m_faBaoActor;

	private FaBaoSoulSlotInfo m_slotInfo;

	private FaBaoSoulType m_soulType;

	private FaBaoSlotIconUIController m_iconCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBG;

	[AutoBind("./Root/PanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_panelGroup;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/Desc1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc1;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title1;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/title2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title2;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/Desc2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc2;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_underButton;

	[AutoBind("./Root/PanelGroup/Detail/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonImage;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/ButtonImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unLockBtn;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/DeedGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton1;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/DeedGroup/ItemButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton2;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/DeedGroup/ItemButton3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton3;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/DeedGroup/ItemButton4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton4;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/NeedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_needText;

	public ConfigDataFaBaoSoulSlotExtInfo CurSoulSlotExtInfo
	{
		get
		{
			if (m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				return m_slotConf.GetLinbaoSlotExtInfo();
			}
			int p = ((m_slotInfo != null) ? m_slotInfo.PointLevel : 0);
			return m_slotConf.GetPointLevelInfo(p);
		}
	}

	public ConfigDataFaBaoSoulSlotExtInfo NextSoulSlotExtInfo
	{
		get
		{
			if (m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				return null;
			}
			int num = ((m_slotInfo != null) ? m_slotInfo.PointLevel : 0);
			return m_slotConf.GetPointLevelInfo(num + 1);
		}
	}

	public bool IsPreConditionMatch
	{
		get
		{
			if (m_faBaoActor == null || m_slotConf == null)
			{
				return false;
			}
			ConfigDataFaBaoSoulSlotExtInfo getUnlockSlotExtInfo = GetUnlockSlotExtInfo;
			if (getUnlockSlotExtInfo == null)
			{
				return false;
			}
			int p;
			return GameStaticVar.gamePlayer._0024jTD(m_faBaoActor, getUnlockSlotExtInfo.PreCondInfoList, out p);
		}
	}

	public ConfigDataFaBaoSoulSlotExtInfo GetUnlockSlotExtInfo
	{
		get
		{
			if (m_faBaoActor == null || m_slotConf == null)
			{
				return null;
			}
			if (m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				return m_slotConf.GetLinbaoSlotExtInfo();
			}
			int num = ((m_slotInfo != null) ? m_slotInfo.PointLevel : 0);
			return m_slotConf.GetPointLevelInfo(num + 1);
		}
	}

	public UIState CurUIState { get; private set; }

	public event Action<ItemType, int, int> EventWeaponShowMat;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1, FaBaoActor p2)
	{
		m_slotId = p1;
		m_faBaoActor = p2;
		m_slotConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(p1);
		m_slotInfo = p2._0024UOC(p1, out m_soulType);
		ShowInternal();
	}

	public void ResetScrollRect()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		Button[] array = new Button[4] { m_itemButton1, m_itemButton2, m_itemButton3, m_itemButton4 };
		for (int i = 0; i < array.Length; i++)
		{
			FaBalSlotTipItemBtnUICtrl faBalSlotTipItemBtnUICtrl = GameObjectUtility.AddControllerToGameObject<FaBalSlotTipItemBtnUICtrl>(array[i].gameObject);
			faBalSlotTipItemBtnUICtrl.EventOnItemClick += OnMatClick;
			m_itemBtnLst.Add(faBalSlotTipItemBtnUICtrl);
		}
		m_iconCtrl = FaBaoSlotIconUIController.CreateItemIcon(m_item.transform);
		m_littleIconCtrl = FaBaoSlotLittleIconUIController.CreateItemIcon(m_item.transform);
		m_titleStr = m_title2.text;
	}

	public void RefreshPos(GameObject p1, int p2)
	{
		UIUtility.RefreshTipPos(m_panelGroup as RectTransform, p1.transform as RectTransform, 0f, p4: false, p5: true, p6: true);
	}

	private void ShowInternal()
	{
		m_littleIconCtrl.SetActiveSafely(p2: false);
		m_iconCtrl.SetActiveSafely(p2: false);
		if (m_soulType == FaBaoSoulType.FaBaoSoulType_Point)
		{
			m_littleIconCtrl.ShowItem(m_slotId, m_faBaoActor);
		}
		else
		{
			m_iconCtrl.ShowItem(m_slotId, m_faBaoActor);
			m_iconCtrl.ShowIsUnLock();
		}
		ShowBasic();
		ShowMat();
		if (m_slotInfo == null || !m_slotInfo.Unlock)
		{
			CurUIState = (IsPreConditionMatch ? UIState.UnLock : UIState.Locked);
			m_underButton.SetToUIStateExtra(IsPreConditionMatch ? "Deed" : "Need");
			return;
		}
		if (m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			CurUIState = ((m_slotInfo.LinbaoId != 0) ? UIState.Change : UIState.Add);
			m_underButton.SetToUIStateExtra((CurUIState == UIState.Add) ? "Add" : "Change");
			return;
		}
		bool flag = m_slotInfo.PointLevel >= m_slotConf.GetPointLevelNum();
		CurUIState = (flag ? UIState.Full : UIState.LevelUp);
		if (flag)
		{
			m_underButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_underButton.SetToUIStateExtra("Deed");
		}
	}

	private void ShowBasic()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.transform as RectTransform);
		m_titleText.text = ConfigDataUtils._0024Shb(m_slotConf.NameStrKey);
		if (CurSoulSlotExtInfo != null)
		{
			m_desc1.text = ConfigDataUtils._0024Shb(CurSoulSlotExtInfo.SlotDescStrKey);
		}
		else
		{
			m_desc1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_None);
		}
		if (m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Linbao && m_slotInfo != null && m_slotInfo.LinbaoId != 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(m_slotInfo.LinbaoId);
			m_titleText.text = ConfigDataUtils._0024Shb(configDataFaBaoLinbaoInfo.ItemInfo.ItemNameStrKey);
			m_desc1.text = ConfigDataUtils._0024Shb(configDataFaBaoLinbaoInfo.ItemInfo.ItemDescStrKey);
		}
		m_desc1.SetActiveSafely(p2: true);
		if (NextSoulSlotExtInfo != null)
		{
			m_desc2.text = ConfigDataUtils._0024Shb(NextSoulSlotExtInfo.SlotDescStrKey);
		}
		else
		{
			m_desc2.text = "";
		}
		m_needText.text = ((GetUnlockSlotExtInfo != null) ? ConfigDataUtils._0024Shb(GetUnlockSlotExtInfo.PreCondInfoStrKey) : "");
		m_title1.SetActiveSafely(m_slotConf.SlotType == FaBaoSoulType.FaBaoSoulType_Point);
		m_title2.text = ((NextSoulSlotExtInfo != null) ? m_titleStr : "");
		m_title2.SetActiveSafely(p2: false);
		Singleton<TimerManager>.Instance.Start(0f, () =>
		{
			m_title2.gameObject.SetActive(value: true);
			ResetScrollRect();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.transform as RectTransform);
		});
	}

	private void ShowMat()
	{
		ConfigDataFaBaoSoulSlotExtInfo getUnlockSlotExtInfo = GetUnlockSlotExtInfo;
		if (getUnlockSlotExtInfo == null)
		{
			return;
		}
		RepeatedField<ItemInfo> unlockNeedItems = getUnlockSlotExtInfo.UnlockNeedItems;
		m_matInfos.Clear();
		if (getUnlockSlotExtInfo.UnlockSkillPoint > 0)
		{
			ItemInfo item = new ItemInfo
			{
				ItemId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoMatPointId),
				ItemType = ItemType.ItemType_Material,
				Count = getUnlockSlotExtInfo.UnlockSkillPoint
			};
			m_matInfos.Add(item);
		}
		m_matInfos.AddRange(unlockNeedItems);
		for (int i = 0; i < m_itemBtnLst.Count; i++)
		{
			FaBalSlotTipItemBtnUICtrl faBalSlotTipItemBtnUICtrl = m_itemBtnLst.get_Item(i);
			if (i < m_matInfos.Count)
			{
				int p = -1;
				if (m_matInfos.get_Item(i).ItemId == ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoMatPointId))
				{
					p = m_faBaoActor._0024hqd();
				}
				faBalSlotTipItemBtnUICtrl.ShowView(m_matInfos.get_Item(i), p);
			}
			else
			{
				faBalSlotTipItemBtnUICtrl.ShowView(null);
			}
		}
	}

	private void OnMatClick(ItemInfo p1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(p1.ItemType, p1.ItemId, p1.Count);
		}
	}
}
