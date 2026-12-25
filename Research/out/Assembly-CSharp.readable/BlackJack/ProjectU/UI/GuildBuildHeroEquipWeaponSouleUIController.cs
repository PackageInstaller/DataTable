using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroEquipWeaponSouleUIController : UIControllerBase
{
	public Action<GuildBuildHeroEquipWeaponSouleUIController> EventOnSoulStoneClick;

	private CommonItemIconUIController m_soulStoneCtrl;

	private int m_slotIndex;

	private SoulItemInfo m_soulItemInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./Lock/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_slotLockLevelTxt;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulStoneIconDummy;

	public int slotIndex => m_slotIndex;

	public SoulItemInfo soulItemInfo => m_soulItemInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int p1, StaticActor p2)
	{
		m_slotIndex = p1;
		m_soulItemInfo = null;
		if (p2 == null)
		{
			return;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p2._0024iNd();
		if (p1 < array.Length)
		{
			WeaponSlotStatus key = array[p1].Key;
			SoulItemInfo value = array[p1].Value;
			if (key == WeaponSlotStatus.Inlayed && value != null)
			{
				m_rootStateCtrl.SetToUIStateExtra("Skill", p2: true, p3: false);
				SetSoulStone(value, p2);
				m_soulItemInfo = value;
				return;
			}
			if (key == WeaponSlotStatus.Unlocked)
			{
				m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
				return;
			}
			m_rootStateCtrl.SetToUIStateExtra("Lock", p2: true, p3: false);
			ConfigDataCharacterWeaponInfo config = p2._0024JNd().Config;
			if (p1 < config.OpenSlotEnhanceLevels.Count)
			{
				int num = config.OpenSlotEnhanceLevels.get_Item(p1);
				m_slotLockLevelTxt.text = num.ToString();
				return;
			}
			Debug.LogErrorFormat("{0}的武器槽索引{1}超过了总的槽位数B{2}", p2._0024IJC(), p1, config.OpenSlotEnhanceLevels.Count);
			m_slotLockLevelTxt.text = string.Empty;
		}
		else
		{
			Debug.LogErrorFormat("{0}的武器槽索引{1}超过了总的槽位数A{2}", p2._0024IJC(), p1, array.Length);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
	}

	private void SetSoulStone(SoulItemInfo p1, StaticActor p2)
	{
		if (p1 != null)
		{
			if (m_soulStoneCtrl == null)
			{
				m_soulStoneCtrl = CommonItemIconUIController.CreateItemIcon(m_soulStoneIconDummy.transform, null, p3: false, p4: true);
			}
			if (m_soulStoneCtrl != null)
			{
				m_soulStoneCtrl.SetItemInfo(p1.m_type, p1.m_itemId, string.Empty, p4: false);
				m_soulStoneCtrl.SetSoulLevelGroup(p1: true);
				m_soulStoneCtrl.m_soulLevelText.text = p1.Level.ToString();
				m_soulStoneCtrl.RegisterItemClickEvent(OnSoulStoneClick);
			}
		}
	}

	private void OnSoulStoneClick(UIControllerBase p1)
	{
		if (EventOnSoulStoneClick != null)
		{
			EventOnSoulStoneClick(this);
		}
	}
}
