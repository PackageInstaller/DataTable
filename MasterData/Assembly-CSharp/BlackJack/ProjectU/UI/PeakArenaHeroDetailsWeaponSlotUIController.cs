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

public class PeakArenaHeroDetailsWeaponSlotUIController : UIControllerBase
{
	public Action<PeakArenaHeroDetailsWeaponSlotUIController> EventOnSoulStoneClick;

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

	public void RefreshView(int _1, StaticActor _1)
	{
		m_slotIndex = _1;
		m_soulItemInfo = null;
		if (_1 == null)
		{
			return;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024Did();
		if (_1 < array.Length)
		{
			WeaponSlotStatus key = array[_1].Key;
			SoulItemInfo value = array[_1].Value;
			if (key == WeaponSlotStatus.Inlayed && value != null)
			{
				m_rootStateCtrl.SetToUIStateExtra("Skill", true, false);
				SetSoulStone(value, _1);
				m_soulItemInfo = value;
				return;
			}
			if (key == WeaponSlotStatus.Unlocked)
			{
				m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
				return;
			}
			m_rootStateCtrl.SetToUIStateExtra("Lock", true, false);
			ConfigDataCharacterWeaponInfo config = _1._0024fid().Config;
			if (_1 < config.OpenSlotEnhanceLevels.Count)
			{
				int num = config.OpenSlotEnhanceLevels.get_Item(_1);
				m_slotLockLevelTxt.text = num.ToString();
				return;
			}
			Debug.LogErrorFormat("{0}的武器槽索引{1}超过了总的槽位数B{2}", _1._0024QeC(), _1, config.OpenSlotEnhanceLevels.Count);
			m_slotLockLevelTxt.text = string.Empty;
		}
		else
		{
			Debug.LogErrorFormat("{0}的武器槽索引{1}超过了总的槽位数A{2}", _1._0024QeC(), _1, array.Length);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
	}

	private void SetSoulStone(SoulItemInfo _1, StaticActor _1)
	{
		if (_1 != null)
		{
			if (m_soulStoneCtrl == null)
			{
				m_soulStoneCtrl = CommonItemIconUIController.CreateItemIcon(m_soulStoneIconDummy.transform, null, false, true);
			}
			if (m_soulStoneCtrl != null)
			{
				m_soulStoneCtrl.SetItemInfo(_1.m_type, _1.m_itemId, string.Empty, _1: false);
				m_soulStoneCtrl.SetSoulLevelGroup(_1: true);
				m_soulStoneCtrl.m_soulLevelText.text = _1.Level.ToString();
				m_soulStoneCtrl.RegisterItemClickEvent(OnSoulStoneClick);
			}
		}
	}

	private void OnSoulStoneClick(UIControllerBase _1)
	{
		if (EventOnSoulStoneClick != null)
		{
			EventOnSoulStoneClick(this);
		}
	}
}
