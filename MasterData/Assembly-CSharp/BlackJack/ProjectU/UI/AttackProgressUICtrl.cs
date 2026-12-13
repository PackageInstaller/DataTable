using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AttackProgressUICtrl : UIControllerBase
{
	private Text[] m_forceStageTexts;

	private CommonUIStateController[] m_forceStageStates;

	[AutoBind("./ScheduleGroup/BuckleSlider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_baseProgressBar;

	[AutoBind("./ScheduleGroup/IconGroup/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceStage;

	[AutoBind("./ScheduleGroup/IconGroup/PrestigeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_forceStageState;

	[AutoBind("./ScheduleGroup/IconGroup/IconImage1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceStage1;

	[AutoBind("./ScheduleGroup/IconGroup/PrestigeGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_forceStage1State;

	[AutoBind("./ScheduleGroup/IconGroup/IconImage2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceStage2;

	[AutoBind("./ScheduleGroup/IconGroup/PrestigeGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_forceStage2State;

	[AutoBind("./GameObject/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainChallengeTimes;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_forceStageTexts = new Text[3] { m_forceStage, m_forceStage1, m_forceStage2 };
		m_forceStageStates = new CommonUIStateController[3] { m_forceStageState, m_forceStage1State, m_forceStage2State };
		m_baseProgressBar.interactable = false;
		m_baseProgressBar.wholeNumbers = true;
	}

	public void UpdateProgress(SBSectChallengeInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes);
		m_remainChallengeTimes.SetTextSafely(Math.Max(0, configDataConfigableConstInt - _1.BattleTimes));
		int[] array = ConfigDataSelfBuildSectBattleSettlementRule.FindMoraleRange(_1.MyForce);
		if (array != null && array.Length == 2)
		{
			m_baseProgressBar.minValue = array[0];
			m_baseProgressBar.maxValue = array[1];
		}
		m_baseProgressBar.value = _1.GetTotalMorale;
		List<ConfigDataSelfBuildSectBattleSettlementRule> list = ConfigDataSelfBuildSectBattleSettlementRule.FindRules(_1.MyForce);
		if (list == null || list.Count < 2)
		{
			Debug.LogError("confRules == null || confRules.Count < 2");
			return;
		}
		SBSectBattleSettlementRuleHelper._0024Ulb(_1.MyForce, _1.OtherForce, _1.GetTotalMorale, out var _2, out var _3);
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		while (num2 < list.Count - 1 && num3 < list.Count)
		{
			list.get_Item(num2);
			ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = list.get_Item(num3);
			SBSectBattleSettlementRuleHelper._0024Ulb(_1.MyForce, _1.OtherForce, configDataSelfBuildSectBattleSettlementRule.MinMorale, out _2, out var _4);
			if (num2 < m_forceStageTexts.Length)
			{
				m_forceStageTexts[num2].SetTextSafely($"{_4 - num:+#;-#;0}");
				num = _4;
			}
			if (num2 < m_forceStageStates.Length)
			{
				bool flag = _3 >= _4 || Mathf.Approximately(_3, _4);
				m_forceStageStates[num2].SetToUIStateExtra(flag ? "Finish" : "Target");
			}
			num2++;
			num3++;
		}
	}
}
