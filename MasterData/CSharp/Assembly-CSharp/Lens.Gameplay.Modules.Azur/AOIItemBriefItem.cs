using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemBriefItem : AOIItemBase
{
	private Action<AOIItemBriefItem> m_RemoveSelfCb;

	private Action<AOIBaseInfo, AOIWorldMapCreateData> m_CreateEntityCb;

	private AOIBaseInfo m_AOICreateData;

	private AOIWorldMapCreateData m_EntityCreateData;

	public override void OnReset()
	{
		base.OnReset();
		m_RemoveSelfCb = null;
		m_CreateEntityCb = null;
		m_EntityCreateData = default;
		m_AOICreateData = default;
	}

	public override bool NeedLoadedInLoading(List<int> worldMapWhiteList)
	{
		return true;
	}

	public override int GetLogicId()
	{
		return m_EntityCreateData.worldMapId;
	}

	public void Init(AOIBaseInfo data, AOIWorldMapCreateData createData, Action<AOIItemBase> removeSelfCb)
	{
		m_AOICreateData = data;
		SetPos(data.pos);
		m_EntityCreateData = createData;
		m_RemoveSelfCb = removeSelfCb;
	}

	protected override void OnItemInRange()
	{
		m_CreateEntityCb?.Invoke(m_AOICreateData, m_EntityCreateData);
		m_RemoveSelfCb?.Invoke(this);
	}
}
