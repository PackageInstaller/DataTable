using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_Equip : UIPageBase
{
	private static readonly string TRAIT_BG_PREFIX = "Trait";

	private static readonly string TRAIT_BG_PREFIX_GREEN = "TraitBgGreen";

	private static readonly string CORE_CARD_PATH = "TipsCore";

	[Header("未穿戴光影")]
	public Transform trans_noWear;

	[Header("穿戴光影")]
	public Transform trans_wear;

	[Header("光影操作")]
	public GameObject uiObj_replace;

	public GameObject uiObj_upgrade;

	public GameObject uiObj_wear;

	public UI2DSprite uiSprite_panelBg;

	[Header("光影信息")]
	public UITexture texture_equip;

	public UI2DSprite sprite_attackType;

	public UI2DSprite sprite_different;

	public UILabel label_awakenLevel;

	public Transform[] starList = new Transform[5];

	public UILabel label_level;

	public UI2DSprite sprite_rarity;

	[Header("属性详情")]
	public UILabel label_attrHpValue;

	public UILabel label_attrAttackValue;

	public UILabel label_attrDefenceValue;

	private Ctrl_Weapon _ctrl_weapon;

	public override byte UniqueID => 2;

	public override string PageLabel => Localization.Get("CS_AutoExportText115");

	public override void Init()
	{
		base.Init();
		_ctrl_weapon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Weapon>();
	}

	public override void CutIn()
	{
		base.CutIn();
		_ctrl_weapon.RP_GetBrowserData();
	}

	public void CB_Wear()
	{
		if (GLMisc.CheckPackgeExistTypeItem(EnumItemType.Core))
		{
			Singleton<DataModelManager>.Get().GetModel<CoreEquipModel>().CurrentBuddy = _ctrl_weapon.GetCurrBuddy();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreEquip });
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText116"));
		}
	}

	public void CB_Upgrade()
	{
		Buddy currBuddy = _ctrl_weapon.GetCurrBuddy();
		if (currBuddy != null)
		{
			CoreStrengthModel model = Singleton<DataModelManager>.Get().GetModel<CoreStrengthModel>();
			long in_itemId = currBuddy.EquipWear[EnumEquipSlot.Core];
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
			model.CurrentBuddy = currBuddy;
			model.UpdateCurrentCore(new CompWeaponData(item));
			model.CurrSelectPage = CoreStrengthPage.Upgrade;
			model.SelectItemList.Clear();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreStrength });
		}
	}

	public void CB_Replace()
	{
		Buddy currBuddy = _ctrl_weapon.GetCurrBuddy();
		if (currBuddy != null)
		{
			if (currBuddy.IsVirtual)
			{
				_ctrl_weapon.RP_CheckVirtualEquip();
			}
			else if (GLMisc.CheckPackgeExistTypeItem(EnumItemType.Core))
			{
				Singleton<DataModelManager>.Get().GetModel<CoreEquipModel>().CurrentBuddy = _ctrl_weapon.GetCurrBuddy();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreEquip });
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText116"));
			}
		}
	}

	public void CB_Awake()
	{
		_ctrl_weapon.RP_Awake();
	}

	public void RefreshCoreInfo(CompWeaponData CoreData)
	{
		RefreshCoreAttrInfo(CoreData);
		Buddy currBuddy = _ctrl_weapon.GetCurrBuddy();
		if (CoreData.Valid())
		{
			if (currBuddy != null && CoreData.Wear == currBuddy.BindChar)
			{
				GLMisc.SetActive(trans_wear, in_enable: true);
				GLMisc.SetActive(trans_noWear, in_enable: false);
				GLMisc.SetUITexture(texture_equip, GLMisc.LoadUITexture(CoreData.Item.icon, CORE_CARD_PATH));
				int rare = CoreData.Item.rare;
				GLMisc.SetColor(sprite_rarity, CommonColor.GetCardColor(rare));
				for (int i = 0; i < starList.Length; i++)
				{
					GLMisc.SetActive(starList[i], rare > i);
				}
				int level = CoreData.Proto.level;
				int level_break = CoreData.Proto.level_break;
				int equipLvEdge = DataMisc.GetEquipLvEdge(CoreData.Item.ID, level_break);
				GLMisc.SetText(label_level, level + "/" + equipLvEdge);
				int awake = CoreData.Proto.awake;
				GLMisc.SetText(label_awakenLevel, GLMisc.ConvertRomanNumber(awake + 1));
				int charType = CoreData.Weapon.charType;
				if (currBuddy.Trait == charType)
				{
					GLMisc.SetActive(sprite_attackType, in_enable: true);
					GLMisc.SetActive(sprite_different, in_enable: false);
					GLMisc.SetUI2DSprite(sprite_attackType, MonoSingleton<UIAtlasMgr>.Get().Growup.GetSprite(TRAIT_BG_PREFIX_GREEN + charType));
				}
				else
				{
					GLMisc.SetActive(sprite_attackType, in_enable: false);
					GLMisc.SetActive(sprite_different, in_enable: true);
				}
			}
		}
		else
		{
			GLMisc.SetActive(trans_wear, in_enable: false);
			GLMisc.SetActive(trans_noWear, in_enable: true);
		}
		if (currBuddy == null || currBuddy.IsVirtual)
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_replace, in_enable: false);
			GLMisc.SetActive(uiObj_upgrade, in_enable: false);
			uiSprite_panelBg.height = 477;
		}
		else
		{
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			GLMisc.SetActive(uiObj_replace, in_enable: true);
			GLMisc.SetActive(uiObj_upgrade, in_enable: true);
			uiSprite_panelBg.height = 581;
		}
	}

	public void RefreshCoreAttrInfo(CompWeaponData CoreData)
	{
		if (CoreData.Valid())
		{
			GLMisc.SetText(label_attrHpValue, CoreData.Attribute.GetValue(CharacterAttribKey.HP).ToString());
			GLMisc.SetText(label_attrAttackValue, CoreData.Attribute.GetValue(CharacterAttribKey.Attack).ToString());
			GLMisc.SetText(label_attrDefenceValue, CoreData.Attribute.GetValue(CharacterAttribKey.Defence).ToString());
		}
		else
		{
			GLMisc.SetText(label_attrHpValue, "—");
			GLMisc.SetText(label_attrAttackValue, "—");
			GLMisc.SetText(label_attrDefenceValue, "—");
		}
	}
}
