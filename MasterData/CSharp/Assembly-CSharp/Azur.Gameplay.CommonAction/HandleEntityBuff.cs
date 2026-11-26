using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class HandleEntityBuff : BaseCommonAction
{
	private int buffId;

	private bool isAdd;

	private int m_worldMapId;

	private int m_triggerEntityId;

	private int m_targetEntityId;

	protected override void OnExecute()
	{
		HandleEntityBuffData handleEntityBuffData = GetConfigData<HandleEntityBuffData>();
		if (handleEntityBuffData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		buffId = handleEntityBuffData.buffId;
		isAdd = handleEntityBuffData.isAdd;
		if (!m_CommonBlackBoard.GetValue<int>("worldMapId", out m_worldMapId))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (m_worldMapId != 0 && !m_CommonBlackBoard.GetValue<int>("entityIdTrigger", out m_triggerEntityId))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (m_CommonBlackBoard.GetValue<int>("entityIdTarget", out m_targetEntityId))
		{
			int triggerEntityId = ((m_worldMapId == 0) ? m_targetEntityId : m_triggerEntityId);
			if (isAdd)
			{
				AzurWorld.AreaTriggerBuffMgr.TryTriggerAddBuff(triggerEntityId, m_targetEntityId, m_worldMapId, buffId);
			}
			else
			{
				AzurWorld.AreaTriggerBuffMgr.TryTriggerRemoveBuff(triggerEntityId, m_targetEntityId, m_worldMapId, buffId);
			}
		}
		else
		{
			if (!m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value) || value == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				IAreaUint areaUint = value.get_Item(i);
				if (areaUint != null)
				{
					int logShowId = areaUint.GetLogShowId();
					int triggerEntityId2 = ((m_worldMapId == 0) ? logShowId : m_triggerEntityId);
					if (isAdd)
					{
						AzurWorld.AreaTriggerBuffMgr.TryTriggerAddBuff(triggerEntityId2, logShowId, m_worldMapId, buffId);
					}
					else
					{
						AzurWorld.AreaTriggerBuffMgr.TryTriggerRemoveBuff(triggerEntityId2, logShowId, m_worldMapId, buffId);
					}
				}
			}
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
