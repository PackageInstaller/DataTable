using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorAccessoriesUI : UIControllerBase
{
	public StaticActor m_staticActor;

	public PeakArenaHeroDetailsEquipmentUIController[] m_equipmentCtrlArr;

	[AutoBind("./Enchantment", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantment;

	[AutoBind("./Enchantment/IconGroup/EquipItem1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipItem1;

	[AutoBind("./Enchantment/IconGroup/EquipItem2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipItem2;

	[AutoBind("./Enchantment/IconGroup/EquipItem3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipItem3;

	[AutoBind("./Enchantment/IconGroup/EquipItem4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipItem4;

	[AutoBind("./Enchantment/ChangeButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_changeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_equipmentCtrlArr = new PeakArenaHeroDetailsEquipmentUIController[4];
		m_equipmentCtrlArr[0] = InitEquipmentCtrl(m_equipItem1.gameObject);
		m_equipmentCtrlArr[1] = InitEquipmentCtrl(m_equipItem2.gameObject);
		m_equipmentCtrlArr[2] = InitEquipmentCtrl(m_equipItem3.gameObject);
		m_equipmentCtrlArr[3] = InitEquipmentCtrl(m_equipItem4.gameObject);
	}

	public void RefreshUI(StaticActor p1)
	{
		m_staticActor = p1;
		try
		{
			if (p1 == null)
			{
				return;
			}
			IEnumerable<CharacterEquipInfo> enumerable = p1._0024gMd();
			if (enumerable == null)
			{
				Debug.LogError("PeakArenaHeroDetailsUIController, equiptInfos is null ! ");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (CharacterEquipInfo item in enumerable)
			{
				if (num < m_equipmentCtrlArr.Length)
				{
					m_equipmentCtrlArr[num++].ShowOrnament(item, p1);
					if (item != null && item.ScrollId > 0 && ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.ScrollId) != null)
					{
						num2++;
					}
					continue;
				}
				break;
			}
			for (int i = num; i < m_equipmentCtrlArr.Length; i++)
			{
				m_equipmentCtrlArr[i].ShowOrnament(null, p1);
			}
			m_enchantment.SetToUIStateExtra((num2 > 0) ? "Normal" : "None", p2: true, p3: false);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private PeakArenaHeroDetailsEquipmentUIController InitEquipmentCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsEquipmentUIController peakArenaHeroDetailsEquipmentUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsEquipmentUIController>(p1);
		peakArenaHeroDetailsEquipmentUIController.EventOnItemClick = OnEventEquipClick;
		return peakArenaHeroDetailsEquipmentUIController;
	}

	private void OnEventEquipClick(PeakArenaHeroDetailsEquipmentUIController p1)
	{
		CharacterEquipInfo equipInfo = p1.equipInfo;
		if (equipInfo != null && ((equipInfo.ScrollId > 0) ? ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(equipInfo.ScrollId) : null) != null)
		{
			EnchantmentTipUITask.StartUITask(equipInfo, EnchantmentTipMode.TipMode, p1.gameObject);
		}
	}
}
