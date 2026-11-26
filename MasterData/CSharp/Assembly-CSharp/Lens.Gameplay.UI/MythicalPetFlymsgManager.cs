using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PriorityQueue;

namespace Lens.Gameplay.UI;

public class MythicalPetFlymsgManager : BasePlay
{
	private bool m_hasTriggered;

	protected override void OnCreate()
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnKibossEnterRange, OnKibossEnterRange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnKibossExitRange, OnKibossExitRange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnKibossEnterRange, OnKibossEnterRange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnKibossExitRange, OnKibossExitRange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		m_hasTriggered = false;
	}

	private void OnKibossEnterRange(EWorldEvent id, VarList args)
	{
		if (!m_hasTriggered)
		{
			m_hasTriggered = true;
			AzurWorld.FlymsgManager.Enqueue("mythicalPet_flyMsg", null, isChangeSceneClear: true);
		}
	}

	private void OnKibossExitRange(EWorldEvent id, VarList args)
	{
		AzurWorld.FlymsgManager.PopFlymsg("mythicalPet_flyMsg");
		IReadOnlyList<PriorityItem> flymsgPlaying = AzurWorld.FlymsgManager.FlymsgPlaying;
		for (int i = 0; i < flymsgPlaying.Count; i++)
		{
			if (flymsgPlaying.get_Item(i).name == "mythicalPet_flyMsg")
			{
				AzurWorld.FlymsgManager.CloseFlymsg(flymsgPlaying.get_Item(i).UUID);
				break;
			}
		}
	}
}
