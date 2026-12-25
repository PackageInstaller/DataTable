using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitUIController : MonoBehaviour, IInnerUpgradeUnitInfoUIController
{
	public CanvasGroup m_canvasGroup;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_desGroupStateCtrl;

	public CommonUIStateController m_skillStateCtrl;

	public InnerAwakenUnitMaterialUIController m_materialCtrl;

	public CommonUIStateController m_awakenForceStateCtrl;

	public List<InnerAwakenPropertyItemUIController> m_awakenProCtrls = new List<InnerAwakenPropertyItemUIController>();

	public InnerAwakenUnitSkillInfoUIController m_skillInfoCtrl;

	public List<InnerAwakenUnitSkillItemUICtrl> m_skills = new List<InnerAwakenUnitSkillItemUICtrl>();

	private int m_charId;

	private int m_orgSkillId;

	private int m_selectSkilId;

	public event Action<ItemInfo> EventOnNeedMaterialClick;

	public event Action<ConfigDataInnerPowerUnitInfo> EventOnConfirmBtnClick;

	public event Action<int, int> EventOnConfirmSkillBtnClick;

	private void Awake()
	{
		m_canvasGroup = transform.Find("MainRoot").GetComponent<CanvasGroup>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_awakenForceStateCtrl = transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/PrimaryNodeGroup/InternalForceUpGroup").GetComponent<CommonUIStateController>();
		m_desGroupStateCtrl = transform.Find("MainRoot/DescGroup").GetComponent<CommonUIStateController>();
		m_materialCtrl = transform.Find("MainRoot/RsualtGroupNew").gameObject.AddComponent<InnerAwakenUnitMaterialUIController>();
		m_skillStateCtrl = transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup").GetComponent<CommonUIStateController>();
		m_skillInfoCtrl = transform.Find("MainRoot/DescGroup/ScrollRect").gameObject.AddComponent<InnerAwakenUnitSkillInfoUIController>();
		m_materialCtrl.EventOnNeedMaterialClick += OnNeedMaterialClickCb;
		m_materialCtrl.EventOnConfirmBtnClick += OnConfirmBtnClickCb;
		m_materialCtrl.EventOnConfirmSkillBtnClick += OnConfirmSkillBtnClickCb;
		AddSkillCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/YuanJi/Button_YuanJi"));
		AddSkillCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/YuanJi/Button_One"));
		AddSkillCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/YuanJi/Button_Two"));
		AddPropertyCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/PrimaryNodeGroup/PropertyGroup/Group0"));
		AddPropertyCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/PrimaryNodeGroup/PropertyGroup/Group1"));
		AddPropertyCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/PrimaryNodeGroup/PropertyGroup/Group2"));
		AddPropertyCtrl(transform.Find("MainRoot/DescGroup/WuNeiInternalForceGroup/PrimaryNodeGroup/PropertyGroup/Group3"));
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0)
	{
		m_charId = p1;
		if (!m_stateCtrl.CheckCurrentUIState("Show"))
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024Cnd();
		m_desGroupStateCtrl.SetToUIStateExtra("PrimaryNode");
		m_skillStateCtrl.SetToUIStateExtra("PrimaryNodeGroup");
		int num = ((characterInnerForceInfo != null) ? Mathf.Min(characterInnerForceInfo.Point, 6) : 6);
		m_awakenForceStateCtrl.SetToUIStateExtra(num.ToString());
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ((configDataInnerForceCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId) : null);
		int num2 = configDataInnerForceRefinedTemplateInfo?.TotalProperties.Count ?? 0;
		int num3 = 1;
		int num4 = 1;
		for (int i = 0; i < m_awakenProCtrls.Count; i++)
		{
			PropertiesId propertiesId = ((i < num2) ? configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(i).Id : PropertiesId.PropertiesId_Level);
			num3 = ((i >= num2) ? 1 : configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(i).Value);
			num4 = ((characterInnerForceInfo == null) ? num3 : (characterInnerForceInfo.TotalProperties.ContainsKey(propertiesId) ? characterInnerForceInfo.TotalProperties.get_Item(propertiesId) : 0));
			m_awakenProCtrls.get_Item(i).UpdateView(m_charId, propertiesId, num3, num4, i < num2);
		}
		m_materialCtrl.UpdateViewForAwaken(p1);
	}

	public void UpdateView(int p1, int p2)
	{
		m_charId = p1;
		m_orgSkillId = p2;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, m_orgSkillId);
		bool flag = CharacterInnerUIUtil.HaveLearnedInnerSkill(p1, p2);
		bool flag2 = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillId(p1, configDataInnerForceArcaneSkillInfo.Skill1);
		bool flag3 = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillId(p1, configDataInnerForceArcaneSkillInfo.Skill2);
		if (configDataInnerForceArcaneSkillInfo != null)
		{
			int selectSkilId;
			if (flag)
			{
				selectSkilId = ((!flag2) ? configDataInnerForceArcaneSkillInfo.Skill1 : configDataInnerForceArcaneSkillInfo.Skill2);
			}
			else
			{
				selectSkilId = p2;
			}
			if (!m_stateCtrl.CheckCurrentUIState("Show"))
			{
				m_stateCtrl.SetToUIStateExtra("Show");
				m_selectSkilId = selectSkilId;
			}
			m_desGroupStateCtrl.SetToUIStateExtra("SkillNode");
			m_skillStateCtrl.SetToUIStateExtra("SkillNodeGroup");
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
			m_skills.get_Item(0).ShowSkillItemInfo(configDataInnerForceArcaneSkillInfo.OriginalSkillId, configDataInnerForceArcaneSkillInfo.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, (!flag) ? SkillStatus.Locked : SkillStatus.Learned, staticActor);
			m_skills.get_Item(1).ShowSkillItemInfo(configDataInnerForceArcaneSkillInfo.Skill1, configDataInnerForceArcaneSkillInfo.IsActive1 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, (!flag2) ? SkillStatus.Locked : SkillStatus.Learned, staticActor);
			m_skills.get_Item(2).ShowSkillItemInfo(configDataInnerForceArcaneSkillInfo.Skill2, configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, (!flag3) ? SkillStatus.Locked : SkillStatus.Learned, staticActor);
			InnerAwakenUnitSkillItemUICtrl p3;
			if (flag)
			{
				p3 = ((!flag2) ? m_skills.get_Item(1) : m_skills.get_Item(2));
			}
			else
			{
				p3 = m_skills.get_Item(0);
			}
			if (m_selectSkilId == configDataInnerForceArcaneSkillInfo.OriginalSkillId)
			{
				p3 = m_skills.get_Item(0);
			}
			OnSkillClick(p3, staticActor);
		}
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

	private void OnConfirmBtnClickCb()
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(configDataInnerPowerInfo?.AwakenUnit);
		}
	}

	private void OnConfirmSkillBtnClickCb(int p1, int p2)
	{
		if (EventOnConfirmSkillBtnClick != null)
		{
			EventOnConfirmSkillBtnClick(p1, p2);
		}
	}

	private void AddSkillCtrl(Transform p1)
	{
		if (!(null == p1))
		{
			InnerAwakenUnitSkillItemUICtrl innerAwakenUnitSkillItemUICtrl = GameObjectUtility.AddControllerToGameObject<InnerAwakenUnitSkillItemUICtrl>(p1.gameObject);
			innerAwakenUnitSkillItemUICtrl.EventOnSkillItemClick += OnSkillClick;
			m_skills.Add(innerAwakenUnitSkillItemUICtrl);
		}
	}

	private void AddPropertyCtrl(Transform p1)
	{
		if (!(null == p1))
		{
			m_awakenProCtrls.Add(p1.gameObject.AddComponent<InnerAwakenPropertyItemUIController>());
		}
	}

	private void OnSkillClick(InnerAwakenUnitSkillItemUICtrl p1, IStaticActor p2)
	{
		m_skillInfoCtrl.UpdateView(p1.SkillId, p1.SkillType, p2, p1.SkillStatus);
		m_selectSkilId = p1.SkillId;
		p1.SetSelectActive(p1: true);
		for (int i = 0; i < m_skills.Count; i++)
		{
			if (m_skills.get_Item(i) != p1)
			{
				m_skills.get_Item(i).SetSelectActive(p1: false);
			}
		}
		m_materialCtrl.UpdateViewForAwakenSkill(m_charId, m_orgSkillId, p1.SkillId);
	}
}
