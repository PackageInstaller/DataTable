using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GmBagUIController : UIControllerBase
{
	private readonly Dictionary<ItemType, string> m_itemType2ItemNameList = new Dictionary<ItemType, string>
	{
		{
			ItemType.ItemType_CharacterFragment,
			"英雄碎片"
		},
		{
			ItemType.ItemType_Item,
			"道具"
		},
		{
			ItemType.ItemType_Material,
			"材料"
		},
		{
			ItemType.ItemType_Soul,
			"精魂"
		},
		{
			ItemType.ItemType_EnchantmentScroll,
			"附魔卷轴"
		},
		{
			ItemType.ItemType_SpecialItem,
			"特殊道具"
		},
		{
			ItemType.ItemType_Recipe,
			"配方"
		},
		{
			ItemType.ItemType_WeaponRecipe,
			"武器配方"
		},
		{
			ItemType.ItemType_CharacterSkin,
			"英雄皮肤"
		},
		{
			ItemType.ItemType_Shenlinjindan,
			"神临金丹"
		},
		{
			ItemType.ItemType_KillEffectSkin,
			"击杀特效"
		}
	};

	private const int ItemCount = 999;

	[AutoBind("./AddAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_addAllBtn;

	[AutoBind("./ClearAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_clearAllBtn;

	[AutoBind("./ItemTypeDropdown", AutoBindAttribute.InitState.NotInit, false)]
	protected Dropdown m_itemTypeDropdown;

	[AutoBind("./ItemCountInputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_itemCountInputField;

	[AutoBind("./AddItemBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_addItemBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemTypeDropdown();
		SetButtonClickListener("m_clearAllBtn", OnClearAllBtnClick);
		SetButtonClickListener("m_addAllBtn", OnAddAllBtnClick);
		SetButtonClickListener("m_addItemBtn", OnAddItemBtnClick);
	}

	private void OnClearAllBtnClick(UIControllerBase _1)
	{
		StartCoroutine(ClearAllBag());
	}

	private void OnAddAllBtnClick(UIControllerBase _1)
	{
		StartCoroutine(AddAll());
	}

	private void OnAddItemBtnClick(UIControllerBase _1)
	{
		StartCoroutine(AddItem());
	}

	private IEnumerator ClearAllBag()
	{
		yield return new WaitForSeconds(0.1f);
		TipWindowUITask.ShowTipWindow("操作成功,1秒后重新登录");
		CommandLineModuleNet.GMCmd.SendGMCmdReq("ClearBagByType", delegate
		{
			Relogin();
		});
	}

	private IEnumerator AddAll()
	{
		TipWindowUITask.ShowTipWindow("操作成功,60秒后重新登录");
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			int key = item.Key;
			ItemType itemType = item.Value.ItemType;
			if (IsExistBag(itemType) && item.Value.QATest != 0 && item.Value.Rarity != Rarity.Rarity_None)
			{
				if (!item.Value.Stackable)
				{
					CommandLineModuleNet.GMCmd.BuildGMCmd($"AddItem {(int)itemType} {key} {1}");
				}
				else
				{
					CommandLineModuleNet.GMCmd.BuildGMCmd($"AddItem {(int)itemType} {key} {999}");
				}
			}
		}
		CommandLineModuleNet.GMCmd.SendBuiltGMCmd();
		yield return new WaitForSeconds(4f);
		Relogin();
	}

	private IEnumerator AddItem()
	{
		if (!int.TryParse(m_itemCountInputField.text, out var result))
		{
			TipWindowUITask.ShowTipWindow("物品数量非法，请重新输入");
			yield break;
		}
		ItemType key = m_itemType2ItemNameList.FirstOrDefault((KeyValuePair<ItemType, string> keyValuePair) => keyValuePair.Value == m_itemTypeDropdown.captionText.text).Key;
		TipWindowUITask.ShowTipWindow("操作成功,10秒后重新登录");
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			int key2 = item.Key;
			if (IsExistBag(key) && item.Value.ItemType == key && item.Value.QATest != 0 && item.Value.Rarity != Rarity.Rarity_None)
			{
				if (!item.Value.Stackable)
				{
					CommandLineModuleNet.GMCmd.BuildGMCmd($"AddItem {(int)key} {key2} {1}", delegate
					{
					});
				}
				else
				{
					CommandLineModuleNet.GMCmd.BuildGMCmd($"AddItem {(int)key} {key2} {result}", delegate
					{
					});
				}
			}
		}
		CommandLineModuleNet.GMCmd.SendBuiltGMCmd();
		yield return new WaitForSeconds(2f);
		Relogin();
	}

	private void InitItemTypeDropdown()
	{
		m_itemTypeDropdown.ClearOptions();
		foreach (string value in m_itemType2ItemNameList.Values)
		{
			Dropdown.OptionData item = new Dropdown.OptionData(value);
			m_itemTypeDropdown.options.Add(item);
		}
		SetDropdownCaption(m_itemTypeDropdown);
	}

	private void SetDropdownCaption(Dropdown _1)
	{
		_1.captionText.text = _1.options.get_Item(0).text;
		_1.value = -1;
	}

	private bool IsExistBag(ItemType _1)
	{
		return m_itemType2ItemNameList.ContainsKey(_1);
	}

	private void Relogin()
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		LoginUITask.ReturnToLoginAndSwitchUser();
		if (UIUtility.FindUITaskWithType(typeof(LoginUITask)) is LoginUITask loginUITask)
		{
			loginUITask.DelaySecondsToEnterGame(1f);
		}
	}
}
