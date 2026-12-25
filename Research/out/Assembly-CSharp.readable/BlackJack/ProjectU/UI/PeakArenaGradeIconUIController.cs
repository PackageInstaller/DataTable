using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaGradeIconUIController : MonoBehaviour
{
	[SerializeField]
	private Text m_numText;

	private string m_path;

	public void Init(string p1)
	{
		m_path = p1;
	}

	public bool IsSamePath(string p1)
	{
		return m_path == p1;
	}

	public void SetNumTextByGrade(int p1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		string numText = string.Empty;
		if (configDataPeakArenaDanInfo != null)
		{
			numText = configDataPeakArenaDanInfo.MinorLv;
		}
		SetNumText(numText);
	}

	public void SetNumText(string p1)
	{
		if (!(m_numText == null))
		{
			if (string.IsNullOrEmpty(p1))
			{
				m_numText.enabled = false;
				return;
			}
			m_numText.text = p1;
			m_numText.enabled = true;
		}
	}
}
