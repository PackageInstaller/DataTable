using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudKiboDuelGroupComponent : HudSubBaseComponent
{
	public GameObject goSucc;

	private int groupId;

	private List<int> levelList = new List<int>();

	private KiBoDuelStore m_petDuelStore;

	public override void Init(HudSysView view)
	{
		base.Init(view);
		EventAdapter<EKiboDuelStoreEvent>.instance.Listen(EKiboDuelStoreEvent.areaLevelChanged, onEvent_areaLevelChanaged);
		EventAdapter<EKiboDuelStoreEvent>.instance.Listen(EKiboDuelStoreEvent.refreshFormationInfo, onEvent_areaLevelChanaged);
		m_petDuelStore = StoreManager.GetStore<KiBoDuelStore>();
	}

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		EventAdapter<EKiboDuelStoreEvent>.instance.Cancel(EKiboDuelStoreEvent.areaLevelChanged, onEvent_areaLevelChanaged);
		EventAdapter<EKiboDuelStoreEvent>.instance.Cancel(EKiboDuelStoreEvent.refreshFormationInfo, onEvent_areaLevelChanaged);
	}

	public override void Refresh()
	{
		if (m_UserToken != null)
		{
			if (m_UserToken is KiboDuelGroupToken kiboDuelGroupToken)
			{
				groupId = kiboDuelGroupToken.groupId;
			}
			if (goSucc != null)
			{
				bool active = m_petDuelStore.IsGroupAllSuccessClear(groupId);
				goSucc.SetActive(active);
			}
			CheckVisible();
		}
	}

	private void onEvent_areaLevelChanaged(EKiboDuelStoreEvent e, VarList v)
	{
		Refresh();
	}

	public void CheckVisible()
	{
		bool visible = m_petDuelStore.IsLevelGroupUnlock(groupId);
		m_View.SetVisible(visible);
	}
}
