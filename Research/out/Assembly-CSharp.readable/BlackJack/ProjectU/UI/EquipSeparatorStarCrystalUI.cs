using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorStarCrystalUI : UIControllerBase
{
	public StaticActor m_staticActor;

	public PeakArenaHeroDetailsStarCrystalUIController[] m_starCrystalCtrlArr;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponStateCtrl;

	[AutoBind("./IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponSlotStateCtrl;

	[AutoBind("./IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_godWeaponBtn;

	[AutoBind("./IconGroup/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_godWeaponIcon;

	[AutoBind("./IconGroup/SlotBig/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_godWeaponGrayIcon;

	[AutoBind("./IconGroup/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponLevelTxt;

	[AutoBind("./IconGroup/IconDummy1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal1;

	[AutoBind("./IconGroup/IconDummy2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal2;

	[AutoBind("./IconGroup/IconDummy3/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal3;

	[AutoBind("./IconGroup/IconDummy4/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal4;

	[AutoBind("./IconGroup/IconDummy5/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal5;

	[AutoBind("./IconGroup/IconDummy6/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal6;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starCrystalCtrlArr = new PeakArenaHeroDetailsStarCrystalUIController[6];
		m_starCrystalCtrlArr[0] = InitStarCrystalCtrl(m_starCrystal1);
		m_starCrystalCtrlArr[1] = InitStarCrystalCtrl(m_starCrystal4);
		m_starCrystalCtrlArr[2] = InitStarCrystalCtrl(m_starCrystal2);
		m_starCrystalCtrlArr[3] = InitStarCrystalCtrl(m_starCrystal5);
		m_starCrystalCtrlArr[4] = InitStarCrystalCtrl(m_starCrystal3);
		m_starCrystalCtrlArr[5] = InitStarCrystalCtrl(m_starCrystal6);
		SetButtonClickListener("m_godWeaponBtn", OnGodWeaponBtnClick);
	}

	public void RefreshUI(StaticActor p1)
	{
		try
		{
			m_staticActor = p1;
			CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = p1._0024uOB();
			bool flag = charDivineWeaponSimpleInfo == null || charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Count <= 0;
			m_godWeaponStateCtrl.SetToUIStateExtra(flag ? "None" : "Normal", p2: true, p3: false);
			if (flag)
			{
				return;
			}
			bool flag2 = charDivineWeaponSimpleInfo.SkillUnitLevel > 0;
			m_godWeaponSlotStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Gray", p2: true, p3: false);
			m_godWeaponLevelTxt.transform.parent.SetActiveSafely(flag2);
			m_godWeaponLevelTxt.text = charDivineWeaponSimpleInfo.SkillUnitLevel.ToString();
			Sprite sprite = null;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(charDivineWeaponSimpleInfo.SkillUnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				int num = Mathf.Max(0, charDivineWeaponSimpleInfo.SkillUnitLevel - 1);
				if (num < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
				{
					sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num).OutIcon);
				}
			}
			m_godWeaponIcon.sprite = sprite;
			m_godWeaponGrayIcon.sprite = sprite;
			CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = p1._0024UOB();
			int num2 = 0;
			foreach (KeyValuePair<int, int> item in charInstanceStarCrystalInfo.StarCrystalSlot)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item.Key);
				if (configDataDivineWeaponEnhanceUnitInfo2 != null && configDataDivineWeaponEnhanceUnitInfo2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					if (num2 >= m_starCrystalCtrlArr.Length)
					{
						break;
					}
					m_starCrystalCtrlArr[num2++].RefreshView(m_staticActor._0024IJC(), item.Key, item.Value, charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Contains(item.Key));
				}
			}
			for (int i = num2; i < m_starCrystalCtrlArr.Length; i++)
			{
				m_starCrystalCtrlArr[i].SetActiveSafely(p2: false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private PeakArenaHeroDetailsStarCrystalUIController InitStarCrystalCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsStarCrystalUIController peakArenaHeroDetailsStarCrystalUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsStarCrystalUIController>(p1);
		peakArenaHeroDetailsStarCrystalUIController.EventOnIconClick = OnEventStarCrystalClick;
		return peakArenaHeroDetailsStarCrystalUIController;
	}

	private void OnEventStarCrystalClick(PeakArenaHeroDetailsStarCrystalUIController p1)
	{
		if (p1.UnitId > 0 && p1.StarCrystalId > 0)
		{
			StarCrystalTipUITask.StartUITask(null, p1.CharId, p1.UnitId, p1.StarCrystalId, ArtifactShowType.Other);
		}
	}

	private void OnGodWeaponBtnClick(UIControllerBase p1)
	{
		if (m_staticActor == null)
		{
			return;
		}
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = m_staticActor._0024uOB();
		if (charDivineWeaponSimpleInfo != null && charDivineWeaponSimpleInfo.SkillUnitId > 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(charDivineWeaponSimpleInfo.SkillUnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				ArtifactSkillUITask.StartShowOtherUITask(null, m_staticActor, configDataDivineWeaponEnhanceUnitInfo);
			}
		}
	}
}
