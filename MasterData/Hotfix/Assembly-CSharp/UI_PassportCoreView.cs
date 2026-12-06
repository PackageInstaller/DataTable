using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_PassportCoreView : UIBase
{
	public UITexture texture_coreIcon;

	public UI2DSprite sprite_charType;

	public UILabel label_coreName;

	public UILabel label_coreDesc;

	public UILabel label_coreHp;

	public UILabel label_coreDefence;

	public UILabel label_coreAttack;

	public UILabel label_coreTips;

	public UIGrid grid_coreList;

	public Transform trans_coreItem;

	private List<Component_PassportViewItem> uIComponent_Items = new List<Component_PassportViewItem>();

	private Ctrl_Passport ctrl_Passport;

	private int _selectCoreId;

	public override void Init()
	{
		base.Init();
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_PassportText16", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		RefreshList();
	}

	public void RefreshList()
	{
		GameData_PassportSeason passportSeasonData = ctrl_Passport.GetPassportSeasonData();
		if (passportSeasonData == null)
		{
			return;
		}
		uIComponent_Items.Clear();
		GLMisc.ReleaseChildItems(grid_coreList.transform);
		List<int> list = passportSeasonData.Memory.ParseIntFromStr_noCache();
		for (int i = 0; i < list.Count; i++)
		{
			int citemId = list.get_Item(i);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(citemId);
			if (data != null)
			{
				Component_PassportViewItem component = GLMisc.GetChildWithClone(grid_coreList.transform, i.ToString(), trans_coreItem).GetComponent<Component_PassportViewItem>();
				component.RefreshData(data, () =>
				{
					SelectCore(citemId);
				});
				uIComponent_Items.Add(component);
			}
		}
		grid_coreList.Reposition();
		if (list.Count > 0)
		{
			SelectCore(list.get_Item(0));
		}
	}

	public void SelectCore(int citemId)
	{
		_selectCoreId = citemId;
		RefreshSelect();
		RefreshPanel();
	}

	private void RefreshSelect()
	{
		for (int i = 0; i < uIComponent_Items.Count; i++)
		{
			uIComponent_Items.get_Item(i).RefreshSelect(uIComponent_Items.get_Item(i).ID == _selectCoreId);
		}
	}

	public void RefreshPanel()
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_selectCoreId);
		if (data != null)
		{
			GLMisc.SetText(label_coreName, data.name);
			GLMisc.SetTexture_Core(texture_coreIcon, data.icon);
			GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(_selectCoreId, 0);
			GLMisc.SetText(label_coreDesc, (equipAwakeData != null) ? equipAwakeData.effectDesc : "");
			CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(_selectCoreId, 1);
			GLMisc.SetText(label_coreHp, weaponAttribute.GetValue(CharacterAttribKey.HP).ToString());
			GLMisc.SetText(label_coreAttack, weaponAttribute.GetValue(CharacterAttribKey.Attack).ToString());
			GLMisc.SetText(label_coreDefence, weaponAttribute.GetValue(CharacterAttribKey.Defence).ToString());
			DataMisc.GetEquipLevelData(_selectCoreId, 1);
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(_selectCoreId);
			if (equipDataOfItemCsvId != null)
			{
				int charType = equipDataOfItemCsvId.charType;
				GLMisc.SetUI2DSprite_CoreTrait(sprite_charType, charType);
				GLMisc.SetText(label_coreTips, GLMisc.StringText("UI_CoreText17", GLMisc.StringText("UI_TraitDesc" + charType)));
			}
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
