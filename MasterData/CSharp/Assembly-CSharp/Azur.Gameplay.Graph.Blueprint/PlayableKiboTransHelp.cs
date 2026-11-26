using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("PlayableKiboTransHelp", 0)]
[Category("世界/解谜")]
[Description("退出变身前缓存当前奇波位置，并在切回编队清空位置账本后恢复该位置")]
public class PlayableKiboTransHelp : WorldFlowNode
{
	private FlowOutput m_Ready;

	private FlowOutput m_Fail;

	private bool m_IsWaitingMainControlSet;

	private int m_KiboEntityId;

	private Vector3 m_CachedPosition;

	private Quaternion m_CachedRotation = Quaternion.identity;

	public override string name => "滚地犰变身修复";

	protected override void RegisterPorts()
	{
		AddFlowInput("缓存退出位置", OnPrepareExit);
		m_Ready = AddFlowOutput("Ready");
		m_Fail = AddFlowOutput("Fail");
	}

	protected override void OnStop()
	{
		ClearPendingState();
	}

	private void OnPrepareExit(Flow flow)
	{
		ClearPendingState();
		PlayerManager playerMgr = AzurWorld.playerMgr;
		MyPlayerData myPlayerData = playerMgr?.myPlayerData;
		if (myPlayerData == null || myPlayerData.mainControlType != EPlayerMainControlType.KiBoTransform || myPlayerData.mainControlEntityId == 0 || !myPlayerData.TryGetControllingEntPosRot(out m_CachedPosition, out m_CachedRotation))
		{
			m_Fail.Call(flow);
			return;
		}
		m_KiboEntityId = myPlayerData.mainControlEntityId;
		m_IsWaitingMainControlSet = true;
		playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		playerMgr.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
		m_Ready.Call(flow);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args = null)
	{
		if (!m_IsWaitingMainControlSet || id != EPlayerEvent.ESetMainControl || args == null)
		{
			return;
		}
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (num == m_KiboEntityId && num2 != 0 && myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.Formation)
		{
			PositionManager positionMgr = AzurWorld.positionMgr;
			if (positionMgr == null)
			{
				ClearPendingState();
				return;
			}
			positionMgr.Set(EPosLedgerSource.SwitchControl, m_CachedPosition, m_CachedRotation);
			positionMgr.Set(EPosLedgerSource.LiveControlling, m_CachedPosition, m_CachedRotation);
			ClearPendingState();
		}
	}

	private void OnTransformMonster(EPlayerEvent id, VarList args = null)
	{
		if (m_IsWaitingMainControlSet && id == EPlayerEvent.ETransformMonsterEvent && args != null && args.GetInt(0) == 0)
		{
			ClearPendingState();
		}
	}

	private void ClearPendingState()
	{
		if (m_IsWaitingMainControlSet)
		{
			PlayerManager playerMgr = AzurWorld.playerMgr;
			playerMgr?.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			playerMgr?.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
		}
		m_IsWaitingMainControlSet = false;
		m_KiboEntityId = 0;
		m_CachedPosition = default;
		m_CachedRotation = Quaternion.identity;
	}
}
