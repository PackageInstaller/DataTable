using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackDefenseCommonInfoUICtrl : UIControllerBase
{
	public Action ActionOnStrategyTipBtnClick;

	public Action ActionOnBunsEffectTipBtnClick;

	private bool m_isDefenseMode;

	private SBSectStrategyUIController m_strategyCtrl;

	private GameObjectPool<DefenseHeroItemUICtrl> m_heroItemCtrls = new GameObjectPool<DefenseHeroItemUICtrl>();

	private GameObjectPool<DefenseOrganItemUICtrl> m_organItemCtrls = new GameObjectPool<DefenseOrganItemUICtrl>();

	[AutoBind("./LeftGroup/StrategyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_strategyObj;

	[AutoBind("./LeftGroup/ArrangementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenseAchieveObj;

	[AutoBind("./LeftGroup/ArrangementGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defenseAchieveText;

	[AutoBind("./LeftGroup/DiscussGroup/FinishGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackAchieveText;

	[AutoBind("./LeftGroup/DiscussGroup/FinishGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackAchieveText1;

	[AutoBind("./LeftGroup/DiscussGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attackAchieveObj;

	[AutoBind("./LeftGroup/DiscussGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_attackAchieveState;

	[AutoBind("./MiddleGroup/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroScrollRect;

	[AutoBind("./MiddleGroup/HeroScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroItemGroupState;

	[AutoBind("./MiddleGroup/HeroScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemsRoot;

	[AutoBind("./MiddleGroup/HeroScrollView/Viewport/Content/HeroGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemsProto;

	[AutoBind("./MiddleGroup/OrganScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_organScrollRect;

	[AutoBind("./MiddleGroup/OrganScrollView/Viewport/Content/OrganGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_organItemGroupState;

	[AutoBind("./MiddleGroup/OrganScrollView/Viewport/Content/OrganGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organItemsRoot;

	[AutoBind("./MiddleGroup/OrganScrollView/Viewport/Content/OrganGroup/OrganItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organItemsProto;

	[AutoBind("./MiddleGroup/CombatPower/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalPower;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_strategyCtrl = GameObjectUtility.AddControllerToGameObject<SBSectStrategyUIController>(m_strategyObj);
		m_strategyCtrl.ActionOnStrategyBtnClick = OnStrategyInfoBtnClick;
		m_heroItemCtrls.Setup(m_heroItemsProto, m_heroItemsRoot);
		m_heroItemsProto.SetActiveSafely(p2: false);
		m_organItemCtrls.Setup(m_organItemsProto, m_organItemsRoot);
		m_organItemsProto.SetActiveSafely(p2: false);
	}

	public void UpdateCommonInfo(bool p1, Dictionary<int, SBSectCityDefenceInfo> p2, int p3)
	{
		if (!p2.ContainsKey(p3))
		{
			Debug.LogError("!cityDefenseInfos.ContainsKey(selectCityId):" + p3);
			return;
		}
		m_isDefenseMode = p1;
		SBSectCityDefenceInfo p4 = p2.get_Item(p3);
		UpdateHeroOrgans(p1, p4);
		UpdateStrategyGroup(p1, p4);
		UpdateAchieveGroup(p1, p4);
	}

	private void UpdateStrategyGroup(bool p1, SBSectCityDefenceInfo p2)
	{
		string p3 = StringTableId.StringTableId_SBSectStrategyTitleEmpty.GetString();
		string p4 = string.Empty;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2.Strategy);
		if (configDataBattleAssistInfo != null)
		{
			p3 = configDataBattleAssistInfo.AssistName;
			p4 = configDataBattleAssistInfo.AssistDesc;
		}
		else
		{
			Debug.LogError("battleAssistCfg == null:" + p2.Strategy);
		}
		m_strategyCtrl.SetStrategyInfo(p3, p4, p1);
	}

	private void UpdateAchieveGroup(bool p1, SBSectCityDefenceInfo p2)
	{
		m_attackAchieveObj.SetActiveSafely(p2: false);
		m_defenseAchieveObj.SetActiveSafely(p2: false);
		if (p2 == null)
		{
			return;
		}
		if (p1)
		{
			m_defenseAchieveObj.SetActiveSafely(p2: true);
			string sBSectCityDefenseTarget = SBSectAttackDefenseUtility.GetSBSectCityDefenseTarget(p2.Id);
			m_defenseAchieveText.SetTextSafely(sBSectCityDefenseTarget);
		}
		else
		{
			if (p2.Id == 1)
			{
				return;
			}
			m_attackAchieveObj.SetActiveSafely(p2: true);
			KeyValuePair<int, string> keyValuePair = SBSectAttackDefenseUtility.GetSBSectCityAchievement(p2.Id).FirstOrDefault();
			m_attackAchieveText.SetTextSafely(keyValuePair.Value);
			m_attackAchieveText1.SetTextSafely(keyValuePair.Value);
			if (m_attackAchieveState != null)
			{
				SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
				bool flag = false;
				if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p2.Id, out var value))
				{
					flag = value.GainAchievements.Contains(keyValuePair.Key);
				}
				m_attackAchieveState.SetToUIStateExtra(flag ? "Finish" : "Target");
			}
		}
	}

	private void UpdateHeroOrgans(bool p1, SBSectCityDefenceInfo p2)
	{
		m_heroItemGroupState.SetToUIStateExtra((p2.CharInfos.Count > 0) ? "Hero" : "None");
		m_heroItemCtrls.Deactive();
		foreach (SBSectDefenceCharInfo charInfo in p2.CharInfos)
		{
			m_heroItemCtrls.Allocate().SetInfo(p1, charInfo.InstanceInfo.m_charId, charInfo.InstanceInfo.m_level, charInfo.InstanceInfo.m_star);
		}
		m_heroScrollRect.horizontal = p2.CharInfos.Count > 0;
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (SBSectDefenceOrganInfo organInfo in p2.OrganInfos)
		{
			if (dictionary.ContainsKey(organInfo.Id))
			{
				dictionary.get_Item(organInfo.Id)[0]++;
				continue;
			}
			dictionary.Add(organInfo.Id, new int[2] { 1, organInfo.Level });
		}
		m_totalPower.SetTextSafely(p2.TotalPower);
		m_organItemGroupState.SetToUIStateExtra((dictionary.Count > 0) ? "Organ" : "None");
		m_organItemCtrls.Deactive();
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			m_organItemCtrls.Allocate().SetInfo(item.Key, item.Value[1], item.Value[0]);
		}
		m_organScrollRect.horizontal = dictionary.Count > 0;
	}

	private void OnStrategyInfoBtnClick()
	{
		if (ActionOnStrategyTipBtnClick != null)
		{
			ActionOnStrategyTipBtnClick();
		}
	}
}
