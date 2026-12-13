using BlackJack.ConfigData;

namespace ProjectU.LogicComp.DataStruct;

public class RiftBattleLevelInfo
{
	public int m_sectionId;

	public RiftSectionGradeType m_grade;

	public int m_challengeNums;

	public RiftBattleLevelInfo(int _1)
	{
		m_sectionId = _1;
		m_challengeNums = 0;
		m_grade = RiftSectionGradeType.RiftSectionGradeType_None;
	}

	public void Reset()
	{
		m_challengeNums = 0;
		m_grade = RiftSectionGradeType.RiftSectionGradeType_None;
	}
}
