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

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, InnerPowerBranch _1 = InnerPowerBranch.InnerPowerBranch_Unknow)
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		InnerPowerType innerPowerType = ((_1 != null) ? CharacterInnerUIUtil.GetInnerPowerType(_1, _1) : CharacterInnerUIUtil.GetInnerPowerType(_1, _1));
		if (innerPowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			m_stateCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(innerPowerType - 1)]);
		}
		int innerLevel = CharacterInnerUIUtil.GetInnerLevel(_1, _1);
		m_levelText.text = UIUtility.GetComplexChineseNumber(innerLevel);
	}
}
