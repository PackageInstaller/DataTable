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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillIconDummy.transform);
		m_skillCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject);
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
			m_costItem.SetActiveSafely(_1: false);
		}
	}

	public void UpdateItem(int _1, SkillTypeEnum _1, SkillStatus _1 = SkillStatus.Learned, bool _1 = true, bool _1 = false)
	{
		m_skillCtrl.ShowSkillItemInfo(_1, _1, _1, _1, _1);
		m_skillCtrl.SetCostGroupActive(_1: false);
		m_skillIconDummy.SetActiveSafely(_1: true);
		SetCostGroupActive(_1 != 0);
		SetBackGroundActive(_1: true);
		if (m_costGroup != null)
		{
			m_costItemPool.Deactive();
			int num = m_skillCtrl.SkillCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			for (int i = 100; i < num + 100; i += 100)
			{
				bool _2 = false;
				GameObject gameObject = m_costItemPool.Allocate(out _2);
				Transform transform = gameObject.transform.Find("Fire_Full");
				Transform transform2 = gameObject.transform.Find("Fire_Half");
				transform.SetActiveSafely(i <= num);
				transform2.SetActiveSafely(i > num);
			}
		}
	}

	public void SetCheckImgActive(bool _1)
	{
		m_skillCtrl.SetCheckImgActive(_1);
	}

	public void SetSelectActive(bool _1)
	{
		m_skillCtrl.SetSelectActive(_1);
	}

	public void SetCostGroupActive(bool _1)
	{
		m_costGroup.SetActiveSafely(_1);
		m_skillCtrl.SetCostGroupActive(_1: false);
	}

	public void SetBackGroundActive(bool _1)
	{
		Transform transform = ((m_skillCtrl != null) ? m_skillCtrl.gameObject.transform.Find("BGImage") : null);
		Transform transform2 = ((m_skillCtrl != null) ? m_skillCtrl.gameObject.transform.Find("EffectImage") : null);
		if (transform != null)
		{
			transform.SetActiveSafely(_1);
		}
		if (transform2 != null)
		{
			transform2.SetActiveSafely(_1);
		}
	}

	public void SetPassiveTag(bool _1)
	{
		if (m_skillCtrl != null)
		{
			m_skillCtrl.m_passiveTag.SetActiveSafely(_1);
		}
	}

	private void OnSkillClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(_1.SkillId, _1.SkillType);
		}
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(this);
		}
	}
}
