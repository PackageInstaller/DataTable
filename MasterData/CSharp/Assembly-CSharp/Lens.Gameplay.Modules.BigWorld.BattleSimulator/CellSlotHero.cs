using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotHero : CellSlot
{
	private List<CellItemInfo> m_heroList;

	public TMP_InputField searchField;

	public CellSlotHeroTemplate slotTemplate;

	public CellSlotHeroGrade gradeSlot;

	public CellSlotWeaponSkin weaponSkinSlot;

	public CellSlotHeroClothing clothingSlot;

	public CellSlotHeroSkin heroSkinSlot;

	protected override void OnEnable()
	{
		base.OnEnable();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_heroList = battleTeam.GetHeroList(searchField.text);
		slotSelectList.totalCount = m_heroList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_heroList = battleTeam.GetHeroList(arg0);
		slotSelectList.totalCount = m_heroList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_heroList = battleTeam.GetHeroList(searchField.text);
		slotSelectList.totalCount = m_heroList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.RemoveAllListeners();
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		if (m_slotData.id > 0)
		{
			txtSelect.text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_slotData.id).name.value;
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslothero_01");
		}
		slotTemplate.SetData(m_slotData);
		gradeSlot.SetData(m_slotData);
		RefreshWeaponSkinSlot();
		RefreshClothingSlot();
		RefreshHeroSkinSlot();
	}

	protected override void OnItemClickCallBack(int templateId)
	{
		base.OnItemClickCallBack(templateId);
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		battleTeam.SetTeamInfo(petId: battleTeam.GetPetIdByTeamIndex(m_slotData.slotIndex), index: m_slotData.slotIndex, heroId: templateId);
		if (templateId > 0)
		{
			txtSelect.text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(templateId).name.value;
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslothero_01");
		}
		RefreshWeaponSkinSlot();
		RefreshClothingSlot();
		RefreshHeroSkinSlot();
		OnClickDown();
	}

	private void OnAddHeroItem(GameObject arg1, int arg2, bool arg3)
	{
		CellHeroItem componentInChildren = arg1.GetComponentInChildren<CellHeroItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_heroList.get_Item(arg2).id, m_itemCallClickBack);
		}
	}

	private bool IsCustomAvatarHero(int heroId)
	{
		if (heroId <= 0)
		{
			return false;
		}
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		IReadOnlyList<int> source = TDGameTable.QueryList(ConstType.AVATAR_MALE_MULTI_FORM_HERO_ID);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		IReadOnlyList<int> source2 = TDGameTable.QueryList(ConstType.AVATAR_FEMALE_MULTI_FORM_HERO_ID);
		if (heroId != num && heroId != num2 && !source2.Contains(heroId))
		{
			return source.Contains(heroId);
		}
		return true;
	}

	private void RefreshWeaponSkinSlot()
	{
		if (!(weaponSkinSlot == null))
		{
			bool flag = IsCustomAvatarHero(m_slotData.id);
			weaponSkinSlot.gameObject.SetActive(flag);
			if (flag)
			{
				weaponSkinSlot.SetData(m_slotData);
			}
			else
			{
				BattleSimulatorManager.instance.battleTeam.SetWeaponSkinId(m_slotData.slotIndex, 0);
			}
		}
	}

	private void RefreshClothingSlot()
	{
		if (clothingSlot == null)
		{
			return;
		}
		int id = m_slotData.id;
		if (id <= 0)
		{
			clothingSlot.gameObject.SetActive(value: false);
			BattleSimulatorManager.instance.battleTeam.SetClothingId(m_slotData.slotIndex, 0);
			return;
		}
		List<int> clothingIdsByHeroId = TDHeroClothingTable.GetClothingIdsByHeroId(id);
		bool flag = clothingIdsByHeroId != null && clothingIdsByHeroId.Count >= 2;
		clothingSlot.gameObject.SetActive(flag);
		if (flag)
		{
			clothingSlot.ValidateClothingData();
			clothingSlot.SetData(m_slotData);
		}
		else
		{
			BattleSimulatorManager.instance.battleTeam.SetClothingId(m_slotData.slotIndex, 0);
		}
	}

	private void RefreshHeroSkinSlot()
	{
		if (!(heroSkinSlot == null))
		{
			bool flag = IsCustomAvatarHero(m_slotData.id);
			heroSkinSlot.gameObject.SetActive(flag);
			if (flag)
			{
				heroSkinSlot.SetData(m_slotData);
			}
			else
			{
				BattleSimulatorManager.instance.battleTeam.SetHeroSkinId(m_slotData.slotIndex, 0);
			}
		}
	}
}
