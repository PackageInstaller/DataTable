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
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), m_skillDesDummy);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			}
			m_skillDescCtrl.ShowSkillDesc(m_staticActor._0024ckC(), SkillTypeEnum.PassiveSkill, true, true);
		});
	}

	public void RefreshUI(IStaticActor _1, Transform _1)
	{
		try
		{
			m_staticActor = _1;
			m_skillDesDummy = _1;
			int num = 0;
			int num2 = _1._0024ckC();
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num2);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
			int num3 = 0;
			foreach (int item in _1._0024OCC())
			{
				if (num3 <= 2)
				{
					m_sillList.get_Item(num3).RefreshUI(item, SkillTypeEnum.PositiveSkill, _1: false, m_staticActor);
					num += m_sillList.get_Item(num3).m_skillItemUIController.SkillCost;
					num3++;
					continue;
				}
				break;
			}
			foreach (int item2 in _1._0024sCC())
			{
				if (num3 > 2)
				{
					return;
				}
				m_sillList.get_Item(num3).RefreshUI(item2, SkillTypeEnum.PassiveSkill, _1: false, m_staticActor);
				num += m_sillList.get_Item(num3).m_skillItemUIController.SkillCost;
				num3++;
			}
			if (num3 < 3)
			{
				for (int i = num3; i <= 2; i++)
				{
					m_sillList.get_Item(i).RefreshUI(0, SkillTypeEnum.PositiveSkill, _1: false, m_staticActor);
				}
			}
			UIUtility.SetGameObjectChildrenActive(m_costGroup, num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnEventSkillClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if ((bool)_1 && _1.SkillId != 0)
		{
			if (!m_skillDescCtrl)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), m_skillDesDummy);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			}
			if ((bool)m_skillDescCtrl)
			{
				m_skillDescCtrl.ShowSkillDesc(_1.SkillId, _1.SkillType);
			}
		}
	}
}
