using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UI_GachaOptional : UIBase
{
	[Header("角色信息")]
	public UITexture texture_bg;

	public UILabel label_name;

	public UI2DSprite sprite_element;

	public UI2DSprite sprite_nameBg;

	[Header("头像列表")]
	public UIGrid grid_list;

	public Transform trans_item;

	[Header("底部按钮")]
	public GameObject uiObj_sureBtn;

	public GameObject uiObj_progress;

	public UILabel label_progress;

	public UILabel label_tips;

	private GameData_GachaRuleExt data_GachaRuleExt;

	private int _selectId;

	private List<Component_CharacterOptionalItem> _CharacterOptionalItems = new List<Component_CharacterOptionalItem>();

	private List<int> _itemList = new List<int>();

	private List<string> _colorList = new List<string>();

	private ProtoData_Gacha__optionalInfo _optionalInfo;

	private Ctrl_Gacha _ctrlGacha;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GachaOptional_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GachaOptional_RefreshBottom>(CallBack_RefreshBottom);
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GachaOptional_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GachaOptional_RefreshBottom>(CallBack_RefreshBottom);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_GachaOptionalTitle", PrefabName);
	}

	private void CallBack_RefreshPanel(int id, ProtoData_Gacha__optionalInfo optionalInfo)
	{
		_optionalInfo = optionalInfo;
		data_GachaRuleExt = Singleton<DataHub>.Get().GetData<GameData_GachaRuleExt>(id);
		if (data_GachaRuleExt == null)
		{
			closeMe();
			return;
		}
		InitData();
		RefreshList();
		RefreshBottomInfo();
		RefreshTips();
	}

	private void CallBack_RefreshBottom(ProtoData_Gacha__optionalInfo optionalInfo)
	{
		_optionalInfo = optionalInfo;
		RefreshBottomInfo();
	}

	private void InitData()
	{
		_colorList = data_GachaRuleExt.SelectItemColor.ParseCommonStrFromStr_noCache('|');
		_itemList = data_GachaRuleExt.SelectItem.ParseIntFromStr_noCache();
	}

	private void RefreshBottomInfo()
	{
		int count = data_GachaRuleExt.Count;
		int rewardCount = _optionalInfo.rewardCount;
		int count2 = _optionalInfo.count;
		if (data_GachaRuleExt.Repeat == 0 && rewardCount >= 1)
		{
			GLMisc.SetActive(uiObj_progress, in_enable: false);
			GLMisc.SetActive(uiObj_sureBtn, in_enable: false);
			return;
		}
		count2 = math.max(0, count2 - count * rewardCount);
		if (count2 < count)
		{
			GLMisc.SetText(label_progress, count2 + "/" + count);
			GLMisc.SetActive(uiObj_progress, in_enable: true);
			GLMisc.SetActive(uiObj_sureBtn, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_progress, in_enable: false);
			GLMisc.SetActive(uiObj_sureBtn, in_enable: true);
		}
	}

	private void RefreshList()
	{
		GLMisc.HideAllChild(grid_list.transform);
		int num = 0;
		for (int i = 0; i < _itemList.Count; i++)
		{
			int cItemId = _itemList.get_Item(i);
			int itemEffectValue = DataMisc.GetItemEffectValue(cItemId);
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(itemEffectValue);
			if (data != null)
			{
				Component_CharacterOptionalItem component = GLMisc.GetChildWithClone(grid_list.transform, i.ToString(), trans_item).GetComponent<Component_CharacterOptionalItem>();
				component.RefreshData(cItemId, data, () =>
				{
					SelectCharacter(cItemId);
				});
				_CharacterOptionalItems.Add(component);
				if (num == 0)
				{
					num = cItemId;
				}
			}
		}
		grid_list.Reposition();
		if (num != 0)
		{
			SelectCharacter(num);
		}
	}

	private void SelectCharacter(int cItemId)
	{
		_selectId = cItemId;
		RefreshSelect();
		RefreshCharacter();
		RefreshTips();
	}

	private void RefreshSelect()
	{
		for (int i = 0; i < _CharacterOptionalItems.Count; i++)
		{
			_CharacterOptionalItems.get_Item(i).RefreshSelect(_CharacterOptionalItems.get_Item(i).ID == _selectId);
		}
	}

	private void RefreshCharacter()
	{
		int itemEffectValue = DataMisc.GetItemEffectValue(_selectId);
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(itemEffectValue);
		if (data != null)
		{
			GLMisc.SetUITexture_CharacterView(texture_bg, data.icon);
			GLMisc.SetText(label_name, data.name);
			GLMisc.SetUI2DSprite_Element(sprite_element, data.element_type);
			GLMisc.SetColor(sprite_nameBg, GetCharacterNameBgColor(_selectId));
		}
	}

	private void RefreshTips()
	{
		if (data_GachaRuleExt.Repeat == 0 && _optionalInfo.rewardCount >= 1)
		{
			int itemEffectValue = DataMisc.GetItemEffectValue(_selectId);
			GLMisc.SetText(label_tips, GLMisc.StringText("UI_Gacha_Charactor_Des_" + itemEffectValue));
			return;
		}
		int count = data_GachaRuleExt.Count;
		if (_optionalInfo.count - count * _optionalInfo.rewardCount < count)
		{
			GLMisc.SetText(label_tips, GLMisc.StringText(data_GachaRuleExt.desc));
			return;
		}
		int itemEffectValue2 = DataMisc.GetItemEffectValue(_selectId);
		GLMisc.SetText(label_tips, GLMisc.StringText("UI_Gacha_Charactor_Des_" + itemEffectValue2));
	}

	public void CB_ClickViewBtn()
	{
		int itemEffectValue = DataMisc.GetItemEffectValue(_selectId);
		if (itemEffectValue != 0)
		{
			CommonUI.ShowCatalogCharacterView(itemEffectValue);
		}
	}

	public void CB_ClickSureBtn()
	{
		_ctrlGacha.RP_SelectOptionalReward(data_GachaRuleExt.ID, _selectId);
	}

	private Color GetCharacterNameBgColor(int cItemId)
	{
		int num = 0;
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == cItemId)
			{
				num = i;
				break;
			}
		}
		if (num < _colorList.Count)
		{
			return GLMisc.Color(_colorList.get_Item(num));
		}
		return Color.white;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
