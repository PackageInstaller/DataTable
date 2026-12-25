using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorWeaponUI : UIControllerBase
{
	public List<EquipSeparatorWeaponSoulItemUI> m_slotUIs = new List<EquipSeparatorWeaponSoulItemUI>();

	[AutoBind("./WeaponPanel/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	[AutoBind("./WeaponPanel/SoulGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot1;

	[AutoBind("./WeaponPanel/SoulGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot2;

	[AutoBind("./WeaponPanel/SoulGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot3;

	[AutoBind("./WeaponPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_changeButton;

	[AutoBind("./WeaponPanel/CarryButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_carryButtonUIState;

	[AutoBind("./WeaponPanel/CarryButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_carryButton;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/WeaponDummy/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/WeaponDummy/FaBaoImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoImage;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leveltext;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/TitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotUIs.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorWeaponSoulItemUI>(m_slot1.gameObject));
		m_slotUIs.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorWeaponSoulItemUI>(m_slot2.gameObject));
		m_slotUIs.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorWeaponSoulItemUI>(m_slot3.gameObject));
	}

	public void RefreshUI(StaticActor p1)
	{
		try
		{
			if (p1 == null)
			{
				Debug.LogError("actor==null");
				return;
			}
			RefreshSoulStoneUI(p1);
			WeaponInfo weaponInfo = p1._0024JNd();
			int p2 = 0;
			int charWeaponUsingFaBao = p1.GetCharWeaponUsingFaBao(out p2);
			bool flag = weaponInfo != null && FaBaoUtility.IsFuncOpen(p1: false) && charWeaponUsingFaBao > 0;
			bool flag2 = FaBaoUtility.CanActorUseFaBao(p1);
			m_carryButton.SetActiveSafely(flag2);
			SetTitleUI(flag);
			if (flag)
			{
				if ((bool)m_carryButtonUIState)
				{
					m_carryButtonUIState.SetToUIStateExtra("Change");
				}
				m_weaponImage.SetActiveSafely(p2: false);
				m_fabaoImage.SetActiveSafely(p2: true);
				IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
				FaBaoActor faBaoActor = ((gamePlayer != null) ? (gamePlayer._0024YtD(charWeaponUsingFaBao) as FaBaoActor) : null);
				FaBaoUtility.SetFaBaoSmallIcon(m_fabaoImage, charWeaponUsingFaBao);
				m_leveltext.text = ((faBaoActor != null) ? faBaoActor._0024QOC().ToString() : string.Empty);
				return;
			}
			if (flag2 && (bool)m_carryButtonUIState)
			{
				m_carryButtonUIState.SetToUIStateExtra("Use");
			}
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024ojC();
			if (configDataWeaponGradeInfo == null)
			{
				Debug.LogError("in UpdateWeaponBasicInfo, gradeInfo is null !!!");
				return;
			}
			m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
			m_weaponImage.SetActiveSafely(p2: true);
			m_fabaoImage.SetActiveSafely(p2: false);
			m_leveltext.text = p1._0024JNd().EnhanceLevel.ToString();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshSoulStoneUI(StaticActor p1)
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
		for (int i = 0; i < array.Length && i < m_slotUIs.Count; i++)
		{
			WeaponSlotStatus key = array[i].Key;
			SoulItemInfo value = array[i].Value;
			if (key == WeaponSlotStatus.Inlayed && value != null)
			{
				m_slotUIs.get_Item(i).RefreshUI(value, p2: false);
				continue;
			}
			if (key == WeaponSlotStatus.Unlocked)
			{
				m_slotUIs.get_Item(i).RefreshUI(null, p2: false);
				continue;
			}
			ConfigDataCharacterWeaponInfo config = p1._0024JNd().Config;
			string empty = string.Empty;
			if (i < config.OpenSlotEnhanceLevels.Count)
			{
				empty = config.OpenSlotEnhanceLevels.get_Item(i).ToString();
			}
			else
			{
				Debug.LogErrorFormat("{0}的武器槽索引{1}超过了总的槽位数B{2}", p1._0024IJC(), i, config.OpenSlotEnhanceLevels.Count);
				empty = string.Empty;
			}
			m_slotUIs.get_Item(i).RefreshUI(null, p2: true, empty);
		}
	}

	private void SetTitleUI(bool p1)
	{
		if ((bool)m_titleGroup)
		{
			m_titleGroup.SetToUIStateExtra(p1 ? "FaBao" : "BingRen");
		}
	}
}
