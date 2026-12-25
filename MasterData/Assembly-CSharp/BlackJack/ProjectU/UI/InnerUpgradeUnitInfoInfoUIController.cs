using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUnitInfoInfoUIController : MonoBehaviour, IInnerUpgradeUnitInfoUIController
{
	private int m_charId;

	private ConfigDataInnerPowerUnitInfo m_innerInfo;

	public InnerUpgradeUnitInfoInnerUIController m_innerCtrl1;

	public InnerUpgradeUnitInfoInnerUIController m_innerCtrl2;

	public InnerUpgradeUnitMaterialUIController m_materialCtrl;

	public InnerUpgradeUnitResultUIController m_resultCtrl;

	public CanvasGroup m_canvasGroup;

	public CommonUIStateController m_stateCtrl;

	public OneKeyCompletionView m_oneKeyCompViewCtrl;

	public event Action<ItemInfo> EventOnNeedMaterialClick;

	public event Action<ConfigDataInnerPowerUnitInfo> EventOnConfirmBtnClick;

	private void Awake()
	{
		m_innerCtrl1 = transform.Find("MainRoot/DescGroup/WuNeiNameGroup/WuNeiName_1").gameObject.AddComponent<InnerUpgradeUnitInfoInnerUIController>();
		m_innerCtrl2 = transform.Find("MainRoot/DescGroup/WuNeiNameGroup/WuNeiName_2").gameObject.AddComponent<InnerUpgradeUnitInfoInnerUIController>();
		m_materialCtrl = transform.Find("MainRoot/RsualtGroupNew").gameObject.AddComponent<InnerUpgradeUnitMaterialUIController>();
		m_resultCtrl = transform.Find("MainRoot/DescGroup/ScrollRect").gameObject.AddComponent<InnerUpgradeUnitResultUIController>();
		m_canvasGroup = transform.Find("MainRoot").GetComponent<CanvasGroup>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_oneKeyCompViewCtrl = GameObjectUtility.AddControllerToGameObject<OneKeyCompletionView>(transform.Find("MainRoot/BuqiButton/ItemImage").gameObject);
		m_oneKeyCompViewCtrl.EventOneKeyCompletionDone += OnOnekeyCompButtonClick;
		m_materialCtrl.EventOnConfirmBtnClick += OnConfirmBtnClickCb;
		m_materialCtrl.EventOnNeedMaterialClick += OnNeedMaterialClickCb;
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0)
	{
		m_charId = p1;
		m_innerInfo = p2;
		m_oneKeyCompViewCtrl.Hide();
		if (p3)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		m_innerCtrl2.gameObject.SetActiveSafely(p2: false);
		m_innerCtrl1.UpdateView(p1, p2);
		m_materialCtrl.UpdateView(p1, p2, m_oneKeyCompViewCtrl);
		m_resultCtrl.UpdateView(p1, p2);
	}

	public void UpdateView(int p1, InnerPowerSkillInfo p2)
	{
		m_oneKeyCompViewCtrl.Hide();
		m_stateCtrl.SetToUIStateExtra("Show");
		m_innerCtrl2.gameObject.SetActiveSafely(p2: false);
		List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(p1, p2);
		if (innerDSkillInfos.Count > 0)
		{
			m_innerCtrl1.UpdateView(p1, innerDSkillInfos.get_Item(0).InnerInfo);
		}
		if (innerDSkillInfos.Count > 1)
		{
			m_innerCtrl2.UpdateView(p1, innerDSkillInfos.get_Item(1).InnerInfo);
		}
		m_materialCtrl.UpdateView(p1, p2);
		m_resultCtrl.UpdateView(p1, p2);
	}

	public void Close()
	{
		if (!m_stateCtrl.CheckCurrentUIState("Close") && !(m_canvasGroup.alpha < float.Epsilon))
		{
			m_stateCtrl.SetToUIStateExtra("Close");
		}
	}

	private void OnNeedMaterialClickCb(CharacterInnerMatUIController p1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(p1.ItemInfo);
		}
	}

	private void OnConfirmBtnClickCb(ConfigDataInnerPowerUnitInfo p1)
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(p1);
		}
	}

	private void OnOnekeyCompButtonClick(OneKeyCompletionView p1, int p2)
	{
		if (p2 == 0)
		{
			UpdateView(m_charId, m_innerInfo, p3: false);
		}
	}
}
