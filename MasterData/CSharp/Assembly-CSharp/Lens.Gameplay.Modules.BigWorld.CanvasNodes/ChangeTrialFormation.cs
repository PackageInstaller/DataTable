using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("添加临时编队")]
[Name("添加临时编队", 0)]
public class ChangeTrialFormation : ActionTask
{
	[Name("试用编队开关", 0)]
	public bool isOn = true;

	[Name("试用编队表ID", 0)]
	public int trialsId;

	private bool m_RequestCompleted;

	private bool m_FormationReady;

	private bool m_ActionEnded;

	protected override string info => "添加临时编队";

	protected override void OnExecute()
	{
		if (isOn)
		{
			if (trialsId <= 0)
			{
				EndAction();
				return;
			}
			ResetWaitState();
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, Reconnect);
			AzurWorld.formationMgr.AddNewFormation(trialsId, TrueCall);
		}
		else
		{
			AzurWorld.formationMgr.ClearAllTemporaryFormations();
			EndAction();
		}
	}

	private void Reconnect(EGameConnectStatus id, VarList args)
	{
		if (isOn)
		{
			if (trialsId > 0)
			{
				ResetWaitState();
				AzurWorld.formationMgr.AddNewFormation(trialsId, TrueCall);
			}
		}
		else
		{
			AzurWorld.formationMgr.ClearAllTemporaryFormations();
		}
	}

	private void TrueCall(int errorcode, object msgdata)
	{
		m_RequestCompleted = true;
		TryEndAction();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_RequestCompleted)
		{
			m_FormationReady = true;
			TryEndAction();
		}
	}

	private void TryEndAction()
	{
		if (!m_ActionEnded && m_RequestCompleted && m_FormationReady)
		{
			m_ActionEnded = true;
			EndAction();
		}
	}

	private void ResetWaitState()
	{
		m_RequestCompleted = false;
		m_FormationReady = false;
		m_ActionEnded = false;
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, Reconnect);
	}
}
