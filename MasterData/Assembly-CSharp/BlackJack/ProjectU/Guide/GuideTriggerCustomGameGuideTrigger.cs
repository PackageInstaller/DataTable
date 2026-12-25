using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_CustomGameGuideTrigger)]
public class GuideTriggerCustomGameGuideTrigger : GuideTrigger
{
	private int m_funcType;

	private int m_levelId;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024xob<GameFunctionType, int>(EventID.CustomGameGuideTrigger, OnTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024Zob<GameFunctionType, int>(EventID.CustomGameGuideTrigger, OnTrigger);
	}

	private void OnTrigger(GameFunctionType p1, int p2)
	{
		m_funcType = (int)p1;
		m_levelId = p2;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		if (ContainsParam(m_funcType.ToString()))
		{
			return ContainsParam(m_levelId.ToString(), 1);
		}
		return false;
	}
}
