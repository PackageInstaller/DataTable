using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPVPResultUIController : UIControllerBase
{
	public Action ActionOnExitBtnClick;

	private GameObjectPool<AttackFinishRewardItemController> m_rewardItemPool = new GameObjectPool<AttackFinishRewardItemController>();

	private Dictionary<int, UTuple<GameObject, Text>> m_cityGateDict = new Dictionary<int, UTuple<GameObject, Text>>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Overall/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_resultState;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exitBtn;

	[AutoBind("./Overall/RightGroup/Results/Text/Textday", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonRemainDay;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup/TextGroup/Textnumber", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currForce;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup/TextGroup/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceAdd;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontGateReputation;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_frontGateReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_midGateReputation;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup02/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_midGateReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_backGateReputation;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup01/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_backGateReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup03", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mainGateReputation;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup03/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mainGateReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup01/Text/TextGroup04/Textnumber01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_thisChallengeReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup02/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reputationOverflow;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup02/Round/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_thisChallengeRealGetReputationValue;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup03/Items/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemsRoot;

	[AutoBind("./Overall/RightGroup/TotalGroup/PowerGroup03/Items/ScrollView/Viewport/Content/ItemsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPool.Setup(m_rewardItemProto, m_rewardItemsRoot);
		m_rewardItemProto.SetActiveSafely(_1: false);
		m_exitBtn.AddClickListener(OnExitBtnClick);
		m_cityGateDict.Clear();
		m_cityGateDict.Add(1, new UTuple<GameObject, Text>(m_mainGateReputation, m_mainGateReputationValue));
		m_cityGateDict.Add(2, new UTuple<GameObject, Text>(m_frontGateReputation, m_frontGateReputationValue));
		m_cityGateDict.Add(3, new UTuple<GameObject, Text>(m_midGateReputation, m_midGateReputationValue));
		m_cityGateDict.Add(4, new UTuple<GameObject, Text>(m_backGateReputation, m_backGateReputationValue));
	}

	public void ShowResultUI(AttackResultData _1, SBSectChallengeInfo _1)
	{
		TimeSpan sBSectSeasonFinishTimeSpan = SBSectAttackDefenseUtility.GetSBSectSeasonFinishTimeSpan();
		string text = string.Format(StringTableId.StringTableId_SBSectSeasonRemain.GetString(), UIUtility.TimeSpanToStringJustDay(sBSectSeasonFinishTimeSpan));
		m_seasonRemainDay.SetTextSafely(text);
		m_currForce.SetTextSafely(_1.MyForce);
		m_forceAdd.SetTextSafely($"({_1.AddForce:+#;-#;0})");
		foreach (KeyValuePair<int, UTuple<GameObject, Text>> item in m_cityGateDict)
		{
			item.Value.Item1.SetActiveSafely(_1: false);
		}
		foreach (KeyValuePair<int, SBSectCityChallengeInfo> cityChallengeInfo in _1.CityChallengeInfos)
		{
			if (m_cityGateDict.ContainsKey(cityChallengeInfo.Key))
			{
				m_cityGateDict.get_Item(cityChallengeInfo.Key).Item1.SetActiveSafely(_1: true);
				m_cityGateDict.get_Item(cityChallengeInfo.Key).Item2.SetTextSafely(cityChallengeInfo.Value.Reputation);
			}
		}
		int num = _1.CityChallengeInfos.Values.Sum((SBSectCityChallengeInfo sBSectCityChallengeInfo) => sBSectCityChallengeInfo.Reputation);
		m_thisChallengeReputationValue.SetTextSafely(num);
		m_thisChallengeRealGetReputationValue.SetTextSafely(_1.GetTotalReputation);
		m_reputationOverflow.SetActiveSafely(num > _1.GetTotalReputation);
		m_rewardItemPool.Deactive();
		foreach (BagItem rewardRecord in _1.RewardRecords)
		{
			m_rewardItemPool.Allocate().SetItemInfo(rewardRecord);
		}
		int num2 = 0;
		int num3 = 0;
		int[] array = ConfigDataSelfBuildSectBattleSettlementRule.FindMoraleRange(_1.MyForce);
		if (array != null && array.Length == 2)
		{
			num2 = array[0];
			num3 = array[1];
		}
		string text2;
		if (_1.GetTotalMorale == num2)
		{
			text2 = "Blue";
		}
		else
		{
			text2 = ((_1.GetTotalMorale == num3) ? "Red" : "Orange");
		}
		m_resultState.SetToUIStateExtra(text2);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseResultUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnExitBtnClick()
	{
		if (ActionOnExitBtnClick != null)
		{
			ActionOnExitBtnClick();
		}
	}
}
