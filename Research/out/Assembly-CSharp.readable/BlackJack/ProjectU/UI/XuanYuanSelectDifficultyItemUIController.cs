using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectDifficultyItemUIController : MonoBehaviour
{
	public Text m_idTxt;

	public Text m_strTxt;

	public CommonUIStateController m_stateCtrl;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_idTxt = transform.Find("BGImage/Text").GetComponent<Text>();
		m_strTxt = transform.Find("TextGroup/Text").GetComponent<Text>();
	}

	public void UpdateSelect(int p1)
	{
		int siblingIndex = transform.GetSiblingIndex();
		string p2 = "Finished";
		if (p1 == siblingIndex)
		{
			p2 = "Current";
		}
		else if (XuanYuanSelectDifficultyUIController.GetServerDifficulty() < siblingIndex)
		{
			p2 = "Locked";
		}
		else if (p1 < siblingIndex)
		{
			p2 = "NoSelect";
		}
		m_stateCtrl.SetToUIStateExtra(p2, p2: true, p3: false);
		m_idTxt.text = siblingIndex.ToString();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(siblingIndex);
		m_strTxt.text = ((configDataClimbTowerDifficultyInfo != null) ? ConfigDataUtils._0024Shb(configDataClimbTowerDifficultyInfo.DescriptionStrKey) : string.Empty);
	}

	public void UpdateText(string p1)
	{
		int siblingIndex = transform.GetSiblingIndex();
		m_idTxt.text = siblingIndex.ToString();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(siblingIndex);
		string arg = ((configDataClimbTowerDifficultyInfo != null) ? ConfigDataUtils._0024Shb(configDataClimbTowerDifficultyInfo.DescriptionStrKey) : string.Empty);
		m_strTxt.text = string.Format(p1, arg);
	}
}
