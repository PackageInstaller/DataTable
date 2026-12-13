using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActorBuffStoreValueChange : ActionProcess
{
	public int m_bufInstanceId;

	public int m_bufId;

	public int m_storeValue1;

	public int m_storeValue2;

	public int m_storeValue3;

	public int m_storeValue4;

	public float m_storeValue5;

	public ActionProcessActorBuffStoreValueChange(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ActorBuffStoreValueChange;
	}
}
