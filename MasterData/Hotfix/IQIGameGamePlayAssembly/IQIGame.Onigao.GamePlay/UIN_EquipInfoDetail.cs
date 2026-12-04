using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoDetail : UIBaseNode
{
	protected class UIB_UIN_EquipInfoDetail
	{
		public ExButton buttonRight { get; protected set; }

		public ExButton buttonLeft { get; protected set; }

		public ExText nameEquip { get; protected set; }

		public GameObject toggleTag { get; protected set; }

		public GameObject panelAttribute { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExProgressBar expBar { get; protected set; }

		public GameObject attMould { get; protected set; }

		public GameObject equipSkinItem { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject panelStory { get; protected set; }

		public ExText textDes { get; protected set; }

		public ExLoopVerticalScrollRect storyScroll { get; protected set; }

		public GameObject equipBody { get; protected set; }

		public GameObject panelSkin { get; protected set; }

		public ExImage equipType { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject bodyStar { get; protected set; }

		public GameObject fx { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonRight", out var value);
			buttonRight = value;
			__binding.TryGetVariableValue<ExButton>("buttonLeft", out var value2);
			buttonLeft = value2;
			__binding.TryGetVariableValue<ExText>("nameEquip", out var value3);
			nameEquip = value3;
			__binding.TryGetVariableValue<GameObject>("toggleTag", out var value4);
			toggleTag = value4;
			__binding.TryGetVariableValue<GameObject>("panelAttribute", out var value5);
			panelAttribute = value5;
			__binding.TryGetVariableValue<ExText>("textLv", out var value6);
			textLv = value6;
			__binding.TryGetVariableValue<ExProgressBar>("expBar", out var value7);
			expBar = value7;
			__binding.TryGetVariableValue<GameObject>("attMould", out var value8);
			attMould = value8;
			__binding.TryGetVariableValue<GameObject>("equipSkinItem", out var value9);
			equipSkinItem = value9;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value10);
			loopVerticalScrollRect = value10;
			__binding.TryGetVariableValue<GameObject>("panelStory", out var value11);
			panelStory = value11;
			__binding.TryGetVariableValue<ExText>("textDes", out var value12);
			textDes = value12;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("storyScroll", out var value13);
			storyScroll = value13;
			__binding.TryGetVariableValue<GameObject>("equipBody", out var value14);
			equipBody = value14;
			__binding.TryGetVariableValue<GameObject>("panelSkin", out var value15);
			panelSkin = value15;
			__binding.TryGetVariableValue<ExImage>("equipType", out var value16);
			equipType = value16;
			__binding.TryGetVariableValue<GameObject>("star", out var value17);
			star = value17;
			__binding.TryGetVariableValue<GameObject>("bodyStar", out var value18);
			bodyStar = value18;
			__binding.TryGetVariableValue<GameObject>("fx", out var value19);
			fx = value19;
		}
	}

	private enum EEquipPanelType
	{
		Attribute,
		Story,
		Skin
	}

	private UIN_EquipBody _equipBody;

	private PrearrangedListAdapter<UIN_CommonToggle> tags;

	private ListScrollAdapter<UIN_CommonAttribute> attrs;

	private ListScrollAdapter<UIN_EquipSkinItem> skins;

	private LoopScrollAdapter<UIN_CommonTitleValue> skillDescs;

	private LoopScrollAdapter<UIN_EquipInfoStory> storys;

	private UIN_EquipSkin _skin;

	private int _tabSelect;

	private EEquipPanelType _panelType;

	private UD_EquipInfo _udEquip;

	private UD_EquipSkin _udSkin;

	private int equipCount;

	private int equipIndex;

	private long? _displayedEquipId;

	private List<EquipSkinItem> skinList = new List<EquipSkinItem>();

	private ListScrollAdapter<UIN_CommonDarkLight> _starList;

	protected UIB_UIN_EquipInfoDetail ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.fx.SetActive(value: false);
		ui.buttonRight.onClick.AddListener(OnClickRight);
		ui.buttonLeft.onClick.AddListener(OnClickLeft);
		_equipBody = InitChildNode<UIN_EquipBody>(ui.equipBody);
		_equipBody.InitStarDisplay(ui.bodyStar);
		_equipBody.SetCallClickView(OnClickEquipView);
		tags = InitPrearrangedList<UIN_CommonToggle>(ui.toggleTag, OnTagChanged);
		tags.InitSelector(UnitSelectType.ByExToggle, OnTagSelected);
		_starList = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarShow);
		attrs = InitListScroll<UIN_CommonAttribute>(ui.attMould, OnAttrChanged);
		skins = InitListScroll<UIN_EquipSkinItem>(ui.equipSkinItem, OnSkinChanged);
		skillDescs = InitLoopScroll<UIN_CommonTitleValue>(ui.loopVerticalScrollRect, OnSkillChanged);
		skins.InitUnitUpdate();
		storys = InitLoopScroll<UIN_EquipInfoStory>(ui.storyScroll, OnStoryChanged);
		_skin = InitChildNode<UIN_EquipSkin>(ui.panelSkin);
		_skin.RegisterCloseBtn(OnSkinClose);
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ui.fx.SetActive(value: false);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int, long>(MsgEventType.EquipSkinChanged, OnEquipSkinChanged);
	}

	private void OnClickRight()
	{
		GetBelongUI()?.ChangeEquip(isNext: true);
	}

	private UIEquipInfo GetBelongUI()
	{
		return belongWindow as UIEquipInfo;
	}

	private void OnClickLeft()
	{
		GetBelongUI()?.ChangeEquip(isNext: false);
	}

	private void OnClickEquipView()
	{
		GetBelongUI()?.ShowEquipPicture();
	}

	protected override void OnDispose()
	{
		attrs = null;
		skins = null;
		skillDescs = null;
		storys = null;
		_panelType = EEquipPanelType.Attribute;
		_udEquip = null;
		equipIndex = 0;
		equipCount = 0;
	}

	public void Show(UD_EquipInfo udEquip)
	{
		Show();
		_udEquip = udEquip;
		ResetSkinData();
		equipCount = udEquip.equipCount;
		equipIndex = udEquip.equipIndex;
		Refresh(udEquip.equipItem);
		tags.RefillCells(2, _tabSelect);
		RefreshSwitchEffect(udEquip.equipItem.id);
	}

	public void ResetSwitchEffect()
	{
		_displayedEquipId = null;
		ui.fx.SetActive(value: false);
	}

	private void RefreshSwitchEffect(long equipId)
	{
		bool num = _displayedEquipId.HasValue && _displayedEquipId.Value != equipId;
		_displayedEquipId = equipId;
		if (num)
		{
			ui.fx.SetActive(value: false);
			ui.fx.SetActive(value: true);
		}
	}

	private void Refresh(ItemEquipmentData equipItem)
	{
		_udEquip.ChangeEquip(equipItem);
		ViewBtn();
		_equipBody.Refresh(equipItem);
		SetImageSprite(ui.equipType, APIUIEquip.GetEquipType(equipItem.cfgData.SubType));
		ui.nameEquip.text = equipItem.cfgData.Name;
		_starList.RefillCells(equipItem.maxStar);
		for (int i = 0; i < skinList.Count; i++)
		{
			ClassPool.Put(skinList.get_Item(i));
		}
		skinList.Clear();
		IReadOnlyList<int> cfgs = TableCenter.equipSkin.GetCfgs(equipItem.cid);
		if (cfgs != null)
		{
			for (int j = 0; j < cfgs.Count; j++)
			{
				int num = cfgs.get_Item(j);
				if (num != 0)
				{
					CfgEquipSkin cfgEquipSkin = TableCenter.equipSkin.Get(num);
					if (Singleton<EquipmentModule>.Instance.IsHasEquipSkin(num) || cfgEquipSkin.IsLockShow)
					{
						EquipSkinItem equipSkinItem = ClassPool<EquipSkinItem>.Get();
						ItemEquipmentData equipItem2 = _udEquip.equipItem;
						equipSkinItem.skinID = num;
						equipSkinItem.isWear = equipItem2.skinCid == num;
						equipSkinItem.isUnlocked = Singleton<EquipmentModule>.Instance.IsHasEquipSkin(num);
						skinList.Add(equipSkinItem);
					}
				}
			}
		}
		skinList.Sort((EquipSkinItem x, EquipSkinItem y) =>
		{
			if (x.isWear != y.isWear)
			{
				if (!x.isWear)
				{
					return 1;
				}
				return -1;
			}
			return (x.isUnlocked != y.isUnlocked) ? ((!x.isUnlocked) ? 1 : (-1)) : 0;
		});
		int count = skinList.Count;
		skins.RefillCells(count);
	}

	private void ViewBtn()
	{
		ui.buttonRight.SetActive(equipIndex < equipCount - 1 && _panelType != EEquipPanelType.Skin);
		ui.buttonLeft.SetActive(equipIndex > 0 && _panelType != EEquipPanelType.Skin);
	}

	private void OnTagChanged(UIN_CommonToggle item, int index)
	{
		item.Show(index);
	}

	private void OnTagSelected(int index, UIN_CommonToggle item, bool isOn)
	{
		if (isOn)
		{
			_tabSelect = index;
			_panelType = (EEquipPanelType)_tabSelect;
			RefreshPanel();
		}
	}

	private void RefreshPanel()
	{
		if (_udSkin == null)
		{
			_equipBody.Refresh(_udEquip.equipItem);
		}
		else
		{
			_equipBody.Refresh(_udSkin);
		}
		ui.panelAttribute.SetActive(value: false);
		ui.panelStory.SetActive(value: false);
		ui.panelSkin.SetActive(value: false);
		(parentNode as UIEquipInfo)?.ShowLockBtn(_panelType != EEquipPanelType.Skin);
		switch (_panelType)
		{
		case EEquipPanelType.Attribute:
			ViewPanelAttribute();
			break;
		case EEquipPanelType.Story:
			ViewPanelStory();
			break;
		case EEquipPanelType.Skin:
			ViewPanelSkin();
			break;
		}
		ViewBtn();
	}

	private void OnStarShow(UIN_CommonDarkLight item, int index)
	{
		item.Show(index < _udEquip.equipItem.star);
	}

	private void ViewPanelAttribute()
	{
		ui.panelAttribute.SetActive(value: true);
		ItemEquipmentData equipItem = _udEquip.equipItem;
		bool isMaxLv = equipItem.isMaxLv;
		int num = ((!isMaxLv) ? equipItem.exp : 0);
		int num2 = (isMaxLv ? 1 : equipItem.cfgLv.NextExp);
		ui.textLv.text = equipItem.level.ToString();
		ui.expBar.SetValue(num, num2);
		if (isMaxLv)
		{
			ui.expBar.text = APICommon.GetMaxLabel();
		}
		ShowAttributes();
		int totalCount = equipItem.cfgStar.SkillIds.Count / 2;
		skillDescs.RefillCells(totalCount);
	}

	private void ShowAttributes()
	{
		attrs.RefillCells(_udEquip.allAttributeCids.Count);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		int num = _udEquip.allAttributeCids.get_Item(index);
		float attributeValue = _udEquip.GetAttributeValue(num);
		item.Show(num, attributeValue);
	}

	private void OnSkinChanged(UIN_EquipSkinItem item, int index)
	{
		item.Show(skinList.get_Item(index), index);
		item.SetClickCall(OnSkinSelected);
	}

	private void OnSkinSelected(int index, UIN_EquipSkinItem item)
	{
		EquipSkinItem equipSkinItem = skinList.get_Item(index);
		_udSkin = UD_EquipSkin.NewFromPool().Sync(_udEquip.equipItem, equipSkinItem.skinID);
		_panelType = EEquipPanelType.Skin;
		RefreshPanel();
		List<UIN_EquipSkinItem> nodes = skins.nodes;
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes.get_Item(i).SetSelectedByPos(i == index);
		}
	}

	private void OnSkillChanged(UIN_CommonTitleValue item, int index)
	{
		IReadOnlyList<int> skillIds = _udEquip.equipItem.cfgStar.SkillIds;
		int num = index * 2;
		if (num < skillIds.Count)
		{
			int num2 = skillIds.get_Item(num);
			int skillLv = skillIds.get_Item(num + 1);
			CfgSkill cfgSkill = TableCenter.skill.Get(num2);
			item.Show(TableCenter.skillLevel.GetCfg(num2, skillLv, getLv1IfNotFound: true)?.EffectText ?? string.Empty, cfgSkill.Name);
		}
	}

	private void ViewPanelStory()
	{
		ui.panelStory.SetActive(value: true);
		ItemEquipmentData equipItem = _udEquip.equipItem;
		_ = equipItem.cfgStar;
		CfgItem cfgData = equipItem.cfgData;
		ui.textDes.text = cfgData.Describe;
		int maxStar = equipItem.maxStar;
		UIN_EquipInfoStory.initRefreshing = true;
		try
		{
			storys.RefillCells(maxStar);
		}
		finally
		{
			UIN_EquipInfoStory.initRefreshing = false;
		}
	}

	private void OnStoryChanged(UIN_EquipInfoStory item, int index)
	{
		int num = index + 1;
		ItemEquipmentData equipItem = _udEquip.equipItem;
		bool flag = equipItem.star < num;
		string desc = "";
		if (!flag)
		{
			desc = TableCenter.equipStar.GetCfg(equipItem.cid, num).Story;
		}
		item.Show(flag, desc, num);
	}

	private void ViewPanelSkin()
	{
		ui.panelSkin.SetActive(value: true);
		_skin.Refresh(_udSkin);
	}

	private void OnSkinClose()
	{
		ResetSkinData();
		_panelType = (EEquipPanelType)_tabSelect;
		RefreshPanel();
		List<UIN_EquipSkinItem> nodes = skins.nodes;
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes.get_Item(i).SetSelectedByPos(skinList.get_Item(i).isWear);
		}
	}

	private void OnEquipSkinChanged(int skinID, long equipID)
	{
		List<UIN_EquipSkinItem> nodes = skins.nodes;
		for (int i = 0; i < nodes.Count; i++)
		{
			UIN_EquipSkinItem uIN_EquipSkinItem = nodes.get_Item(i);
			if (uIN_EquipSkinItem.skinCid == skinID)
			{
				uIN_EquipSkinItem.SetSelectedByBorder(isSelected: true);
			}
			else
			{
				uIN_EquipSkinItem.SetSelectedByBorder(isSelected: false);
			}
		}
	}

	private void ResetSkinData()
	{
		if (_udEquip.equipItem.skinCid > 0)
		{
			_udSkin = UD_EquipSkin.NewFromPool().Sync(_udEquip.equipItem, _udEquip.equipItem.skinCid);
		}
		else
		{
			_udSkin = null;
		}
	}
}
