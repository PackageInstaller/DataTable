using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class EventRoomComponent : BaseComponent
{
	private WorldMapComponent m_WorldMapComponent => m_Entity.GetComponent<WorldMapComponent>();

	private UIFlowComponent m_UIFlowComponent => m_Entity.GetComponent<UIFlowComponent>();

	protected override void OnCreate()
	{
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeEventSelectRsp, OnSocket_CSProtoRogueLikeEventSelectRsp);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeEventSelectRsp, OnSocket_CSProtoRogueLikeEventSelectRsp);
	}

	protected override void OnReadyForPlayLogic()
	{
	}

	private void OnSocket_CSProtoRogueLikeEventSelectRsp(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeEventSelectRsp sCRogueLikeEventSelectRsp))
		{
			return;
		}
		m_UIFlowComponent.SyncEventSelect(sCRogueLikeEventSelectRsp);
		if (sCRogueLikeEventSelectRsp.effectCaseType == 1)
		{
			TDRogueEmergenciesEffectcase data = TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>.GetData((int)sCRogueLikeEventSelectRsp.effectCaseId);
			List<int> effectcasepara = data.effectcasepara;
			if (effectcasepara == null || effectcasepara.Count == 0)
			{
				MJLog.LogError("[事件效果：{0}参数配置有误]", data, ELogModule.Rogue);
				return;
			}
			List<int> list = new List<int>();
			list.Add(effectcasepara.get_Item(0));
			m_WorldMapComponent.CreateWorldMapByTag(list);
		}
	}
}
