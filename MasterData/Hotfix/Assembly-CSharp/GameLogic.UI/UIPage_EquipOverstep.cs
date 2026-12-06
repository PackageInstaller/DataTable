using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_EquipOverstep : UIPageBase
{
	private static readonly int EQUIP_ATTR_COUNT = 3;

	private static readonly int CONSUM_COUNT = 4;

	public UILabel uiLabel_equipName;

	public UIComponent_item uiCom_item;

	public UILabel uiLabel_levelOri;

	public UILabel uiLabel_levelAft;

	public UILabel uiLabel_powerOri;

	public UILabel uiLabel_powerAft;

	public GameObject uiObj_powerChange;

	public GameObject[] arrObj_attr = new GameObject[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attrOri = new UILabel[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attrAft = new UILabel[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attrText = new UILabel[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attrText2 = new UILabel[EQUIP_ATTR_COUNT];

	public UI2DSprite[] arrSprite_attrValue = new UI2DSprite[EQUIP_ATTR_COUNT];

	public UI2DSprite uiSprite_powerValue;

	public UIComponent_item[] arrCom_consum = new UIComponent_item[CONSUM_COUNT];

	public UILabel[] arrLabel_count = new UILabel[CONSUM_COUNT];

	public UI2DSprite uiSprite_consum;

	public UILabel uiLabel_consum;

	private Ctrl_EquipLevelBreak _ctrl_levelBreak;

	public override byte UniqueID => 1;

	public override string PageLabel => Localization.Get("CS_AutoExportText103");

	public override void CutIn()
	{
		base.CutIn();
		_ctrl_levelBreak.RP_GetEquipLevelBreakData();
	}

	public override void Init()
	{
		base.Init();
		_ctrl_levelBreak = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipLevelBreak>();
	}

	public void CB_Overstep()
	{
		_ctrl_levelBreak.RP_LevelBreak();
	}

	public void RefreshPromote()
	{
		_ctrl_levelBreak.RP_GetEquipLevelBreakData();
	}

	public void RefreshBaseInfo(CompItemData comData)
	{
		uiCom_item.RefreshData(comData);
		uiLabel_equipName.text = comData.Item.name;
	}

	public void RefreshRankOri(int current, int max)
	{
		uiLabel_levelOri.text = current + "/" + max;
	}

	public void RefreshRankAft(int current, int max)
	{
		if (current == 0 || max == 0)
		{
			uiLabel_levelAft.text = string.Empty;
		}
		else
		{
			uiLabel_levelAft.text = current + "/" + max;
		}
	}

	public void RefreshPowerOri(CharacterAttribute attr)
	{
		uiLabel_powerOri.text = attr.ToPower(0).ToString();
		List<VecStr2> list = attr.ToString();
		for (int i = 0; i < EQUIP_ATTR_COUNT; i++)
		{
			if (i < list.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				arrLabel_attrText[i].text = list.get_Item(i).x;
				arrLabel_attrText2[i].text = list.get_Item(i).x;
				arrLabel_attrOri[i].text = list.get_Item(i).y;
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
	}

	public void RefreshPowerAft(CharacterAttribute ori, CharacterAttribute aft)
	{
		HiddenValueSprite();
		uiLabel_powerAft.text = aft.ToPower(0).ToString();
		if (aft.ToPower(0) != ori.ToPower(0))
		{
			GLMisc.SetActive(uiSprite_powerValue, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiSprite_powerValue, in_enable: false);
		}
		int i = 0;
		for (int j = 0; j < EQUIP_ATTR_COUNT; j++)
		{
			List<VecStr2> list = ori.ToString();
			if (aft.ToString().get_Item(j).y != list.get_Item(j).y)
			{
				GLMisc.SetActive(arrSprite_attrValue[j], in_enable: true);
			}
			for (; i < 60; i++)
			{
				CharacterAttribKey key = (CharacterAttribKey)i;
				int num = ori.Get(key);
				int num2 = aft.Get(key);
				if (num != 0 || num2 != 0)
				{
					GLMisc.SetActive(arrObj_attr[j], in_enable: true);
					arrLabel_attrAft[j].text = GLMisc.GetAttributeValueText(i, num2);
					i++;
					break;
				}
			}
			if (i >= 60)
			{
				GLMisc.SetActive(arrObj_attr[j], in_enable: false);
			}
		}
	}

	private void HiddenValueSprite()
	{
		for (int i = 0; i < EQUIP_ATTR_COUNT; i++)
		{
			GLMisc.SetActive(arrSprite_attrValue[i], in_enable: false);
		}
	}

	public void RefreshConsumCoin(VectItemInt itemData)
	{
		if (itemData != null && itemData.item != null)
		{
			uiSprite_consum.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.item.icon);
			uiLabel_consum.text = itemData.count.ToString();
		}
		else
		{
			uiSprite_consum.sprite2D = null;
			uiLabel_consum.text = string.Empty;
		}
	}

	public void RefreshConsumItem(List<VectItemIntInt> listItem)
	{
		for (int i = 0; i < CONSUM_COUNT; i++)
		{
			if (i < listItem.Count && listItem.get_Item(i) != null && listItem.get_Item(i).item != null)
			{
				GLMisc.SetActive(arrCom_consum[i].gameObject, in_enable: true);
				arrCom_consum[i].RefreshData(listItem.get_Item(i).item);
				arrLabel_count[i].text = listItem.get_Item(i).own + "/" + listItem.get_Item(i).count;
			}
			else
			{
				GLMisc.SetActive(arrCom_consum[i], in_enable: false);
			}
		}
	}
}
