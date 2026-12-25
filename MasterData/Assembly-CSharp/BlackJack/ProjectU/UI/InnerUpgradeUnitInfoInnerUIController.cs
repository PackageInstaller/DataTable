using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUnitInfoInnerUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Text m_levelText;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_levelText = transform.Find("Nums").GetComponent<Text>();
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, InnerPowerBranch p3 = InnerPowerBranch.InnerPowerBranch_Unknow)
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		InnerPowerType innerPowerType = ((p2 != null) ? CharacterInnerUIUtil.GetInnerPowerType(p1, p2) : CharacterInnerUIUtil.GetInnerPowerType(p1, p3));
		if (innerPowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			m_stateCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(innerPowerType - 1)]);
		}
		int innerLevel = CharacterInnerUIUtil.GetInnerLevel(p1, p2);
		m_levelText.text = UIUtility.GetComplexChineseNumber(innerLevel);
	}
}
