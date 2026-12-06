using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_CoreStrength : UIBase
{
	[Header("珖影信息")]
	public UITexture texture_core;

	public UI2DSprite sprite_rarity;

	public Transform[] trans_starList = new Transform[5];

	public UIGrid grid_star;

	public UILabel label_name;

	public UI2DSprite sprite_attackType;

	public UILabel label_attackType;

	public UILabel label_level;

	public UILabel label_awaken;

	public Transform trans_lock;

	public Transform trans_unlock;

	public UILabel label_attrHp;

	public UILabel label_attrAttack;

	public UILabel label_attrDefence;

	public UI2DSprite sprite_different;

	public UI2DSprite sprite_active;

	public UILabel label_activeDesc;

	public UILabel label_skillDesc;

	[Header("当前穿戴")]
	public GameObject uiObj_wear;

	public UI2DSprite sprite_wear;

	public UILabel label_wear;

	[Header("分页")]
	public UIPage_CoreAwaken page_CoreAwaken;

	public UIPage_CoreBreak page_CoreBreak;

	public UIPage_CoreUpgrade page_CoreUpgrade;

	[Header("按钮组")]
	public DEffect_Toggle dEffect_Toggle;

	[Header("红点")]
	public Transform trans_coreUpRed;

	public Transform trans_coreAwakenRed;

	private Ctrl_CoreStrength _ctrl_CoreStrength;

	private int page;

	public override void Init()
	{
		base.Init();
		_ctrl_CoreStrength = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CoreStrength>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_UpdateUpgradePage>(CallBack_RefreshUpgradePage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_UpdateBreakPage>(CallBack_RefreshBreakPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_UpdateAwakenPage>(CallBack_RefreshAwakenPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_CoreAwakenRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_CoreLevelUpRed>(CallBack_RefreshCoreLevelUpRed);
		InitOneKeyFilter();
		CallBack_RefreshCoreAwakenRed();
		CallBack_RefreshCoreLevelUpRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_UpdateUpgradePage>(CallBack_RefreshUpgradePage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_UpdateBreakPage>(CallBack_RefreshBreakPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_UpdateAwakenPage>(CallBack_RefreshAwakenPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_CoreAwakenRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_CoreLevelUpRed>(CallBack_RefreshCoreLevelUpRed);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		if (page == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText29", PrefabName);
		}
		else if (page == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText30", PrefabName);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText31", PrefabName);
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_CoreStrength.RP_RequestData();
	}

	public void InitOneKeyFilter()
	{
		int initIndex = GLMisc.GetPlayerPrefsValue("CoreOneKeyFilter").ToInt();
		page_CoreUpgrade.InitFilter(new List<string>
		{
			Localization.Get("Prefab_AutoExportText516"),
			Localization.Get("Prefab_AutoExportText517"),
			Localization.Get("Prefab_AutoExportText518")
		}, (int index) =>
		{
			_ctrl_CoreStrength.RP_SetOneKeyFilter(index);
			_ctrl_CoreStrength.RP_QuickSelect();
		}, (int index) =>
		{
			GLMisc.SetPlayerPrefsValue("CoreOneKeyFilter", index.ToString());
		}, initIndex);
	}

	public void CallBack_UpdateCoreInfo(CompWeaponData coreData, Buddy buddy)
	{
		RefreshTopCoreInfo(coreData, buddy);
	}

	public void RefreshTopCoreInfo(CompWeaponData coreData, Buddy buddy)
	{
		if (coreData.Valid())
		{
			GLMisc.SetText(label_name, coreData.Item.name);
			GLMisc.SetTexture_Core(texture_core, coreData.Item.icon);
			_ = coreData.Proto.level;
			int level_break = coreData.Proto.level_break;
			int equipLvEdge = DataMisc.GetEquipLvEdge(coreData.Item.ID, level_break);
			GLMisc.SetText(label_level, coreData.Proto.level + "/" + equipLvEdge);
			int awake = coreData.Proto.awake;
			GLMisc.SetText(label_awaken, GLMisc.StringText("UI_CoreText16", (awake + 1).ToString()));
			int rare = coreData.Item.rare;
			GLMisc.SetColor(sprite_rarity, CommonColor.GetRarity(rare));
			for (int i = 0; i < trans_starList.Length; i++)
			{
				GLMisc.SetActive(trans_starList[i], rare > i);
			}
			grid_star.Reposition();
			RefreshCoreLock(coreData.Proto.locked == 1);
			int charType = coreData.Weapon.charType;
			GLMisc.SetUI2DSprite_CoreTrait(sprite_attackType, charType);
			GLMisc.SetText(label_attackType, GLMisc.GetCareerName(charType));
			string text = GLMisc.StringText("UI_CoreText17", GLMisc.StringText("UI_TraitDesc" + charType));
			if (buddy != null && buddy.Trait == charType)
			{
				GLMisc.SetActive(sprite_active, in_enable: true);
				GLMisc.SetActive(sprite_different, in_enable: false);
				GLMisc.SetUI2DSprite_CoreTrait(sprite_active, charType, isGreen: true);
			}
			else
			{
				GLMisc.SetActive(sprite_active, in_enable: false);
				GLMisc.SetActive(sprite_different, in_enable: true);
				text = CommonColor.WRed(text);
			}
			GLMisc.SetText(label_activeDesc, text);
			GLMisc.SetText(label_skillDesc, (coreData.WeaponAwake != null) ? coreData.WeaponAwake.effectDesc : "");
			GLMisc.SetText(label_attrHp, coreData.Attribute.GetValue(CharacterAttribKey.HP).ToString());
			GLMisc.SetText(label_attrAttack, coreData.Attribute.GetValue(CharacterAttribKey.Attack).ToString());
			GLMisc.SetText(label_attrDefence, coreData.Attribute.GetValue(CharacterAttribKey.Defence).ToString());
			if (coreData.Wear != null)
			{
				GLMisc.SetActive(uiObj_wear, in_enable: true);
				GLMisc.SetUI2DSprite(sprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(coreData.Wear.Data.icon));
				GLMisc.SetText(label_wear, GLMisc.StringText("UI_EquipWear_Wearing", coreData.Wear.Data.name));
			}
			else
			{
				GLMisc.SetActive(uiObj_wear, in_enable: false);
			}
		}
	}

	public void RefreshCoreLock(bool isLock)
	{
		GLMisc.SetActive(trans_lock, isLock);
		GLMisc.SetActive(trans_unlock, !isLock);
	}

	public void CallBack_RefreshUpgradePage(List<ProtoData_Item> dataList, CompWeaponData coreData)
	{
		page_CoreAwaken.ShowPage(isShow: false);
		page_CoreBreak.ShowPage(isShow: false);
		page_CoreUpgrade.ShowPage(isShow: true);
		page_CoreUpgrade.RefreshPanel(dataList, coreData);
		page = 0;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText29", PrefabName);
	}

	public void CallBack_RefreshBreakPage(CompWeaponData coreData)
	{
		page_CoreAwaken.ShowPage(isShow: false);
		page_CoreUpgrade.ShowPage(isShow: false);
		page_CoreBreak.ShowPage(isShow: true);
		page_CoreBreak.RefreshPanel(coreData);
		page = 1;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText30", PrefabName);
	}

	public void CallBack_RefreshAwakenPage(List<ProtoData_Item> selectList, CompWeaponData coreData)
	{
		page_CoreAwaken.ShowPage(isShow: true);
		page_CoreBreak.ShowPage(isShow: false);
		page_CoreUpgrade.ShowPage(isShow: false);
		page_CoreAwaken.RefreshPanel(selectList, coreData);
		page = 2;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText31", PrefabName);
	}

	public void CallBack_ClickUpgradeBtn()
	{
		if (dEffect_Toggle.Index != 0)
		{
			dEffect_Toggle.SwitchTo(0, () =>
			{
				_ctrl_CoreStrength.RP_SwitchPage(CoreStrengthPage.Upgrade);
			});
		}
	}

	public void CallBack_ClickAwakenBtn()
	{
		if (dEffect_Toggle.Index != 1)
		{
			dEffect_Toggle.SwitchTo(1, () =>
			{
				_ctrl_CoreStrength.RP_SwitchPage(CoreStrengthPage.Awaken);
			});
		}
	}

	public void CallBack_ClickSelectBtn()
	{
		_ctrl_CoreStrength.RP_CoreUpgradeSelect();
	}

	public void CallBack_UpgradeCore()
	{
		_ctrl_CoreStrength.RP_TryUpgradeCore();
	}

	public void CallBack_BreakCore()
	{
		_ctrl_CoreStrength.RP_TryBreakCore();
	}

	public void CallBack_ClickAwakenSelectBtn()
	{
		_ctrl_CoreStrength.RP_CoreAwakenSelect();
	}

	public void CallBack_AwakenCore()
	{
		_ctrl_CoreStrength.RP_TryCoreAwaken();
	}

	public void CallBack_ClickViewBtn()
	{
		CompWeaponData currSelectCore = _ctrl_CoreStrength.GetCurrSelectCore();
		if (currSelectCore.Valid())
		{
			CommonUI.OpenCoreView(currSelectCore.Item);
		}
	}

	public void CallBack_ClickLockBtn()
	{
		_ctrl_CoreStrength.RP_CoreLock();
	}

	public void CallBack_CoreLock(ProtoData_Item protoData)
	{
		RefreshCoreLock(protoData.locked == 1);
	}

	public void CallBack_RefreshCoreAwakenRed()
	{
		int num = 0;
		CompWeaponData currSelectCore = _ctrl_CoreStrength.GetCurrSelectCore();
		if (!(currSelectCore.Wear == null) && currSelectCore.Wear.OwnerBuddy != null)
		{
			num = currSelectCore.Wear.OwnerBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterCoreCanAwaken(num);
			GLMisc.SetRedPoint(trans_coreAwakenRed, active, 174, 70);
		}
	}

	public void CallBack_RefreshCoreLevelUpRed()
	{
		int num = 0;
		CompWeaponData currSelectCore = _ctrl_CoreStrength.GetCurrSelectCore();
		if (!(currSelectCore.Wear == null) && currSelectCore.Wear.OwnerBuddy != null)
		{
			num = currSelectCore.Wear.OwnerBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelUp(num) || Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelBreak(num);
			GLMisc.SetRedPoint(trans_coreUpRed, active, 205, 70);
		}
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
