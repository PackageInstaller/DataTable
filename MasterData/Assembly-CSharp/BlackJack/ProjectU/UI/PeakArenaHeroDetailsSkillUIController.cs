using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroDetailsSkillUIController : UIControllerBase
{
	public Action<int, SkillTypeEnum> EventOnSkillClick;

	private CharacterSkillItemUIController m_skillCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./SkillIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy;

	public int skillId => m_skillCtrl.SkillId;

	public SkillTypeEnum skillType => m_skillCtrl.SkillType;

	public SkillStatus skillStatus => m_skillCtrl.SkillStatus;

	public int skillCost
	{
		get
		{
			if (m_skillCtrl.SkillId <= 0)
			{
				return 0;
			}
			return m_skillCtrl.SkillCost;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotBtn.onClick.RemoveAllListeners();
		m_slotBtn.onClick.AddListener(OnSlotBtnClick);
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillIconDummy.transform);
		m_skillCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p);
		m_skillCtrl.EventOnSkillItemClick += OnSkillClick;
	}

	public void RefreshView(int p1, SkillTypeEnum p2)
	{
		m_skillCtrl.ShowSkillItemInfo(p1, p2);
		if (p1 <= 0)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
			m_skillIconDummy.SetActiveSafely(p2: false);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Skill", p2: true, p3: false);
			m_skillIconDummy.SetActiveSafely(p2: true);
		}
	}

	private void OnSlotBtnClick()
	{
	}

	private void OnSkillClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(p1.SkillId, p1.SkillType);
		}
	}
}
