using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouPropertyGroupUIController : UIControllerBase
{
	public PropertiesId[] m_propertyArr = new PropertiesId[6]
	{
		PropertiesId.PropertiesId_HpMax_F,
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_MagicDefend_F,
		PropertiesId.PropertiesId_CriticalRate_F
	};

	private HuanShouPropertyItemUIController[] m_propItemCtrls;

	[AutoBind("./QiXueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hpGroup;

	[AutoBind("./WuFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_phyDefendGroup;

	[AutoBind("./WuGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_phyAttackGroup;

	[AutoBind("./FaFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_magicDefendGroup;

	[AutoBind("./FaGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_magicAttackGroup;

	[AutoBind("./HuiXinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_criticalGroup;

	public static HuanShouPropertyGroupUIController Create(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<HuanShouPropertyGroupUIController>(p1);
	}

	public void Refresh(ISBSectHuanShouCrystalInstance p1)
	{
		for (int i = 0; i < m_propItemCtrls.Length; i++)
		{
			m_propItemCtrls[i].SetActiveSafely(i < m_propertyArr.Length);
			if (i < m_propertyArr.Length)
			{
				m_propItemCtrls[i].Refresh(m_propertyArr[i], p1);
			}
		}
	}

	public HuanShouPropertyItemUIController GetPropCtrl(PropertiesId p1)
	{
		for (int i = 0; i < m_propertyArr.Length; i++)
		{
			if (m_propertyArr[i] == p1)
			{
				if (i >= m_propItemCtrls.Length)
				{
					return null;
				}
				return m_propItemCtrls[i];
			}
		}
		return null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propItemCtrls = new HuanShouPropertyItemUIController[6];
		m_propItemCtrls[0] = HuanShouPropertyItemUIController.AddComponent(m_hpGroup);
		m_propItemCtrls[1] = HuanShouPropertyItemUIController.AddComponent(m_phyAttackGroup);
		m_propItemCtrls[2] = HuanShouPropertyItemUIController.AddComponent(m_phyDefendGroup);
		m_propItemCtrls[3] = HuanShouPropertyItemUIController.AddComponent(m_magicAttackGroup);
		m_propItemCtrls[4] = HuanShouPropertyItemUIController.AddComponent(m_magicDefendGroup);
		m_propItemCtrls[5] = HuanShouPropertyItemUIController.AddComponent(m_criticalGroup);
	}
}
