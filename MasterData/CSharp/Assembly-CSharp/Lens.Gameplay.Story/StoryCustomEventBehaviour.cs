using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCustomEventBehaviour : PlayableBehaviour
{
	[Serializable]
	public class StoryCustomEventParam
	{
		public int intValue1;

		public int intValue2;

		public int intValue3;

		public float floatValue1;

		public float floatValue2;

		public float floatValue3;

		public string stringValue1 = "";

		public string stringValue2 = "";

		public string stringValue3 = "";
	}

	public string eventName = "";

	public StoryCustomEventParam param = new StoryCustomEventParam();

	private bool m_IsPlay;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (m_IsPlay)
		{
			return;
		}
		m_IsPlay = true;
		if (eventName == "PlayQVOSystemIntoBattle")
		{
			EntityHandle entityHandle = null;
			ulong value = 0uL;
			switch (param.intValue1)
			{
			case 0:
				StoreManager.GetStore<KiboArenaStore>().firstPickInfo.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out value);
				if (value != 0L)
				{
					entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
				}
				break;
			case 1:
			{
				Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
				int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
				firstPickInfo.TryGetValue(enemyId, out value);
				if (value != 0L)
				{
					entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
				}
				break;
			}
			}
			if (entityHandle != null && entityHandle.IsValid())
			{
				GameAudioManager.PlaySound("Play_QVO_Battle_" + entityHandle.entity.data.configId + "_IntoBattle_QBF", entityHandle.GetEntity<AliveEntity>().model.gameObject);
			}
		}
		else if (EventAdapter<EStoryEvent>.instance != null)
		{
			VarList varList = VarList.Get();
			varList.AddString(eventName);
			varList.AddObject(param);
			varList.AddBool(value: true);
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.TimelineClipCustomEvent, varList);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_IsPlay)
		{
			m_IsPlay = false;
			if (EventAdapter<EStoryEvent>.instance != null)
			{
				VarList varList = VarList.Get();
				varList.AddString(eventName);
				varList.AddObject(param);
				varList.AddBool(value: false);
				EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.TimelineClipCustomEvent, varList);
			}
		}
	}
}
