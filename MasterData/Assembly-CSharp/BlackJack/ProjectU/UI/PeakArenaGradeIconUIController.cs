using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaGradeIconUIController : MonoBehaviour
{
	[SerializeField]
	private Text m_numText;

	private string m_path;

	public void Init(string _1)
	{
		m_path = _1;
	}

	public bool IsSamePath(string _1)
	{
		return m_path == _1;
	}

	public void SetNumTextByGrade(int _1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		string numText = string.Empty;
		if (configDataPeakArenaDanInfo != null)
		{
			numText = configDataPeakArenaDanInfo.MinorLv;
		}
		SetNumText(numText);
	}

	public void SetNumText(string _1)
	{
		if (!(m_numText == null))
		{
			if (string.IsNullOrEmpty(_1))
			{
				m_numText.enabled = false;
				return;
			}
			m_numText.text = _1;
			m_numText.enabled = true;
		}
	}
}
