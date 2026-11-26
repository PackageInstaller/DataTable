using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class TrialFormationSPC : SProxyComponent
{
	private int m_TeamId;

	private int m_TrialsId;

	private bool m_IsCompleted;

	protected override void OnCreate()
	{
		m_IsCompleted = false;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonExit, OnDungeonExit);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonExit, OnDungeonExit);
		RemoveTempFormation();
	}

	private void OnDungeonExit(EWorldEvent id, VarList args)
	{
		RemoveTempFormation();
	}

	public void LoadTrialFormationData()
	{
		m_IsCompleted = false;
		m_TrialsId = 0;
		RemoveTempFormation();
		TrialFormationContext trialFormationContext = GetTrialFormationContext();
		if (trialFormationContext == null)
		{
			m_IsCompleted = true;
		}
		else
		{
			ProcessTrialFormation(trialFormationContext);
		}
	}

	public bool IsCompleted()
	{
		return m_IsCompleted;
	}

	private TrialFormationContext GetTrialFormationContext()
	{
		if (targetProxy.proxyType == EWorldType.Dungeon)
		{
			return GetDungeonContext();
		}
		return null;
	}

	private TrialFormationContext GetDungeonContext()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == 0)
		{
			MJLog.LogError("设置临时编队缺少副本场景id", ELogModule.GameFlowTask);
			return null;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(curWorldId);
		if (data == null)
		{
			MJLog.LogError("找不到DungeonScene配置{0}", curWorldId, ELogModule.GameFlowTask);
			return null;
		}
		return new TrialFormationContext
		{
			TrialsId = data.trialsId
		};
	}

	private void ProcessTrialFormation(TrialFormationContext context)
	{
		if (context == null || context.TrialsId == 0)
		{
			m_IsCompleted = true;
			return;
		}
		m_TrialsId = context.TrialsId;
		TemporaryFormation temporaryFormation = TemporaryFormation.Get();
		temporaryFormation.trialsId = context.TrialsId;
		temporaryFormation.trueCallback = (int _, object _) =>
		{
			m_IsCompleted = true;
		};
		m_TeamId = AzurWorld.formationMgr.InsertTemporaryFormation(temporaryFormation);
	}

	private void RemoveTempFormation()
	{
		if (m_TeamId != 0)
		{
			AzurWorld.formationMgr.RemoveTemporaryFormation(m_TeamId);
			m_TeamId = 0;
		}
	}
}
