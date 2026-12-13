using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionRewardItemUIController : UIControllerBase
{
	private int m_grade;

	public List<ConfigDataJiuruCompanionDifficultyInfo> m_rewardDifficultyInfoList;

	public List<JiuRuCompanionRewardIconUIController> m_rewardItemList = new List<JiuRuCompanionRewardIconUIController>();

	[AutoBind("./GradeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeText;

	[AutoBind("./ItemGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public void CreateItem(GameObject _1)
	{
		foreach (GameObject child in m_rewardItemRoot.GetChildren())
		{
			GameObjectInstanteUtil.Instantiate(_1, child.transform);
		}
	}

	public void Init(int _1)
	{
		m_grade = _1;
		m_rewardDifficultyInfoList = JiuRuCompanionUtils.GetGradeDifficultyInfoList(_1);
		m_rewardItemList.Clear();
		m_rewardItemList.AddRange(m_rewardItemRoot.GetComponentsInChildren<JiuRuCompanionRewardIconUIController>());
		for (int i = 0; i < m_rewardDifficultyInfoList.Count && i < m_rewardItemList.Count; i++)
		{
			m_rewardItemList.get_Item(i).Init(m_rewardDifficultyInfoList.get_Item(i));
		}
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(m_grade);
		m_gradeText.SetTextSafely(configDataJiuruCompanionGradeInfo.Name);
	}

	public void UpdateItem(int _1, int _1)
	{
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (m_grade == _1)
		{
			text = "Next";
		}
		else
		{
			text = ((m_grade < _1) ? "Gray" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(text);
		foreach (JiuRuCompanionRewardIconUIController rewardItem in m_rewardItemList)
		{
			rewardItem.UpdateItem(_1);
		}
	}
}
