using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_CharacterListPanelOpen)]
public class GuideTriggerCharacterListPanelOpen : GuideTrigger
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024Wob<CharacterListMode>(EventID.CharacterListPanelOpened, OnCharacterListPanelOpened);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024zob<CharacterListMode>(EventID.CharacterListPanelOpened, OnCharacterListPanelOpened);
	}

	private void OnCharacterListPanelOpened(CharacterListMode p1)
	{
		if (p1 == CharacterListMode.ListMode)
		{
			TryTrigger();
		}
	}

	protected override bool CheckTrigger()
	{
		return true;
	}
}
