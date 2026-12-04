using System.Collections.Generic;
using ProtoObject;

namespace Model;

public struct MissionData(int m_id, int m_type, int m_state)
{
	public int id = m_id;

	public MISSION_SYSTEM type = (MISSION_SYSTEM)m_type;

	public MISSION_STATE state = (MISSION_STATE)m_state;

	public List<MissionConditionData> lstCondition = new List<MissionConditionData>();
}
