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

public class EquipSeparatorSkillUI : UIControllerBase
{
	public IStaticActor m_staticActor;

	public List<EquipSeparatorSkillItemUI> m_sillList = new List<EquipSeparatorSkillItemUI>();

	public List<GameObject> m_costObjList = new List<GameObject>();

	public CommonSkillDescUIControllder m_skillDescCtrl;

	public Transform m_skillDesDummy;

	[AutoBind("./SkillPanel/GiftDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentBtn;

	[AutoBind("./SkillPanel/GiftDummy/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentImage;

	[AutoBind("./SkillPanel/SkillGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot1;

	[AutoBind("./SkillPanel/SkillGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot2;

	[AutoBind("./SkillPanel/SkillGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slot3;

	[AutoBind("./SkillPanel/SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_changeButton;

	[AutoBind("./CostGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_costGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sillList.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorSkillItemUI>(m_slot1.gameObject));
		m_sillList.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorSkillItemUI>(m_slot2.gameObject));
		m_sillList.Add(GameObjectUtility.AddControllerToGameObject<EquipSeparatorSkillItemUI>(m_slot3.gameObject));
		foreach (EquipSeparatorSkillItemUI sill in m_sillList)
		{
			sill.m_skillItemUIController.EventOnSkillItemClick += OnEventSkillClick;
		}
		m_talentBtn.OnClick.AddListener(() =>
		{
			if (!m_skillDescCtrl)
			{
				GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), m_skillDesDummy);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p);
			}
			m_skillDescCtrl.ShowSkillDesc(m_staticActor._0024xpC(), SkillTypeEnum.PassiveSkill, p3: true, p4: true);
		});
	}

	public void RefreshUI(IStaticActor p1, Transform p2)
	{
		try
		{
			m_staticActor = p1;
			m_skillDesDummy = p2;
			int num = 0;
			int p3 = p1._0024xpC();
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(p3);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
			int num2 = 0;
			foreach (int item in p1._0024giC())
			{
				if (num2 <= 2)
				{
					m_sillList.get_Item(num2).RefreshUI(item, SkillTypeEnum.PositiveSkill, p3: false, m_staticActor);
					num += m_sillList.get_Item(num2).m_skillItemUIController.SkillCost;
					num2++;
					continue;
				}
				break;
			}
			foreach (int item2 in p1._0024JiC())
			{
				if (num2 > 2)
				{
					return;
				}
				m_sillList.get_Item(num2).RefreshUI(item2, SkillTypeEnum.PassiveSkill, p3: false, m_staticActor);
				num += m_sillList.get_Item(num2).m_skillItemUIController.SkillCost;
				num2++;
			}
			if (num2 < 3)
			{
				for (int i = num2; i <= 2; i++)
				{
					m_sillList.get_Item(i).RefreshUI(0, SkillTypeEnum.PositiveSkill, p3: false, m_staticActor);
				}
			}
			UIUtility.SetGameObjectChildrenActive(m_costGroup, num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnEventSkillClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if ((bool)p1 && p1.SkillId != 0)
		{
			if (!m_skillDescCtrl)
			{
				GameObject p3 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), m_skillDesDummy);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p3);
			}
			if ((bool)m_skillDescCtrl)
			{
				m_skillDescCtrl.ShowSkillDesc(p1.SkillId, p1.SkillType);
			}
		}
	}
}
