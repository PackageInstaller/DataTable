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

	public void UpdateSelect(int _1)
	{
		int siblingIndex = transform.GetSiblingIndex();
		string text = "Finished";
		if (_1 == siblingIndex)
		{
			text = "Current";
		}
		else if (XuanYuanSelectDifficultyUIController.GetServerDifficulty() < siblingIndex)
		{
			text = "Locked";
		}
		else if (_1 < siblingIndex)
		{
			text = "NoSelect";
		}
		m_stateCtrl.SetToUIStateExtra(text, true, false);
		m_idTxt.text = siblingIndex.ToString();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(siblingIndex);
		m_strTxt.text = ((configDataClimbTowerDifficultyInfo != null) ? ConfigDataUtils._0024MGb(configDataClimbTowerDifficultyInfo.DescriptionStrKey) : string.Empty);
	}

	public void UpdateText(string _1)
	{
		int siblingIndex = transform.GetSiblingIndex();
		m_idTxt.text = siblingIndex.ToString();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(siblingIndex);
		string arg = ((configDataClimbTowerDifficultyInfo != null) ? ConfigDataUtils._0024MGb(configDataClimbTowerDifficultyInfo.DescriptionStrKey) : string.Empty);
		m_strTxt.text = string.Format(_1, arg);
	}
}
