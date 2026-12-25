using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUnitMaterialUIController : MonoBehaviour
{
	private int m_charId;

	public CommonUIStateController m_stateCtrl;

	public GameObject m_itemCost;

	public ButtonEx m_confirmButton;

	public GameObject m_innerPointItem;

	public Text m_lockText;

	public CommonUIStateController m_teamLvl;

	public CommonUIStateController m_innerLvl;

	public CommonUIStateController m_dependLvl;

	public GameObject m_redMark;

	public ConfigDataInnerPowerUnitInfo InnerInfo { get; private set; }

	public event Action<CharacterInnerMatUIController> EventOnNeedMaterialClick;

	public event Action<ConfigDataInnerPowerUnitInfo> EventOnConfirmBtnClick;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_itemCost = transform.Find("ItemCost").gameObject;
		m_confirmButton = transform.Find("ButtonGroup/ConfirmButton").GetComponent<ButtonEx>();
		m_lockText = transform.Find("ButtonGroup/Text").GetComponent<Text>();
		m_redMark = transform.Find("ButtonGroup/ConfirmButton/RedMark").gameObject;
		m_innerPointItem = transform.Find("ButtonGroup/InnerPointItem").gameObject;
		m_teamLvl = transform.Find("LvGroup/LvNum").GetComponent<CommonUIStateController>();
		m_innerLvl = transform.Find("LvGroup/LvNum1").GetComponent<CommonUIStateController>();
		m_dependLvl = transform.Find("LvGroup/LvNum2").GetComponent<CommonUIStateController>();
		m_confirmButton.onClick.AddListener(OnConfirmBtnClick);
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, OneKeyCompletionView p3)
	{
		m_charId = p1;
		InnerInfo = p2;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p1, p2);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || p2 == null || configDataInnerPowerInfo == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow)
		{
			return;
		}
		int p4 = 0;
		staticActor?._0024YMd(innerPowerBranch, out p4);
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(InnerInfo.DependencyUnitId);
		CharacterInnerUIUtil.GetInnerPowerType(p1, configDataInnerPowerUnitInfo);
		bool flag = CharacterInnerUIUtil.GetInnerPowerBranch(p1, configDataInnerPowerUnitInfo) != InnerPowerBranch.InnerPowerBranch_Unknow && CharacterInnerUIUtil.IsInnerUnitLock(p1, configDataInnerPowerUnitInfo);
		bool flag2 = CharacterInnerUIUtil.GetCurInnerLevel(p1, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
		bool flag3 = staticActor != null && p2.NeedCharLevel > staticActor._0024WgC();
		bool flag4 = CharacterInnerUIUtil.IsInnerUnitLock(p1, CharacterInnerUIUtil.GetPrevUnit(p1, p2));
		CharacterInnerUIUtil.GetInnerLevel(p1, p2);
		p3.Hide();
		if (flag2)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		if (flag3 | flag4 | flag)
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
			m_teamLvl.SetToUIStateExtra(flag3 ? "Red" : "Normal");
			m_teamLvl.transform.Find("Text").GetComponent<Text>().text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedCharLevel), p2.NeedCharLevel);
			m_teamLvl.SetActiveSafely(p2.NeedCharLevel > 0);
			SetDependUnitInfo(m_innerLvl, p1, CharacterInnerUIUtil.GetPrevUnit(p1, p2));
			SetDependUnitInfo(m_dependLvl, p1, configDataInnerPowerUnitInfo);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Normal");
		IEnumerable<ItemInfo> enumerable;
		if (staticActor == null)
		{
			IEnumerable<ItemInfo> emptyItemInfos = EnumerableEmptyRefs.EmptyItemInfos;
			enumerable = emptyItemInfos;
		}
		else
		{
			enumerable = staticActor._0024ZMd(innerPowerBranch);
		}
		IEnumerable<ItemInfo> enumerable2 = enumerable;
		int num = 0;
		int num2 = ((InnerInfo != null && InnerInfo.CostPointCount > 0) ? 1 : 0);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemCost, enumerable2.Count() + num);
		m_innerPointItem.SetActiveSafely(num2 > 0);
		if (num2 > 0)
		{
			CharacterInnerMatUIController orAddComponent = m_innerPointItem.GetOrAddComponent<CharacterInnerMatUIController>();
			ItemInfo innerPointItemInfo = CharacterInnerUIUtil.GetInnerPointItemInfo();
			innerPointItemInfo.Count = InnerInfo.CostPointCount;
			orAddComponent.ShowView(p1, innerPointItemInfo, OnNeedMaterialClick);
		}
		int num3 = m_itemCost.transform.childCount - num;
		for (int i = 0; i < num3 && i < enumerable2.Count(); i++)
		{
			m_itemCost.transform.GetChild(i + num).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(p1, enumerable2.ElementAt(i), OnNeedMaterialClick);
		}
		if (InnerInfo != null && staticActor != null)
		{
			_ = InnerInfo.NeedCharLevel;
			staticActor._0024WgC();
		}
		bool flag5 = InnerInfo != null && projectUPlayerContext.GamePlayer._0024WnD(m_charId, innerPowerBranch, out p4);
		m_redMark.SetActiveSafely(((staticActor != null) & flag5) && staticActor._0024And() >= staticActor._0024and(innerPowerBranch));
		m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag5 ? "Normal" : "Grey");
		m_confirmButton.SetActiveSafely(InnerInfo != null);
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out p4))
		{
			int p5 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId4);
			p3.Refresh(new List<ItemInfo>(enumerable2), p5);
		}
	}

	public void UpdateView(int p1, InnerPowerSkillInfo p2)
	{
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(p1, p2, out var p3, out var _);
		if (!p3)
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
			m_teamLvl.SetActiveSafely(p2: false);
			List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(p1, p2);
			SetDependUnitInfo(m_innerLvl, p1, (innerDSkillInfos.Count > 0) ? innerDSkillInfos.get_Item(0).InnerInfo : null);
			SetDependUnitInfo(m_dependLvl, p1, (innerDSkillInfos.Count > 1) ? innerDSkillInfos.get_Item(1).InnerInfo : null);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Done");
		}
	}

	public void UpdateViewByOneKey(int p1, ConfigDataInnerPowerUnitInfo p2, List<ItemInfo> p3, int p4, OneKeyCompletionView p5)
	{
		m_charId = p1;
		InnerInfo = p2;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p1, p2);
		int p6 = 0;
		bool flag = CharacterInnerUIUtil.GetCurInnerLevel(p1, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
		p5.Hide();
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Normal");
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemCost, Enumerable.Count(p3));
		m_innerPointItem.SetActiveSafely(p4 > 0);
		if (p4 > 0)
		{
			CharacterInnerMatUIController orAddComponent = m_innerPointItem.GetOrAddComponent<CharacterInnerMatUIController>();
			ItemInfo innerPointItemInfo = CharacterInnerUIUtil.GetInnerPointItemInfo();
			innerPointItemInfo.Count = p4;
			orAddComponent.ShowView(p1, innerPointItemInfo, OnNeedMaterialClick);
		}
		int childCount = m_itemCost.transform.childCount;
		for (int i = 0; i < childCount && i < Enumerable.Count(p3); i++)
		{
			m_itemCost.transform.GetChild(i).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(p1, p3.ElementAt(i), OnNeedMaterialClick);
		}
		if (InnerInfo != null && staticActor != null)
		{
			_ = InnerInfo.NeedCharLevel;
			staticActor._0024WgC();
		}
		bool flag2 = InnerInfo != null && projectUPlayerContext.GamePlayer._0024xnD(p1, p2.ID, innerPowerBranch, out p6);
		m_redMark.SetActiveSafely(((staticActor != null) & flag2) && staticActor._0024And() >= p4);
		m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		m_confirmButton.SetActiveSafely(InnerInfo != null);
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out p6))
		{
			int p7 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId4);
			p5.Refresh(p3, p7);
		}
	}

	private void SetDependUnitInfo(CommonUIStateController p1, int p2, ConfigDataInnerPowerUnitInfo p3)
	{
		InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(p2, p3);
		string text = ((innerPowerType != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(innerPowerType - 1)] : string.Empty);
		int innerLevel = CharacterInnerUIUtil.GetInnerLevel(p2, p3);
		p1.SetToUIStateExtra(CharacterInnerUIUtil.IsInnerUnitLock(p2, p3) ? "Red" : "Normal");
		p1.transform.Find("Text").GetComponent<Text>().text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedInnerLevel), text + "-", UIUtility.GetComplexChineseNumber(innerLevel));
		p1.SetActiveSafely(p3 != null);
	}

	private void OnNeedMaterialClick(CharacterInnerMatUIController p1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(p1);
		}
	}

	private void OnConfirmBtnClick()
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(InnerInfo);
		}
	}
}
