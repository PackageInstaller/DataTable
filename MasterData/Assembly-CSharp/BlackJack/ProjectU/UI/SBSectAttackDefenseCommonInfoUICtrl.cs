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
		m_heroItemsProto.SetActiveSafely(_1: false);
		m_organItemCtrls.Setup(m_organItemsProto, m_organItemsRoot);
		m_organItemsProto.SetActiveSafely(_1: false);
	}

	public void UpdateCommonInfo(bool _1, Dictionary<int, SBSectCityDefenceInfo> _1, int _1)
	{
		if (!_1.ContainsKey(_1))
		{
			Debug.LogError("!cityDefenseInfos.ContainsKey(selectCityId):" + _1);
			return;
		}
		m_isDefenseMode = _1;
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _1.get_Item(_1);
		UpdateHeroOrgans(_1, sBSectCityDefenceInfo);
		UpdateStrategyGroup(_1, sBSectCityDefenceInfo);
		UpdateAchieveGroup(_1, sBSectCityDefenceInfo);
	}

	private void UpdateStrategyGroup(bool _1, SBSectCityDefenceInfo _1)
	{
		string text = StringTableId.StringTableId_SBSectStrategyTitleEmpty.GetString();
		string text2 = string.Empty;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1.Strategy);
		if (configDataBattleAssistInfo != null)
		{
			text = configDataBattleAssistInfo.AssistName;
			text2 = configDataBattleAssistInfo.AssistDesc;
		}
		else
		{
			Debug.LogError("battleAssistCfg == null:" + _1.Strategy);
		}
		m_strategyCtrl.SetStrategyInfo(text, text2, _1);
	}

	private void UpdateAchieveGroup(bool _1, SBSectCityDefenceInfo _1)
	{
		m_attackAchieveObj.SetActiveSafely(_1: false);
		m_defenseAchieveObj.SetActiveSafely(_1: false);
		if (_1 == null)
		{
			return;
		}
		if (_1)
		{
			m_defenseAchieveObj.SetActiveSafely(_1: true);
			string sBSectCityDefenseTarget = SBSectAttackDefenseUtility.GetSBSectCityDefenseTarget(_1.Id);
			m_defenseAchieveText.SetTextSafely(sBSectCityDefenseTarget);
		}
		else
		{
			if (_1.Id == 1)
			{
				return;
			}
			m_attackAchieveObj.SetActiveSafely(_1: true);
			KeyValuePair<int, string> keyValuePair = SBSectAttackDefenseUtility.GetSBSectCityAchievement(_1.Id).FirstOrDefault();
			m_attackAchieveText.SetTextSafely(keyValuePair.Value);
			m_attackAchieveText1.SetTextSafely(keyValuePair.Value);
			if (m_attackAchieveState != null)
			{
				SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
				bool flag = false;
				if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1.Id, out var value))
				{
					flag = value.GainAchievements.Contains(keyValuePair.Key);
				}
				m_attackAchieveState.SetToUIStateExtra(flag ? "Finish" : "Target");
			}
		}
	}

	private void UpdateHeroOrgans(bool _1, SBSectCityDefenceInfo _1)
	{
		m_heroItemGroupState.SetToUIStateExtra((_1.CharInfos.Count > 0) ? "Hero" : "None");
		m_heroItemCtrls.Deactive();
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			m_heroItemCtrls.Allocate().SetInfo(_1, charInfo.InstanceInfo.m_charId, charInfo.InstanceInfo.m_level, charInfo.InstanceInfo.m_star);
		}
		m_heroScrollRect.horizontal = _1.CharInfos.Count > 0;
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (SBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			if (dictionary.ContainsKey(organInfo.Id))
			{
				dictionary.get_Item(organInfo.Id)[0]++;
				continue;
			}
			dictionary.Add(organInfo.Id, new int[2] { 1, organInfo.Level });
		}
		m_totalPower.SetTextSafely(_1.TotalPower);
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
