using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelAttribute : UIModule
{
	protected const string TXT_ACTOR_RANK = "txt_actorRank";

	protected const string BTN_RANK_TIP = "btn_RankTip";

	protected const string LIST_ACTOR_ATTRIBUTES = "list_actorAttributes";

	protected const string LIST_ACTOR_STATUS = "list_actorStatus";

	protected const string GO_TALENT_EMPTY = "go_talent_empty";

	protected const string BTN_TALENT_LIST = "btn_talentList";

	protected const string MODULE_SCENARIO_MOOD_UP = "moduleScenarioMoodUp";

	protected LTextMeshProUGUIBinderWrap<string> m_txtActorRank;

	protected LButtonBinderWrap<UnityAction> m_btnRankTip;

	protected LListBinderModuleWrap<CellRaisingActorAttributeTravel> m_listActorAttributes;

	protected LListBinderModuleWrap<CellRaisingActorTalent> m_listActorStatus;

	protected GameObjectBinderWrapBool m_goTalentEmpty;

	protected LButtonBinderWrap<UnityAction> m_btnTalentList;

	protected UIBindingBinderWrap<ModuleScenarioMoodUp> m_moduleScenarioMoodUp;

	protected int _rank;

	private readonly List<int> buffTravel = new List<int>();

	private readonly HashSet<int> m_PreviousBuffIds = new HashSet<int>();

	protected int lastStamina;

	protected virtual void BindAttributesList()
	{
		m_listActorAttributes = new LListBinderModuleWrap<CellRaisingActorAttributeTravel>("list_actorAttributes", bind, this);
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtActorRank = new LTextMeshProUGUIBinderWrap<string>("txt_actorRank", bind);
		m_btnRankTip = new LButtonBinderWrap<UnityAction>("btn_RankTip", bind);
		m_listActorStatus = new LListBinderModuleWrap<CellRaisingActorTalent>("list_actorStatus", bind, this);
		m_goTalentEmpty = new GameObjectBinderWrapBool("go_talent_empty", bind);
		m_btnTalentList = new LButtonBinderWrap<UnityAction>("btn_talentList", bind);
		m_moduleScenarioMoodUp = new UIBindingBinderWrap<ModuleScenarioMoodUp>("moduleScenarioMoodUp", bind, this);
		BindAttributesList();
	}

	protected virtual void DisposeAttributeList()
	{
		m_listActorAttributes.Dispose();
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listActorStatus.Dispose();
		m_moduleScenarioMoodUp.Dispose();
		DisposeAttributeList();
	}

	protected virtual void InitAttributeList()
	{
		m_listActorAttributes.SetOnAddAction(ListHandle_Attribute);
	}

	public override void Created()
	{
		InitAttributeList();
		m_listActorStatus.SetOnAddAction(ListHandle_Status);
		m_btnRankTip.Add = OnRankClick;
		m_btnTalentList.Add = OnTalentClick;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
	}

	protected virtual void SetAttributesCount(int count)
	{
		if (count > 0)
		{
			m_listActorAttributes.Count = count;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		Refresh();
		SetAttributesCount(AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length);
	}

	private void OnRankClick()
	{
		Emit(EModuleScenarioEvent.OnTravelAttributeRankClick);
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.bHideArrow = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.trans = bind.Get<LButton>("btn_RankTip").gameObject.transform;
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/cellRaisingTipText.prefab";
		uITipBubbleParams.moduleType = typeof(CellRaisingTipText);
		uITipBubbleParams.pointTo = 1;
		uITipBubbleParams.posOffset = new Vector3(0f, -15f, 0f);
		uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
		CellRaisingTipTextParams cellRaisingTipTextParams = ClassManager.Get<CellRaisingTipTextParams>();
		int subRank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
		int subAttrValue = AzurWorld.scenarioManager.RuntimeData.GetSubAttrValue();
		int subAttrValueWithTargetRank = AzurWorld.scenarioManager.RuntimeData.GetSubAttrValueWithTargetRank(subRank + 1);
		string value = TDWordsTable.GetValue("ui_cul_101010_rank_tips");
		string arg = $"<color=#e7782d>RANK{subRank + 1}</color>";
		string arg2 = $"<color=#e7782d>{subAttrValueWithTargetRank + 1}</color>";
		string arg3 = $"<color=#479939>{subAttrValue}</color>";
		cellRaisingTipTextParams.txtDesc = string.Format(value, arg3, arg, arg2);
		uITipBubbleParams.moduleOptions = cellRaisingTipTextParams;
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}

	private void OnTalentClick()
	{
		if (!m_goTalentEmpty.Value)
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.bHideArrow = false;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.trans = bind.Get<LButton>("btn_talentList").gameObject.transform;
			uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipTalent.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleRaisingTipTalent);
			uITipBubbleParams.pointTo = 2;
			uITipBubbleParams.posOffset = new Vector3(207f, 0f, 0f);
			uITipBubbleParams.borderDistance = new Vector2(0f, 30f);
			ModuleRaisingTipTalentParams moduleRaisingTipTalentParams = ClassManager.Get<ModuleRaisingTipTalentParams>();
			moduleRaisingTipTalentParams.showType = "dice";
			uITipBubbleParams.moduleOptions = moduleRaisingTipTalentParams;
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		Refresh();
	}

	protected virtual void Refresh()
	{
		_rank = AzurWorld.scenarioManager.RuntimeData.GetSubRank();
		m_PreviousBuffIds.Clear();
		foreach (int item in buffTravel)
		{
			m_PreviousBuffIds.Add(item);
		}
		buffTravel.Clear();
		foreach (int statusBuff in AzurWorld.scenarioManager.RuntimeData.statusBuffList)
		{
			TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusBuff);
			if (data != null && (data.showtype == "all" || data.showtype == "dice"))
			{
				buffTravel.Add(statusBuff);
			}
		}
		m_listActorStatus.Count = buffTravel.Count;
		m_goTalentEmpty.Value = buffTravel.Count == 0;
		RefreshView_Rank();
	}

	protected void ListHandle_Attribute(GameObject go, int index, bool isReload, CellRaisingActorAttributeTravel cell)
	{
		int[] attributeKeys = AzurWorld.scenarioManager.RuntimeData.attributeKeys;
		int attribute = attributeKeys[Mathf.Clamp(index, 0, attributeKeys.Length - 1)];
		cell.SetAttribute(attribute);
	}

	private void ListHandle_Status(GameObject go, int index, bool isReload, CellRaisingActorTalent cell)
	{
		if (index < buffTravel.Count)
		{
			int num = buffTravel.get_Item(index);
			cell.Init(num, index);
			if (!m_PreviousBuffIds.Contains(num))
			{
				Animation component = go.GetComponent<Animation>();
				if (component != null && component.clip != null)
				{
					component.Play();
				}
			}
		}
		else
		{
			cell.Init(-1, index);
		}
	}

	protected virtual void RefreshView_Rank()
	{
		m_txtActorRank.Value = TDWordsTable.Get("ui_cul_101010_rank") + " <size=38><voffset=-0.06em>" + _rank + "</size>";
	}
}
