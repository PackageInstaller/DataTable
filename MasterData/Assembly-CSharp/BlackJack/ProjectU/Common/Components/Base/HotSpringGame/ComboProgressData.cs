using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public struct ComboProgressData
{
	public Fix64 m_currentComboScore;

	public Fix64 m_totalNeedComboScoreStartSpaTime;

	public Fix64 _0024Bsc()
	{
		return m_currentComboScore / m_totalNeedComboScoreStartSpaTime;
	}
}
