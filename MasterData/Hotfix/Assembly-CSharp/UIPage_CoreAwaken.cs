using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPage_CoreAwaken : MonoBehaviour
{
	[Header("未满级")]
	public Transform[] trans_noMax;

	public UILabel label_currAwaken;

	public UILabel label_nextAwaken;

	public Transform trans_maxAwaken;

	public UILabel label_costCoin;

	public UIGrid grid_cost;

	public Transform trans_addBtn;

	[Header("满级")]
	public Transform[] trans_max;

	public UILabel label_maxAwaken;

	public UIController uIController;

	[Header("记忆效果")]
	public UILabel label_info_currAwaken;

	public UILabel label_info_nextAwaken;

	public UILabel label_info_currEffect;

	public UILabel label_info_nextEffect;

	public UILabel label_info_currActive;

	public UILabel label_info_nextActive;

	public UI2DSprite sprite_info_currDifferent;

	public UI2DSprite sprite_info_nextDifferent;

	public UI2DSprite sprite_info_currActive;

	public UI2DSprite sprite_info_nextActive;

	private Ctrl_CoreStrength _ctrl_CoreStrength;

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
		GLMisc.SetActive(uIController.transform, isShow);
	}

	public void RefreshPanel(List<ProtoData_Item> selectList, CompWeaponData coreData)
	{
		if (!coreData.Valid())
		{
			return;
		}
		_ctrl_CoreStrength = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CoreStrength>();
		int awake = coreData.Proto.awake;
		int num = GetTotleAwakenLevel(selectList) + awake;
		RefreshCoreAwakenInfo(coreData, num, _ctrl_CoreStrength.GetCurrBuddy());
		if (awake >= GlobalConfig.WEAPON_AWAKE_MAX)
		{
			GLMisc.SetActive(trans_max, in_enable: true);
			GLMisc.SetActive(trans_noMax, in_enable: false);
			GLMisc.SetText(label_maxAwaken, (awake + 1).ToString());
			return;
		}
		GLMisc.SetActive(trans_max, in_enable: false);
		GLMisc.SetActive(trans_noMax, in_enable: true);
		GLMisc.HideAllChild(grid_cost.transform);
		GLMisc.ReleaseChildItems(grid_cost.transform);
		GLMisc.SetText(label_currAwaken, (awake + 1).ToString());
		GLMisc.SetText(label_nextAwaken, "Green" + Mathf.Min(num + 1, 5));
		GLMisc.SetActive(trans_maxAwaken, num >= GlobalConfig.WEAPON_AWAKE_MAX);
		int num2 = 0;
		if (selectList.Count == 0)
		{
			GLMisc.SetActive(trans_addBtn, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_addBtn, in_enable: false);
			for (int i = 0; i < selectList.Count; i++)
			{
				ProtoData_Item itemData = selectList.get_Item(i);
				GameObject gameObject = GLMisc.CreateItem(selectList.get_Item(i), grid_cost.transform, (GameObject obj) =>
				{
					_ctrl_CoreStrength.RP_CoreAwakenSelect();
				}, 1f, null, (GameObject obj) =>
				{
					_ctrl_CoreStrength.RP_ReduceSelectItem(itemData);
				});
				gameObject.GetComponent<UIComponent_item>().RefreshSelect(isSelected: false);
				gameObject.GetComponent<UIComponent_item>().RefreshReduce(isReduce: true);
				num2 += DataMisc.GetItemUseCostGold(itemData.cItemId);
			}
			grid_cost.Reposition();
		}
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		if (itemNumber >= num2)
		{
			GLMisc.SetText(label_costCoin, itemNumber + "/" + num2);
		}
		else
		{
			GLMisc.SetText(label_costCoin, CommonColor.WRed(itemNumber) + "/" + num2);
		}
	}

	public void RefreshCoreAwakenInfo(CompWeaponData coreData, int nextAwaken, Buddy buddy)
	{
		if (!coreData.Valid())
		{
			return;
		}
		int awake = coreData.Proto.awake;
		if (awake >= GlobalConfig.WEAPON_AWAKE_MAX)
		{
			uIController.Switch(1);
		}
		else
		{
			uIController.Switch(0);
		}
		GLMisc.SetText(label_info_currEffect, (coreData.WeaponAwake != null) ? coreData.WeaponAwake.effectDesc : "");
		GLMisc.SetText(label_info_currAwaken, (awake + 1).ToString());
		int charType = coreData.Weapon.charType;
		string text = GLMisc.StringText("UI_CoreText17", GLMisc.StringText("UI_TraitDesc" + charType));
		if (buddy != null && buddy.Trait == charType)
		{
			GLMisc.SetActive(sprite_info_currActive, in_enable: true);
			GLMisc.SetActive(sprite_info_currDifferent, in_enable: false);
			GLMisc.SetUI2DSprite(sprite_info_currActive, MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("TraitBgGreen" + charType));
		}
		else
		{
			GLMisc.SetActive(sprite_info_currActive, in_enable: false);
			GLMisc.SetActive(sprite_info_currDifferent, in_enable: true);
			text = CommonColor.WRed(text);
		}
		GLMisc.SetText(label_info_currActive, text);
		GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(coreData.Proto.cItemId, nextAwaken);
		if (equipAwakeData != null)
		{
			GLMisc.SetText(label_info_nextEffect, equipAwakeData.effectDesc);
			GLMisc.SetText(label_info_nextAwaken, "Green" + (nextAwaken + 1));
			if (buddy != null && buddy.Trait == charType)
			{
				GLMisc.SetActive(sprite_info_nextActive, in_enable: true);
				GLMisc.SetActive(sprite_info_nextDifferent, in_enable: false);
				GLMisc.SetUI2DSprite(sprite_info_nextActive, MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("TraitBgGreen" + charType));
			}
			else
			{
				GLMisc.SetActive(sprite_info_nextActive, in_enable: false);
				GLMisc.SetActive(sprite_info_nextDifferent, in_enable: true);
				text = CommonColor.WRed(text);
			}
			GLMisc.SetText(label_info_nextActive, text);
		}
	}

	private int GetTotleAwakenLevel(List<ProtoData_Item> selectList)
	{
		int num = 0;
		for (int i = 0; i < selectList.Count; i++)
		{
			num += selectList.get_Item(i).awake + 1;
		}
		if (num >= GlobalConfig.WEAPON_AWAKE_MAX)
		{
			num = GlobalConfig.WEAPON_AWAKE_MAX;
		}
		return num;
	}
}
