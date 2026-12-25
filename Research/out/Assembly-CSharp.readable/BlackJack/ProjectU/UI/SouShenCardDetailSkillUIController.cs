using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenCardDetailSkillUIController : UIControllerBase
{
	public Action<int, SkillTypeEnum> EventOnSkillClick;

	public Action<SouShenCardDetailSkillUIController> EventOnSkillItemClick;

	private CharacterSkillItemUIController m_skillCtrl;

	private GameObjectPoolIns m_costItemPool = new GameObjectPoolIns();

	[AutoBind("./SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy;

	[AutoBind("./FireGroup/Fire", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_costItem;

	[AutoBind("./FireGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_costGroup;

	public int SkillId => m_skillCtrl.SkillId;

	public SkillTypeEnum SkillType => m_skillCtrl.SkillType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillIconDummy.transform);
		m_skillCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p);
		m_skillCtrl.EventOnSkillItemClick += OnSkillClick;
	}

	public void Init()
	{
		if (m_skillCtrl == null)
		{
			m_skillCtrl = m_skillIconDummy.GetComponentInChildren<CharacterSkillItemUIController>();
			if (m_skillCtrl != null)
			{
				m_skillCtrl.BindFields();
				m_skillCtrl.EventOnSkillItemClick += OnSkillClick;
			}
		}
		if (m_costGroup != null)
		{
			m_costItemPool.Setup(m_costItem, m_costGroup);
			m_costItem.SetActiveSafely(p2: false);
		}
	}

	public void UpdateItem(int p1, SkillTypeEnum p2, SkillStatus p3 = SkillStatus.Learned, bool p4 = true, bool p5 = false)
	{
		m_skillCtrl.ShowSkillItemInfo(p1, p2, p3, p4, p5);
		m_skillCtrl.SetCostGroupActive(p1: false);
		m_skillIconDummy.SetActiveSafely(p2: true);
		SetCostGroupActive(p1 != 0);
		SetBackGroundActive(p1: true);
		if (m_costGroup != null)
		{
			m_costItemPool.Deactive();
			int num = m_skillCtrl.SkillCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			for (int i = 100; i < num + 100; i += 100)
			{
				bool p6 = false;
				GameObject gameObject = m_costItemPool.Allocate(out p6);
				Transform p7 = gameObject.transform.Find("Fire_Full");
				Transform p8 = gameObject.transform.Find("Fire_Half");
				p7.SetActiveSafely(i <= num);
				p8.SetActiveSafely(i > num);
			}
		}
	}

	public void SetCheckImgActive(bool p1)
	{
		m_skillCtrl.SetCheckImgActive(p1);
	}

	public void SetSelectActive(bool p1)
	{
		m_skillCtrl.SetSelectActive(p1);
	}

	public void SetCostGroupActive(bool p1)
	{
		m_costGroup.SetActiveSafely(p1);
		m_skillCtrl.SetCostGroupActive(p1: false);
	}

	public void SetBackGroundActive(bool p1)
	{
		Transform transform = ((m_skillCtrl != null) ? m_skillCtrl.gameObject.transform.Find("BGImage") : null);
		Transform transform2 = ((m_skillCtrl != null) ? m_skillCtrl.gameObject.transform.Find("EffectImage") : null);
		if (transform != null)
		{
			transform.SetActiveSafely(p1);
		}
		if (transform2 != null)
		{
			transform2.SetActiveSafely(p1);
		}
	}

	public void SetPassiveTag(bool p1)
	{
		if (m_skillCtrl != null)
		{
			m_skillCtrl.m_passiveTag.SetActiveSafely(p1);
		}
	}

	private void OnSkillClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(p1.SkillId, p1.SkillType);
		}
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(this);
		}
	}
}
