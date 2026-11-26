using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class DungeonEntrustSetTroop : UIModule
{
	public class HeroCardInfo
	{
		public bool IsMainCtrl;

		public ulong PetGuid;

		public ulong HeoroGuid;

		public int HeroInterimCid;

		public bool IsSelect;

		public bool IsSelectPet;

		public DungeonEntrustSetTroopCardItem Item;

		public bool IsLockState;

		public int Index;

		public uint CurTeamIndex;
	}

	public class HeroInfo
	{
		public uint index;

		public ulong heroGuid;

		public ulong petGuid;
	}

	public enum EEditType
	{
		None,
		Team,
		Hero,
		Pet
	}

	private const string BTN_SAVE = "btn_save";

	private const string BTN_ONE_KEY_SET = "btn_oneKeySet";

	private const string BTN_ONE_KEY_DELETE = "btn_oneKeyDelete";

	private const string BTN_HERO_DETAIL = "btn_heroDetail";

	private const string GB_EDIT_MODE = "gb_editMode";

	private const string GB_CARD_SELECT = "gb_cardSelect";

	private const string GB_TEAM_SELECT = "gb_teamSelect";

	private const string GB_TEAM_MODULE = "gb_teamModule";

	private const string GB_CARD_MODULE = "gb_cardModule";

	private GameObjectBinderWrapBool m_gbEditMode;

	private GameObjectBinderWrapBool m_gbCardSelect;

	private GameObjectBinderWrapBool m_gbTeamSelect;

	private GameObjectBinderWrapBool m_gbTeamModule;

	private GameObjectBinderWrapBool m_gbCardModule;

	private LButton m_btn_save;

	private LButton m_btn_set;

	private LButton m_btn_oneKeySet;

	private bool m_isEditChange;

	private LButton m_btn_onKeyDelete;

	private LButton m_btn_heroDetail;

	private PageDungeonEntrustSetTroopParam m_editPram;

	private List<HeroCardInfo> heroCarList;

	private ModuleCommonPresetTeam m_teamModule;

	private moduleCommonTeamEdit m_cardModule;

	private List<List<HeroInfo>> m_allPreList;

	private int m_lastSetHeroIndex;

	private int m_lastSetPetIndex;

	private double _nextPlayAudioTime;

	private uint m_usingTeamIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbEditMode = new GameObjectBinderWrapBool("gb_editMode", bind);
		m_gbCardSelect = new GameObjectBinderWrapBool("gb_cardSelect", bind);
		m_gbTeamSelect = new GameObjectBinderWrapBool("gb_teamSelect", bind);
		m_gbTeamModule = new GameObjectBinderWrapBool("gb_teamModule", bind);
		m_gbCardModule = new GameObjectBinderWrapBool("gb_cardModule", bind);
	}

	public override void Created()
	{
		m_btn_save = bind.Get<RectTransform>("btn_save").GetComponent<LButton>();
		m_btn_oneKeySet = bind.Get<RectTransform>("btn_oneKeySet").GetComponent<LButton>();
		m_btn_onKeyDelete = bind.Get<RectTransform>("btn_oneKeyDelete").GetComponent<LButton>();
		m_btn_heroDetail = bind.Get<RectTransform>("btn_heroDetail").GetComponent<LButton>();
		GameObject go = bind.Get<RectTransform>("gb_cardModule").gameObject;
		GameObject go2 = bind.Get<RectTransform>("gb_teamModule").gameObject;
		m_teamModule = AddComponent<TableComponent<ModuleCommonPresetTeam>>().Spawn(go2);
		m_cardModule = AddComponent<TableComponent<moduleCommonTeamEdit>>().Spawn(go);
	}

	public void RefreshSelectSlot(PageDungeonEntrustSetTroopParam pram)
	{
		ETeamEditMode eTeamEditMode = ((m_editPram.EditType != EEditType.Pet) ? ETeamEditMode.Hero : ETeamEditMode.Pet);
		if (m_cardModule.EditMode != eTeamEditMode)
		{
			SetParam(pram);
		}
		else
		{
			RefreshModuleList();
		}
	}

	private void RefreshModuleList()
	{
		m_cardModule.RefreshShow((m_editPram.EditType == EEditType.Pet) ? m_editPram.CardInfo.PetGuid : m_editPram.CardInfo.HeoroGuid);
	}

	private void RefreshAllSlotModuleList()
	{
		foreach (HeroCardInfo item in m_editPram.list)
		{
			m_cardModule.RefreshShow((m_editPram.EditType == EEditType.Pet) ? item.PetGuid : item.HeoroGuid, isUpdateOtherSlot: true);
		}
	}

	public void RefreshTeamList()
	{
		m_cardModule.RefreshUI(reloadList: true, keepKiboHouse: false, forceHeroReload: true);
	}

	public void OnBeforeHideEditor()
	{
		m_cardModule?.RestorePetBoxListView();
	}

	public void SetParam(PageDungeonEntrustSetTroopParam param)
	{
		m_editPram = param;
		heroCarList = param.list;
		m_gbEditMode.Value = true;
		m_gbTeamSelect.Value = param.EditType == EEditType.Team;
		m_gbCardSelect.Value = param.EditType != EEditType.Team;
		m_btn_save.onClick.RemoveAllListeners();
		m_btn_oneKeySet.onClick.RemoveAllListeners();
		m_btn_onKeyDelete.onClick.RemoveAllListeners();
		m_btn_heroDetail.onClick.RemoveAllListeners();
		m_btn_save.SetActive(_active: true);
		m_btn_save.onClick.AddListener(OnSaveClick);
		m_btn_oneKeySet.onClick.AddListener(OnOneKeySetClick);
		m_btn_onKeyDelete.onClick.AddListener(OnOneKeyDeleteClick);
		m_btn_heroDetail.onClick.AddListener(OnHeroDetailClick);
		m_lastSetHeroIndex = 0;
		m_lastSetPetIndex = 0;
		m_usingTeamIndex = AzurWorld.formationMgr.GetUsingTeamIndex(param.SetTeamType);
		if (m_gbTeamSelect.Value)
		{
			InitPreList();
			ModuleCommonPresetTeamParams moduleCommonPresetTeamParams = new ModuleCommonPresetTeamParams();
			moduleCommonPresetTeamParams.checkIsCurSelectedTeam = CheckIsCurSelectedTeam;
			moduleCommonPresetTeamParams.usePresetTeam = OnPreSetCall;
			moduleCommonPresetTeamParams.getPresetTeamIndex = GetPresetTeamIndex;
			moduleCommonPresetTeamParams.editType = ETeamEditGroupType.Single;
			moduleCommonPresetTeamParams.closeAction = HideModule;
			m_teamModule.InitData(moduleCommonPresetTeamParams);
		}
		else if (m_gbCardSelect.Value)
		{
			moduleCommonTeamEditParams moduleCommonTeamEditParams2 = new moduleCommonTeamEditParams();
			moduleCommonTeamEditParams2.editMode = ((param.EditType != EEditType.Pet) ? ETeamEditMode.Hero : ETeamEditMode.Pet);
			moduleCommonTeamEditParams2.clickSelectHero = OnClickHeroSelect;
			moduleCommonTeamEditParams2.clickSelectPet = OnClickPetSelect;
			moduleCommonTeamEditParams2.closeAction = HideModule;
			moduleCommonTeamEditParams2.HideDetailBtn = param.hideDetailBtn;
			moduleCommonTeamEditParams2.dragEndFunc = (GameObject go, ulong guid) =>
			{
				RefreshSlotUI(go, guid);
				if (param.OnDragEnd != null)
				{
					param.OnDragEnd(go, guid);
				}
			};
			moduleCommonTeamEditParams2.dragStartFunc = param.OnDragStart;
			moduleCommonTeamEditParams2.getTeamIndexByGuid = GetTeamIndexByGUID;
			moduleCommonTeamEditParams2.initGuid = ((m_editPram.EditType == EEditType.Pet) ? param.CardInfo.PetGuid : param.CardInfo.HeoroGuid);
			m_cardModule.InitData(moduleCommonTeamEditParams2);
		}
		string toUIState = ((m_editPram.EditType == EEditType.Pet) ? "pet" : "hero");
		m_btn_onKeyDelete.GetComponent<LUIStateController>().SetToUIState(toUIState);
	}

	private void InitPreList()
	{
		if (m_allPreList == null)
		{
			uint num = FormationConst.FormationTeamPresetCount.get_Item((FormationConst.FormationType)m_editPram.SetTeamType);
			m_allPreList = new List<List<HeroInfo>>();
			for (uint num2 = 1u; num2 <= num; num2++)
			{
				List<HeroInfo> presetTeamList = DungeonEntrustSetTroopShow.GetPresetTeamList(m_editPram.SetTeamType, num2);
				m_allPreList.Add(presetTeamList);
			}
		}
	}

	private bool CheckIsCurSelectedTeam(PresetTeam team)
	{
		if (team.index == m_editPram.SetTeamIndex)
		{
			return true;
		}
		return false;
	}

	private bool CheckIsCurSelectedTeam(List<TeamSlotData> list)
	{
		if (heroCarList.Count != list.Count)
		{
			return false;
		}
		for (int i = 0; i < heroCarList.Count; i++)
		{
			if (heroCarList.get_Item(i).PetGuid - list.get_Item(i).petGuid != 0L || heroCarList.get_Item(i).HeoroGuid - list.get_Item(i).heroGuid != 0L)
			{
				return false;
			}
		}
		return true;
	}

	private int GetPresetTeamIndex(PresetTeam team)
	{
		if (m_editPram.SetTeamIndex == team.index)
		{
			bool flag = true;
			if (m_editPram.list.Count != team.slotDatas.Count)
			{
				flag = false;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < m_editPram.list.Count; i++)
				{
					if (m_editPram.list.get_Item(i).PetGuid != team.slotDatas.get_Item(i).petGuid || m_editPram.list.get_Item(i).HeoroGuid != team.slotDatas.get_Item(i).heroGuid)
					{
						flag = false;
					}
					if (m_editPram.list.get_Item(i).HeoroGuid != 0)
					{
						num++;
					}
				}
				if (num == 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return 1;
			}
		}
		return -1;
	}

	private int GetTeamIndexByGUID(ulong guid)
	{
		if (guid != 0)
		{
			if (m_editPram.EditType == EEditType.Pet)
			{
				return m_editPram.list.FindIndex((HeroCardInfo a) => a.PetGuid == guid);
			}
			if (m_editPram.EditType == EEditType.Hero)
			{
				return m_editPram.list.FindIndex((HeroCardInfo a) => a.HeoroGuid == guid);
			}
		}
		return -1;
	}

	private void OnClickHeroSelect(ulong heroGuid)
	{
		if (m_editPram.CardInfo.HeoroGuid == heroGuid)
		{
			m_editPram.CardInfo.HeoroGuid = 0uL;
			m_editPram.CardInfo.PetGuid = 0uL;
		}
		else
		{
			SetHeroGuid(heroGuid);
		}
		UpdateShow();
		GameAudioManager.PlaySound("Play_SFX_System_UI_CHAR_Role_Choose");
	}

	private void SetHeroGuid(ulong guid)
	{
		SetHeroGuid(guid, m_editPram.CardInfo);
	}

	private void SetHeroGuid(ulong guid, HeroCardInfo cardInfo, bool isGotoNextIndex = true)
	{
		int num = heroCarList.FindIndex((HeroCardInfo a) => a.HeoroGuid == guid);
		if (num >= 0 && cardInfo.HeoroGuid != 0)
		{
			heroCarList.get_Item(num).HeoroGuid = cardInfo.HeoroGuid;
			heroCarList.get_Item(num).PetGuid = cardInfo.PetGuid;
		}
		else if (num >= 0)
		{
			heroCarList.get_Item(num).HeoroGuid = 0uL;
			heroCarList.get_Item(num).PetGuid = 0uL;
		}
		cardInfo.HeoroGuid = guid;
		ulong num2 = AzurWorld.heroMgr.GetHero(guid).petId;
		if (num2 != 0)
		{
			foreach (HeroCardInfo heroCar in heroCarList)
			{
				if (heroCar.PetGuid == num2)
				{
					num2 = 0uL;
					break;
				}
			}
		}
		cardInfo.PetGuid = num2;
		if (!isGotoNextIndex)
		{
			return;
		}
		int num3 = heroCarList.FindIndex((HeroCardInfo a) => a.HeoroGuid == 0);
		if (num3 >= 0)
		{
			m_editPram.SelectCard(num3);
			return;
		}
		num3 = heroCarList.FindIndex((HeroCardInfo a) => a.HeoroGuid == guid);
		m_editPram.SelectCard(num3);
	}

	private void OnClickPetSelect(ulong petGuid)
	{
		if (m_editPram.CardInfo.HeoroGuid != 0L)
		{
			if (m_editPram.CardInfo.PetGuid == petGuid)
			{
				m_editPram.CardInfo.PetGuid = 0uL;
			}
			else
			{
				SetPetGuid(petGuid);
			}
			UpdateShow();
			GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Click");
		}
	}

	private void SetPetGuid(ulong guid)
	{
		SetPetGuid(guid, m_editPram.CardInfo);
	}

	private void SetPetGuid(ulong guid, HeroCardInfo cardInfo, bool isGotoNextIndex = true)
	{
		int num = heroCarList.FindIndex((HeroCardInfo a) => a.PetGuid == guid);
		if (num >= 0 && cardInfo.PetGuid != 0)
		{
			heroCarList.get_Item(num).PetGuid = cardInfo.PetGuid;
		}
		else if (num >= 0)
		{
			heroCarList.get_Item(num).PetGuid = 0uL;
		}
		cardInfo.PetGuid = guid;
		if (!isGotoNextIndex)
		{
			return;
		}
		int num2 = heroCarList.FindIndex((HeroCardInfo a) => a.PetGuid == 0L && a.HeoroGuid != 0);
		if (num2 >= 0)
		{
			m_editPram.SelectCard(num2);
			return;
		}
		num2 = heroCarList.FindIndex((HeroCardInfo a) => a.PetGuid == guid);
		m_editPram.SelectCard(num2);
	}

	public void RefreshSlotUI(GameObject target, ulong ugui)
	{
		if (target == null || ugui == 0L)
		{
			return;
		}
		LImage component = target.GetComponent<LImage>();
		if (component == null)
		{
			return;
		}
		int num = -1;
		bool flag = false;
		for (int i = 0; i < heroCarList.Count; i++)
		{
			HeroCardInfo heroCardInfo = heroCarList.get_Item(i);
			if (heroCardInfo.Item == null)
			{
				continue;
			}
			if (heroCardInfo.Item.IsFindHero(component))
			{
				if (m_editPram.EditType == EEditType.Pet)
				{
					return;
				}
				SetHeroGuid(ugui, heroCarList.get_Item(i), isGotoNextIndex: false);
				num = i;
				flag = false;
				break;
			}
			if (!heroCardInfo.Item.IsFindPet(component))
			{
				continue;
			}
			if (m_editPram.EditType != EEditType.Hero)
			{
				if (heroCardInfo.HeoroGuid != 0L)
				{
					SetPetGuid(ugui, heroCarList.get_Item(i), isGotoNextIndex: false);
					num = i;
					flag = true;
					break;
				}
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("residual_code_pagequickformation_03"));
			}
			return;
		}
		for (int j = 0; j < heroCarList.Count; j++)
		{
			heroCarList.get_Item(j).IsSelect = false;
			heroCarList.get_Item(j).IsSelectPet = false;
		}
		if (num >= 0)
		{
			m_editPram.CardInfo = heroCarList.get_Item(num);
			m_editPram.EditType = (flag ? EEditType.Pet : EEditType.Hero);
			if (flag)
			{
				heroCarList.get_Item(num).IsSelectPet = true;
			}
			else
			{
				heroCarList.get_Item(num).IsSelect = true;
			}
		}
		foreach (HeroCardInfo heroCar in heroCarList)
		{
			if (heroCar.Item != null)
			{
				heroCar.Item.RefreshSelect();
			}
		}
		UpdateShow();
	}

	private void HideModule()
	{
		OnCLoseClick();
	}

	private void UpdateShow(bool isEditChange = true)
	{
		m_editPram.Update();
	}

	private void OnOneKeySetClick()
	{
		List<FormationPosData> list = new List<FormationPosData>();
		for (int i = 0; i < heroCarList.Count; i++)
		{
			list.Add(new FormationPosData
			{
				hero_guid = heroCarList.get_Item(i).HeoroGuid,
				pet_guid = heroCarList.get_Item(i).PetGuid
			});
		}
		AzurWorld.formationMgr.DoAutoQuickFormation(list);
		for (int j = 0; j < list.Count; j++)
		{
			heroCarList.get_Item(j).HeoroGuid = list.get_Item(j).hero_guid;
			heroCarList.get_Item(j).PetGuid = list.get_Item(j).pet_guid;
		}
		UpdateShow();
		RefreshModuleList();
	}

	private void OnHeroDetailClick()
	{
		if (m_editPram.EditType == EEditType.Hero)
		{
			if (m_editPram.CardInfo != null && m_editPram.CardInfo.HeoroGuid != 0)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.Set("heroId", m_editPram.CardInfo.HeoroGuid);
				luaOptions.Set("pageType", 1);
				UIManager.Open("pageHero", luaOptions);
			}
			else
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("residual_code_pagequickformation_01"));
			}
		}
		else if (m_editPram.EditType == EEditType.Pet)
		{
			if (m_editPram.CardInfo != null && m_editPram.CardInfo.PetGuid != 0)
			{
				LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions2.Set("petId", m_editPram.CardInfo.PetGuid);
				UIManager.Open("pagePet", luaOptions2);
			}
			else
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("residual_code_pagequickformation_01"));
			}
		}
	}

	private void OnOneKeyDeleteClick()
	{
		foreach (HeroCardInfo heroCar in heroCarList)
		{
			heroCar.HeoroGuid = 0uL;
			heroCar.PetGuid = 0uL;
		}
		m_editPram.CardInfo.IsSelectPet = false;
		UpdateShow();
		RefreshAllSlotModuleList();
		m_editPram.KeyDeletePetCall?.Invoke(m_editPram.EditType == EEditType.Pet);
	}

	private void OnPreSetCall(PresetTeam team)
	{
		m_editPram.SetTeamIndex = (uint)team.index;
		UpdateShow();
	}

	public void OnCLoseClick(bool isSave = false)
	{
		m_editPram.RequestCloseCall(isSave);
	}

	private void OnSaveClick()
	{
		Action action = () =>
		{
			if (LuaShitManager.PlayerManager.DoFunc<bool>("inMountFly") || LuaShitManager.PlayerManager.DoFunc<bool>("inMountGlide") || LuaShitManager.PlayerManager.DoFunc<bool>("inHookFly"))
			{
				WorldAdapter.ShowFlyMsg("notice_dungeon_team_fly", isWordsKey: true);
			}
			else
			{
				List<FormationPosData> list = new List<FormationPosData>();
				for (int i = 0; i < heroCarList.Count; i++)
				{
					list.Add(new FormationPosData
					{
						hero_guid = heroCarList.get_Item(i).HeoroGuid,
						pet_guid = heroCarList.get_Item(i).PetGuid
					});
				}
				bool flag = true;
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j).hero_guid != 0 && AzurWorld.formationMgr.GetFormationHeroHp(list.get_Item(j).hero_guid) > 0f)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					WorldAdapter.ShowFlyMsg("notice_fightTeam_05", isWordsKey: true);
				}
				else
				{
					AzurWorld.formationMgr.ReqQuickFormation(m_editPram.SetTeamType, m_editPram.SetTeamIndex, list, (int errorCode, object rspData) =>
					{
						if (errorCode == 0)
						{
							EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.SaveTrooped);
							OnCLoseClick(isSave: true);
						}
					});
				}
			}
		};
		List<ulong> changedPet = getChangedPet();
		if (GameSettingManager.GetSettingValue(SettingType.FormationPetConfirm) == "true" && changedPet.Count > 0)
		{
			string text = "";
			for (int num = 0; num < changedPet.Count; num++)
			{
				ulong guid = changedPet.get_Item(num);
				TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(guid).configId);
				if (num != 0)
				{
					text += "、";
				}
				text += data.name;
			}
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("notice_formation_change_pet"), text);
			pageCommonTipParams.confirmCallback = action;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			action();
		}
	}

	private List<ulong> getChangedPet()
	{
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < heroCarList.Count; i++)
		{
			if (heroCarList.get_Item(i).HeoroGuid != 0)
			{
				AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroCarList.get_Item(i).HeoroGuid);
				ulong heroPetGuid = AzurWorld.heroMgr.GetHeroPetGuid(heroCarList.get_Item(i).HeoroGuid);
				if (heroCarList.get_Item(i).PetGuid != heroPetGuid)
				{
					list.Add(heroCarList.get_Item(i).HeoroGuid);
				}
			}
		}
		return list;
	}
}
