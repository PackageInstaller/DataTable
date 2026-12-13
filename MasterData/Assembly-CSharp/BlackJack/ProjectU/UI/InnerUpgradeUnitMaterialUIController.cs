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

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, OneKeyCompletionView _1)
	{
		m_charId = _1;
		InnerInfo = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || _1 == null || configDataInnerPowerInfo == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow)
		{
			return;
		}
		int _2 = 0;
		staticActor?._0024WLd(innerPowerBranch, out _2);
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(InnerInfo.DependencyUnitId);
		CharacterInnerUIUtil.GetInnerPowerType(_1, configDataInnerPowerUnitInfo);
		bool flag = CharacterInnerUIUtil.GetInnerPowerBranch(_1, configDataInnerPowerUnitInfo) != InnerPowerBranch.InnerPowerBranch_Unknow && CharacterInnerUIUtil.IsInnerUnitLock(_1, configDataInnerPowerUnitInfo);
		bool flag2 = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
		bool flag3 = staticActor != null && _1.NeedCharLevel > staticActor._0024bFC();
		bool flag4 = CharacterInnerUIUtil.IsInnerUnitLock(_1, CharacterInnerUIUtil.GetPrevUnit(_1, _1));
		CharacterInnerUIUtil.GetInnerLevel(_1, _1);
		_1.Hide();
		if (flag2)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		if (flag3 | flag4 | flag)
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
			m_teamLvl.SetToUIStateExtra(flag3 ? "Red" : "Normal");
			m_teamLvl.transform.Find("Text").GetComponent<Text>().text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNeedCharLevel), _1.NeedCharLevel);
			m_teamLvl.SetActiveSafely(_1.NeedCharLevel > 0);
			SetDependUnitInfo(m_innerLvl, _1, CharacterInnerUIUtil.GetPrevUnit(_1, _1));
			SetDependUnitInfo(m_dependLvl, _1, configDataInnerPowerUnitInfo);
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
			enumerable = staticActor._0024XLd(innerPowerBranch);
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
			orAddComponent.ShowView(_1, innerPointItemInfo, OnNeedMaterialClick);
		}
		int num3 = m_itemCost.transform.childCount - num;
		for (int i = 0; i < num3 && i < enumerable2.Count(); i++)
		{
			m_itemCost.transform.GetChild(i + num).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(_1, enumerable2.ElementAt(i), OnNeedMaterialClick);
		}
		if (InnerInfo != null && staticActor != null)
		{
			_ = InnerInfo.NeedCharLevel;
			staticActor._0024bFC();
		}
		bool flag5 = InnerInfo != null && projectUPlayerContext.GamePlayer._0024UmD(m_charId, innerPowerBranch, out _2);
		m_redMark.SetActiveSafely(((staticActor != null) & flag5) && staticActor._0024YLd() >= staticActor._0024yLd(innerPowerBranch));
		m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag5 ? "Normal" : "Grey");
		m_confirmButton.SetActiveSafely(InnerInfo != null);
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out _2))
		{
			int num4 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId4);
			_1.Refresh(new List<ItemInfo>(enumerable2), num4);
		}
	}

	public void UpdateView(int _1, InnerPowerSkillInfo _1)
	{
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(_1, _1, out var _2, out var _);
		if (!_2)
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
			m_teamLvl.SetActiveSafely(_1: false);
			List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(_1, _1);
			SetDependUnitInfo(m_innerLvl, _1, (innerDSkillInfos.Count > 0) ? innerDSkillInfos.get_Item(0).InnerInfo : null);
			SetDependUnitInfo(m_dependLvl, _1, (innerDSkillInfos.Count > 1) ? innerDSkillInfos.get_Item(1).InnerInfo : null);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Done");
		}
	}

	public void UpdateViewByOneKey(int _1, ConfigDataInnerPowerUnitInfo _1, List<ItemInfo> _1, int _1, OneKeyCompletionView _1)
	{
		m_charId = _1;
		InnerInfo = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1);
		int _2 = 0;
		bool flag = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
		_1.Hide();
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Normal");
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemCost, Enumerable.Count(_1));
		m_innerPointItem.SetActiveSafely(_1 > 0);
		if (_1 > 0)
		{
			CharacterInnerMatUIController orAddComponent = m_innerPointItem.GetOrAddComponent<CharacterInnerMatUIController>();
			ItemInfo innerPointItemInfo = CharacterInnerUIUtil.GetInnerPointItemInfo();
			innerPointItemInfo.Count = _1;
			orAddComponent.ShowView(_1, innerPointItemInfo, OnNeedMaterialClick);
		}
		int childCount = m_itemCost.transform.childCount;
		for (int i = 0; i < childCount && i < Enumerable.Count(_1); i++)
		{
			m_itemCost.transform.GetChild(i).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(_1, _1.ElementAt(i), OnNeedMaterialClick);
		}
		if (InnerInfo != null && staticActor != null)
		{
			_ = InnerInfo.NeedCharLevel;
			staticActor._0024bFC();
		}
		bool flag2 = InnerInfo != null && projectUPlayerContext.GamePlayer._0024vmD(_1, _1.ID, innerPowerBranch, out _2);
		m_redMark.SetActiveSafely(((staticActor != null) & flag2) && staticActor._0024YLd() >= _1);
		m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		m_confirmButton.SetActiveSafely(InnerInfo != null);
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out _2))
		{
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId4);
			_1.Refresh(_1, num);
		}
	}

	private void SetDependUnitInfo(CommonUIStateController _1, int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(_1, _1);
		string text = ((innerPowerType != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(innerPowerType - 1)] : string.Empty);
		int innerLevel = CharacterInnerUIUtil.GetInnerLevel(_1, _1);
		_1.SetToUIStateExtra(CharacterInnerUIUtil.IsInnerUnitLock(_1, _1) ? "Red" : "Normal");
		_1.transform.Find("Text").GetComponent<Text>().text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNeedInnerLevel), text + "-", UIUtility.GetComplexChineseNumber(innerLevel));
		_1.SetActiveSafely(_1 != null);
	}

	private void OnNeedMaterialClick(CharacterInnerMatUIController _1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(_1);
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
