using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_EquipSuit : UIPageBase
{
	[Header("魂迹技能")]
	public UIWidget uiWidget_group;

	public GameObject[] arrObj_groupNode = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public UILabel[] arrLabel_groupName = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_groupEffActive2 = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_groupEffInactive2 = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_groupEffActive3 = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_groupEffInactive3 = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public UILabel[] arrLabel_groupEffDesc2 = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	public UILabel[] arrLabel_groupEffDesc3 = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_operate = new GameObject[2];

	[Header("魂迹属性")]
	public UILabel uiLabel_attrHp;

	public UILabel uiLabel_attrAttack;

	public UILabel uiLabel_attrDefence;

	[Header("魂迹槽位")]
	public UINode_suit[] arrNode_suit = new UINode_suit[GlobalConfig.SUIT_SEAT_MAX];

	[Header("mask")]
	public UI2DSprite uiSprite_mask;

	[Header("红点")]
	public Transform trans_wearall_red_point;

	private Ctrl_Suit _ctrl_suit;

	public override byte UniqueID => 3;

	public override string PageLabel => Localization.Get("CS_AutoExportText119");

	public override void Init()
	{
		base.Init();
		_ctrl_suit = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Suit>();
		GLMisc.SetActive(uiWidget_group, in_enable: false);
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: false);
	}

	public override void Quit()
	{
		base.Quit();
	}

	public override void CutIn()
	{
		base.CutIn();
		_ctrl_suit.RP_OpenMainPage();
	}

	public void CB_WearAll(CUWwiseEvent wwiseEvent)
	{
		_ctrl_suit.RP_WearAllSuit(() =>
		{
			if (wwiseEvent != null)
			{
				wwiseEvent.Play();
			}
		});
	}

	public void CB_UnWearAll()
	{
		_ctrl_suit.RP_UnwearAllSuit();
	}

	public void CB_ToggleGroup()
	{
		_ctrl_suit.RP_OpenDetail();
	}

	public void CB_CloseStorage()
	{
		RefreshSelect(0);
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: false);
		_ctrl_suit.RP_CloseStorage();
	}

	public void ClickSlot(int seat)
	{
		if (!_ctrl_suit.CheckCurrentBuddyIsVirtual())
		{
			GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: true);
			_ctrl_suit.RP_GotoStorage(seat);
		}
	}

	public void RefreshSelect(int seat)
	{
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			arrNode_suit[i].RefreshSelect(seat);
		}
	}

	public void RefreshAttr(CompSuitData[] suitsData, Buddy buddy, AnimDir dir)
	{
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < suitsData.Length; i++)
		{
			if (!suitsData[i].Valid())
			{
				continue;
			}
			List<VecInt2> attribute = suitsData[i].Attribute;
			for (int j = 0; j < attribute.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (attribute.get_Item(j).x == list.get_Item(k).x)
					{
						list.set_Item(k, new VecInt2(attribute.get_Item(j).x, attribute.get_Item(j).y + list.get_Item(k).y));
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(new VecInt2(attribute.get_Item(j).x, attribute.get_Item(j).y));
				}
			}
		}
		uiLabel_attrHp.text = "0";
		uiLabel_attrAttack.text = "0";
		uiLabel_attrDefence.text = "0";
		if (buddy != null && buddy.BindChar != null)
		{
			CharacterAttribute suitBonusAttribute = buddy.BindChar.GetSuitBonusAttribute();
			uiLabel_attrHp.text = suitBonusAttribute.Get(CharacterAttribKey.HP).ToString();
			uiLabel_attrAttack.text = suitBonusAttribute.Get(CharacterAttribKey.Attack).ToString();
			uiLabel_attrDefence.text = suitBonusAttribute.Get(CharacterAttribKey.Defence).ToString();
		}
	}

	public void RefreshGroupEffect(List<VecInt2> groups)
	{
		if (groups == null || groups.Count == 0)
		{
			for (int i = 0; i < GlobalConfig.SUIT_GROUP_MAX; i++)
			{
				GLMisc.SetActive(arrObj_groupNode[i], in_enable: false);
			}
			return;
		}
		for (int j = 0; j < GlobalConfig.SUIT_GROUP_MAX; j++)
		{
			if (j < groups.Count)
			{
				GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(groups.get_Item(j).x);
				if (data != null)
				{
					GLMisc.SetActive(arrObj_groupNode[j], in_enable: true);
					arrLabel_groupName[j].text = data.name;
					string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(data);
					if (suitGroupEffectText.Length != 0)
					{
						arrLabel_groupEffDesc2[j].text = suitGroupEffectText[0];
					}
					else
					{
						arrLabel_groupEffDesc2[j].text = string.Empty;
					}
					if (suitGroupEffectText.Length > 1)
					{
						arrLabel_groupEffDesc3[j].text = suitGroupEffectText[1];
					}
					else
					{
						arrLabel_groupEffDesc3[j].text = string.Empty;
					}
					if (GlobalConfig.SuitEffectStage.Count > 0 && groups.get_Item(j).y >= GlobalConfig.SuitEffectStage.get_Item(0))
					{
						GLMisc.SetActive(arrObj_groupEffActive2[j], in_enable: true);
						GLMisc.SetActive(arrObj_groupEffInactive2[j], in_enable: false);
					}
					else
					{
						GLMisc.SetActive(arrObj_groupEffActive2[j], in_enable: false);
						GLMisc.SetActive(arrObj_groupEffInactive2[j], in_enable: true);
					}
					if (GlobalConfig.SuitEffectStage.Count > 1 && groups.get_Item(j).y >= GlobalConfig.SuitEffectStage.get_Item(1))
					{
						GLMisc.SetActive(arrObj_groupEffActive3[j], in_enable: true);
						GLMisc.SetActive(arrObj_groupEffInactive3[j], in_enable: false);
					}
					else
					{
						GLMisc.SetActive(arrObj_groupEffActive3[j], in_enable: false);
						GLMisc.SetActive(arrObj_groupEffInactive3[j], in_enable: true);
					}
				}
				else
				{
					GLMisc.SetActive(arrObj_groupNode[j], in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_groupNode[j], in_enable: false);
			}
		}
	}

	public void EnableOperate(bool enabled)
	{
		for (int i = 0; i < arrObj_operate.Length; i++)
		{
			GLMisc.SetActive(arrObj_operate[i], enabled);
		}
	}

	public void RefreshSuitSlot(CompSuitData[] suitsData)
	{
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			CompSuitData suitsData2 = new CompSuitData(null);
			if (i < suitsData.Length)
			{
				suitsData2 = suitsData[i];
			}
			int seat = i + 1;
			RefreshOneSuitSlot(suitsData2, seat);
		}
	}

	public void ShowActiveEffect(List<int> slots)
	{
		if (slots == null)
		{
			return;
		}
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			if (slots.Contains(i))
			{
				arrNode_suit[i].ActiveGroup();
			}
		}
	}

	public void RefreshOneSuitSlot(CompSuitData suitsData, int seat)
	{
		if (seat > 0 && seat <= GlobalConfig.SUIT_SEAT_MAX)
		{
			int num = seat - 1;
			arrNode_suit[num].RefreshSuitSlot(suitsData, seat, this);
		}
	}

	public void RefreshSuitRed()
	{
		int item = MonoSingleton<Ctrl_Growup>.Get().GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterSuitCanReplaceRed(item) || Singleton<RedManager>.Get().CheckCharacterSuitCanWearRed(item);
		GLMisc.SetRedPoint(trans_wearall_red_point, active, 106, 50);
	}

	public void RefreshSuitSlotRed()
	{
		for (int i = 0; i < arrNode_suit.Length; i++)
		{
			int seat = i + 1;
			if (arrNode_suit[i] != null)
			{
				arrNode_suit[i].RefreshSuitRed(seat);
			}
		}
	}
}
