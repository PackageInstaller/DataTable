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
		Singleton<EventManager>.Instance._0024NNb<GameFunctionType, int>(EventID.CustomGameGuideTrigger, OnTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024qNb<GameFunctionType, int>(EventID.CustomGameGuideTrigger, OnTrigger);
	}

	private void OnTrigger(GameFunctionType _1, int _1)
	{
		m_funcType = (int)_1;
		m_levelId = _1;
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
