using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeLineGradeUIController : MonoBehaviour
{
	private int[] m_grades = new int[14]
	{
		0, 10, 15, 20, 25, 30, 35, 40, 45, 50,
		55, 60, 65, 70
	};

	private CommonUIStateController[] m_gradeStateCtrls;

	private void Awake()
	{
		m_gradeStateCtrls = new CommonUIStateController[13];
		string text = "Image";
		for (int i = 1; i < 14; i++)
		{
			Transform transform = base.transform.Find(text + i);
			if (null != transform)
			{
				m_gradeStateCtrls[i - 1] = transform.GetComponent<CommonUIStateController>();
			}
		}
	}

	public void CloseUnitInfo()
	{
		CommonUIStateController[] gradeStateCtrls = m_gradeStateCtrls;
		foreach (CommonUIStateController commonUIStateController in gradeStateCtrls)
		{
			if (null != commonUIStateController)
			{
				commonUIStateController.SetToUIStateExtra("Normal", p2: false, p3: false);
			}
		}
	}

	public void OpenUnitInfo(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (p2 == null || configDataInnerPowerInfo == null)
		{
			return;
		}
		int num = -1;
		for (int i = 1; i < m_grades.Length; i++)
		{
			if (m_grades[i - 1] <= p2.NeedCharLevel && p2.NeedCharLevel < m_grades[i])
			{
				num = i - 1;
				break;
			}
		}
		if (p2 == configDataInnerPowerInfo.AwakenUnit)
		{
			num = m_gradeStateCtrls.Length - 1;
		}
		if (num >= 0 && num < m_gradeStateCtrls.Length)
		{
			m_gradeStateCtrls[num].SetToUIStateExtra("Selected", p2: false, p3: false);
		}
	}
}
