using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public struct SpaTimeStateData
{
	public Fix64 m_leftSpaTimeFrames;

	public Fix64 m_totalSpaTimeFrames;

	public bool m_isInSpaTimeState;

	public Fix64 _0024bsc()
	{
		return m_leftSpaTimeFrames / m_totalSpaTimeFrames;
	}
}
