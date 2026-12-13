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
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateResultState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_resultCtrl, "Show", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_resultCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public void UpdateView(int _1, int _1)
	{
		m_actor = GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor;
		if (m_actor == null)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController UpdateView error, can not find actor with charId {0}", _1);
			return;
		}
		m_charId = _1;
		List<CharacterFastUpgradeInfo> list = GameStaticVar.gamePlayer._0024cnD(m_charId);
		if (list == null || list.Count == 0)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController UpdateView error, can not get upgrade region with charId {0}", _1);
			return;
		}
		m_minLevelGroup = list.get_Item(0).LevelGroup;
		m_maxLevelGroup = list.get_Item(list.Count - 1).LevelGroup;
		m_minProgressLevelGroup = m_minLevelGroup;
		CharacterFastUpgradeInfo characterFastUpgradeInfo = list.get_Item(0);
		if (characterFastUpgradeInfo != null && characterFastUpgradeInfo._0024Hgb())
		{
			m_minProgressLevelGroup--;
		}
		TargetLevelGroup = ((_1 < 0) ? GetInitialLevelGroup() : _1);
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
				bool  = false;
				OneGradePanelMatItemUIController oneGradePanelMatItemUIController = m_itemPool.Allocate(out );
				if ()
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
			m_confirmButton.SetActiveSafely(_1: true);
		}
		else
		{
			m_confirmButton.SetActiveSafely(_1: false);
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
		m_costGroup0.SetActiveSafely(_1: false);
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
			if (GameStaticVar.gamePlayer._0024CnD(m_charId, num, out var ) &&  != null && ._0024Hgb())
			{
				Dictionary<int, int> dictionary = ._0024igb();
				bool flag = true;
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
					if (configDataItemInfo == null)
					{
						Debug.LogErrorFormat("CharacterFastUpgradeUIController GetInitialLevelGroup error, can not find item conf with itemId {0}", item.Key);
						continue;
					}
					ItemInfo itemInfo = new ItemInfo
					{
						ItemId = item.Key,
						ItemType = configDataItemInfo.ItemType,
						Count = item.Value
					};
					flag &= GameStaticVar.gamePlayer._0024thD(itemInfo);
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

	private void ShowInternal(bool _1 = true)
	{
		UpdateTargetUpdateInfo();
		ShowMats();
		if (_1)
		{
			UpdateSlider();
		}
		UpdateLevelText();
		ShowProp();
	}

	private void UpdateTargetUpdateInfo()
	{
		CharacterFastUpgradeInfo  = null;
		if (TargetLevelGroup >= m_minLevelGroup && GameStaticVar.gamePlayer._0024CnD(m_charId, TargetLevelGroup, out ) &&  != null && ._0024Hgb())
		{
			m_fastUpgradeInfo = ;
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

	private void OnItemClick(ItemInfo _1, int _1)
	{
		if (OnItemPath != null)
		{
			OnItemPath(_1.ItemType, _1.ItemId, _1.Count);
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
		Dictionary<int, int> dictionary = m_fastUpgradeInfo._0024igb();
		GameStaticVar.gamePlayer._0024enD(m_fastUpgradeInfo, m_actor, out m_existMats, out var );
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
			if (.ContainsKey(item.Key))
			{
				m_lackItems.Add(itemInfo);
			}
		}
		m_confItems.Sort((ItemInfo itemInfo2, ItemInfo itemInfo3) => itemInfo2.ItemId - itemInfo3.ItemId);
	}

	private void ShowProp()
	{
		CharacterFastUpgradeInfo  = m_fastUpgradeInfo;
		bool flag = false;
		if ( == null)
		{
			flag = true;
			GameStaticVar.gamePlayer._0024CnD(m_charId, m_minLevelGroup, out );
		}
		if ( == null)
		{
			Debug.LogErrorFormat("CharacterFastUpgradeUIController ShowProp error, can not get upgrade info with charId {0} and levelGroup {1}", m_charId, m_minLevelGroup);
			return;
		}
		SetPropTxt(m_levelTxt, .LevelUnitInfo, flag);
		SetPropTxt(m_weaponTxt, .WeaponUnitInfo, flag);
		SetPropTxt(m_innerTxt, .MainInnerUnitInfo, flag);
		SetPropTxt(m_equipSectionTxt, .EquipSectionUnitInfo, flag);
		SetPropTxt(m_weaponGradeTxt, .WeaponGradeUnitInfo, flag);
		SetPropTxt(m_stargazingTxt, .StargazingUnitInfo, flag);
		SetPropTxt(m_divineWeaponTxt, .DivineWeaponUnitInfo, flag);
		SetPropTxt(m_innerForceTxt, .InnerForceRefineUnitInfo, flag);
	}

	private void SetPropTxt(Text _1, CharFastUpgradeUnitBaseInfo _1, bool _1)
	{
		bool flag = _1 || !_1._0024Qhd();
		string empty = string.Empty;
		if (_1 is CharFastUpgradeMainInnerUnitInfo)
		{
			empty = string.Format(StringTableId.StringTableId_CharFastUpgradeTipInner.GetString(), flag ? UIUtility.GetComplexChineseNumber(_1._0024qhd()) : UIUtility.GetComplexChineseNumber(_1._0024Phd()));
		}
		else if (_1 is CharFastUpgradeEquipSectionUnitInfo)
		{
			empty = $"+{(flag ? (_1._0024qhd() - 1) : (_1._0024Phd() - 1))}";
		}
		else if (_1 is CharFastUpgradeWeaponGradeUnitInfo)
		{
			empty = string.Format(StringTableId.StringTableId_LevelTip.GetString(), flag ? _1._0024qhd() : _1._0024Phd());
		}
		else if (_1 is CharFastUpgradeDivineWeaponUnitInfo)
		{
			empty = $"{(flag ? _1._0024qhd() : _1._0024Phd())}%";
		}
		else if (_1 is CharFastUpgradeInnerForceRefineUnitInfo)
		{
			int num = ((!flag) ? (_1 as CharFastUpgradeInnerForceRefineUnitInfo)._0024Ggb() : 0);
			m_actor._0024Fmd(num, out var _2, out var _3);
			empty = $"{(int)((float)_2 / (float)_3 * 100f)}%";
		}
		else
		{
			empty = (flag ? _1._0024qhd().ToString() : _1._0024Phd().ToString());
		}
		_1.SetTextSafely(UIUtility.AddColorTag(empty, flag ? "#FFFFFF" : "#15FF00"));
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

	private void OnProgressCb(float _1)
	{
		int num = m_minProgressLevelGroup + Mathf.RoundToInt(_1 * (float)(m_maxLevelGroup - m_minProgressLevelGroup));
		if (num != TargetLevelGroup)
		{
			TargetLevelGroup = num;
			ShowInternal(_1: false);
		}
	}

	private void OnEndDrag(GameObject _1, PointerEventData _1)
	{
		ShowInternal();
	}
}
