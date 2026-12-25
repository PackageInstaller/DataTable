using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceUIController : UIControllerBase
{
	private int m_charId;

	private InnerUpgradeForceSlotParentUIController m_slotParentCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/LeftOutPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftoutState;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/InfoPanel/PromoteTimeGroup/DetailGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./Root/InfoPanel/InnerPowerGroup/ConsumeGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forcePointParent;

	[AutoBind("./Root/InfoPanel/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyParent;

	[AutoBind("./Root/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forceSlotParent;

	[AutoBind("./Root/Prefab/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forceSlotPrefab;

	[AutoBind("./Root/Prefab/AvailableEffect", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_availableEffectPrefab;

	[AutoBind("./Root/Prefab/CompleteEffect", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_completeEffectPrefab;

	[AutoBind("./Root/Prefab/ResultEffect", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_resultEffectPrefab;

	[AutoBind("./Root/Prefab/FailEffect", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_failEffectPrefab;

	[AutoBind("./Root/InfoPanel/PromoteTimeGroup/TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_countState;

	[AutoBind("./Root/InfoPanel/InnerPowerGroup/TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_forceState;

	public event Action<int> EventLightUnitBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_propertyParent.childCount; i++)
		{
			m_propertyParent.GetChild(i).gameObject.AddComponent<InnerUpgradeForcePropertyItemUIController>();
		}
		m_slotParentCtrl = m_forceSlotParent.gameObject.AddComponent<InnerUpgradeForceSlotParentUIController>();
		m_slotParentCtrl.SetSlotPrefab(m_forceSlotPrefab, m_availableEffectPrefab, m_completeEffectPrefab, m_resultEffectPrefab, m_failEffectPrefab);
		m_forceSlotPrefab.parent.SetActiveSafely(p2: false);
		m_slotParentCtrl.EventLightUnitBtnClick += OnLightUnitBtnClickCb;
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateLeftOutProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_leftoutState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Close()
	{
		m_slotParentCtrl.Close();
	}

	public void UpdateView(int p1, bool p2)
	{
		m_charId = p1;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor?._0024dnd();
		CharacterInnerForceInfo characterInnerForceInfo = staticActor?._0024Cnd();
		if (characterInnerForceInfo != null && innerForceRefinedInfo != null)
		{
			UpdateProperties(p1, characterInnerForceInfo, innerForceRefinedInfo);
			m_slotParentCtrl.UpdateView(p1, innerForceRefinedInfo, p2);
		}
	}

	public void UpdateProperties(int p1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor?._0024dnd();
		CharacterInnerForceInfo characterInnerForceInfo = staticActor?._0024Cnd();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ((configDataInnerForceCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId) : null);
		if (characterInnerForceInfo == null || innerForceRefinedInfo == null || configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		InnerForceRefinedUnitInfo innerForceUnitInfoBySlotId = CharacterInnerUIUtil.GetInnerForceUnitInfoBySlotId(m_charId, p1);
		if (innerForceUnitInfoBySlotId != null)
		{
			m_countState.SetToUIStateExtra("Show");
		}
		if (innerForceUnitInfoBySlotId != null && innerForceUnitInfoBySlotId.IsLight)
		{
			if (innerForceUnitInfoBySlotId.Config.InnerForcePoint > 0)
			{
				m_forceState.SetToUIStateExtra("Show");
				m_forceState.transform.Find("ChangeText").GetComponent<Text>().text = "+" + innerForceUnitInfoBySlotId.Config.InnerForcePoint;
			}
			foreach (CommonPropertyInfo prop in innerForceUnitInfoBySlotId.Config.Properties)
			{
				int num = configDataInnerForceRefinedTemplateInfo.TotalProperties.FindIndex((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == prop.Id);
				if (num >= 0 && m_propertyParent.childCount > num)
				{
					m_propertyParent.GetChild(num).Find("TextState").GetComponent<CommonUIStateController>()
						.SetToUIStateExtra("Show");
					m_propertyParent.GetChild(num).Find("TextState/ChangeText").GetComponent<Text>()
						.text = "+" + prop.Value;
				}
			}
		}
		UpdateProperties(m_charId, characterInnerForceInfo, innerForceRefinedInfo);
	}

	public void UpdateSlots()
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor?._0024dnd();
		CharacterInnerForceInfo characterInnerForceInfo = staticActor?._0024Cnd();
		if (characterInnerForceInfo != null && innerForceRefinedInfo != null)
		{
			m_slotParentCtrl.UpdateView(m_charId, innerForceRefinedInfo, p3: false);
		}
	}

	public void ShowActiveState(int p1, Action p2 = null)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		m_slotParentCtrl.GetSkillActiveEffects(list, p1);
		if (list.Count > 0)
		{
			PlayActiveEffect(p1, list, UIProcess.ProcessExecMode.Parallel, () =>
			{
				if (p2 != null)
				{
					p2();
				}
			});
		}
		else if (p2 != null)
		{
			p2();
		}
	}

	private void PlayActiveEffect(int p1, List<UIPlayingEffectInfo> p2, UIProcess.ProcessExecMode p3, Action p4 = null)
	{
		List<InnerForceRefinedUnitInfo> list = (InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024dnd())?.UnitInfos;
		bool isSucess = false;
		if (list != null)
		{
			foreach (InnerForceRefinedUnitInfo item in list)
			{
				if (item.SlotId == p1 && item.IsLight)
				{
					isSucess = true;
					break;
				}
			}
		}
		if (isSucess)
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_sfx_01upgraded");
		}
		UIProcessFactory.CreateCommonUIStateEffectProcess(p3, p2.ToArray()).Start((UIProcess uIProcess, bool flag) =>
		{
			if (isSucess)
			{
				AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.Sound, "Play_ui_system01_yingling_wunei_sfx_01upgraded");
			}
			if (p4 != null)
			{
				p4();
			}
		});
	}

	private void UpdateProperties(int p1, CharacterInnerForceInfo p2, InnerForceRefinedInfo p3)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ((configDataInnerForceCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId) : null);
		if (configDataInnerForceRefinedTemplateInfo != null && p2 != null && p3 != null)
		{
			m_countTxt.text = p3.CurrCount + "/" + p3.TotalCount;
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_forcePointParent.gameObject, p2.Point);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < m_propertyParent.transform.childCount; i++)
			{
				PropertiesId propertiesId = ((i < configDataInnerForceRefinedTemplateInfo.TotalProperties.Count) ? configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(i).Id : PropertiesId.PropertiesId_Level);
				num = ((i >= configDataInnerForceRefinedTemplateInfo.TotalProperties.Count) ? 1 : configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(i).Value);
				num2 = (p2.TotalProperties.ContainsKey(propertiesId) ? p2.TotalProperties.get_Item(propertiesId) : 0);
				m_propertyParent.GetChild(i).GetComponent<InnerUpgradeForcePropertyItemUIController>().UpdateView(propertiesId, num, num2, p4: true);
			}
		}
	}

	private void OnLightUnitBtnClickCb(int p1)
	{
		if (EventLightUnitBtnClick != null)
		{
			EventLightUnitBtnClick(p1);
		}
	}
}
