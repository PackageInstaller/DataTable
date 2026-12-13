using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistoryCharItem : BattleCardHistoryItemUIBase
{
	public BattleActorChar m_previewActor;

	public List<BattleCardSkillItemUI> m_skillItemList;

	public List<int> skillIdList = new List<int>();

	[AutoBind("./SkillGroup/TalentPassiveSkill/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentPassiveSkill;

	[AutoBind("./SkillGroup/SkillContainer/ActiveSkill3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill1;

	[AutoBind("./SkillGroup/SkillContainer/ActiveSkill2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill2;

	[AutoBind("./SkillGroup/SkillContainer/ActiveSkill1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItemList = new List<BattleCardSkillItemUI>();
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill1));
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill2));
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill3));
	}

	public override void RefreshUI(CardRecord _1)
	{
		base.RefreshUI(_1);
		m_previewActor = BattleStaticVar.mainBattle._0024BVC(m_cardInstanceIfo.ControllerId, m_cardInstanceIfo.CardInstanceId) as BattleActorChar;
		if (m_previewActor == null)
		{
			Debug.LogError($"m_previewActor==null ControllerId:{m_cardInstanceIfo.ControllerId} CardInstanceId:{m_cardInstanceIfo.CardInstanceId}");
		}
		else
		{
			RefreshSkillUI();
		}
	}

	private void RefreshSkillUI()
	{
		RefreshTalentIcon(m_previewActor._0024hi().GetValueOrDefault(), m_talentPassiveSkill);
		skillIdList.Clear();
		foreach (ActorSkillBase item in m_previewActor._0024fhC())
		{
			if (!item._0024LSC())
			{
				skillIdList.Add(item._0024XsC());
			}
		}
		foreach (ActorPassiveSkill item2 in m_previewActor._0024THC())
		{
			skillIdList.Add(item2._0024XsC());
		}
		for (int i = 0; i < m_skillItemList.Count; i++)
		{
			m_skillItemList.get_Item(i).RefreshUI((skillIdList.Count > i) ? skillIdList.get_Item(i) : 0);
		}
	}

	private void RefreshTalentIcon(int _1, Image _1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(_1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
