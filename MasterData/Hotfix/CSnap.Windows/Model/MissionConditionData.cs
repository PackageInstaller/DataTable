namespace Model;

public struct MissionConditionData(int m_id, bool completed, int m_value)
{
	public int id = m_id;

	public bool isCompleted = completed;

	public int value = m_value;
}
