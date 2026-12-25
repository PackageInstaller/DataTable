using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterFastUpgradeUIController : UIControllerBase
{
	public GameObjectPool<OneGradePanelMatItemUIController> m_itemPool = new GameObjectPool<OneGradePanelMatItemUIController>();

	public List<ItemInfo> m_lackItems = new List<ItemInfo>();

	public StaticActor m_actor;

	public CharacterFastUpgradeInfo m_fastUpgradeInfo;

	public int m_charId;

	public int m_minLevelGroup;

	public int m_minProgressLevelGroup;

	private int m_targetLevelGroup = -1;

	public int m_maxLevelGroup;

	private EventTriggerEndDragListener m_endDragListener;

	private Dictionary<int, int> m_existMats;

	private List<ItemInfo> m_confItems = new List<ItemInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/AllChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ConsumablesGroup/CostListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ConsumablesGroup/CostListScrollView/Viewport/Content/CostGroup0", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_costGroup0;

	[AutoBind("./Detail/OneKey", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneKeyCompletionGameObject;

	public OneKeyCompletionMultiView m_oneKeyCompletionView;

	[AutoBind("./Detail/PropertyGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/PropertyGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusButton;

	[AutoBind("./Detail/PropertyGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Detail/PropertyGroup/SlideGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./Detail/DevelopGroup/Information/WeiJie/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/DevelopGroup/Information/cuhuo/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponTxt;

	[AutoBind("./Detail/DevelopGroup/Information/wunei/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_innerTxt;

	[AutoBind("./Detail/DevelopGroup/Information/jishen/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipSectionTxt;

	[AutoBind("./Detail/DevelopGroup/Information/bingren/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponGradeTxt;

	[AutoBind("./Detail/DevelopGroup/Information/liexing/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stargazingTxt;

	[AutoBind("./Detail/DevelopGroup/Information/shenbing/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_divineWeaponTxt;

	[AutoBind("./Detail/DevelopGroup/Information/neilijingjin/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_innerForceTxt;

	[AutoBind("./KuaiJieResultUIPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_resultCtrl;

	public int TargetLevelGroup
	{
		get
		{
			return m_targetLevelGroup;
		}
		set
		{
			if (m_targetLevelGroup != value)
			{
				m_targetLevelGroup = value;
				if (OnLevelGroupChange != null)
				{
					OnLevelGroupChange(m_targetLevelGroup);
				}
			}
		}
	}

	public event Action<ItemType, int, int> OnItemPath;

	public event Action<int> OnLevelGroupChange;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateResultState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_resultCtrl, "Show", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_resultCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public void UpdateView(int p1, int p2)
	{
		m_actor = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		if (m_actor == null)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController UpdateView error, can not find actor with charId {0}", p1);
			return;
		}
		m_charId = p1;
		List<CharacterFastUpgradeInfo> list = GameStaticVar.gamePlayer._0024eoD(m_charId);
		if (list == null || list.Count == 0)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController UpdateView error, can not get upgrade region with charId {0}", p1);
			return;
		}
		m_minLevelGroup = list.get_Item(0).LevelGroup;
		m_maxLevelGroup = list.get_Item(list.Count - 1).LevelGroup;
		m_minProgressLevelGroup = m_minLevelGroup;
		CharacterFastUpgradeInfo characterFastUpgradeInfo = list.get_Item(0);
		if (characterFastUpgradeInfo != null && characterFastUpgradeInfo._0024NGb())
		{
			m_minProgressLevelGroup--;
		}
		TargetLevelGroup = ((p2 < 0) ? GetInitialLevelGroup() : p2);
		ShowInternal();
	}

	public void ShowMats()
	{
		m_itemPool.Deactive();
		m_confItems.Clear();
		if (m_fastUpgradeInfo != null)
		{
			CalCostMat();
			foreach (ItemInfo confItem in m_confItems)
			{
				bool p = false;
				OneGradePanelMatItemUIController oneGradePanelMatItemUIController = m_itemPool.Allocate(out p);
				if (p)
				{
					oneGradePanelMatItemUIController.EventOnItemClick += OnItemClick;
				}
				if (m_existMats.ContainsKey(confItem.ItemId))
				{
					oneGradePanelMatItemUIController.ShowView(confItem, m_existMats.get_Item(confItem.ItemId));
				}
				else
				{
					oneGradePanelMatItemUIController.ShowView(confItem);
				}
			}
			RefreshOneKeyCompleteView();
			m_confirmButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_confirmButton.SetActiveSafely(p2: false);
			if ((bool)m_oneKeyCompletionView)
			{
				m_oneKeyCompletionView.Hide();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_costGroup0.gameObject, m_content);
		m_costGroup0.SetActiveSafely(p2: false);
		m_minusButton.onClick.AddListener(OnMinusClick);
		m_addButton.onClick.AddListener(OnAddClick);
		m_slider.onValueChanged.AddListener(OnProgressCb);
		m_endDragListener = EventTriggerEndDragListener.Get(m_slider.gameObject);
		m_endDragListener.onEndDrag = OnEndDrag;
		m_oneKeyCompletionView = GameObjectUtility.AddControllerToGameObject<OneKeyCompletionMultiView>(m_oneKeyCompletionGameObject);
	}

	private int GetInitialLevelGroup()
	{
		for (int num = m_maxLevelGroup; num >= m_minLevelGroup; num--)
		{
			if (GameStaticVar.gamePlayer._0024EoD(m_charId, num, out var p) && p != null && p._0024NGb())
			{
				Dictionary<int, int> dictionary = p._0024oGb();
				bool flag = true;
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
					if (configDataItemInfo == null)
					{
						Debug.LogErrorFormat("CharacterFastUpgradeUIController GetInitialLevelGroup error, can not find item conf with itemId {0}", item.Key);
						continue;
					}
					ItemInfo p2 = new ItemInfo
					{
						ItemId = item.Key,
						ItemType = configDataItemInfo.ItemType,
						Count = item.Value
					};
					flag &= GameStaticVar.gamePlayer._0024viD(p2);
					if (flag)
					{
						continue;
					}
					break;
				}
				if (flag)
				{
					return num;
				}
			}
		}
		return Mathf.Clamp((m_minLevelGroup > m_minProgressLevelGroup) ? m_minLevelGroup : (m_minLevelGroup + 1), m_minProgressLevelGroup, m_maxLevelGroup);
	}

	private void ShowInternal(bool p1 = true)
	{
		UpdateTargetUpdateInfo();
		ShowMats();
		if (p1)
		{
			UpdateSlider();
		}
		UpdateLevelText();
		ShowProp();
	}

	private void UpdateTargetUpdateInfo()
	{
		CharacterFastUpgradeInfo p = null;
		if (TargetLevelGroup >= m_minLevelGroup && GameStaticVar.gamePlayer._0024EoD(m_charId, TargetLevelGroup, out p) && p != null && p._0024NGb())
		{
			m_fastUpgradeInfo = p;
		}
		else
		{
			m_fastUpgradeInfo = null;
		}
	}

	private void UpdateSlider()
	{
		float value = ((m_maxLevelGroup == m_minProgressLevelGroup) ? 1f : ((float)(TargetLevelGroup - m_minProgressLevelGroup) / (float)(m_maxLevelGroup - m_minProgressLevelGroup)));
		m_slider.value = value;
	}

	private void UpdateLevelText()
	{
		string format = "{0}<size=33>/{1}</size>";
		m_levelText.text = string.Format(format, TargetLevelGroup, m_maxLevelGroup);
	}

	private void RefreshOneKeyCompleteView()
	{
		if ((bool)m_oneKeyCompletionView)
		{
			m_oneKeyCompletionView.Refresh(m_lackItems);
		}
	}

	private void OnItemClick(ItemInfo p1, int p2)
	{
		if (OnItemPath != null)
		{
			OnItemPath(p1.ItemType, p1.ItemId, p1.Count);
		}
	}

	private void CalCostMat()
	{
		m_confItems.Clear();
		m_lackItems.Clear();
		if (m_fastUpgradeInfo == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = m_fastUpgradeInfo._0024oGb();
		GameStaticVar.gamePlayer._0024goD(m_fastUpgradeInfo, m_actor, out m_existMats, out var p);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			ItemInfo itemInfo = new ItemInfo();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo == null)
			{
				Debug.LogErrorFormat("CharacterFastUpgradeUIController CalCostMat error, can not find item conf with itemId {0}", item.Key);
				continue;
			}
			itemInfo.ItemId = item.Key;
			itemInfo.Count = item.Value;
			itemInfo.ItemType = configDataItemInfo.ItemType;
			m_confItems.Add(itemInfo);
			if (p.ContainsKey(item.Key))
			{
				m_lackItems.Add(itemInfo);
			}
		}
		m_confItems.Sort((ItemInfo itemInfo2, ItemInfo itemInfo3) => itemInfo2.ItemId - itemInfo3.ItemId);
	}

	private void ShowProp()
	{
		CharacterFastUpgradeInfo p = m_fastUpgradeInfo;
		bool p2 = false;
		if (p == null)
		{
			p2 = true;
			GameStaticVar.gamePlayer._0024EoD(m_charId, m_minLevelGroup, out p);
		}
		if (p == null)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController ShowProp error, can not get upgrade info with charId {0} and levelGroup {1}", m_charId, m_minLevelGroup);
			return;
		}
		SetPropTxt(m_levelTxt, p.LevelUnitInfo, p2);
		SetPropTxt(m_weaponTxt, p.WeaponUnitInfo, p2);
		SetPropTxt(m_innerTxt, p.MainInnerUnitInfo, p2);
		SetPropTxt(m_equipSectionTxt, p.EquipSectionUnitInfo, p2);
		SetPropTxt(m_weaponGradeTxt, p.WeaponGradeUnitInfo, p2);
		SetPropTxt(m_stargazingTxt, p.StargazingUnitInfo, p2);
		SetPropTxt(m_divineWeaponTxt, p.DivineWeaponUnitInfo, p2);
		SetPropTxt(m_innerForceTxt, p.InnerForceRefineUnitInfo, p2);
	}

	private void SetPropTxt(Text p1, CharFastUpgradeUnitBaseInfo p2, bool p3)
	{
		bool flag = p3 || !p2._0024Sid();
		string empty = string.Empty;
		if (p2 is CharFastUpgradeMainInnerUnitInfo)
		{
			empty = string.Format(StringTableId.StringTableId_CharFastUpgradeTipInner.GetString(), flag ? UIUtility.GetComplexChineseNumber(p2._0024sid()) : UIUtility.GetComplexChineseNumber(p2._0024Rid()));
		}
		else if (p2 is CharFastUpgradeEquipSectionUnitInfo)
		{
			empty = $"+{(flag ? (p2._0024sid() - 1) : (p2._0024Rid() - 1))}";
		}
		else if (p2 is CharFastUpgradeWeaponGradeUnitInfo)
		{
			empty = string.Format(StringTableId.StringTableId_LevelTip.GetString(), flag ? p2._0024sid() : p2._0024Rid());
		}
		else if (p2 is CharFastUpgradeDivineWeaponUnitInfo)
		{
			empty = $"{(flag ? p2._0024sid() : p2._0024Rid())}%";
		}
		else if (p2 is CharFastUpgradeInnerForceRefineUnitInfo)
		{
			int p4 = ((!flag) ? (p2 as CharFastUpgradeInnerForceRefineUnitInfo)._0024MGb() : 0);
			m_actor._0024Hnd(p4, out var p5, out var p6);
			empty = $"{(int)((float)p5 / (float)p6 * 100f)}%";
		}
		else
		{
			empty = (flag ? p2._0024sid().ToString() : p2._0024Rid().ToString());
		}
		p1.SetTextSafely(UIUtility.AddColorTag(empty, flag ? "#FFFFFF" : "#15FF00"));
	}

	private void OnMinusClick()
	{
		if (TargetLevelGroup > m_minProgressLevelGroup)
		{
			TargetLevelGroup--;
			ShowInternal();
		}
	}

	private void OnAddClick()
	{
		if (TargetLevelGroup < m_maxLevelGroup)
		{
			TargetLevelGroup++;
			ShowInternal();
		}
	}

	private void OnProgressCb(float p1)
	{
		int num = m_minProgressLevelGroup + Mathf.RoundToInt(p1 * (float)(m_maxLevelGroup - m_minProgressLevelGroup));
		if (num != TargetLevelGroup)
		{
			TargetLevelGroup = num;
			ShowInternal(p1: false);
		}
	}

	private void OnEndDrag(GameObject p1, PointerEventData p2)
	{
		ShowInternal();
	}
}
